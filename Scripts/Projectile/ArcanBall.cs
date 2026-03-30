using System;
using UnityEngine;
using System.Collections;

public class ArcanBall : MonoBehaviour
{
    private Vector2 direction;
    public float speed;

    public float lifeSpawn;
    public GameObject particlesPrefab;

    void Start()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.arcanFire);
        RotateBall();
        Destroy(gameObject, lifeSpawn);
    }

    private void RotateBall()
    {
        float angle = (float)Math.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }

    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag("EnemyHitbox"))
        {
            GameObject enemy = other.gameObject.transform.parent.gameObject;

            if (enemy != null)
            {
                PlayerAttack.OnKilledEnemy?.Invoke(PlayerAttack.ENEMY_KILLED_BY_ARCAN_BALL);
                Destroy(enemy);
            }
        }


        if (!other.CompareTag("Player") && !other.CompareTag("EnemyAttackArea"))
        {
            StartCoroutine(DestroyProjectile());
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        StartCoroutine(DestroyProjectile());
    }

    private IEnumerator DestroyProjectile()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.arcanCollide);

        var rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        var collider = GetComponent<Collider2D>();
        if(collider != null) collider.enabled = false; 

        var sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = false;

        GameObject particle = null;
        if (particlesPrefab != null)
        {
            particle = Instantiate(particlesPrefab, transform.position, Quaternion.identity);
        }
        yield return new WaitForSeconds(0.35f);
        if (particle != null) {
            Destroy(particle);
        }
        Destroy(gameObject);
    }
}
