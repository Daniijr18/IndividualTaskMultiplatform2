using System.Globalization;
using UnityEngine;

[CreateAssetMenu(fileName = "tp", menuName = "Console/Commands/Tp")]
public class TpCommand : ConsoleCommand
{
    GameObject player;
    public void InitializePlayer()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }
    public override ConsoleMessage ExecuteCommand(string[] arguments)
    {
        if(player == null)
        {
            InitializePlayer();
            if(player == null)
            {
                return ConsoleMessage.Error("Player not found, make sure the player has the tag Player");
            }
        }
        float posX = 0f;
        float posY = 0f;
        float posZ = 0f;
        if (arguments.Length < 3)
        {
            return ConsoleMessage.Error("Wrong format usage, please use the following format: /tp <x> <y> <z>");
        }
        CultureInfo culture = CultureInfo.InvariantCulture;
        if (!(float.TryParse(arguments[0], NumberStyles.Float, culture, out posX)))
        {
            return ConsoleMessage.Error("Position X is not a valid number");
        }
        if (!(float.TryParse(arguments[1], NumberStyles.Float, culture, out posY)))
        {
            return ConsoleMessage.Error("Position Y is not a valid number");
        }
        if (!(float.TryParse(arguments[2], NumberStyles.Float, culture, out posZ)))
        {
            return ConsoleMessage.Error("Position Z is not a valid number");
        }
        Vector3 newPlayerPos = new Vector3(posX, posY, posZ);
        player.transform.position = newPlayerPos;
        return ConsoleMessage.Normal($"Succesfully teleported to position: X={posX}, Y={posY}, Z={posZ}");
    }
}
