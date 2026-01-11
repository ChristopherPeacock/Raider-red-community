namespace engine.services;

public interface ISubdomainDiscovery
{
    Task<List<string>> DiscoverAsync(string domain);
    Task<bool> IsAliveAsync(string url);
}