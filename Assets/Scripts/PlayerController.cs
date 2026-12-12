using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] GameObject sceneInfo;
    [SerializeField] InputActionReference openAction;
    private void Start()
    {
        sceneInfo.SetActive(true);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        openAction.action.performed += OnOpenPerformed;
        openAction.action.Enable();
    }

    void OnDisable()
    {
        openAction.action.performed -= OnOpenPerformed;
        openAction.action.Disable();
    }

    void OnOpenPerformed(InputAction.CallbackContext context)
    {
        if (ConsoleUIManager.Instance.GetIsOpened()) return;

        ClearUI();
        ConsoleUIManager.Instance.OpenConsole();
    }
    private void ClearUI()
    {
        sceneInfo.SetActive(false);
    }
}
