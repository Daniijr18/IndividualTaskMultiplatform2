using System.Collections.Generic;
using System.Linq;
using UnityEditor;

public class CommandRegistryUpdater : AssetPostprocessor
{
    static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
    {
        string[] registryGuids = AssetDatabase.FindAssets("t:CommandRegistry");
        if (registryGuids.Length == 0) return;

        CommandRegistry registry = AssetDatabase.LoadAssetAtPath<CommandRegistry>(AssetDatabase.GUIDToAssetPath(registryGuids[0]));

        List<ConsoleCommand> foundCommands = AssetDatabase.FindAssets("t:ConsoleCommand").Select(guid => AssetDatabase.LoadAssetAtPath<ConsoleCommand>(AssetDatabase.GUIDToAssetPath(guid))).OrderBy(command => command.name).ToList();

        if (registry.commands.SequenceEqual(foundCommands)) return;

        registry.commands = foundCommands;
        EditorUtility.SetDirty(registry);
        AssetDatabase.SaveAssetIfDirty(registry);
    }
}