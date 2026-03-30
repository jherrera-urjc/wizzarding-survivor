using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    private int[] healthLevels = { 3, 4, 5, 6 };
    private int level = 0;
    private int currentMaxHealth;
    private int currentHealth;

    public GameObject deathParticlesPrefab;

    public static Action OnDeadPlayer;
    public static Action OnMaxHealthUpdate;


    private void OnEnable()
    {
        OnMaxHealthUpdate += MaxHealthUpdate;

    }

    private void OnDisable()
    {
        OnMaxHealthUpdate -= MaxHealthUpdate;

    }

    void Start()
    {
        currentMaxHealth = healthLevels[level];
        currentHealth = currentMaxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        HUDController.OnHealthBarUpdate?.Invoke(currentHealth);
        if (currentHealth == 0)
        {
            DieEffect();
            OnDeadPlayer?.Invoke();
        }
    }

    public void Heal(int health)
    {
        if (currentHealth + health > currentMaxHealth)
        {
            return;
        }
        currentHealth += health;
        HUDController.OnHealthBarUpdate?.Invoke(currentHealth);
    }

    private void DieEffect()
    {
        var animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetBool("IsWalking", false);
            animator.SetBool("IsAttacking", false);
        }

        var movement = GetComponent<PlayerMovement>();
        if (movement != null) movement.enabled = false;

        var rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        var sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = false;

        if (deathParticlesPrefab != null)
        {
            Instantiate(deathParticlesPrefab, transform.position, Quaternion.identity);
        }

    }

    private void MaxHealthUpdate()
    {
        if (level + 1 >= healthLevels.Length)
        {
            return;
        }
        level++;
        currentMaxHealth = healthLevels[level];
        HUDController.OnMaxHealthUpdate?.Invoke(currentMaxHealth);
    }
}
