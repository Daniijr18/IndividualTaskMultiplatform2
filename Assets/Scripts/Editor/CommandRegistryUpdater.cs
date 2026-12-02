using System.Collections.Generic;
using System.Linq;
using UnityEditor;

public class CommandRegistryUpdater : AssetPostprocessor
{
    static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
    {
        string[] registryGuids = AssetDatabase.FindAssets("t:CommandRegistry");
        if (registryGuids.Length == 0) return;

        CommandRegistry registry = AssetDatabase.LoadAssetAtPath<CommandRegistry>(
            AssetDatabase.GUIDToAssetPath(registryGuids[0]));

        List<ConsoleCommand> found = AssetDatabase.FindAssets("t:ConsoleCommand").Select(guid => AssetDatabase.LoadAssetAtPath<ConsoleCommand>(AssetDatabase.GUIDToAssetPath(guid))).ToList();

        if (registry.commands.SequenceEqual(found)) return;

        registry.commands = found;
        EditorUtility.SetDirty(registry);
    }
}