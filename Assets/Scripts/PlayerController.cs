using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] GameObject sceneInfo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        HandleInput();
    }
    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            ClearUI();
            ConsoleUIManager.Instance.OpenConsole();
        }
    }
    private void ClearUI()
    {
        sceneInfo.SetActive(false);
    }
}
