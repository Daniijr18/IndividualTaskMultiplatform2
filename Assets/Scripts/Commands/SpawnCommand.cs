using System.Globalization;
using UnityEngine;

[CreateAssetMenu(fileName = "spawn", menuName = "Console/Commands/Spawn")]
public class SpawnCommand : ConsoleCommand
{
    [SerializeField] GameObject[] availablePrefabs;
    [SerializeField] int maxAmount = 10;
    public override ConsoleMessage ExecuteCommand(string[] arguments)
    {
        if (arguments.Length < 5)
        {
            return ConsoleMessage.Error("Wrong format usage, please use the following format: /spawn <name> <amount> <x> <y> <z>");
        }
        string prefabName = arguments[0];
        int prefabsToSpawn = 0;
        GameObject prefabToSpawn = null;
        CultureInfo culture = CultureInfo.InvariantCulture;
        bool foundPrefab = false;
        float posX = 0f;
        float posY = 0f;
        float posZ = 0f;
        if (!(int.TryParse(arguments[1], NumberStyles.Integer, culture, out prefabsToSpawn)))
        {
            return ConsoleMessage.Error("Amount of prefabs is not a valid number");
        }
        if (prefabsToSpawn < 1 || prefabsToSpawn > maxAmount)
        {
            return ConsoleMessage.Error($"Amount must be between 1 and {maxAmount}");
        }
        foreach (GameObject prefab in availablePrefabs)
        {
            if (prefab.name == prefabName)
            {
                prefabToSpawn = prefab;
                foundPrefab = true;
                break;
            }
        }
        if (!foundPrefab)
        {
            return ConsoleMessage.Error($"Prefab with name: {prefabName} not found, make sure the prefab is added to the available prefabs list");
        }
        if (!(float.TryParse(arguments[2], NumberStyles.Float, culture, out posX)))
        {
            return ConsoleMessage.Error("Position X is not a valid number");
        }
        if (!(float.TryParse(arguments[3], NumberStyles.Float, culture, out posY)))
        {
            return ConsoleMessage.Error("Position Y is not a valid number");
        }
        if (!(float.TryParse(arguments[4], NumberStyles.Float, culture, out posZ)))
        {
            return ConsoleMessage.Error("Position Z is not a valid number");
        }
        Vector3 spawnPos = new Vector3(posX, posY, posZ);
        for (int i = 0; i < prefabsToSpawn; i++)
        {
            Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
        }
        return ConsoleMessage.Normal($"Succesfully spawned {prefabsToSpawn} prefab(s) of type: {prefabName} at position: X={posX}, Y={posY}, Z={posZ}");
    }
}
