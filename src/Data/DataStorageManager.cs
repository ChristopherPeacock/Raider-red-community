using engine.UI;

namespace engine.Data
{
    public class DataStorageManager
    {
        private readonly SqliteDataService _sqliteService;
        private static bool _apiAvailable = true;
        private static bool _checkedApiAvailability = false;

        public DataStorageManager()
        {
            _sqliteService = new SqliteDataService();
        }

        public async Task<bool> IsApiAvailableAsync()
        {
            if (_checkedApiAvailability)
                return _apiAvailable;

            try
            {
                var result = await engine.ApiClients.PingServer.Ping();
                _apiAvailable = result == "true";
                _checkedApiAvailability = true;

                if (!_apiAvailable)
                {
                    SpectreDisplay.ShowWarning("⚠️ API server unavailable. Using local SQLite database as fallback.");
                }

                return _apiAvailable;
            }
            catch
            {
                _apiAvailable = false;
                _checkedApiAvailability = true;
                SpectreDisplay.ShowWarning("⚠️ API server unavailable. Using local SQLite database as fallback.");
                return false;
            }
        }

        public static void ResetApiCheck()
        {
            _checkedApiAvailability = false;
        }

        public async Task<bool> SaveScanResultAsync(string targetName, List<engine.Models.SubdomainDiscovery> subdomains)
        {
            var isApiAvailable = await IsApiAvailableAsync();

            if (isApiAvailable)
            {
                try
                {
                    // Try to save to API
                    string? apiUrl = engine.External.History.GetApiUrl();

                    if (!string.IsNullOrEmpty(apiUrl))
                    {
                        var apiClient = new engine.ApiClients.APIClient();
                        var scanResult = new
                        {
                            target = targetName,
                            subdomains = subdomains.Select(s => s.SubdomainName).ToList()
                        };

                        string json = Newtonsoft.Json.JsonConvert.SerializeObject(scanResult);
                        string fullUrl = $"{apiUrl}/api/history";

                        var response = await apiClient.PostAsync(fullUrl, json);

                        if (response.Contains("Success"))
                        {
                            SpectreDisplay.ShowSuccess("✅ Results saved to API successfully");
                            return true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    SpectreDisplay.ShowWarning($"⚠️ Failed to save to API: {ex.Message}. Falling back to SQLite...");
                }
            }

            // Fallback to SQLite
            var sqliteSuccess = await _sqliteService.SaveScanResultAsync(targetName, subdomains);
            if (sqliteSuccess)
            {
                SpectreDisplay.ShowSuccess("✅ Results saved to local SQLite database");
            }
            else
            {
                SpectreDisplay.ShowError("❌ Failed to save results to local database");
            }

            return sqliteSuccess;
        }

        public async Task<List<string>> GetTargetsAsync()
        {
            var isApiAvailable = await IsApiAvailableAsync();

            if (isApiAvailable)
            {
                try
                {
                    string? apiUrl = engine.External.History.GetApiUrl();

                    if (!string.IsNullOrEmpty(apiUrl))
                    {
                        var request = new engine.ApiClients.APIClient();
                        string fullUrl = $"{apiUrl}/api/history";

                        var response = await request.GetAsync(fullUrl);
                        var dataArray = Newtonsoft.Json.Linq.JArray.Parse(response);

                        var targets = dataArray?.Select(item => item["name"]?.ToString())
                                      .Where(name => !string.IsNullOrEmpty(name))
                                      .ToList() ?? new List<string>();

                        if (targets.Any())
                            return targets;
                    }
                }
                catch
                {
                    // Fall through to SQLite
                }
            }

            // Fallback to SQLite
            return await _sqliteService.GetTargetsAsync();
        }

        public async Task<engine.Models.TargetInfo?> GetTargetWithSubdomainsAsync(string targetName)
        {
            var isApiAvailable = await IsApiAvailableAsync();

            if (isApiAvailable)
            {
                try
                {
                    string? baseUrl = engine.External.History.GetApiUrl();

                    if (!string.IsNullOrEmpty(baseUrl))
                    {
                        var client = new HttpClient();
                        string apiUrl = $"{baseUrl}/api/targets/{targetName}";
                        string response = await client.GetStringAsync(apiUrl);
                        var targetResponse = System.Text.Json.JsonSerializer.Deserialize<engine.Models.TargetApiResponse>(response);

                        if (targetResponse?.Subdomains != null && targetResponse.Subdomains.Any())
                        {
                            var subdomains = new List<engine.Models.SubdomainDiscovery>();

                            foreach (var apiSubdomain in targetResponse.Subdomains)
                            {
                                var subdomain = new engine.Models.SubdomainDiscovery
                                {
                                    Id = apiSubdomain.Id,
                                    SubdomainName = apiSubdomain.Subdomain,
                                    Ips = new List<string>(),
                                    Cnames = new List<string>(),
                                    Identified = ""
                                };

                                if (apiSubdomain.Discoveries != null && apiSubdomain.Discoveries.Any())
                                {
                                    var disc = apiSubdomain.Discoveries.First();

                                    // Parse IPs from JSON string
                                    if (!string.IsNullOrEmpty(disc.IpsJson) && disc.IpsJson != "[]")
                                    {
                                        try
                                        {
                                            var ips = System.Text.Json.JsonSerializer.Deserialize<List<string>>(disc.IpsJson);
                                            subdomain.Ips = ips ?? new List<string>();
                                        }
                                        catch { subdomain.Ips = new List<string>(); }
                                    }

                                    // Parse CNAMEs from JSON string
                                    if (!string.IsNullOrEmpty(disc.CnamesJson) && disc.CnamesJson != "[]")
                                    {
                                        try
                                        {
                                            var cnames = System.Text.Json.JsonSerializer.Deserialize<List<string>>(disc.CnamesJson);
                                            subdomain.Cnames = cnames ?? new List<string>();
                                        }
                                        catch { subdomain.Cnames = new List<string>(); }
                                    }

                                    subdomain.Identified = disc.Identified ?? "";
                                }

                                subdomains.Add(subdomain);
                            }

                            return new engine.Models.TargetInfo
                            {
                                Id = targetResponse.Id,
                                Name = targetResponse.Name,
                                Subdomains = subdomains
                            };
                        }
                    }
                }
                catch
                {
                    // Fall through to SQLite
                }
            }

            // Fallback to SQLite
            return await _sqliteService.GetTargetWithSubdomainsAsync(targetName);
        }
    }
}
