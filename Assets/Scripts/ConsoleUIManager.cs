using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum ConsoleMessageType { Info, Warning, Error, Normal, Exception }

public class ConsoleUIManager : MonoBehaviour
{
    private readonly List<ConsoleLine> activeLines = new List<ConsoleLine>();
    private readonly List<ConsoleLine> pooledLines = new List<ConsoleLine>();
    public static ConsoleUIManager Instance { get; private set; }
    Dictionary<string, ConsoleCommand> commands = new Dictionary<string, ConsoleCommand>();
    [SerializeField] CommandRegistry commandRegistry;
    [SerializeField] TMP_InputField inputField;
    [SerializeField] ScrollRect scrollRect;
    [SerializeField] ConsoleLine messagePrefab;
    [SerializeField] int maxLines = 200;
    [SerializeField] GameObject commandConsole;
    [SerializeField] TextMeshProUGUI suggestionText;
    [SerializeField] Color normalColor = Color.white;
    [SerializeField] Color infoColor = Color.cyan;
    [SerializeField] Color warningColor = Color.yellow;
    [SerializeField] Color errorColor = Color.red;
    [SerializeField] Color exceptionColor = Color.green;
    bool isOpened = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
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
    private void Update()
    {
        HandleInput();
    }
    private void HandleInput()
    {
        if(Input.GetKeyDown(KeyCode.Tab))
        {
            if(inputField.isFocused && suggestionText.text.Length > 0)
            {
                inputField.text = $"{suggestionText.text} ";
                inputField.MoveTextEnd(false);
            }
        }
    }
    void OnEnable()
    {
        inputField.onSubmit.AddListener(SubmitMessage);
        inputField.onValueChanged.AddListener(SuggestMessage);
        inputField.ActivateInputField();
        Application.logMessageReceived += HandleUnityConsoleLogs;
    }

    void OnDisable()
    {
        inputField.onSubmit.RemoveListener(SubmitMessage);
        inputField.onValueChanged.RemoveListener(SuggestMessage);
        Application.logMessageReceived -= HandleUnityConsoleLogs;
    }
    void SuggestMessage(string currentMessage)
    {
        string  currentSuggestionText = string.Empty;
        if (string.IsNullOrEmpty(currentMessage) || !currentMessage.StartsWith("/") || currentMessage.Contains(" "))
        {
            suggestionText.text = "";
        }
        else
        {
            currentSuggestionText = GetSuggestedCommand(currentMessage);
            suggestionText.text = currentSuggestionText;
        }
    }
    string GetSuggestedCommand(string currentMessage)
    {
        string textTyped = currentMessage.Substring(1);
        string suggestiontext = string.Empty;
        if (textTyped.Length == 0) return "";

        string best = null;

        foreach (string name in commands.Keys)
        {
            if (name.Length <= textTyped.Length) continue;
            if (!name.StartsWith(textTyped, StringComparison.OrdinalIgnoreCase)) continue;

            if (best == null || string.Compare(name, best, StringComparison.OrdinalIgnoreCase) < 0) 
            {
                best = name;
            }
        }

        if (best == null) return "";
        suggestiontext = currentMessage + best.Substring(textTyped.Length);
        return suggestiontext;
    }
    void HandleUnityConsoleLogs(string logMessage, string trackRace, LogType messageType)
    {
        ConsoleMessageType consoleMessageType = ConsoleMessageType.Normal;
        switch(messageType)
        {
            case LogType.Log:
                consoleMessageType = ConsoleMessageType.Info;
                break;
            case LogType.Warning:
                consoleMessageType = ConsoleMessageType.Warning;
                break;
            case LogType.Error:
                consoleMessageType = ConsoleMessageType.Error;
                break;
            case LogType.Exception:
                consoleMessageType = ConsoleMessageType.Exception;
                break;
            case LogType.Assert:
                consoleMessageType = ConsoleMessageType.Error;
                break;
        }
        AddMessage(logMessage, consoleMessageType);
    }
    void SubmitMessage(string inputMessage)
    {
        if (string.IsNullOrWhiteSpace(inputMessage)) return;

        AddMessage(">\u00A0" + inputMessage, ConsoleMessageType.Normal);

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

        if (content.childCount >= maxLines) 
        {
            return;
        };

        ConsoleLine line = GetLine();
        line.SetText(message, GetColor(lineType));

        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }

    void Execute(string input)
    {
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

        string[] arguments = words[1..];
        ConsoleMessage outputMessage = command.ExecuteCommand(arguments);
        string messageText = outputMessage.GetMessageText();
        ConsoleMessageType messageType = outputMessage.GetMessageType();
        if (!string.IsNullOrEmpty(messageText))
        {
            AddMessage(messageText, messageType);
        }
    }

    public void ClearConsole()
    {
        foreach(ConsoleLine line in activeLines)
        {
            line.gameObject.SetActive(false);
        }
        pooledLines.AddRange(activeLines);
        activeLines.Clear();
        SetConsoleInitialState();
    }
    public void SetConsoleInitialState()
    {
        AddMessage("Write a command after the /", ConsoleMessageType.Info);
        AddMessage("Type /help to see commands info", ConsoleMessageType.Info);
    }
    private ConsoleLine GetLine()
    {
        ConsoleLine line;

        if (pooledLines.Count > 0)
        {
            int last = pooledLines.Count - 1;
            line = pooledLines[last];
            pooledLines.RemoveAt(last);
            line.gameObject.SetActive(true);
        }
        else if (activeLines.Count >= maxLines)
        {
            line = activeLines[0];
            activeLines.RemoveAt(0);
        }
        else
        {
            line = Instantiate(messagePrefab, scrollRect.content);
        }

        line.transform.SetAsLastSibling();
        activeLines.Add(line);
        return line;
    }
    Color GetColor(ConsoleMessageType type)
    {
        switch(type)
        {
            case ConsoleMessageType.Info:
                return infoColor;
            case ConsoleMessageType.Normal:
                return normalColor;
            case ConsoleMessageType.Error:
                return errorColor;
            case ConsoleMessageType.Warning:
                return warningColor;
            case ConsoleMessageType.Exception:
                return exceptionColor;
            default:
                return normalColor;
        }
    }
    public void OpenConsole()
    {
        commandConsole.SetActive(true);
        inputField.text = "";
        inputField.ActivateInputField();
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
        isOpened = true;
    }
    public void DebugLogTest()
    {
        Debug.Log("Console log test");
    }
    public void DebugWarnLogTest()
    {
        Debug.LogWarning("Console warn test");
    }
    public void DebugErrorLogTest()
    {
        Debug.LogError("Console error test");
    }
    public void DebugExceptionLogTest()
    {
        throw new System.Exception("Console exception test");
    }
    public void CloseConsole()
    {
        commandConsole.SetActive(false);
        isOpened = false;
    }
    public bool GetIsOpened()
    {
        return isOpened;
    }
}