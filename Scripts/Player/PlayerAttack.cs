using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    private float lastShotTime = -Mathf.Infinity;
    private Animator animator;
    private Vector2 aimDirection = Vector2.right;
    private PlayerMovement movementComponent;
    private float projectileCooldown = 1.5f;

    private int killAccForSpecialAttack = 0;

    public ArcanBall projectile;
    public DarkOrb specialProjectile;
    public Transform shootPoint;

    public static Action<string> OnKilledEnemy;
    public static Action OnAttackSpeedUpdate;

   
    private int level = 0;

    private readonly float[] ATTACK_SPEED_LEVELS = { 2f, 1.6f, 1.2f, 0.8f };
    private const int SPECIAL_ATTACK_KILLS_NEEDED = 5;
    public const string ENEMY_KILLED_BY_ARCAN_BALL = "ARCAN_BALL";
    public const string ENEMY_KILLED_BY_DARK_ORB = "DARK_ORB";

    void Start()
    {
        animator = GetComponent<Animator>();
        movementComponent = GetComponent<PlayerMovement>();
        if (movementComponent == null)
        {
            Debug.Log("PlayerMovement could not be obtained");
        }

    }

    private void OnEnable()
    {
        OnKilledEnemy += IncrementKilledEnemiesForSpecialAttack;
        OnAttackSpeedUpdate += IncrementAttackSpeed;
;
    }

    private void OnDisable()
    {
        OnKilledEnemy -= IncrementKilledEnemiesForSpecialAttack;
        OnAttackSpeedUpdate -= IncrementAttackSpeed;
    }

    private void FixedUpdate()
    {
        if (CanAttack())
        {
            HUDController.OnReadyProjectileUpdate?.Invoke(true);
        }
    }

    private bool CanAttack()
    {
        return Time.time >= lastShotTime + projectileCooldown;
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }
        if (CanAttack() && !animator.GetBool("IsAttacking"))
        {
            lastShotTime = Time.time;
            HUDController.OnReadyProjectileUpdate?.Invoke(false);
            StartCoroutine(PerformAttack());
        }
    }

    private IEnumerator PerformSpecialAttack()
    {
        animator.SetBool("IsAttacking", true);
        animator.SetBool("IsWalking", false);
        // Tiempo de espera para sincronizar con la animación
        yield return new WaitForSeconds(0.35f);
        LaunchDarkOrb();
    }

    private IEnumerator PerformAttack()
    {
        animator.SetBool("IsAttacking", true);
        animator.SetBool("IsWalking", false);
        // Tiempo de espera para sincronizar con la animación
        yield return new WaitForSeconds(0.35f);
        LaunchBall();
    }

    public void FinishAttack()
    {
        animator.SetBool("IsAttacking", false);
        if (movementComponent.IsMoving())
        {
            animator.SetBool("IsWalking", true);
        }
    }



    private void LaunchBall()
    {
        aimDirection = movementComponent.GetFacingDirection().normalized;
        if (!aimDirection.Equals(Vector2.zero))
        {
            Vector3 spawn = new Vector3(shootPoint.position.x, shootPoint.position.y, 0);
            ArcanBall arcanBall = Instantiate(projectile, spawn, Quaternion.identity).GetComponent<ArcanBall>();
            arcanBall.SetDirection(aimDirection);

        }
    }

    private void LaunchDarkOrb()
    {
        Vector3 spawn = new Vector3(shootPoint.position.x, shootPoint.position.y, 0);
        Instantiate(specialProjectile, spawn, Quaternion.identity).GetComponent<DarkOrb>();
    }

    private void IncrementKilledEnemiesForSpecialAttack(string killedBy)
    {
        GameManager.Instance.OnKilledEnemy?.Invoke();
        if (ENEMY_KILLED_BY_ARCAN_BALL.Equals(killedBy))
        {
            killAccForSpecialAttack++;
            HUDController.OnSpecialAttackBarUpdate?.Invoke(killAccForSpecialAttack);
        }

    }

    public void SpecialAttack(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }
        if (killAccForSpecialAttack >= SPECIAL_ATTACK_KILLS_NEEDED)
        {
            killAccForSpecialAttack = 0;
            HUDController.OnSpecialAttackBarUpdate?.Invoke(killAccForSpecialAttack);
            StartCoroutine(PerformSpecialAttack());
        }
    }

    private void IncrementAttackSpeed()
    {
        if (level + 1 >= ATTACK_SPEED_LEVELS.Length)
        {
            return;
        }
        level++;
        projectileCooldown = ATTACK_SPEED_LEVELS[level];
    }
}
