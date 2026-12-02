using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Console/Command Registry")]
public class CommandRegistry : ScriptableObject
{
    public List<ConsoleCommand> commands = new List<ConsoleCommand>();
}
