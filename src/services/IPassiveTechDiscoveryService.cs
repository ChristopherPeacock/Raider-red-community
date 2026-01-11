using engine.External.Recon;

namespace engine.services;

public interface IPassiveTechDiscoveryService
{
    Task<List<PassiveTechDiscovery.TechnologyStack>> DiscoverAsync(string domain, string targetName);
}