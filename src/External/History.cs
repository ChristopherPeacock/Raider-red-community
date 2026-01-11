using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using engine.ApiClients;
using engine.UI;
using Newtonsoft.Json.Linq;
using Spectre.Console;

namespace engine.External
{
    class History
    {
        public static Dictionary<string, string> _envVariables;

        // Search upward through directory tree to find .env file
        public static string FindEnvFile()
        {
            string currentDir = AppDomain.CurrentDomain.BaseDirectory;

            while (currentDir != null)
            {
                string envPath = Path.Combine(currentDir, ".env");
                if (File.Exists(envPath))
                {
                    return envPath;
                }

                // Move up one directory
                DirectoryInfo parent = Directory.GetParent(currentDir);
                currentDir = parent?.FullName;
            }

            throw new FileNotFoundException(".env file not found in any parent directory");
        }

        // Load and parse .env file
        public static void LoadEnvFile()
        {
            if (_envVariables != null) return; // Already loaded

            _envVariables = new Dictionary<string, string>();

            try
            {
                string envPath = FindEnvFile();
                string[] lines = File.ReadAllLines(envPath);

                foreach (string line in lines)
                {
                    // Skip empty lines and comments
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                        continue;

                    // Split on first '=' character
                    int equalIndex = line.IndexOf('=');
                    if (equalIndex > 0)
                    {
                        string key = line.Substring(0, equalIndex).Trim();
                        string value = line.Substring(equalIndex + 1).Trim();

                        // Remove quotes if present
                        if ((value.StartsWith("\"") && value.EndsWith("\"")) ||
                            (value.StartsWith("'") && value.EndsWith("'")))
                        {
                            value = value.Substring(1, value.Length - 2);
                        }

                        _envVariables[key] = value;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error loading .env file: {ex.Message}", ex);
            }
        }

        // Get environment variable value
        public static string GetEnvVariable(string key)
        {
            LoadEnvFile();
            return _envVariables.TryGetValue(key, out string value) ? value : null;
        }

        // Get API URL from .env file
        public static string? GetApiUrl()
        {
            try
            {
                string? baseUrl = GetEnvVariable("CSURL") ?? GetEnvVariable("VITE_API_URL") ?? GetEnvVariable("API_URL") ?? GetEnvVariable("BASE_URL") ?? GetEnvVariable("URL");

                // Return null if not configured - will trigger SQLite fallback
                return baseUrl;
            }
            catch
            {
                // If .env file doesn't exist or can't be read, return null for SQLite fallback
                return null;
            }
        }

        public static async Task<string> Show()
        {
            AnsiConsole.Clear();
            SpectreDisplay.ShowHeader("Scan History");

            try
            {
                SpectreDisplay.ShowDiscoveryProgress("Fetching scan history...");

                var dataManager = new engine.Data.DataStorageManager();
                var targets = await dataManager.GetTargetsAsync();

                if (targets != null && targets.Count > 0)
                {
                    SpectreDisplay.ShowSuccess($"Found {targets.Count} targets in history");

                    var table = new Table()
                        .Border(TableBorder.Rounded)
                        .BorderColor(Color.Blue)
                        .Title("[bold yellow]📜 Scan History[/]");

                    table.AddColumn(new TableColumn("[bold]#[/]").Centered());
                    table.AddColumn(new TableColumn("[bold]Target Name[/]").LeftAligned());
                    table.AddColumn(new TableColumn("[bold]Status[/]").Centered());

                    int index = 1;
                    foreach (var target in targets)
                    {
                        table.AddRow(
                            $"[dim]{index}[/]",
                            $"[aqua]{target ?? "NULL/EMPTY"}[/]",
                            "[green]✓ Scanned[/]"
                        );
                        index++;
                    }

                    AnsiConsole.Write(table);
                }
                else
                {
                    SpectreDisplay.ShowError("No targets found in history.");
                }
            }
            catch (Exception ex)
            {
                SpectreDisplay.ShowError($"Error fetching history: {ex.Message}");
                return "error";
            }

            return "done";
        }
    }
}