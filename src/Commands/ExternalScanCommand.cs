using engine.Commands;
using engine.services;

namespace engine.External.Commands;

public class ExternalScanCommand : ICommand
{
    private readonly IExternalScanService _scanService;

    public string Name => "external scan";
    public string Description => "Perform external reconnaissance scan";

    public ExternalScanCommand(IExternalScanService scanService)
    {
        _scanService = scanService;
    }

    public async Task ExecuteAsync()
    {
        Console.Clear();

        string targetName = await GetTargetNameAsync();
        if (string.IsNullOrEmpty(targetName))
            return;

        string domain = GetDomainName();
        if (string.IsNullOrEmpty(domain))
            return;

        Console.WriteLine($"Performing Recon on {domain}...");

        var result = await _scanService.ScanAsync(domain, targetName);

        if (result.Success)
        {
            Console.WriteLine($"Scan completed successfully. Found {result.SubdomainCount} subdomains.");
        }
        else
        {
            Console.WriteLine($"Scan failed: {result.ErrorMessage}");
        }
    }

    private static async Task<string> GetTargetNameAsync()
    {
        Console.Write("Enter target name: ");
        string targetName = Console.ReadLine()?.Trim() ?? "";
        
        if (string.IsNullOrEmpty(targetName))
        {
            Console.WriteLine("Target name cannot be empty.");
            return string.Empty;
        }

        return targetName;
    }

    private static string GetDomainName()
    {
        Console.Write("Enter domain to scan: ");
        string domain = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrEmpty(domain))
        {
            Console.WriteLine("Domain cannot be empty.");
            return string.Empty;
        }

        return domain;
    }
}