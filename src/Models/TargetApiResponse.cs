using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace engine.Models
{
    public class TargetApiResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("created_at")]
        public string? CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        public string? UpdatedAt { get; set; }

        [JsonPropertyName("subdomains")]
        public List<SubdomainApiResponse> Subdomains { get; set; } = new();
    }

    public class SubdomainApiResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("target_id")]
        public int TargetId { get; set; }

        [JsonPropertyName("subdomain")]
        public string? Subdomain { get; set; }

        [JsonPropertyName("created_at")]
        public string? CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        public string? UpdatedAt { get; set; }

        [JsonPropertyName("discoveries")]
        public List<DiscoveryApiResponse> Discoveries { get; set; } = new();
    }

    public class DiscoveryApiResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("subdomain_id")]
        public int SubdomainId { get; set; }

        [JsonPropertyName("ips")]
        public string? IpsJson { get; set; }

        [JsonPropertyName("cnames")]
        public string? CnamesJson { get; set; }

        [JsonPropertyName("identified")]
        public string? Identified { get; set; }

        [JsonPropertyName("risk_score")]
        public int RiskScore { get; set; }

        [JsonPropertyName("created_at")]
        public string? CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        public string? UpdatedAt { get; set; }
    }
}