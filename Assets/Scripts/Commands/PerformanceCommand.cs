using System.Globalization;
using UnityEngine;

[CreateAssetMenu(fileName = "performance", menuName = "Console/Commands/Performance")]
public class PerformanceCommand : ConsoleCommand
{
    public override ConsoleMessage ExecuteCommand(string[] arguments)
    {
        float ms = Time.unscaledDeltaTime * 1000f;
        if (ms <= 0f)
        {
            return ConsoleMessage.Error("Frame time not available yet");
        }

        float fps = 1000f / ms;
        return ConsoleMessage.Normal(string.Format(CultureInfo.InvariantCulture, "Performance: {0:F1} ms | {1:F0} FPS", ms, fps));
    }
}
