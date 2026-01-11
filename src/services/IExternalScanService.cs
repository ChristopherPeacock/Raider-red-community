using engine.Models;

namespace engine.services;

public interface IExternalScanService
{
    Task<ScanResult> ScanAsync(string domain, string targetName);
}