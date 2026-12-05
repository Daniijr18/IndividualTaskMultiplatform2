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
            return ConsoleMessage.Error("No scene index provided");
        }
        string sceneIndexText = arguments[0];
        int sceneIndex = int.Parse(sceneIndexText);
        int sceneCount = SceneManager.sceneCountInBuildSettings;
        if(sceneIndex < 0)
        {
            return ConsoleMessage.Error("Scene index not valid, use an index above 0");
        }
        else if(sceneIndex >= sceneCount) 
        {
            return ConsoleMessage.Error($"Scene with index: {sceneIndex} does not exist, use a valid one. Current amount of scenes: {sceneCount}");
        }
        SceneManager.LoadScene(sceneIndex);
        return ConsoleMessage.Normal($"Scene {sceneIndex} succesfully loaded");
    }
}
