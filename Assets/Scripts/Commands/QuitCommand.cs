using UnityEngine;

[CreateAssetMenu(fileName = "quit", menuName = "Console/Commands/Quit")]
public class QuitCommand : ConsoleCommand
{
    public override string ExecuteCommand(string[] arguments)
    {
        Application.Quit();
        return "";
    }
}
