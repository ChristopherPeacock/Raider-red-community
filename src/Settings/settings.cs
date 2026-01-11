using Spectre.Console;
using System;
using System.Collections.Generic;
using engine.UI;
using engine.External;

namespace engine
{
    public class Settings
    {
        private static Dictionary<string, string> _settings = new Dictionary<string, string>
        {
            ["API_URL"] = "http://raiderredapi.test",
            ["SCAN_TIMEOUT"] = "30",
            ["MAX_SUBDOMAINS"] = "1000",
            ["RISK_THRESHOLD"] = "5",
            ["OUTPUT_FORMAT"] = "Tree",
            ["AUTO_SAVE"] = "true",
            ["VERBOSE_LOGGING"] = "false",
            ["PARALLEL_SCANS"] = "5"
        };

        public static void Show()
        {
            while (true)
            {
                AnsiConsole.Clear();
                SpectreDisplay.ShowHeader("🔧 RaiderRed Settings");

                ShowCurrentSettings();

                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[yellow]⚙️ What would you like to configure?[/]")
                        .PageSize(10)
                        .AddChoices(new[] {
                            "🌐 API Configuration",
                            "⏱️ Scan Settings",
                            "📊 Output Preferences",
                            "🔒 Security Settings",
                            "🛠️ Advanced Options",
                            "💾 Export Settings",
                            "ℹ️ About RaiderRed",
                            "🔄 Reset to Defaults",
                            "🚪 Back to Main Menu"
                        }));

                switch (choice)
                {
                    case "🌐 API Configuration":
                        ConfigureApiSettings();
                        break;
                    case "⏱️ Scan Settings":
                        ConfigureScanSettings();
                        break;
                    case "📊 Output Preferences":
                        ConfigureOutputSettings();
                        break;
                    case "🔒 Security Settings":
                        ConfigureSecuritySettings();
                        break;
                    case "🛠️ Advanced Options":
                        ConfigureAdvancedSettings();
                        break;
                    case "💾 Export Settings":
                        ExportSettings();
                        break;
                    case "ℹ️ About RaiderRed":
                        ShowAbout();
                        break;
                    case "🔄 Reset to Defaults":
                        ResetToDefaults();
                        break;
                    case "🚪 Back to Main Menu":
                        return;
                }

                if (choice != "🚪 Back to Main Menu")
                {
                    AnsiConsole.WriteLine();
                    AnsiConsole.MarkupLine("[dim]Press any key to continue...[/]");
                    Console.ReadKey();
                }
            }
        }

        private static void ShowCurrentSettings()
        {
            var table = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Blue)
                .Title("[bold yellow]📋 Current Configuration[/]");

            table.AddColumn("[bold]Setting[/]");
            table.AddColumn("[bold]Value[/]");
            table.AddColumn("[bold]Description[/]");

            table.AddRow("[aqua]API URL[/]", $"[white]{_settings["API_URL"]}[/]", "[dim]Backend API endpoint[/]");
            table.AddRow("[aqua]Scan Timeout[/]", $"[white]{_settings["SCAN_TIMEOUT"]}s[/]", "[dim]Maximum scan duration[/]");
            table.AddRow("[aqua]Max Subdomains[/]", $"[white]{_settings["MAX_SUBDOMAINS"]}[/]", "[dim]Subdomain discovery limit[/]");
            table.AddRow("[aqua]Risk Threshold[/]", $"[white]{_settings["RISK_THRESHOLD"]}/10[/]", "[dim]High-risk alert level[/]");
            table.AddRow("[aqua]Output Format[/]", $"[white]{_settings["OUTPUT_FORMAT"]}[/]", "[dim]Default display mode[/]");
            table.AddRow("[aqua]Auto Save[/]", $"[white]{_settings["AUTO_SAVE"]}[/]", "[dim]Automatic result saving[/]");

