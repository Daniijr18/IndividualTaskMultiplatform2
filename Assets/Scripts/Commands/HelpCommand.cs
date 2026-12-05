using System;
using UnityEngine;

[CreateAssetMenu(fileName = "help", menuName = "Console/Commands/Help")]
public class HelpCommand : ConsoleCommand
{
    [SerializeField] CommandRegistry commandRegistry;
    public override ConsoleMessage ExecuteCommand(string[] arguments)
    {
        string helpString = "";
        if (arguments.Length == 0)
        {
            helpString = "Available commands:\n";
            foreach (var command in commandRegistry.commands)
            {
                helpString += $"/{command.CommandName} - {command.Description}\n";
            }
            return ConsoleMessage.Normal(helpString);
        }
        else
        {
            string wanted = arguments[0].TrimStart('/');
            foreach (ConsoleCommand command in commandRegistry.commands)
            {
                if (string.Equals(command.CommandName, wanted))
                {
                    return ConsoleMessage.Normal($"/{command.CommandName} - {command.Description}");
                }
            }
            return ConsoleMessage.Normal($"Command '{wanted}' not found.");
        }
    }
}
