using Spectre.Console;
using engine.Models;
using System.Collections.Generic;
using System.Linq;

namespace engine.UI
{
    public static class SpectreDisplay
    {
        public static void ShowSubdomainTree(TargetInfo target)
        {
            var tree = new Tree($"[bold yellow]🎯 Target: {target.Name}[/]")
                .Style(Style.Parse("dim"));

            if (!target.Subdomains.Any())
            {
                tree.AddNode("[red]No subdomains discovered[/]");
            }
            else
            {
                var domainNode = tree.AddNode($"[aqua]🌐 Domain: {target.Domain}[/]");
                var subdomainsNode = domainNode.AddNode($"[green]📋 Subdomains ({target.Subdomains.Count})[/]");

                // Group subdomains by their discovery status
                var analyzedSubdomains = target.Subdomains.Where(s => s.Ips.Any() || s.Cnames.Any() || !string.IsNullOrEmpty(s.Identified)).ToList();
                var basicSubdomains = target.Subdomains.Where(s => !s.Ips.Any() && !s.Cnames.Any() && string.IsNullOrEmpty(s.Identified)).ToList();

                // Show analyzed subdomains first
                if (analyzedSubdomains.Any())
                {
                    var analyzedNode = subdomainsNode.AddNode($"[green]✅ Analyzed Subdomains ({analyzedSubdomains.Count})[/]");
                    
                    foreach (var subdomain in analyzedSubdomains.OrderBy(s => s.SubdomainName))
                    {
                        var subNode = analyzedNode.AddNode($"[bold blue]{subdomain.SubdomainName}[/]");
                        
                        // Add status indicator
                        var statusColor = subdomain.Status switch
                        {
                            "Analyzed" => "green",
                            "Basic Data Only" => "yellow",
                            _ => "gray"
                        };
                        subNode.AddNode($"[{statusColor}]📊 Status: {subdomain.Status ?? "Unknown"}[/]");

                        // Add IP addresses with enhanced display
                        if (subdomain.Ips.Any())
                        {
                            var ipNode = subNode.AddNode($"[yellow]🔌 IP Addresses ({subdomain.Ips.Count})[/]");
                            foreach (var ip in subdomain.Ips.Take(5)) // Limit to first 5 IPs
                            {
                                // Detect IP type
                                var ipType = ip.Contains(":") ? "IPv6" : "IPv4";
                                var ipColor = ip.Contains(":") ? "purple" : "white";
                                ipNode.AddNode($"[{ipColor}]{ip}[/] [dim]({ipType})[/]");
                            }
                            if (subdomain.Ips.Count > 5)
                            {
                                ipNode.AddNode($"[dim]... and {subdomain.Ips.Count - 5} more IPs[/]");
                            }
                        }
                        else
                        {
                            subNode.AddNode("[dim]🔌 No IP addresses resolved[/]");
                        }

                        // Add CNAME records with enhanced display
                        if (subdomain.Cnames.Any())
                        {
                            var cnameNode = subNode.AddNode($"[purple]🔗 CNAME Records ({subdomain.Cnames.Count})[/]");
                            foreach (var cname in subdomain.Cnames.Take(3)) // Limit to first 3 CNAMEs
                            {
                                // Identify service providers
                                var serviceIcon = GetServiceIcon(cname);
                                cnameNode.AddNode($"{serviceIcon}[white]{cname}[/]");
                            }
                            if (subdomain.Cnames.Count > 3)
                            {
                                cnameNode.AddNode($"[dim]... and {subdomain.Cnames.Count - 3} more CNAMEs[/]");
                            }
                        }
                        else
                        {
                            subNode.AddNode("[dim]🔗 No CNAME records found[/]");
                        }

                        // Add identified technologies with enhanced display
                        if (!string.IsNullOrEmpty(subdomain.Identified))
                        {
                            var techNode = subNode.AddNode($"[aqua]⚙️ Technologies Identified[/]");
                            var techs = subdomain.Identified.Split(',', StringSplitOptions.RemoveEmptyEntries);
                            foreach (var tech in techs.Take(5))
                            {
                                var techIcon = GetTechIcon(tech.Trim());
                                techNode.AddNode($"{techIcon}[white]{tech.Trim()}[/]");
                            }
                            if (techs.Length > 5)
                            {
                                techNode.AddNode($"[dim]... and {techs.Length - 5} more technologies[/]");
                            }
                        }
                        else
                        {
                            subNode.AddNode("[dim]⚙️ No technologies identified[/]");
                        }

                        // Add risk score with enhanced color coding and description
                        var riskColor = subdomain.RiskScore switch
                        {
                            >= 8 => "red",
                            >= 6 => "orange1",
                            >= 4 => "yellow",
                            >= 2 => "green",
                            _ => "gray"
                        };
                        
                        var riskLevel = subdomain.RiskScore switch
                        {
                            >= 8 => "Critical",
                            >= 6 => "High", 
                            >= 4 => "Medium",
                            >= 2 => "Low",
                            _ => "Minimal"
                        };

                        subNode.AddNode($"[{riskColor}]⚠️ Risk Score: {subdomain.RiskScore}/10 ({riskLevel})[/]");
                    }
                }

                // Show basic subdomains if any
                if (basicSubdomains.Any())
                {
                    var basicNode = subdomainsNode.AddNode($"[yellow]📝 Basic Subdomains ({basicSubdomains.Count})[/]");
                    foreach (var subdomain in basicSubdomains.Take(10).OrderBy(s => s.SubdomainName))
                    {
                        var subNode = basicNode.AddNode($"[aqua]{subdomain.SubdomainName}[/]");
                        
                        // Show actual status or default message
                        var statusMessage = !string.IsNullOrEmpty(subdomain.Status) 
                            ? $"📊 Status: {subdomain.Status}"
                            : "🔍 Awaiting detailed analysis";
                        
                        var statusColor = subdomain.Status switch
                        {
                            "Discovery Pending" => "yellow",
                            "Basic Data Only" => "orange1", 
                            "Failed" => "red",
                            _ => "dim"
                        };
                        
                        subNode.AddNode($"[{statusColor}]{statusMessage}[/]");

                        // Add IP addresses even for basic subdomains
                        if (subdomain.Ips != null && subdomain.Ips.Any())
                        {
                            var ipNode = subNode.AddNode($"[yellow]🔌 IP Addresses ({subdomain.Ips.Count})[/]");
                            foreach (var ip in subdomain.Ips.Take(5)) // Limit to first 5 IPs
                            {
                                // Detect IP type
                                var ipType = ip.Contains(":") ? "IPv6" : "IPv4";
                                var ipColor = ip.Contains(":") ? "purple" : "white";
                                ipNode.AddNode($"[{ipColor}]{ip}[/] [dim]({ipType})[/]");
                            }
                            if (subdomain.Ips.Count > 5)
                            {
                                ipNode.AddNode($"[dim]... and {subdomain.Ips.Count - 5} more IPs[/]");
                            }
                        }

                        // Add CNAME records even for basic subdomains
                        if (subdomain.Cnames != null && subdomain.Cnames.Any())
                        {
                            var cnameNode = subNode.AddNode($"[purple]🔗 CNAME Records ({subdomain.Cnames.Count})[/]");
                            foreach (var cname in subdomain.Cnames.Take(3)) // Limit to first 3 CNAMEs
                            {
                                // Identify service providers
                                var serviceIcon = GetServiceIcon(cname);
                                cnameNode.AddNode($"{serviceIcon}[white]{cname}[/]");
                            }
                            if (subdomain.Cnames.Count > 3)
                            {
                                cnameNode.AddNode($"[dim]... and {subdomain.Cnames.Count - 3} more CNAMEs[/]");
                            }
                        }
                    }
                    if (basicSubdomains.Count > 10)
                    {
                        basicNode.AddNode($"[dim]... and {basicSubdomains.Count - 10} more subdomains[/]");
                    }
                }
            }

            AnsiConsole.Write(tree);
        }

