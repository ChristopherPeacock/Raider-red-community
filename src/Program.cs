using engine.External;
using engine.UI;
using engine;
using Spectre.Console;

namespace engine
{
    class Program
    {
        static async Task Main(string[] args)
        {
            AnsiConsole.Clear();

            while (true)
            {
                AnsiConsole.Clear();
                
                Banner.DisplayCompact();
                
                // Create a selection prompt with SpectreConsole
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[yellow]🎯 Select an operation:[/]")
                        .PageSize(10)
                        .MoreChoicesText("[grey](Move up and down to reveal more options)[/]")
                        .AddChoices(new[] {
                            "📜 History",
                            "🌐 External Scan", 
                            "🔍 Internal Scan",
                            "🔧 Settings",
                            "📊 View Subdomain Tree",
                            "🎭 Demo: Show Sample Results",
                            "🚪 Exit"
                        }));

                switch (choice)
                {
                    case "📜 History":
                        await History.Show();
                        break;
                    case "🌐 External Scan":
                        await ExternalScan.Run();
                        break;
                    case "🔍 Internal Scan":
                        SpectreDisplay.ShowDiscoveryProgress("Performing internal scan...");
                        break;
                    case "🔧 Settings":
                        SpectreDisplay.ShowDiscoveryProgress("Opening settings menu...");
                        Settings.Show();
                        break;
                    case "📊 View Subdomain Tree":
                        await ShowSubdomainTreeMenu();
                        break;
                    case "🎭 Demo: Show Sample Results":
                        engine.Utilities.DemoDataGenerator.DisplaySampleTree();
                        break;
                    case "🚪 Exit":
                        SpectreDisplay.ShowSuccess("Goodbye! 👋");
                        return;
                    default:
                        SpectreDisplay.ShowError("Unknown command");
                        break;
                }
                
                if (choice != "🚪 Exit")
                {
                    AnsiConsole.WriteLine();
                    AnsiConsole.MarkupLine("[dim]Press any key to continue...[/]");
                    Console.ReadKey();
                }
            }
        }

