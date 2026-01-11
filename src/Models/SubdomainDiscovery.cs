using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace engine.Models
{
    public class SubdomainDiscovery
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("subdomain")]
        public string? SubdomainName { get; set; }

        [JsonPropertyName("ips")]
        public List<string> Ips { get; set; } = new();

        [JsonPropertyName("cnames")]
        public List<string> Cnames { get; set; } = new();

        [JsonPropertyName("identified")]
        public string? Identified { get; set; }

        [JsonPropertyName("risk_score")]
        public int RiskScore { get; set; } = 0;

        [JsonPropertyName("status")]
        public string Status { get; set; } = "Unknown";

        [JsonPropertyName("tech_stack")]
        public List<string> TechStack { get; set; } = new();
    }

    public class TargetInfo
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("domain")]
        public string? Domain { get; set; }

        [JsonPropertyName("subdomains")]
        public List<SubdomainDiscovery> Subdomains { get; set; } = new();
    }
}