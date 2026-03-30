using UnityEngine;
using System.Collections;

public class HealthSpawnArea : MonoBehaviour
{
    public float minX;
    public float maxX;
    public float minY;
    public float maxY;
    public GameObject healthPrefab;

    private float swpawnProbability = 0.15f;

    void Start()
    {
        string currentDifficulty = PlayerPrefs.GetString("DIFFICULTY");
        switch (currentDifficulty)
        {
            case "EASY":
                swpawnProbability = 0.2f;
                break;
            case "MEDIUM":
                swpawnProbability = 0.15f;
                break;
            case "HARD":
                swpawnProbability = 0.1f;
                break;
            default:
                Debug.Log("No matching difficulty");
                break;
        }

        StartCoroutine(TryToInstantiatePeriodicaly());
    }

    private IEnumerator TryToInstantiatePeriodicaly()
    {
        while (true)
        {
            TryToInstanceHealth();
            yield return new WaitForSeconds(15f);
        }
    }

    private void TryToInstanceHealth()
    {
        float randNumber = Random.value;

        if (randNumber > swpawnProbability)
        {
            return;
        }

        float x = Random.Range(minX, maxX);
        float y = Random.Range(minY, maxY);
        Vector3 spawnPoint = new Vector3(x, y, 0);
        Instantiate(healthPrefab, spawnPoint, Quaternion.identity);

    }
}