        private static string GetServiceIcon(string cname)
        {
            cname = cname.ToLowerInvariant();
            return cname switch
            {
                var c when c.Contains("cloudflare") => "☁️ ",
                var c when c.Contains("amazonaws") || c.Contains("aws") => "🟠 ",
                var c when c.Contains("google") => "🔵 ",
                var c when c.Contains("microsoft") || c.Contains("azure") => "🔷 ",
                var c when c.Contains("github") => "🐙 ",
                var c when c.Contains("fastly") => "⚡ ",
                var c when c.Contains("akamai") => "🔺 ",
                _ => "🔗 "
            };
        }

        private static string GetTechIcon(string tech)
        {
            tech = tech.ToLowerInvariant();
            return tech switch
            {
                var t when t.Contains("apache") => "🪶 ",
                var t when t.Contains("nginx") => "🟢 ",
                var t when t.Contains("cloudflare") => "☁️ ",
                var t when t.Contains("node") => "🟩 ",
                var t when t.Contains("php") => "🐘 ",
                var t when t.Contains("python") => "🐍 ",
                var t when t.Contains("docker") => "🐳 ",
                var t when t.Contains("kubernetes") => "⚙️ ",
                var t when t.Contains("wordpress") => "📝 ",
                var t when t.Contains("react") => "⚛️ ",
                _ => "🔧 "
            };
        }

        public static void ShowSubdomainTable(List<SubdomainDiscovery> subdomains)
        {
            var table = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Blue)
                .Title("[bold yellow]🔍 Detailed Subdomain Analysis[/]");

            // Add columns
            table.AddColumn(new TableColumn("[bold]Subdomain[/]").Centered());
            table.AddColumn(new TableColumn("[bold]IPs[/]").Centered());
            table.AddColumn(new TableColumn("[bold]CNAMEs[/]").Centered());
            table.AddColumn(new TableColumn("[bold]Technologies[/]").Centered());
            table.AddColumn(new TableColumn("[bold]Risk[/]").Centered());
            table.AddColumn(new TableColumn("[bold]Status[/]").Centered());

