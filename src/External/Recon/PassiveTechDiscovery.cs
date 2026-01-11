using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Linq;
using engine.ApiClients;
using DnsClient;
using DnsClient.Protocol;
using engine.External;
using engine.UI;
using Spectre.Console;

namespace engine.External.Recon
{
    public class PassiveTechDiscovery
    {
        public class SubDomain
        {
            [JsonPropertyName("id")]
            public int Id { get; set; }

            [JsonPropertyName("subdomain")]
            public string? SubdomainName { get; set; }
        }

        public class TechnologyStack
        {
            public int SubdomainId { get; set; }
            public List<string> Ips { get; set; } = new();
            public List<string> Cnames { get; set; } = new();
            public string? Identified { get; set; }
            public int RiskScore { get; set; } = 0;
        }

        private static string GetRootDomain(string cname)
        {
            if (string.IsNullOrEmpty(cname))
                return string.Empty;

            cname = cname.TrimEnd('.').ToLowerInvariant();

            var parts = cname.Split('.');
            if (parts.Length < 2)
               return cname;

            return string.Join(".", parts[^2], parts[^1]);
        }

        public static async Task Run(string domain, string target)
        {
            string baseUrl = History.GetApiUrl();
            SpectreDisplay.ShowDiscoveryProgress($"Fetching subdomains from target: {target}");

            var client = new HttpClient();
            string apiUrl = $"{baseUrl}/api/{target}/subdomains";

            var results = new List<TechnologyStack>();
            var lookup = new LookupClient();

            try
            {
                // Fetch JSON from API
                string response = await client.GetStringAsync(apiUrl);

                // Deserialize JSON
                List<SubDomain>? subdomains = JsonSerializer.Deserialize<List<SubDomain>>(response);

                if (subdomains == null || subdomains.Count == 0)
                {
                    SpectreDisplay.ShowError("No subdomains found.");
                    return;
                }

                subdomains.Sort((a, b) => a.Id.CompareTo(b.Id));
                SpectreDisplay.ShowSuccess($"Found {subdomains.Count} subdomains for analysis");

                // Analyze subdomains without nested progress
                AnsiConsole.MarkupLine($"[green]Analyzing {subdomains.Count} subdomains...[/]");

                foreach (var subdomain in subdomains)
                {
                    AnsiConsole.MarkupLine($"[dim]Analyzing: {subdomain.SubdomainName}[/]");
                    
                    var record = new TechnologyStack
                    {
                        SubdomainId = subdomain.Id,
                    };

                    if (!string.IsNullOrEmpty(subdomain.SubdomainName))
                    {
                        try
                        {
                            // Resolve IPs
                            IPAddress[] addresses = Dns.GetHostAddresses(subdomain.SubdomainName);
                            foreach (var addr in addresses)
                            {
                                record.Ips.Add(addr.ToString());
                            }
                            
                            if (record.Ips.Any())
                            {
                                SpectreDisplay.ShowDiscoveryProgress($"Resolved {subdomain.SubdomainName} to {record.Ips.Count} IP(s)");
                            }
                        }
                        catch (Exception)
                        {
                            // IP resolution failure is common, don't spam errors
                        }

                        try
                        {
                            // resolve Cnames
                            var cnameResult = await lookup.QueryAsync(subdomain.SubdomainName, QueryType.CNAME);
                            var identifiedSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                            foreach (var cnameRecord in cnameResult.Answers.CnameRecords())
                            {
                                var cname = cnameRecord.CanonicalName.Value.TrimEnd('.');
                                record.Cnames.Add(cname);
                                string saas = GetRootDomain(cname);
                                if (!string.IsNullOrEmpty(saas))
                                {
                                    identifiedSet.Add(saas);
                                    SpectreDisplay.ShowSuccess($"Identified technology: {saas} for {subdomain.SubdomainName}");
                                }
                            }

                            record.Identified = string.Join(",", identifiedSet);
                        }
                        catch (Exception)
                        {
                            // CNAMEs are optional, so we don't show error for every failure
                        }
                    }

                    results.Add(record);
                    
                    // Small delay to make progress visible
                    await Task.Delay(50);
                }

                SpectreDisplay.ShowSuccess($"Technology discovery completed for {subdomains.Count} subdomains");

                // Display results summary
                var totalIps = results.Sum(r => r.Ips.Count);
                var totalCnames = results.Sum(r => r.Cnames.Count);
                var techCount = results.Count(r => !string.IsNullOrEmpty(r.Identified));
                
                SpectreDisplay.ShowScanSummary(subdomains.Count, totalIps, totalCnames, techCount);

                // Show detailed tech stack table if we have interesting results
                var interestingResults = results.Where(r => r.Ips.Any() || !string.IsNullOrEmpty(r.Identified)).Take(15).ToList();
                
                if (interestingResults.Any())
                {
                    var techTable = new Table()
                        .Border(TableBorder.Rounded)
                        .BorderColor(Color.Blue)
                        .Title("[bold yellow]🔧 Technology Stack Discovery[/]");

                    techTable.AddColumn("[bold]Subdomain[/]");
                    techTable.AddColumn("[bold]IPs[/]");
                    techTable.AddColumn("[bold]Technologies[/]");

                    foreach (var result in interestingResults)
                    {
                        var subdomain = subdomains.First(s => s.Id == result.SubdomainId);
                        techTable.AddRow(
                            $"[aqua]{subdomain.SubdomainName}[/]",
                            string.Join("\n", result.Ips.Take(2)) + (result.Ips.Count > 2 ? "\n..." : ""),
                            result.Identified ?? "[dim]None detected[/]"
                        );
                    }

                    AnsiConsole.Write(techTable);
                }
            }
            catch (HttpRequestException ex)
            {
                SpectreDisplay.ShowError($"HTTP Request failed: {ex.Message}");
                return;
            }
            catch (JsonException ex)
            {
                SpectreDisplay.ShowError($"Failed to deserialize JSON: {ex.Message}");
                return;
            }
            catch (Exception ex)
            {
                SpectreDisplay.ShowError($"Unexpected error: {ex.Message}");
                return;
            }

            try
            {
                SpectreDisplay.ShowDiscoveryProgress("Saving technology discovery results...");
                
                var payload = JsonSerializer.Serialize(results);
                var content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");
                string postUrl = $"{baseUrl}/api/{target}/subdomains/discoveries/";

                var postResponse = await client.PostAsync(postUrl, content);

                if (postResponse.IsSuccessStatusCode)
                {
                    SpectreDisplay.ShowSuccess("Technology discovery results saved to database successfully");
                }
                else
                {
                    SpectreDisplay.ShowError($"Failed to save results. StatusCode: {postResponse.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                SpectreDisplay.ShowError($"Error sending results to API: {ex.Message}");
            }
        }
    }
}