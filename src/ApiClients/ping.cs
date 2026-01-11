
using System.Threading.Tasks;

namespace engine.ApiClients
{
    class PingServer
{
    private static readonly HttpClient client = new HttpClient();

    public static async Task<string> Ping()
    {
        string url = "http://raiderredapi.test/api/health";

        try
        {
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
