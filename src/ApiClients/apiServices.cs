using System.Net.Http;
using System.Threading;

namespace engine.ApiClients;

public class APIClient
{
    private readonly HttpClient _httpClient;

    public APIClient()
    {
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Add("User-Agent",
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 " +
            "(KHTML, like Gecko) Chrome/58.0.3029.110 Safari/537.3");
    }

    public async Task<string> GetAsync(string url)
    {
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<string> PostAsync(string url, string payload)
    {
        string? isAlive = await PingServer.Ping();
        if (isAlive == "true")
        {
            var content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            if (response.StatusCode == System.Net.HttpStatusCode.Created)
            {
                Console.WriteLine("Successfuly store data");
                return "Successfully saved data";
            }
            else
            {
                Console.WriteLine("failed to store data to API");
                return "Sending to api failed";
            }
        }
        else
        {
            return "No server response";
        }
    }


}