using System;
using System.Text;
using UnityEngine;

[CreateAssetMenu(fileName = "help", menuName = "Console/Commands/Help")]
public class HelpCommand : ConsoleCommand
{
    [SerializeField] CommandRegistry commandRegistry;
    public override ConsoleMessage ExecuteCommand(string[] arguments)
    {
        if (arguments.Length == 0)
        {
            StringBuilder text = new StringBuilder("Available commands:");
            foreach (ConsoleCommand command in commandRegistry.commands)
            {
                text.Append($"\n/{command.CommandName} - {command.Description}");
            }
            return ConsoleMessage.Normal(text.ToString());
        }

        string wanted = arguments[0].TrimStart('/');
        foreach (ConsoleCommand command in commandRegistry.commands)
        {
            if (string.Equals(command.CommandName, wanted, StringComparison.OrdinalIgnoreCase))
            {
                return ConsoleMessage.Normal($"/{command.CommandName} - {command.Description}");
            }
        }
        return ConsoleMessage.Error($"Command '{wanted}' not found.");
    }
}
