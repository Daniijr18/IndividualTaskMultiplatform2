using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum ConsoleMessageType { Info, Warning, Error, Normal, Exception }

public class ConsoleUIManager : MonoBehaviour
{
    private ConsoleLine[] consoleLines;
    private int oldestLineIndex = 0;
    private int activeLinesCount = 0;
    public static ConsoleUIManager Instance { get; private set; }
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
            enabled = false;
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        consoleLines = new ConsoleLine[maxLines];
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
        if(!isOpened) return; 
        if (Input.GetKeyDown(KeyCode.Tab))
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
    ConsoleCommand FindCommand(string input, int nameLength)
    {
        ConsoleCommand[] all = commandRegistry.commands;

        for (int i = 0; i < all.Length; i++)
        {
            string name = all[i].CommandName;

            if (name.Length == nameLength && string.Compare(name, 0, input, 1, nameLength, StringComparison.OrdinalIgnoreCase) == 0)
            {
                return all[i];
            }
        }
        return null;
    }
    void SuggestMessage(string currentMessage)
    {
        string  currentSuggestionText = "";
        if (currentMessage.Length > 1 && currentMessage[0] == '/' && currentMessage.IndexOf(' ') < 0)
        {
            currentSuggestionText = GetSuggestedCommand(currentMessage);
        }

        if (suggestionText.text != currentSuggestionText)
        {
            suggestionText.text = currentSuggestionText;
        }
    }
    string GetSuggestedCommand(string currentMessage)
    {
        int typedLength = currentMessage.Length - 1;
        string best = null;

        foreach (ConsoleCommand command in commandRegistry.commands)
        {
            string name = command.CommandName;
            if (name.Length <= typedLength) continue;
            if (string.Compare(name, 0, currentMessage, 1, typedLength, StringComparison.OrdinalIgnoreCase) != 0) continue;

            if (best == null || string.Compare(name, best, StringComparison.OrdinalIgnoreCase) < 0)
            {
                best = name;
            }
        }

        if (best == null) return "";
        return currentMessage + best.Substring(typedLength);
    }
    void HandleUnityConsoleLogs(string logMessage, string stackTrace, LogType messageType)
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

        if(inputMessage[0] == '/')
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
        ConsoleLine line = GetLine();
        line.SetText(message, GetColor(lineType));

        if (!isOpened) return;
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }

    void Execute(string input)
    {
        int nameEnd = input.IndexOf(' ');
        if (nameEnd < 0)
        {
            nameEnd = input.Length;
        }

        if (nameEnd <= 1)
        {
            AddMessage("Write a command after the /", ConsoleMessageType.Error);
            return;
        }

        ConsoleCommand command = FindCommand(input, nameEnd - 1);
        if (command == null)
        {
            AddMessage("Unknown command: " + input.Substring(1, nameEnd - 1), ConsoleMessageType.Error);
            return;
        }

        string[] arguments = input.Substring(nameEnd).Split(' ', StringSplitOptions.RemoveEmptyEntries);

        ConsoleMessage outputMessage;
        outputMessage = command.ExecuteCommand(arguments);

        if (!string.IsNullOrEmpty(outputMessage.GetMessageText()))
        {
            AddMessage(outputMessage.GetMessageText(), outputMessage.GetMessageType());
        }
    }

    public void ClearConsole()
    {
        for (int i = 0; i < activeLinesCount; i++)
        {
            consoleLines[(oldestLineIndex + i) % maxLines].gameObject.SetActive(false);
        }

        oldestLineIndex = 0;
        activeLinesCount = 0;
        SetConsoleInitialState();
    }
    public void SetConsoleInitialState()
    {
        AddMessage("Write a command after the /", ConsoleMessageType.Info);
        AddMessage("Type /help to see commands info", ConsoleMessageType.Info);
    }
    private ConsoleLine GetLine()
    {
        int lineSlot;

        if (activeLinesCount < maxLines)
        {
            lineSlot = (oldestLineIndex + activeLinesCount) % maxLines;
            activeLinesCount++;
        }
        else
        {
            lineSlot = oldestLineIndex;
            oldestLineIndex = (oldestLineIndex + 1) % maxLines;
        }

        ConsoleLine line = consoleLines[lineSlot];
        if (line == null)
        {
            line = Instantiate(messagePrefab, scrollRect.content);
            consoleLines[lineSlot] = line;
        }
        else
        {
            line.gameObject.SetActive(true);
        }

        line.transform.SetAsLastSibling();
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