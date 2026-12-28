using System.Reflection;
using MoreToolEnchantments.Framework.Util;

namespace MoreToolEnchantments.Framework.Commands;

[Registrable]
[Command]
public class MainCommand : ICommandAware, ICommand
{
    #nullable disable
    private static MainCommand Instance { get; set; }
    #nullable enable

    public string Name => "wb11.mtench";
    
    public string Documentation =>
        $@"
The general point of entry for More Tool Enchantments console commands.

Usage: wb11.mtench <command> [args]

- command: the command to execute. {EligibleCommands} Use 'help' to get more information on each command.
- args: the arguments for the <command>. Varies by the command.                                  
        ";

    private const string EligibleCommands = "Can be one of: 'reroll', 'remove', 'add', 'help'.";
    
    public Dictionary<string, ICommand> Commands { get; set; }
    
    public MainCommand(Dictionary<string, ICommand> commands)
    {
        Commands = commands;
    }

    public void Execute(string command, string[] args)
    {
        if (args.Length is 0)
        {
            Log.Info($"Incorrect usage. 'wb11.mtench' documentation:\n{Documentation}");
            return;
        }
        if (Commands.TryGetValue(args[0], out var subCommand))
        {
            var subCommandArgs = args.Skip(1).ToArray();
            subCommand.Execute(subCommand.Name, subCommandArgs);
        } else
        {
            Log.Error($"Unknown command: '{args[0]}'. {EligibleCommands}");
        }
    }


    public static void Register()
    {
        var dict = new Dictionary<string, ICommand>();
        var commands = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsDefined(typeof(Command)))
            .Select(t =>
            {
                var isCommand = typeof(ICommand).IsAssignableFrom(t);
                if (typeof(ICommandAware).IsAssignableFrom(t) && isCommand)
                {
                    return t
                        .GetConstructor(new[] { typeof(Dictionary<string, ICommand>) })
                        ?.Invoke(new object[] { dict });
                }
                if (isCommand) 
                    return t.GetConstructor(Array.Empty<Type>())?.Invoke(Array.Empty<object>());
                return null;
            }).OfType<ICommand>();
        foreach (var command in commands)
        {
            dict[command.Name] = command;
        }
        Instance = (MainCommand)dict["wb11.mtench"];
        Helper.ConsoleCommands.Add("wb11.mtench", Instance.Documentation, Instance.Execute);
    }
}
