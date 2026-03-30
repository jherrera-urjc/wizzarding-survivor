using System;
using System.Collections;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class DarkOrb : MonoBehaviour
{
    private Transform playerTransform;

    public float speed = 180f;
    public float radius = 1f;
    private float actualAngle;
    public float lifeSpawn;
    public GameObject particlesPrefab;

    private void OnEnable()
    {
        PlayerHealth.OnDeadPlayer += DestroyProjectile;
    }

    private void OnDisable()
    {
        PlayerHealth.OnDeadPlayer -= DestroyProjectile;
    }

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;
        playerTransform = player.transform;

        Vector2 direction = playerTransform.position - transform.position;
        actualAngle = Vector2.SignedAngle(playerTransform.position, direction);

        Destroy(gameObject, lifeSpawn);
    }

    private void Update()
    {
        if (playerTransform == null) return;

        actualAngle += speed * Time.deltaTime;

        float rad = actualAngle * Mathf.Deg2Rad;

        Vector3 offset = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0);
        offset = offset * radius;
        transform.position = playerTransform.position + offset;
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("EnemyHitbox"))
        {
            GameObject enemy = other.gameObject.transform.parent.gameObject;
            if (enemy != null)
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.darkOrb);
                PlayerAttack.OnKilledEnemy?.Invoke(PlayerAttack.ENEMY_KILLED_BY_DARK_ORB);
                Destroy(enemy);
            }
        }


        if (!other.CompareTag("Player") && !other.CompareTag("EnemyAttackArea"))
        {
            StartCoroutine(CollisionEffect(false));
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("MapBorder"))
        {
            DestroyProjectile();
        }
    }

    private void DestroyProjectile()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.darkOrb);

        var rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        var collider = GetComponent<Collider2D>();
        if (collider != null) collider.enabled = false;

        var sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = false;

        StartCoroutine(CollisionEffect(true));
    }

    private IEnumerator CollisionEffect(bool isDestroy)
    {
        GameObject particleEffect = null;
        if (particlesPrefab != null)
        {
            particleEffect = Instantiate(particlesPrefab, transform.position, Quaternion.identity);
        }
        yield return new WaitForSeconds(0.35f);
        if (particleEffect != null)
        {
            Destroy(particleEffect);
        }
            
        if (isDestroy)
        {
            Destroy(gameObject);
        }
    }
}
