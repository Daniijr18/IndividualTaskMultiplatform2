using UnityEngine;

[CreateAssetMenu(fileName = "help", menuName = "Console/Commands/Help")]
public class HelpCommand : ConsoleCommand
{
    [SerializeField] CommandRegistry commandRegistry;
    public override string ExecuteCommand(string[] args)
    {
        string helpString = "Available commands:\n";
        foreach (var command in commandRegistry.commands)
        {
            helpString += $"/{command.CommandName} - {command.Description}\n";
        }
        return helpString;
    }
}
