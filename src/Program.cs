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
                var dataManager = new engine.Data.DataStorageManager();
                return await dataManager.GetTargetsAsync();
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
                var dataManager = new engine.Data.DataStorageManager();
                SpectreDisplay.ShowDiscoveryProgress($"Loading target data for {targetName}...");

                var targetInfo = await dataManager.GetTargetWithSubdomainsAsync(targetName);

                if (targetInfo == null || !targetInfo.Subdomains.Any())
                {
                    SpectreDisplay.ShowError("No subdomains found for this target.");
                    return null;
                }

                targetInfo.Domain = ExtractDomainFromSubdomains(targetInfo.Subdomains);

                var totalIps = targetInfo.Subdomains.Sum(s => s.Ips.Count);
                var totalCnames = targetInfo.Subdomains.Sum(s => s.Cnames.Count);
                SpectreDisplay.ShowSuccess($"Loaded {targetInfo.Subdomains.Count} subdomains with {totalIps} IPs and {totalCnames} CNAMEs");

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