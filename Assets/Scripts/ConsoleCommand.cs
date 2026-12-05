using UnityEngine;

public abstract class ConsoleCommand : ScriptableObject
{
    [SerializeField] private string commandName;
    [SerializeField] private string commandDescription;

    public string CommandName => commandName;
    public string Description => commandDescription;
    public abstract ConsoleMessage ExecuteCommand(string[] args);
}
