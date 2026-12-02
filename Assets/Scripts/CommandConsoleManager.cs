using UnityEngine;

public class CommandConsoleManager : MonoBehaviour
{
    [SerializeField] GameObject commandConsole;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnCloseButtonPressed()
    {
        CloseCommandConsole();
    }
    private void CloseCommandConsole()
    {
        commandConsole.SetActive(false);
    }
    public void OpenCommandConsole()
    {
        commandConsole.SetActive(true);
        ConsoleUIManager.Instance.SetConsoleInitialState();
    }
}
