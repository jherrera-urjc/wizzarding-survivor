using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private float elapsedTime = 0f;
    private float enemyMovementUpgradeWaitInterval = 1f * 60f;
    private int killCount = 0;
    private bool isGameover = false;
    private Coroutine incrementEnemyMovementSpeed;
    private Coroutine loadGameOverScene;

    public Action OnKilledEnemy;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnEnable()
    {
        PlayerHealth.OnDeadPlayer += FinishGame;
        incrementEnemyMovementSpeed = StartCoroutine(IncrementEnemyMovementSpeed());
        OnKilledEnemy += IncreaseKillCount;
    }

    void OnDisable()
    {
        PlayerHealth.OnDeadPlayer -= FinishGame;
        StopCoroutine(incrementEnemyMovementSpeed);
        OnKilledEnemy -= IncreaseKillCount;
    }

    private void Start()
    {
        string currentDifficulty = PlayerPrefs.GetString("DIFFICULTY");
        switch (currentDifficulty)
        {
            case "EASY":
                enemyMovementUpgradeWaitInterval = 2f * 60f;
                break;
            case "MEDIUM":
                enemyMovementUpgradeWaitInterval = 1.5f * 60f;
                break;
            case "HARD":
                enemyMovementUpgradeWaitInterval = 1f * 60f;
                break;
            default:
                Debug.Log("No matching difficulty");
                break;
        }
    }

    private void Update()
    {
        if (isGameover)
        {
            return;
        }

        elapsedTime += Time.deltaTime;
    }

    private void FinishGame()
    {
        isGameover = true;
        int elapsedTimeRecord = PlayerPrefs.GetInt("ELAPSED_TIME_RECORD", 0);
        int killCountRecord = PlayerPrefs.GetInt("KILL_COUNT_RECORD", 0);

        int elapsedTimeSeconds = Mathf.FloorToInt(elapsedTime);

        if ((elapsedTimeSeconds > elapsedTimeRecord) ||
            ((elapsedTimeSeconds == elapsedTimeRecord) &&(killCount > killCountRecord)))
        {
            PlayerPrefs.SetInt("ELAPSED_TIME_RECORD", elapsedTimeSeconds);
            PlayerPrefs.SetInt("KILL_COUNT_RECORD", killCount);
        }
        PlayerPrefs.SetInt("ELAPSED_TIME", elapsedTimeSeconds);
        PlayerPrefs.SetInt("KILL_COUNT", killCount);
        PlayerPrefs.Save();
        loadGameOverScene = StartCoroutine(LoadGameOverScene());

    }

    private IEnumerator LoadGameOverScene()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("GameOverScene");
    }

    public float GetElapsedTime()
    {
        return elapsedTime;
    }

    public int GetKillCount()
    {
        return killCount;
    }

    private void IncreaseKillCount()
    {
        killCount++;
    }

    private IEnumerator IncrementEnemyMovementSpeed()
    {
        while (true)
        {
            yield return new WaitForSeconds(enemyMovementUpgradeWaitInterval);
            EnemyMovement.OnIncrementEnemyMovementSpeed?.Invoke(0.1f);
        }
       
    }
}
