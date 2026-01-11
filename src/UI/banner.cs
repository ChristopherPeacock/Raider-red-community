
using Spectre.Console;
using System;

namespace engine.UI
{
    public class Banner
    {
        public static void DisplayCompact()
        {
            // Animated startup sequence
            AnsiConsole.Status()
                .Start("Initializing RaiderRed...", ctx =>
                {
                    ctx.Spinner(Spinner.Known.Dots);
                    ctx.Status("Loading reconnaissance modules...");
                    System.Threading.Thread.Sleep(300);
                    
                    ctx.Status("Connecting to SpectreConsole...");
                    System.Threading.Thread.Sleep(200);
                    
                    ctx.Status("Ready!");
                    System.Threading.Thread.Sleep(100);
                });

            var figlet = new FigletText("RAIDER RECON")
                .Centered()
                .Color(Color.Red);

            var panel = new Panel(figlet)
                .Border(BoxBorder.Double)
                .BorderColor(Color.Blue)
                .Padding(1, 0, 1, 0);

            AnsiConsole.Write(panel);

            // Version and subtitle with gradient effect
            var versionPanel = new Panel(
                new Markup("[bold yellow]🦄[/] [dim]Reconnaissance & Attack Surface Detection[/] [bold yellow]⚡[/]\n" +
                          "[dim]v1.0.0 - Powered by [blue]R.A.I.D.E.R[/][/]\n"
                          )
            )
            .Border(BoxBorder.None)
            .Padding(0, 0, 0, 1);

            AnsiConsole.Write(versionPanel);

            // Status indicators
            var statusTable = new Table()
                .Border(TableBorder.None)
                .HideHeaders()
                .AddColumn("")
                .AddColumn("");

            AnsiConsole.Write(statusTable);

            // Cool animated separator
            var rule = new Rule("[silver]Ready for Reconnaissance[/]")
                .RuleStyle("blue dim")
                .Centered();
            
            AnsiConsole.Write(rule);
            AnsiConsole.WriteLine();
        }

        public static void DisplayFull()
        {
            AnsiConsole.Clear();
            
            // Large ASCII art with gradient
            var asciiArt = new Panel(
                new Markup(
                    "[red]      ██████╗  █████╗ ██╗██████╗ ███████╗██████╗[/]\n" +
                    "[red1]      ██╔══██╗██╔══██╗██║██╔══██╗██╔════╝██╔══██╗[/]\n" +
                    "[red2]      ██████╔╝███████║██║██║  ██║█████╗  ██████╔╝[/]\n" +
                    "[red3]      ██╔══██╗██╔══██║██║██║  ██║██╔══╝  ██╔══██╗[/]\n" +
                    "[maroon]      ██║  ██║██║  ██║██║██████╔╝███████╗██║  ██║[/]\n" +
                    "[red4]      ╚═╝  ╚═╝╚═╝  ╚═╝╚═╝╚═════╝ ╚══════╝╚═╝  ╚═╝[/]"
                ))
                .Border(BoxBorder.Double)
                .BorderColor(Color.Blue)
                .Padding(2, 1);

            AnsiConsole.Write(asciiArt);

            // Feature highlights
            var features = new Columns(
                new Panel("[green]🌐 Subdomain Discovery[/]\nFind hidden subdomains")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Green),
                
                new Panel("[blue]🔍 Tech Stack Analysis[/]\nIdentify technologies")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Blue),
                
                new Panel("[yellow]📊 Risk Assessment[/]\nEvaluate security posture")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Yellow),
                
                new Panel("[purple]🌳 Tree Visualization[/]\nBeautiful data display")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Purple)
            );

            AnsiConsole.Write(features);
            AnsiConsole.WriteLine();
        }

        public static void ShowWelcomeMessage()
        {
            var welcomeTable = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Blue)
                .AddColumn(new TableColumn("[bold]Welcome to RaiderRed![/]").Centered());

            welcomeTable.AddRow("[dim]Your advanced reconnaissance toolkit[/]");
            welcomeTable.AddRow("[green]✅ SpectreConsole Interface Active[/]");
            welcomeTable.AddRow("[blue]🌳 Tree Visualization Ready[/]");
            welcomeTable.AddRow("[yellow]⚡ Enhanced Performance Mode[/]");

            AnsiConsole.Write(welcomeTable);
            AnsiConsole.WriteLine();
        }
    }
}