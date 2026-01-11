
using System.Threading.Tasks;

namespace engine.ApiClients
{
    class PingServer
    {
        private static readonly HttpClient client = new HttpClient();

        public static async Task<string> Ping()
        {
            try
            {
                // Get API URL from configuration
                string? baseUrl = engine.External.History.GetApiUrl();

                // If no API URL configured, return false to trigger SQLite fallback
                if (string.IsNullOrEmpty(baseUrl))
                {
                    return "false";
                }

                string url = $"{baseUrl}/api/health";
                var response = await client.GetAsync(url);
                return response.IsSuccessStatusCode ? "true" : "false";
            }
            catch
            {
                return "false";
            }
        }
    }

}
