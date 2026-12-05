using UnityEngine;

public readonly struct ConsoleMessage
{
    public readonly string messagetext;
    public readonly ConsoleMessageType messageType;

    public ConsoleMessage(string text, ConsoleMessageType type)
    {
        messagetext = text;
        messageType = type;
    }
    public string GetMessageText()
    {
        return messagetext;
    }
    public ConsoleMessageType GetMessageType()
    {
        return messageType;
    }
    public static ConsoleMessage Info(string text) => new ConsoleMessage(text, ConsoleMessageType.Info);
    public static ConsoleMessage Normal(string text) => new ConsoleMessage(text, ConsoleMessageType.Normal);
    public static ConsoleMessage Warning(string text) => new ConsoleMessage(text, ConsoleMessageType.Warning);
    public static ConsoleMessage Error(string text) => new ConsoleMessage(text, ConsoleMessageType.Error);
}