        private static async Task ShowSubdomainTreeMenu()
        {
            try
            {
                SpectreDisplay.ShowHeader("Subdomain Discovery Viewer");
                
                // Get available targets
                var targets = await GetAvailableTargets();
                
                if (!targets.Any())
                {
                    SpectreDisplay.ShowError("No targets found. Please run an external scan first.");
                    return;
                }

                var selectedTarget = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[cyan]🎯 Select a target to view:[/]")
                        .AddChoices(targets));

                await DisplaySubdomainData(selectedTarget);
            }
            catch (Exception ex)
            {
                SpectreDisplay.ShowError($"Error loading subdomain data: {ex.Message}");
            }
        }

        private static async Task<List<string>> GetAvailableTargets()
        {
            try
            {
                var request = new engine.ApiClients.APIClient();
                string apiUrl = engine.External.History.GetApiUrl();
                string fullUrl = $"{apiUrl}/api/history";
                
                var response = await request.GetAsync(fullUrl);
                var dataArray = Newtonsoft.Json.Linq.JArray.Parse(response);

                return dataArray?.Select(item => item["name"]?.ToString())
                              .Where(name => !string.IsNullOrEmpty(name))
                              .ToList() ?? new List<string>();
            }
            catch (Exception)
            {
                return new List<string>();
            }
        }

        private static async Task DisplaySubdomainData(string targetName)
        {
            try
            {
                SpectreDisplay.ShowDiscoveryProgress($"Loading data for {targetName}...");
                
                var targetData = await GetTargetWithSubdomains(targetName);
                
                if (targetData == null)
                {
                    SpectreDisplay.ShowError($"No data found for target: {targetName}");
                    return;
                }

                var displayChoice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[yellow]📊 How would you like to view the data?[/]")
                        .AddChoices(new[] {
                            "🌳 Tree View",
                            "📋 Table View",
                            "📈 Summary Only"
                        }));

                switch (displayChoice)
                {
                    case "🌳 Tree View":
                        SpectreDisplay.ShowSubdomainTree(targetData);
                        break;
                    case "📋 Table View":
                        SpectreDisplay.ShowSubdomainTable(targetData.Subdomains);
                        break;
                    case "📈 Summary Only":
                        var ipCount = targetData.Subdomains.Sum(s => s.Ips.Count);
                        var cnameCount = targetData.Subdomains.Sum(s => s.Cnames.Count);
                        var techCount = targetData.Subdomains.Count(s => !string.IsNullOrEmpty(s.Identified));
                        SpectreDisplay.ShowScanSummary(targetData.Subdomains.Count, ipCount, cnameCount, techCount);
                        break;
                }
            }
            catch (Exception ex)
            {
                SpectreDisplay.ShowError($"Error displaying data: {ex.Message}");
            }
        }

        private static async Task<engine.Models.TargetInfo?> GetTargetWithSubdomains(string targetName)
        {
            try
            {
                var client = new HttpClient();
                string baseUrl = engine.External.History.GetApiUrl();
                
                SpectreDisplay.ShowDiscoveryProgress($"Loading target data for {targetName}...");

                // Get target data with subdomains and discoveries
                string apiUrl = $"{baseUrl}/api/targets/{targetName}";
                string response = await client.GetStringAsync(apiUrl);
                var targetResponse = System.Text.Json.JsonSerializer.Deserialize<engine.Models.TargetApiResponse>(response);

                if (targetResponse?.Subdomains == null || !targetResponse.Subdomains.Any())
                {
                    SpectreDisplay.ShowError("No subdomains found for this target.");
                    return null;
                }

                SpectreDisplay.ShowDiscoveryProgress($"Processing {targetResponse.Subdomains.Count} subdomains with discovery data...");

                // Convert API response to our domain models
                var subdomains = new List<engine.Models.SubdomainDiscovery>();
                
                foreach (var apiSubdomain in targetResponse.Subdomains)
                {
                    var subdomain = new engine.Models.SubdomainDiscovery
                    {
                        Id = apiSubdomain.Id,
                        SubdomainName = apiSubdomain.Subdomain,
                        Ips = new List<string>(),
                        Cnames = new List<string>(),
                        Status = "Discovery Pending"
                    };

                    // Process discovery data if available
                    if (apiSubdomain.Discoveries.Any())
                    {
                        var discovery = apiSubdomain.Discoveries.First(); // Take the first discovery record
                        
                        // Parse IPs from JSON string
                        if (!string.IsNullOrEmpty(discovery.IpsJson) && discovery.IpsJson != "[]")
                        {
                            try
                            {
                                var ips = System.Text.Json.JsonSerializer.Deserialize<List<string>>(discovery.IpsJson);
                                subdomain.Ips = ips ?? new List<string>();
                            }
                            catch (System.Text.Json.JsonException)
                            {
                                // If parsing fails, keep empty list
                                subdomain.Ips = new List<string>();
                            }
                        }

                        // Parse CNAMEs from JSON string
                        if (!string.IsNullOrEmpty(discovery.CnamesJson) && discovery.CnamesJson != "[]")
                        {
                            try
                            {
                                var cnames = System.Text.Json.JsonSerializer.Deserialize<List<string>>(discovery.CnamesJson);
                                subdomain.Cnames = cnames ?? new List<string>();
                            }
                            catch (System.Text.Json.JsonException)
                            {
                                // If parsing fails, keep empty list
                                subdomain.Cnames = new List<string>();
                            }
                        }

                        subdomain.Identified = discovery.Identified;
                        subdomain.RiskScore = discovery.RiskScore;
                        
                        // Determine status based on available data
                        if (subdomain.Ips.Any() || subdomain.Cnames.Any() || !string.IsNullOrEmpty(subdomain.Identified))
                        {
                            subdomain.Status = "Analyzed";
                        }
                        else
                        {
                            subdomain.Status = "Basic Data Only";
                        }
                    }

                    subdomains.Add(subdomain);
                }

                var targetInfo = new engine.Models.TargetInfo
                {
                    Name = targetName,
                    Domain = ExtractDomainFromSubdomains(subdomains),
                    Subdomains = subdomains
                };

                var totalIps = subdomains.Sum(s => s.Ips.Count);
                var totalCnames = subdomains.Sum(s => s.Cnames.Count);
                SpectreDisplay.ShowSuccess($"Loaded {subdomains.Count} subdomains with {totalIps} IPs and {totalCnames} CNAMEs");
                return targetInfo;
            }
            catch (Exception ex)
            {
                SpectreDisplay.ShowError($"Failed to load target data: {ex.Message}");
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