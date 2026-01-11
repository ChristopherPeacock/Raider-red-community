using engine.Commands;
using engine.External;
using engine.UI;

namespace engine.services;

public class MenuService : IMenuService
{
    private readonly IEnumerable<ICommand> _commands;

    public MenuService(IEnumerable<ICommand> commands)
    {
        _commands = commands;
    }

    public async Task RunAsync()
    {
        Console.Clear();

        while (true)
        {
            Console.Write("\x1b[2J\x1b[H");
            
            Banner.DisplayCompact();
            Console.WriteLine("Enter command (type 'exit' to quit):");
            
            // Display available commands
            foreach (var command in _commands)
            {
                Console.WriteLine($"- {command.Description}");
            }
            Console.WriteLine("- History");
            Console.WriteLine("- Settings");
            
            Console.Write("Command: ");
            string input = Console.ReadLine()?.Trim().ToLower() ?? "";
            
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Please enter a valid command.");
                continue;
            }

            switch (input)
            {
                case "exit":
                    return;
                case "history":
                    await History.Show();
                    break;
                case "settings":
                    Console.WriteLine("Opening setting menu");
                    Settings.Show();
                    break;
                default:
                    var command = _commands.FirstOrDefault(c => c.Name.Equals(input, StringComparison.OrdinalIgnoreCase));
                    if (command != null)
                    {
                        await command.ExecuteAsync();
                    }
                    else
                    {
                        Console.WriteLine("Unknown command");
                    }
                    break;
            }
            
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}