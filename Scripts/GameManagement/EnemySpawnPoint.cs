using UnityEngine;

public class EnemySpawnPoint : MonoBehaviour
{
    private Transform target;
    private Camera cam;
    private float lastSwpawnTime = -Mathf.Infinity;
    private int spawnCooldown;


    public int minSpawnCooldown;
    public int maxSpawnCooldown;
    public GameObject enemyPrefab;


    void Start()
    {
        cam = Camera.main;
        target = GetComponent<Transform>();
        spawnCooldown = Random.Range(minSpawnCooldown + 1, maxSpawnCooldown + 1);
    }

    void FixedUpdate()
    {
        if (!IsInsideCamera() && CanSpawn())
        {
            Instantiate(enemyPrefab, target.position, Quaternion.identity);
            lastSwpawnTime = Time.time;
        }
    }

    private bool CanSpawn()
    {
        return Time.time >= lastSwpawnTime + spawnCooldown;
    }

    private bool IsInsideCamera()
    {

        float camHeight = cam.orthographicSize * 2f;
        float camWidth = camHeight * cam.aspect;


        Vector3 camPos = cam.transform.position;

        float margin = 0.5f;

        return (
            target.position.x >= camPos.x - camWidth / 2 - margin &&
            target.position.x <= camPos.x + camWidth / 2 + margin &&
            target.position.y >= camPos.y - camHeight / 2 - margin &&
            target.position.y <= camPos.y + camHeight / 2 + margin
        );
    }
}
