using System;
using System.Text;
using UnityEngine;

[CreateAssetMenu(fileName = "help", menuName = "Console/Commands/Help")]
public class HelpCommand : ConsoleCommand
{
    [SerializeField] CommandRegistry commandRegistry;
    readonly StringBuilder helpBuilder = new StringBuilder();
    public override ConsoleMessage ExecuteCommand(string[] arguments)
    {
        if (arguments.Length == 0)
        {
            helpBuilder.Clear();
            helpBuilder.Append("Available commands:");
            foreach (ConsoleCommand command in commandRegistry.commands)
            {
                helpBuilder.Append('\n').Append('/').Append(command.CommandName).Append(" - ").Append(command.Description);
            }
            return ConsoleMessage.Normal(helpBuilder.ToString());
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
