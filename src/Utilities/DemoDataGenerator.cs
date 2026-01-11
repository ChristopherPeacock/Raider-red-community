using engine.Models;
using engine.UI;
using Spectre.Console;
using System.Collections.Generic;
using System.Linq;

namespace engine.Utilities
{
    public static class DemoDataGenerator
    {
        public static TargetInfo CreateSampleTarget()
        {
            return new TargetInfo
            {
                Id = 1,
                Name = "ExampleCorp",
                Domain = "example.com",
                Subdomains = new List<SubdomainDiscovery>
                {
                    new SubdomainDiscovery
                    {
                        Id = 1,
                        SubdomainName = "www.example.com",
                        Ips = new List<string> { "93.184.216.34", "2606:2800:220:1:248:1893:25c8:1946" },
                        Cnames = new List<string> { "www.example.com.edgekey.net", "e13678.dscb.akamaiedge.net" },
                        Identified = "Cloudflare,Akamai,Apache",
                        RiskScore = 2,
                        Status = "Analyzed"
                    },
                    new SubdomainDiscovery
                    {
                        Id = 2,
                        SubdomainName = "api.example.com",
                        Ips = new List<string> { "104.16.123.45", "104.16.124.45", "2606:4700:3033::6815:7b2d" },
                        Cnames = new List<string> { "api.example.com.cdn.cloudflare.net" },
                        Identified = "Cloudflare,Nginx,Node.js",
                        RiskScore = 4,
                        Status = "Analyzed"
                    },
                    new SubdomainDiscovery
                    {
                        Id = 3,
                        SubdomainName = "admin.example.com",
                        Ips = new List<string> { "192.168.1.100", "10.0.0.50" },
                        Cnames = new List<string>(),
                        Identified = "Apache,PHP,WordPress",
                        RiskScore = 8,
                        Status = "Analyzed"
                    },
                    new SubdomainDiscovery
                    {
                        Id = 4,
                        SubdomainName = "mail.example.com",
                        Ips = new List<string> { "203.0.113.45", "198.51.100.25" },
                        Cnames = new List<string> { "mail.example.com.googleapis.com", "googlemail.l.google.com" },
                        Identified = "Google Workspace,Postfix",
                        RiskScore = 1,
                        Status = "Analyzed"
                    },
                    new SubdomainDiscovery
                    {
                        Id = 5,
                        SubdomainName = "dev.example.com",
                        Ips = new List<string> { "10.0.0.50", "172.16.1.100", "2001:db8::1" },
                        Cnames = new List<string>(),
                        Identified = "Nginx,Node.js,Docker,React",
                        RiskScore = 7,
                        Status = "Analyzed"
                    },
                    new SubdomainDiscovery
                    {
                        Id = 6,
                        SubdomainName = "staging.example.com",
                        Ips = new List<string> { "172.16.0.100", "172.16.0.101" },
                        Cnames = new List<string> { "staging-lb.us-east-1.elb.amazonaws.com" },
                        Identified = "Docker,Kubernetes,AWS",
                        RiskScore = 6,
                        Status = "Analyzed"
                    },
                    new SubdomainDiscovery
                    {
                        Id = 7,
                        SubdomainName = "ftp.example.com",
                        Ips = new List<string> { "198.51.100.25" },
                        Cnames = new List<string>(),
                        Identified = "vsftpd,ProFTPD",
                        RiskScore = 5,
                        Status = "Analyzed"
                    },
                    new SubdomainDiscovery
                    {
                        Id = 8,
                        SubdomainName = "blog.example.com",
                        Ips = new List<string> { "185.199.108.153", "185.199.109.153", "185.199.110.153" },
                        Cnames = new List<string> { "blog.example.com.github.io", "github.github.io" },
                        Identified = "GitHub Pages,Jekyll,Ruby",
                        RiskScore = 2,
                        Status = "Analyzed"
                    },
                    new SubdomainDiscovery
                    {
                        Id = 9,
                        SubdomainName = "cdn.example.com",
                        Ips = new List<string> { "13.107.42.14", "13.107.213.14" },
                        Cnames = new List<string> { "cdn.example.com.azureedge.net", "example.azureedge.net" },
                        Identified = "Microsoft Azure,CDN",
                        RiskScore = 3,
                        Status = "Analyzed"
                    },
                    new SubdomainDiscovery
                    {
                        Id = 10,
                        SubdomainName = "test.example.com",
                        Ips = new List<string>(),
                        Cnames = new List<string>(),
                        Identified = "",
                        RiskScore = 0,
                        Status = "Discovery Pending"
                    },
                    new SubdomainDiscovery
                    {
                        Id = 11,
                        SubdomainName = "beta.example.com",
                        Ips = new List<string>(),
                        Cnames = new List<string>(),
                        Identified = "",
                        RiskScore = 0,
                        Status = "Basic Data Only"
                    }
                }
            };
        }

        public static void DisplaySampleTree()
        {
            var sampleTarget = CreateSampleTarget();
            
            SpectreDisplay.ShowHeader("🎯 Demo: Subdomain Discovery Results");
            
            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[dim]This is a demonstration of how RaiderRed displays subdomain discovery results in a tree format.[/]");
            AnsiConsole.WriteLine();
            
            SpectreDisplay.ShowSubdomainTree(sampleTarget);
            
            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[yellow]📊 Would you like to see the table view?[/]");
            
            var showTable = AnsiConsole.Confirm("Show table view?");
            if (showTable)
            {
                AnsiConsole.WriteLine();
                SpectreDisplay.ShowSubdomainTable(sampleTarget.Subdomains);
            }
            
            AnsiConsole.WriteLine();
            var ipCount = sampleTarget.Subdomains.Sum(s => s.Ips.Count);
            var cnameCount = sampleTarget.Subdomains.Sum(s => s.Cnames.Count);
            var techCount = sampleTarget.Subdomains.Count(s => !string.IsNullOrEmpty(s.Identified));
            
            SpectreDisplay.ShowScanSummary(sampleTarget.Subdomains.Count, ipCount, cnameCount, techCount);
        }
    }
}