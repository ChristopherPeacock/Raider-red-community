using System;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text.Json;
using System.Collections.Generic;
using engine.ApiClients;
using engine.External;
using engine.UI;
using Spectre.Console;

namespace engine.External.Recon
{
    class SubDomain
    {
        public static async Task<string[]> Run(string domain, string targetName)
        {
            string baseUrl = History.GetApiUrl();
            var subDomainsList = new List<string>();
            string rootDomain = Filter(domain);
            string testSubdomain = "www." + rootDomain;

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 " +
                "(KHTML, like Gecko) Chrome/58.0.3029.110 Safari/537.3");

            SpectreDisplay.ShowDiscoveryProgress($"Testing connectivity to {testSubdomain}...");

            // Check if the "www" subdomain is alive before moving further
            if (await IsAlive("https://" + testSubdomain, client))
            {
                SpectreDisplay.ShowSuccess($"Found accessible subdomain: {testSubdomain}");
                SpectreDisplay.ShowDiscoveryProgress($"Querying certificate transparency logs for {rootDomain}...");

                string certLogUrl = $"https://crt.sh/?q=%25.{rootDomain}&output=json";
                
                try
                {
                    string response = await client.GetStringAsync(certLogUrl);

                    using var doc = JsonDocument.Parse(response);
                    HashSet<string> uniqueSubdomains = new HashSet<string>();

                    // Process certificate data without nested status
                    AnsiConsole.MarkupLine("[dim]Processing certificate data...[/]");
                    foreach (var item in doc.RootElement.EnumerateArray())
                    {
                        if (item.TryGetProperty("name_value", out var nameProperty))
                        {
                            string nameValue = nameProperty.GetString();
                            if (!string.IsNullOrWhiteSpace(nameValue))
                            {
                                var subs = nameValue.Split('\n', StringSplitOptions.RemoveEmptyEntries);

                                foreach (var sub in subs)
                                {
                                    string cleaned = sub.Trim();
                                    if (uniqueSubdomains.Add(cleaned))
                                    {
                                        AnsiConsole.MarkupLine($"[dim]Discovered: {cleaned}[/]");
                                        subDomainsList.Add(cleaned);
                                        
                                        // Add small delay to make progress visible
                                        await Task.Delay(10);
                                    }
                                }
                            }
                        }
                    }

                    SpectreDisplay.ShowSuccess($"Discovered {subDomainsList.Count} unique subdomains");

                    // Display subdomain list in a nice format
                    if (subDomainsList.Count > 0)
                    {
                        var table = new Table()
                            .Border(TableBorder.Rounded)
                            .BorderColor(Color.Green)
                            .Title($"[bold yellow]🔍 Discovered Subdomains for {rootDomain}[/]");

                        table.AddColumn("[bold]Subdomain[/]");
                        
                        var displayCount = Math.Min(10, subDomainsList.Count);
                        for (int i = 0; i < displayCount; i++)
                        {
                            table.AddRow($"[aqua]{subDomainsList[i]}[/]");
                        }
                        
                        if (subDomainsList.Count > 10)
                        {
                            table.AddRow($"[dim]... and {subDomainsList.Count - 10} more[/]");
                        }

                        AnsiConsole.Write(table);
                    }

                    // Save to API
                    SpectreDisplay.ShowDiscoveryProgress("Saving results to database...");
                    
                    string url = $"{baseUrl}/api/subdomains";
                    string payload = JsonSerializer.Serialize(new
                    {
                        target = targetName,
                        subdomains = subDomainsList
                    });

                    var api = new APIClient();
                    var result = await api.PostAsync(url, payload);

                    if (result == "Sending to api failed")
                    {
                        string fileName = $"subdomains_{rootDomain}.txt";
                        await File.WriteAllLinesAsync(fileName, subDomainsList);
                        SpectreDisplay.ShowError($"API save failed. Subdomains saved to {fileName}");
                    }
                    else
                    {
                        SpectreDisplay.ShowSuccess("Results saved to database successfully");
                    }

                    return subDomainsList.ToArray();
                }
                catch (Exception ex)
                {
                    SpectreDisplay.ShowError($"Error querying certificate logs: {ex.Message}");
                    return subDomainsList.ToArray();
                }
            }

            SpectreDisplay.ShowError($"No response from {testSubdomain}");
            return subDomainsList.ToArray();
        }

        private static string Filter(string domain)
        {
            // Normalize domain (remove http/https and leading www.)
            domain = domain.Replace("https://", "").Replace("http://", "");

            if (domain.StartsWith("www.", StringComparison.OrdinalIgnoreCase))
                domain = domain.Substring(4);

            return domain;
        }

        private static async Task<bool> IsAlive(string url, HttpClient client)
        {
            try
            {
                var response = await client.GetAsync(url);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}