using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    private Vector2 movementInput, facingDirection;
    private Animator animator;
    private Rigidbody2D rb;
    private float currentMovementSpeed;
    private const float shootPointDistance = 0.4f;

    public static Action OnUpgradeMovementSpeed;
    
    private float[] movementSpeedLevels = {2.5f, 2.75f, 3f, 3.25f};
    private int level = 0;

    private void OnEnable()
    {
        OnUpgradeMovementSpeed += HandleUpgrade;
    }

    private void OnDisable()
    {
        OnUpgradeMovementSpeed -= HandleUpgrade;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        facingDirection = Vector2.down;
        UpdateShootingPoint();
        animator.SetFloat("FacingDirectionX", facingDirection.x);
        animator.SetFloat("FacingDirectionY", facingDirection.y);
        currentMovementSpeed = movementSpeedLevels[level];
    }

    void FixedUpdate()
    {
        if (movementInput != Vector2.zero && !animator.GetBool("IsAttacking"))
        {
            rb.MovePosition(rb.position + movementInput * currentMovementSpeed * Time.fixedDeltaTime);
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        animator.SetBool("IsWalking", true);
        movementInput = context.ReadValue<Vector2>();
        animator.SetFloat("InputX", movementInput.x);
        animator.SetFloat("InputY", movementInput.y);

        if (movementInput != Vector2.zero)
        {
            facingDirection = movementInput;
            animator.SetFloat("FacingDirectionX", facingDirection.x);
            animator.SetFloat("FacingDirectionY", facingDirection.y);

            UpdateShootingPoint();
        }

        if (context.canceled)
        {
            animator.SetBool("IsWalking", false);

        }
    }

    private void UpdateShootingPoint()
    {
        Transform shootPoint = transform.Find("ShootPoint");
        if (shootPoint == null)
        {
            Debug.LogError("ShootPoint not found");
            return;
        }
 
        Vector2 playerPosition = new Vector2(transform.position.x, transform.position.y);
        Vector2 aux = facingDirection.normalized * shootPointDistance;
        shootPoint.position = new Vector3(playerPosition.x + aux.x, playerPosition.y + aux.y, 0);
    }

    public Vector2 GetFacingDirection()
    {
        return facingDirection;
    }

    public bool IsMoving()
    {
        return movementInput != Vector2.zero;
    }

    private void HandleUpgrade()
    {
        if ( level + 1 >= movementSpeedLevels.Length)
        {
            return;
        }
        level++;
        currentMovementSpeed = movementSpeedLevels[level];
    }
}