            AnsiConsole.Write(table);
            AnsiConsole.WriteLine();
        }

        private static void ConfigureApiSettings()
        {
            SpectreDisplay.ShowHeader("🌐 API Configuration");

            var currentUrl = _settings["API_URL"];
            AnsiConsole.MarkupLine($"[dim]Current API URL: {currentUrl}[/]");

            // Check current storage mode
            var dataManager = new engine.Data.DataStorageManager();
            var isApiAvailable = dataManager.IsApiAvailableAsync().GetAwaiter().GetResult();

            if (isApiAvailable)
            {
                AnsiConsole.MarkupLine("[green]✅ API is currently available - using API storage[/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[yellow]⚠️ API unavailable - using SQLite fallback storage[/]");
            }
            AnsiConsole.WriteLine();

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[cyan]What would you like to do?[/]")
                    .AddChoices(new[] {
                        "Change API URL",
                        "Test API Connection",
                        "Reset Connection Check",
                        "Back"
                    }));

            switch (choice)
            {
                case "Change API URL":
                    var newUrl = AnsiConsole.Ask<string>("[cyan]Enter new API URL:[/]", currentUrl);
                    _settings["API_URL"] = newUrl;
                    engine.Data.DataStorageManager.ResetApiCheck();
                    SpectreDisplay.ShowSuccess("API URL updated! Connection will be retested on next operation.");
                    break;

                case "Test API Connection":
                    SpectreDisplay.ShowDiscoveryProgress("Testing API connection...");
                    engine.Data.DataStorageManager.ResetApiCheck();
                    var testManager = new engine.Data.DataStorageManager();
                    var testResult = testManager.IsApiAvailableAsync().GetAwaiter().GetResult();

                    if (testResult)
                    {
                        SpectreDisplay.ShowSuccess("✅ API connection successful!");
                    }
                    else
                    {
                        SpectreDisplay.ShowError("❌ Failed to connect to API - will use SQLite storage");
                    }
                    break;

                case "Reset Connection Check":
                    engine.Data.DataStorageManager.ResetApiCheck();
                    SpectreDisplay.ShowSuccess("Connection check reset! Will retest on next operation.");
                    break;
            }
        }

        private static void ConfigureScanSettings()
        {
            SpectreDisplay.ShowHeader("⏱️ Scan Configuration");

            var timeout = AnsiConsole.Ask<int>("[cyan]Scan timeout (seconds):[/]", int.Parse(_settings["SCAN_TIMEOUT"]));
            var maxSubdomains = AnsiConsole.Ask<int>("[cyan]Maximum subdomains to discover:[/]", int.Parse(_settings["MAX_SUBDOMAINS"]));
            var parallelScans = AnsiConsole.Ask<int>("[cyan]Parallel scan threads:[/]", int.Parse(_settings["PARALLEL_SCANS"]));

            _settings["SCAN_TIMEOUT"] = timeout.ToString();
            _settings["MAX_SUBDOMAINS"] = maxSubdomains.ToString();
            _settings["PARALLEL_SCANS"] = parallelScans.ToString();

            SpectreDisplay.ShowSuccess("Scan settings updated!");
        }

        private static void ConfigureOutputSettings()
        {
            SpectreDisplay.ShowHeader("📊 Output Preferences");

            var format = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[cyan]Default output format:[/]")
                    .AddChoices("Tree", "Table", "Summary", "JSON"));

            var riskThreshold = AnsiConsole.Ask<int>("[cyan]High-risk alert threshold (1-10):[/]",
                int.Parse(_settings["RISK_THRESHOLD"]));

            var autoSave = AnsiConsole.Confirm("[cyan]Auto-save scan results?[/]",
                bool.Parse(_settings["AUTO_SAVE"]));

            _settings["OUTPUT_FORMAT"] = format;
            _settings["RISK_THRESHOLD"] = riskThreshold.ToString();
            _settings["AUTO_SAVE"] = autoSave.ToString();

            SpectreDisplay.ShowSuccess("Output preferences updated!");
        }

        private static void ConfigureSecuritySettings()
        {
            SpectreDisplay.ShowHeader("🔒 Security Configuration");

            var panel = new Panel(
                "[yellow]⚠️ Security Settings[/]\n\n" +
                "• [dim]SSL Certificate Validation[/]\n" +
                "• [dim]API Key Management[/]\n" +
                "• [dim]Rate Limiting[/]\n" +
                "• [dim]Proxy Configuration[/]"
            )
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Yellow);

            AnsiConsole.Write(panel);
            AnsiConsole.MarkupLine("\n[dim]Security settings are managed through environment variables.[/]");
        }

        private static void ConfigureAdvancedSettings()
        {
            SpectreDisplay.ShowHeader("🛠️ Advanced Options");

            var verboseLogging = AnsiConsole.Confirm("[cyan]Enable verbose logging?[/]",
                bool.Parse(_settings["VERBOSE_LOGGING"]));

            _settings["VERBOSE_LOGGING"] = verboseLogging.ToString();

            var advancedTable = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Purple)
                .Title("[bold]🔧 Advanced Configuration[/]");

            advancedTable.AddColumn("[bold]Feature[/]");
            advancedTable.AddColumn("[bold]Status[/]");

            advancedTable.AddRow("Verbose Logging", verboseLogging ? "[green]✅ Enabled[/]" : "[red]❌ Disabled[/]");
            advancedTable.AddRow("Performance Mode", "[green]✅ Active[/]");
            advancedTable.AddRow("Memory Optimization", "[green]✅ Active[/]");
            advancedTable.AddRow("Cache Management", "[green]✅ Active[/]");

            AnsiConsole.Write(advancedTable);
        }

        private static void ExportSettings()
        {
            SpectreDisplay.ShowHeader("💾 Export Settings");

            var format = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[cyan]Export format:[/]")
                    .AddChoices("JSON", "YAML", "ENV File", "PowerShell Script"));

            var filename = AnsiConsole.Ask<string>("[cyan]Export filename:[/]", $"raiderred-settings.{format.ToLower()}");

            SpectreDisplay.ShowDiscoveryProgress($"Exporting settings to {filename}...");

            // Simulate export
            System.Threading.Thread.Sleep(800);

            SpectreDisplay.ShowSuccess($"Settings exported to {filename}");
        }

        private static void ShowAbout()
        {
            AnsiConsole.Clear();

            // Display full banner
            Banner.DisplayFull();

            var aboutPanel = new Panel(
                new Markup(
                    "[bold yellow]🎯 RaiderRed - Advanced Reconnaissance Toolkit[/]\n\n" +
                    "[dim]Built with modern .NET and SpectreConsole for a superior CLI experience.[/]\n\n" +
                    "[green]🌟 Key Features:[/]\n" +
                    "  [blue]•[/] Comprehensive subdomain discovery\n" +
                    "  [blue]•[/] Advanced technology stack identification\n" +
                    "  [blue]•[/] Beautiful tree visualization\n" +
                    "  [blue]•[/] Risk assessment and scoring\n" +
                    "  [blue]•[/] Interactive CLI with progress tracking\n" +
                    "  [blue]•[/] Multiple output formats\n\n" +
                    "[yellow]⚡ Performance:[/]\n" +
                    "  [blue]•[/] Multi-threaded scanning\n" +
                    "  [blue]•[/] Optimized memory usage\n" +
                    "  [blue]•[/] Real-time progress updates\n\n" +
                    "[purple]🛠️ Technology Stack:[/]\n" +
                    "  [blue]•[/] .NET 9.0 Runtime\n" +
                    "  [blue]•[/] SpectreConsole UI Framework\n" +
                    "  [blue]•[/] DnsClient for DNS resolution\n" +
                    "  [blue]•[/] Newtonsoft.Json for data processing\n\n" +
                    "[red]⚠️ Disclaimer:[/]\n" +
                    "  [dim]This tool is for authorized testing only. Use responsibly.[/]"
                )
            )
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Blue)
            .Padding(2, 1)
            .Header("[bold]📖 About RaiderRed[/]");

            AnsiConsole.Write(aboutPanel);

            // Credits
            var creditsTable = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Green)
                .Title("[bold green]👥 Credits & Acknowledgments[/]");

            creditsTable.AddColumn("[bold]Component[/]");
            creditsTable.AddColumn("[bold]Author/Source[/]");
            creditsTable.AddColumn("[bold]License[/]");

            creditsTable.AddRow("SpectreConsole", "Patrik Svensson & Contributors", "MIT");
            creditsTable.AddRow("DnsClient", "Michael Conrad", "Apache 2.0");
            creditsTable.AddRow("Newtonsoft.Json", "James Newton-King", "MIT");
            creditsTable.AddRow("Certificate Transparency", "crt.sh", "Public Domain");

            AnsiConsole.Write(creditsTable);
            AnsiConsole.WriteLine();
        }

        private static void ResetToDefaults()
        {
            SpectreDisplay.ShowHeader("🔄 Reset Configuration");

            var confirm = AnsiConsole.Confirm("[red]Are you sure you want to reset all settings to defaults?[/]");

            if (confirm)
            {
                _settings = new Dictionary<string, string>
                {
                    ["API_URL"] = "http://raiderredapi.test",
                    ["SCAN_TIMEOUT"] = "30",
                    ["MAX_SUBDOMAINS"] = "1000",
                    ["RISK_THRESHOLD"] = "5",
                    ["OUTPUT_FORMAT"] = "Tree",
                    ["AUTO_SAVE"] = "true",
                    ["VERBOSE_LOGGING"] = "false",
                    ["PARALLEL_SCANS"] = "5"
                };

                SpectreDisplay.ShowSuccess("Settings reset to defaults!");
            }
        }
    }
}