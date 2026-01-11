using System;
using System.Threading.Tasks;
using engine.External.Recon;
using engine.ApiClients;
using engine.UI;
using System.Text.Json;
using Spectre.Console;

namespace engine.External
{
    public class ExternalScan
    {
        public static async Task Run()
        {
            AnsiConsole.Clear();
            SpectreDisplay.ShowHeader("External Reconnaissance Scan");

            string targetName = await getTargetName();
            if (string.IsNullOrEmpty(targetName))
                return;

            string domain = getDomainName();
            if (string.IsNullOrEmpty(domain))
                return;

            // Create a progress task
            await AnsiConsole.Progress()
                .StartAsync(async ctx =>
                {
                    // Define tasks
                    var subdomainTask = ctx.AddTask("[green]Subdomain Discovery[/]");
                    var techDiscoveryTask = ctx.AddTask("[blue]Technology Discovery[/]");
                    var networkTask = ctx.AddTask("[yellow]Network Analysis[/]");

                    // Subdomain discovery
                    subdomainTask.StartTask();
                    SpectreDisplay.ShowDiscoveryProgress($"Performing reconnaissance on {domain}...");
                    var subdomains = await SubDomain.Run(domain, targetName);
                    subdomainTask.StopTask();
                    SpectreDisplay.ShowSuccess($"Discovered {subdomains.Length} subdomains");

                    // Technology discovery
                    techDiscoveryTask.StartTask();
                    SpectreDisplay.ShowDiscoveryProgress("Performing passive technology discovery...");
                    await PassiveTechDiscovery.Run(domain, targetName);
                    techDiscoveryTask.StopTask();
                    SpectreDisplay.ShowSuccess("Technology discovery completed");

                    // Network analysis
                    networkTask.StartTask();
                    SpectreDisplay.ShowDiscoveryProgress("Starting network traffic analysis...");
                    await NetworkTraffic.Run(domain);
                    networkTask.StopTask();
                    SpectreDisplay.ShowSuccess("Network analysis completed");
                });

            SpectreDisplay.ShowSuccess("External scan complete! 🎉");
            
            // Offer to view results immediately
            var viewResults = AnsiConsole.Confirm("[cyan]Would you like to view the discovered subdomains now?[/]");
            if (viewResults)
            {
                try
                {
                    var targetData = await GetTargetData(targetName);
                    if (targetData?.Subdomains.Any() == true)
                    {
                        SpectreDisplay.ShowSubdomainTree(targetData);
                    }
                    else
                    {
                        SpectreDisplay.ShowError("No subdomain data found to display.");
                    }
                }
                catch (Exception ex)
                {
                    SpectreDisplay.ShowError($"Error displaying results: {ex.Message}");
                }
            }
        }

        internal static async Task<string> getTargetName()
        {
            var targetName = AnsiConsole.Ask<string>("[cyan]🎯 Enter target name:[/]");

            if (string.IsNullOrEmpty(targetName))
            {
                SpectreDisplay.ShowError("Target name is required to proceed.");
                return string.Empty;
            }

            try
            {
                string url = "http://raiderredapi.test/api/targets";
                string payload = JsonSerializer.Serialize(new {
                    name = targetName,
                });

                var api = new APIClient();
                var result = await api.PostAsync(url, payload);

                if (result == "Sending to api failed")
                {
                    SpectreDisplay.ShowError("Failed to send target to API");
                    return string.Empty;
                }

                SpectreDisplay.ShowSuccess($"Target '{targetName}' registered successfully");
                return targetName;
            }
            catch (Exception ex)
            {
                SpectreDisplay.ShowError($"Error registering target: {ex.Message}");
                return string.Empty;
            }
        }

        internal static string getDomainName()
        {
            var domain = AnsiConsole.Ask<string>("[cyan]🌐 Enter target domain:[/]");
            
            if (string.IsNullOrEmpty(domain))
            {
                SpectreDisplay.ShowError("Domain is required to proceed.");
                return string.Empty;
            }

            SpectreDisplay.ShowSuccess($"Domain '{domain}' set for scanning");
            return domain;
        }

        private static async Task<engine.Models.TargetInfo?> GetTargetData(string targetName)
        {
            try
            {
                var client = new System.Net.Http.HttpClient();
                string baseUrl = History.GetApiUrl();
                string apiUrl = $"{baseUrl}/api/{targetName}/subdomains";

                string response = await client.GetStringAsync(apiUrl);
                var subdomains = System.Text.Json.JsonSerializer.Deserialize<List<engine.Models.SubdomainDiscovery>>(response);

                return new engine.Models.TargetInfo
                {
                    Name = targetName,
                    Domain = ExtractDomainFromSubdomains(subdomains),
                    Subdomains = subdomains ?? new List<engine.Models.SubdomainDiscovery>()
                };
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static string ExtractDomainFromSubdomains(List<engine.Models.SubdomainDiscovery>? subdomains)
        {
            if (subdomains?.Any() == true)
            {
                var firstSubdomain = subdomains.First().SubdomainName;
                if (!string.IsNullOrEmpty(firstSubdomain))
                {
                    var parts = firstSubdomain.Split('.');
                    if (parts.Length >= 2)
                    {
                        return string.Join(".", parts.Skip(Math.Max(0, parts.Length - 2)));
                    }
                }
            }
            return "Unknown";
        }
    }
}