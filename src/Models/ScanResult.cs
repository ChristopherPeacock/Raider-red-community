namespace engine.Models;

public class ScanResult
{
    public string Target { get; set; } = string.Empty;
    public List<string> Subdomains { get; set; } = new();
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public DateTime ScanTime { get; set; } = DateTime.UtcNow;
    public int SubdomainCount => Subdomains.Count;
}