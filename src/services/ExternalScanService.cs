using engine.Models;
using engine.services;
using System.Text.Json;

namespace engine.External;

public class ExternalScanService : IExternalScanService
{
    private readonly ISubdomainDiscovery _subdomainDiscovery;
    private readonly IApiClient _apiClient;

    public ExternalScanService(ISubdomainDiscovery subdomainDiscovery, IApiClient apiClient)
    {
        _subdomainDiscovery = subdomainDiscovery;
        _apiClient = apiClient;
    }

    public async Task<ScanResult> ScanAsync(string domain, string targetName)
    {
        var result = new ScanResult { Target = targetName };

        try
        {
            // Discover subdomains
            result.Subdomains = await _subdomainDiscovery.DiscoverAsync(domain);
            
            Console.WriteLine($"Discovered {result.Subdomains.Count} subdomains");

            // Save to API
            await SaveToApiAsync(targetName, result.Subdomains);
            
            result.Success = true;
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.ErrorMessage = ex.Message;
            Console.WriteLine($"Error during scan: {ex.Message}");
        }

        return result;
    }

    private async Task SaveToApiAsync(string targetName, List<string> subdomains)
    {
        string baseUrl = History.GetApiUrl();
        string url = $"{baseUrl}/api/subdomains";
        
        string payload = JsonSerializer.Serialize(new
        {
            target = targetName,
            subdomains = subdomains
        });

        var apiResult = await _apiClient.PostAsync(url, payload);

        if (apiResult == "Sending to api failed")
        {
            string fileName = $"subdomains_{targetName}.txt";
            await File.WriteAllLinesAsync(fileName, subdomains);
            Console.WriteLine($"Subdomains saved to {fileName}");
        }
    }
}