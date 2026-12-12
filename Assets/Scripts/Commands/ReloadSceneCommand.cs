using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;

[CreateAssetMenu(fileName = "reloadscene", menuName = "Console/Commands/ReloadScene")]
public class ReloadSceneCommand : ConsoleCommand
{
    public override ConsoleMessage ExecuteCommand(string[] arguments)
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (sceneIndex < 0 || sceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
            return ConsoleMessage.Error($"Current scene index {sceneIndex} is out of bounds");
        }
        SceneManager.LoadScene(sceneIndex);
        ConsoleUIManager.Instance.CloseConsole();
        return ConsoleMessage.Normal($"Reloading current scene");
    }
}
