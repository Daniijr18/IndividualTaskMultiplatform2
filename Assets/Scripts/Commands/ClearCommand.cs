using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "clear", menuName = "Console/Commands/Clear")]
public class ClearCommand : ConsoleCommand
{
    public override ConsoleMessage ExecuteCommand(string[] arguments)
    {
        ConsoleUIManager.Instance.ClearConsole();
        return ConsoleMessage.Normal("");
    }
}
