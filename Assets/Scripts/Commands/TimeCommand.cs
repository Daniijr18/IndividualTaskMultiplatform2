using System;
using System.Globalization;
using UnityEngine;

[CreateAssetMenu(fileName = "time", menuName = "Console/Commands/Time")]
public class TimeCommand : ConsoleCommand
{
    public override ConsoleMessage ExecuteCommand(string[] arguments)
    {
        string sessionTime = TimeSpan.FromSeconds(Time.realtimeSinceStartup).ToString(@"mm\:ss", CultureInfo.InvariantCulture);
        string realTime = DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
        return ConsoleMessage.Normal($"Session time: {sessionTime} | Clock time: {realTime}");
    }
}
