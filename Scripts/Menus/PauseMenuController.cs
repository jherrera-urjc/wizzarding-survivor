using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    private PlayerInput playerInput;

     void Start()
    {
        canvasGroup = gameObject.GetComponent<CanvasGroup>();
        canvasGroup.interactable = false;
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Player is null");
            return;
        }
        playerInput = player.GetComponent<PlayerInput>();
        if (playerInput == null)
        {
            Debug.LogError("Player input is null");
            return;
        }
     }

    public void OnPause()
    {
        Time.timeScale = 0f;
        canvasGroup.interactable = true;
        canvasGroup.alpha = 255f;
        canvasGroup.blocksRaycasts = true;
        playerInput?.SwitchCurrentActionMap("UI");
    }
    public void OnContinueClick()
    {
        canvasGroup.interactable = false;
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        Time.timeScale = 1f;
        playerInput?.SwitchCurrentActionMap("Player");
    }

    public void OnExitClick()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }
}