            foreach (var subdomain in subdomains.OrderBy(s => s.SubdomainName))
            {
                var riskColor = subdomain.RiskScore switch
                {
                    >= 8 => "[red]",
                    >= 6 => "[orange1]",
                    >= 4 => "[yellow]",
                    >= 2 => "[green]",
                    _ => "[gray]"
                };

                var riskLevel = subdomain.RiskScore switch
                {
                    >= 8 => "Critical",
                    >= 6 => "High",
                    >= 4 => "Medium", 
                    >= 2 => "Low",
                    _ => "Minimal"
                };

                // Format IP addresses with type indicators
                var ipDisplay = subdomain.Ips.Any() 
                    ? string.Join("\n", subdomain.Ips.Take(3).Select(ip => 
                        $"{ip} [dim]({(ip.Contains(":") ? "IPv6" : "IPv4")})[/]")) +
                      (subdomain.Ips.Count > 3 ? $"\n[dim]+{subdomain.Ips.Count - 3} more[/]" : "")
                    : "[dim]None[/]";

                // Format CNAMEs with service detection
                var cnameDisplay = subdomain.Cnames.Any()
                    ? string.Join("\n", subdomain.Cnames.Take(2).Select(cname =>
                        $"{GetServiceIcon(cname)}{cname}")) +
                      (subdomain.Cnames.Count > 2 ? $"\n[dim]+{subdomain.Cnames.Count - 2} more[/]" : "")
                    : "[dim]None[/]";

                // Format technologies with icons
                var techDisplay = !string.IsNullOrEmpty(subdomain.Identified)
                    ? string.Join("\n", subdomain.Identified.Split(',').Take(3).Select(tech =>
                        $"{GetTechIcon(tech.Trim())}{tech.Trim()}")) +
                      (subdomain.Identified.Split(',').Length > 3 ? $"\n[dim]+{subdomain.Identified.Split(',').Length - 3} more[/]" : "")
                    : "[dim]Not detected[/]";

                // Status with color coding
                var statusColor = subdomain.Status switch
                {
                    "Analyzed" => "[green]✅",
                    "Basic Data Only" => "[yellow]📝",
                    "Discovery Pending" => "[blue]🔄",
                    _ => "[gray]❓"
                };

                table.AddRow(
                    $"[aqua]{subdomain.SubdomainName ?? "N/A"}[/]",
                    ipDisplay,
                    cnameDisplay,
                    techDisplay,
                    $"{riskColor}{subdomain.RiskScore}/10[/]\n[dim]{riskLevel}[/]",
                    $"{statusColor} {subdomain.Status ?? "Unknown"}[/]"
                );
            }

            AnsiConsole.Write(table);
            
            // Add summary statistics
            var totalIps = subdomains.Sum(s => s.Ips.Count);
            var totalCnames = subdomains.Sum(s => s.Cnames.Count);
            var analyzedCount = subdomains.Count(s => s.Ips.Any() || s.Cnames.Any() || !string.IsNullOrEmpty(s.Identified));
            var highRiskCount = subdomains.Count(s => s.RiskScore >= 6);
            
            var statsPanel = new Panel(
                $"[yellow]📊 Analysis Summary[/]\n" +
                $"• [aqua]Total Subdomains:[/] {subdomains.Count}\n" +
                $"• [green]Analyzed:[/] {analyzedCount}\n" +
                $"• [yellow]IP Addresses:[/] {totalIps}\n" +
                $"• [purple]CNAME Records:[/] {totalCnames}\n" +
                $"• [red]High Risk (≥6):[/] {highRiskCount}"
            )
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Yellow)
            .Header("[bold]Quick Stats[/]");

            AnsiConsole.Write(statsPanel);
        }

        public static void ShowDiscoveryProgress(string message, bool isCompleted = false)
        {
            var color = isCompleted ? "green" : "blue";
            var icon = isCompleted ? "✅" : "🔄";
            
            AnsiConsole.MarkupLine($"[{color}]{icon} {message}[/]");
        }

        public static void ShowError(string message)
        {
            AnsiConsole.MarkupLine($"[red]❌ {message}[/]");
        }

        public static void ShowSuccess(string message)
        {
            AnsiConsole.MarkupLine($"[green]✅ {message}[/]");
        }

        public static void ShowHeader(string title)
        {
            var rule = new Rule($"[bold yellow]{title}[/]")
                .Centered()
                .RuleStyle("blue");
            
            AnsiConsole.Write(rule);
        }

        public static void ShowScanSummary(int subdomainCount, int ipCount, int cnameCount, int techCount)
        {
            var panel = new Panel(
                new Rows(
                    new Text($"🌐 Subdomains Discovered: {subdomainCount}", new Style(Color.Aqua)),
                    new Text($"🔌 IP Addresses Found: {ipCount}", new Style(Color.Yellow)),
                    new Text($"🔗 CNAME Records: {cnameCount}", new Style(Color.Purple)),
                    new Text($"⚙️ Technologies Identified: {techCount}", new Style(Color.Green))
                )
            )
            .Header("[bold]📊 Scan Summary[/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Blue);

            AnsiConsole.Write(panel);
        }
    }
}