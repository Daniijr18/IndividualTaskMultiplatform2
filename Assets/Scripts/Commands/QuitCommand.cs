using UnityEngine;

[CreateAssetMenu(fileName = "quit", menuName = "Console/Commands/Quit")]
public class QuitCommand : ConsoleCommand
{
    public override ConsoleMessage ExecuteCommand(string[] arguments)
    {
        Application.Quit();
        return ConsoleMessage.Normal("");
    }
}
