using Pathfinding;
using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public static Action<float> OnIncrementEnemyMovementSpeed;
    private static float CreationMovementSpeed = 2f;

    private GameObject player;
    private EnemyAttack enemyAttack;
    private Animator animator;
    private float currentMovementSpeed = CreationMovementSpeed;
    private float nextWaypointDistance = 0.5f;

    Path path;
    int currentWaypoint = 0;

    private Seeker seeker;
    private Rigidbody2D rb;


    void OnEnable()
    {
        OnIncrementEnemyMovementSpeed += IncrementMovementSpeed;
    }

    void Start()
    {
        currentMovementSpeed = CreationMovementSpeed;
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        enemyAttack = gameObject.GetComponent<EnemyAttack>();
        player = GameObject.FindGameObjectWithTag("Player");
        InvokeRepeating("UpdatePath", 0f, 0.2f);
    }

    void UpdatePath()
    {
        if (seeker.IsDone() && player != null && player.transform != null)
            seeker.StartPath(rb.position, player.transform.position, OnPathComplete);
    }

    void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWaypoint = 0;
        }
    }

    void FixedUpdate()
    {
        if (path == null) return;

        if (enemyAttack.IsPlayerInRange() && player != null && player.transform != null)
        {
            rb.angularVelocity = 0f;
            rb.MovePosition(rb.position);
            animator.SetBool("IsWalking", false);
            animator.SetFloat("FacingX", player.transform.position.x - rb.position.x);
            animator.SetFloat("FacingY", player.transform.position.y - rb.position.y);
            enemyAttack.TryToAttack();
            return;
        }

        if (currentWaypoint >= path.vectorPath.Count)
        {
            animator.SetBool("IsWalking", false);
            return;
        }


        Vector2 direction = ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;
        float distanceToPlayer = Vector2.Distance(rb.position, player.transform.position);
        Vector2 finalVelocity = direction * currentMovementSpeed;
        rb.MovePosition(rb.position + finalVelocity * Time.fixedDeltaTime);
        animator.SetBool("IsWalking", true);
        animator.SetFloat("MovementX", direction.x);
        animator.SetFloat("MovementY", direction.y);

        float distance = Vector2.Distance(rb.position, path.vectorPath[currentWaypoint]);
        if (distance < nextWaypointDistance)
        {
            currentWaypoint++;
        }
    }

    private void IncrementMovementSpeed(float speedPercentage)
    {
        currentMovementSpeed = currentMovementSpeed + (speedPercentage * currentMovementSpeed);
    }
}
