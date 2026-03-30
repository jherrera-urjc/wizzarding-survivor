using UnityEngine;
using System.Collections;
using System;

public class HealthPotion : MonoBehaviour
{
    public GameObject particlesPrefab;
    private float instanceTime = -Mathf.Infinity;
    private Coroutine almostDisappearedEffect = null;

    private const float TIME_TIL_ALMOST_DISAPPEARED = 7f;
    private const float TIME_ALMOST_DISAPPEARED_EFFECT = 3f;

    private void Start()
    {
        instanceTime = Time.time;
    }

    private void FixedUpdate()
    {
        if (almostDisappearedEffect == null && Time.time - instanceTime >= TIME_TIL_ALMOST_DISAPPEARED)
        {
            almostDisappearedEffect = StartCoroutine(AlmostDisappearedEffect());
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        GameObject playerGameObject = other.gameObject;
        if (playerGameObject == null)
        {
            Debug.LogError("Null game object");
            return;
        }

        PlayerHealth playerHealth = playerGameObject.GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            Debug.LogError("Null Player Health component");
            return;
        }
        StartCoroutine(DestroyPotion());
        playerHealth.Heal(1);
        AudioManager.Instance.PlaySFX(AudioManager.Instance.healing);
    }

    private IEnumerator DestroyPotion()
    {
        if (almostDisappearedEffect != null)
        {
            StopCoroutine(almostDisappearedEffect);
        }

        var collider = GetComponent<Collider2D>();
        if (collider != null) collider.enabled = false;

        var sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = false;

        yield return CollisionEffect();

        Destroy(gameObject);
    }

    private IEnumerator CollisionEffect()
    {
        if (particlesPrefab != null)
        {
            Instantiate(particlesPrefab, transform.position, Quaternion.identity);
        }
        yield return new WaitForSeconds(0.35f);
    }

    private IEnumerator AlmostDisappearedEffect()
    {
        float effectStartedTime = Time.time;

        while (Time.time - effectStartedTime <= TIME_ALMOST_DISAPPEARED_EFFECT)
        {
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null) sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(0.25f);
        }

        Destroy(gameObject);
    }
}
