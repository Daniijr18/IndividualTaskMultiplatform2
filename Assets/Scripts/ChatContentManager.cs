using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum ConsoleMessageType { Info, Warning, Error, Command }

public class ConsoleUI : MonoBehaviour
{
    [SerializeField] TMP_InputField inputField;
    [SerializeField] ScrollRect scrollRect;
    [SerializeField] ConsoleLine messagePrefab;
    [SerializeField] int maxLines = 200;

    void OnEnable()
    {
        inputField.onSubmit.AddListener(Submit);
        inputField.ActivateInputField();
    }

    void OnDisable()
    {
        inputField.onSubmit.RemoveListener(Submit);
    }

    void Submit(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return;

        AddMessage("> " + input, ConsoleMessageType.Command);
        // later: CommandRegistry.Execute(input);

        inputField.text = "";
        inputField.ActivateInputField();
    }

    public void AddMessage(string message, ConsoleMessageType type = ConsoleMessageType.Info)
    {
        Transform content = scrollRect.content;

        if (content.childCount >= maxLines)
            Destroy(content.GetChild(0).gameObject);

        ConsoleLine line = Instantiate(messagePrefab, content);
        line.SetText(message, GetColor(type));

        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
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