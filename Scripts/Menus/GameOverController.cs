using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    public TextMeshProUGUI currentScoreTime;
    public TextMeshProUGUI currentScoreEnemiesKilled;
    public TextMeshProUGUI bestScoreTime;
    public TextMeshProUGUI bestScoreEnemiesKilled;

    private void Start()
    {
        int elapsedTime = PlayerPrefs.GetInt("ELAPSED_TIME");
        int elapsedTimeMinutes = (elapsedTime / 60);
        int elapsedTimeSeconds = (elapsedTime % 60);
        int killCount = PlayerPrefs.GetInt("KILL_COUNT");
        currentScoreTime.text = $"{elapsedTimeMinutes:00}:{elapsedTimeSeconds:00}";
        currentScoreEnemiesKilled.text = $"{killCount}";


        int elapsedTimeRecord = PlayerPrefs.GetInt("ELAPSED_TIME_RECORD");
        int elapsedTimeRecordMinutes = (elapsedTimeRecord / 60);
        int elapsedTimeRecordSeconds = (elapsedTimeRecord % 60);
        int killCountRecord = PlayerPrefs.GetInt("KILL_COUNT_RECORD");
        bestScoreTime.text = $"{elapsedTimeRecordMinutes:00}:{elapsedTimeRecordSeconds:00}";
        bestScoreEnemiesKilled.text = $"{killCountRecord}";


    }

    public void OnMenuClick()
   { 
        SceneManager.LoadScene("MainMenuScene"); 
   }
}
