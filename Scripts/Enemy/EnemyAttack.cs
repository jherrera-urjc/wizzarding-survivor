using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyAttack : MonoBehaviour
{
    private float lastAttackTime = -Mathf.Infinity;
    private float attackCooldown = 1f;
    private bool isPlayerInRange;
    private Animator animator;
    private PlayerHealth playerHealth;



    public void Start()
    {
        isPlayerInRange = false;
        animator = GetComponent<Animator>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.Log("Player not found");
            return;
        }
        playerHealth = player.GetComponent<PlayerHealth>();
    }

    public void TryToAttack()
    {
        if (CanAttack())
        {
            lastAttackTime = Time.time;
            StartCoroutine(PerformAttack());
        }
    }

    private IEnumerator PerformAttack()
    {
        animator.SetBool("IsAttacking", true);
        animator.SetBool("IsWalking", false);
        yield return new WaitForSeconds(0.35f); // justo cuando debe atacar
        PerformDamage();
    }

    public void PerformDamage()
    {
        if (isPlayerInRange && playerHealth != null)
        {
            playerHealth.TakeDamage(1);
        }
    }

    public void SetPlayerInRange(bool value)
    {
        this.isPlayerInRange = value;
    }

    public bool IsPlayerInRange()
    {
        return isPlayerInRange;
    }

    public void FinishAttack()
    {
        animator.SetBool("IsAttacking", false);
        animator.SetBool("IsWalking", true);
    }

    private bool CanAttack()
    {
        return Time.time >= lastAttackTime + attackCooldown;
    }
}