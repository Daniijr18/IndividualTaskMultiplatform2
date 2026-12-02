using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum ConsoleMessageType { Info, Warning, Error, Command }

public class ConsoleUIManager : MonoBehaviour
{

    Dictionary<string, ConsoleCommand> commands = new Dictionary<string, ConsoleCommand>();
    [SerializeField] CommandRegistry commandRegistry;
    [SerializeField] TMP_InputField inputField;
    [SerializeField] ScrollRect scrollRect;
    [SerializeField] ConsoleLine messagePrefab;
    [SerializeField] int maxLines = 200;

    void Awake()
    {
        foreach (ConsoleCommand command in commandRegistry.commands)
        {
            if (string.IsNullOrWhiteSpace(command.CommandName))
            {
                Debug.LogWarning("Command asset without name: " + command.name);
                continue;
            }
            commands[command.CommandName] = command;
        }
    }
    private void Start()
    {
        SetConsoleInitialState();
    }
    void OnEnable()
    {
        inputField.onSubmit.AddListener(SubmitMessage);
        inputField.ActivateInputField();
    }

    void OnDisable()
    {
        inputField.onSubmit.RemoveListener(SubmitMessage);
    }

    void SubmitMessage(string inputMessage)
    {
        if (string.IsNullOrWhiteSpace(inputMessage)) return;

        AddMessage(">\u00A0" + inputMessage, ConsoleMessageType.Command);

        if(inputMessage.StartsWith("/"))
        {
            Execute(inputMessage);
        }
        else
        {
            AddMessage("Commands must start with a /", ConsoleMessageType.Error);
        }
        inputField.text = "";
        inputField.ActivateInputField();
    }

    public void AddMessage(string message, ConsoleMessageType lineType)
    {
        Transform content = scrollRect.content;

        if (content.childCount >= maxLines) Destroy(content.GetChild(0).gameObject);

        ConsoleLine line = Instantiate(messagePrefab, content);
        line.SetText(message, GetColor(lineType));

        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }

    void Execute(string input)
    {
        // Remove the "/" and split into words: "/echo hi there" -> ["echo", "hi", "there"]
        string[] words = input.Substring(1).Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (words.Length == 0)
        {
            AddMessage("Write a command after the /", ConsoleMessageType.Error);
            return;
        }

        if (!commands.TryGetValue(words[0], out ConsoleCommand command))
        {
            AddMessage("Unknown command: " + words[0], ConsoleMessageType.Error);
            return;
        }

        string[] args = words[1..];          // everything after the command name
        string output = command.ExecuteCommand(args);

        if (!string.IsNullOrEmpty(output))
        {
            AddMessage(output, ConsoleMessageType.Command);
        }
    }

    void SetConsoleInitialState()
    {
        AddMessage("Write a command after the /", ConsoleMessageType.Info);
        AddMessage("Type /help to see commands info", ConsoleMessageType.Info);
    }
    static Color GetColor(ConsoleMessageType type)
    {
        switch(type)
        {
            case ConsoleMessageType.Info:
                return Color.cyan;
            case ConsoleMessageType.Command:
                return Color.white;
            case ConsoleMessageType.Error:
                return Color.red;
            case ConsoleMessageType.Warning:
                return Color.yellow;
            default:
                return Color.white;
        }
    }
}