using UnityEngine;

[CreateAssetMenu(fileName = "print", menuName = "Console/Commands/Print")]
public class PrintCommand : ConsoleCommand
{
    public override ConsoleMessage ExecuteCommand(string[] arguments)
    {
        string printMessage = string.Join(" ", arguments);
        return ConsoleMessage.Normal(printMessage);
    }
}
