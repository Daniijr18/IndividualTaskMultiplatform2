using UnityEngine;

[CreateAssetMenu(fileName = "echo", menuName = "Console/Commands/Echo")]
public class EchoCommand : ConsoleCommand
{
    public override string ExecuteCommand(string[] args)
    {
        return string.Join(" ", args);
    }
}
