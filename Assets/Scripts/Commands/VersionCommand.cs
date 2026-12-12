using System;
using System.Globalization;
using UnityEngine;

[CreateAssetMenu(fileName = "version", menuName = "Console/Commands/Version")]
public class Version : ConsoleCommand
{
    public override ConsoleMessage ExecuteCommand(string[] arguments)
    {
        string gameVersion = Application.version;
        string unityVersion = Application.unityVersion;
        return ConsoleMessage.Normal($"Game version: {gameVersion} | Unity version: {unityVersion}");
    }
}
