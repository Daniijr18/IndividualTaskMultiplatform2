using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;

[CreateAssetMenu(fileName = "loadscene", menuName = "Console/Commands/LoadScene")]
public class LoadSceneCommand : ConsoleCommand
{
    public override ConsoleMessage ExecuteCommand(string[] arguments)
    {
        if (arguments.Length == 0)
        {
            return ConsoleMessage.Error("No scene index or name provided. Usage: /loadscene <index or name>");
        }
        if (int.TryParse(arguments[0], out int index))
        {
            if (index < 0 || index >= SceneManager.sceneCountInBuildSettings)
            {
                return ConsoleMessage.Error($"Scene index {index} does not exist. Valid indexes: 0 to {SceneManager.sceneCountInBuildSettings - 1}");

            }
            SceneManager.LoadScene(index);
            ConsoleUIManager.Instance.CloseConsole();
            return ConsoleMessage.Normal($"Loading scene {index}");
        }

        string sceneName = string.Join(" ", arguments);

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            return ConsoleMessage.Error($"Scene '{sceneName}' was not found in the Build Settings, add it or create it");
        }

        SceneManager.LoadScene(sceneName);
        ConsoleUIManager.Instance.CloseConsole();
        return ConsoleMessage.Normal($"Loading scene {sceneName}");
    }
}
