using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    public GameObject mainButtonsLayout;
    public GameObject difficultyButtonsLayout;
    public GameObject mapButtonsLayout;

    public Image background;

    public Sprite mainMenuBackgroundSprite;
    public Sprite difficultySelectionBackgroundSprite;
    public Sprite mapSelectionBackgroundSprite;

    public void Start()
    {
        background.sprite = mainMenuBackgroundSprite;
        mainButtonsLayout.SetActive(true);
        difficultyButtonsLayout.SetActive(false);
        mapButtonsLayout.SetActive(false);
    }

    public void OnStartClick()
    {
        mainButtonsLayout.SetActive(false);
        background.sprite = difficultySelectionBackgroundSprite;
        difficultyButtonsLayout.SetActive(true);
    }

    public void OnExitClick()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #endif
        Application.Quit();
    }

    public void OnDifficultySelectClick(string difficulty)
    {
        PlayerPrefs.SetString("DIFFICULTY", difficulty);
        PlayerPrefs.Save();
        difficultyButtonsLayout.SetActive(false);
        background.sprite = mapSelectionBackgroundSprite;
        mapButtonsLayout.SetActive(true);
    }

    public void OnMapSelectionClick(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
