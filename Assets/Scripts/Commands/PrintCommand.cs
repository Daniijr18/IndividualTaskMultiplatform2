using UnityEngine;

[CreateAssetMenu(fileName = "print", menuName = "Console/Commands/Print")]
public class PrintCommand : ConsoleCommand
{
    public override string ExecuteCommand(string[] arguments)
    {
        return string.Join(" ", arguments);
    }
}
