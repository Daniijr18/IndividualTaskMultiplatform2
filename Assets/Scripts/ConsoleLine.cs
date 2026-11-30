using TMPro;
using UnityEngine;

public class ConsoleLine : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI messageText;
    public void SetText(string message, Color messageColor)
    {
        messageText.text = message;
        messageText.color = messageColor;
    }
}
