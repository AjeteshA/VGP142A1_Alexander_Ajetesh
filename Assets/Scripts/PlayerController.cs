using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[DisallowMultipleComponent]
[RequireComponent(typeof(CharacterController))]
public sealed class PlayerController : MonoBehaviour
{
    #region Inspector
    [SerializeField] private Transform attackOriginTransform;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6.5f;
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float deceleration = 25f;

    [Header("Jumping")]
    [SerializeField] private float jumpHeight = 1.6f;
    [SerializeField] private float gravity = -25f;
    [SerializeField] private float groundedSnapVelocity = -2f;

    [Header("Attacking")]
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private LayerMask attackMask;

    [Header("References")]
    [SerializeField] private Transform cameraRoot;
    #endregion

    private CharacterController controller;
    private Vector3 velocity;
    private Vector3 planarVelocity;
    private float verticalVelocity;
    private Animator animator;

    private Vector2 inputMove;
    private bool inputJump;
    private bool inputAttack;

    #region Unity Lifecycle

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (cameraRoot == null)
            cameraRoot = Camera.main.transform;

        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        ReadInput();
        HandleMovement(Time.deltaTime);

        // --- Attack ---
        if (inputAttack)
        {
            animator.SetTrigger("Attack");
            StartCoroutine(AttackWindow());
            inputAttack = false;
        }

        // --- Animation Speed ---
        if (!animator) return;

        Vector3 horizontalVelocity = controller.velocity;
        horizontalVelocity.y = 0f;

        float speed = horizontalVelocity.magnitude;
        animator.SetFloat("Speed", speed);
    }

    #endregion

    #region Input

    private void ReadInput()
    {
        var keyboard = Keyboard.current;

        if (Mouse.current != null)
            inputAttack = Mouse.current.leftButton.wasPressedThisFrame;

        Vector2 move = Vector2.zero;

        if (keyboard != null)
        {
            move.x = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
            move.y = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
            inputJump = keyboard.spaceKey.wasPressedThisFrame;
        }

        inputMove = Vector2.ClampMagnitude(move, 1f);
    }

    #endregion

    #region Attack

   private IEnumerator AttackWindow()
{
    yield return new WaitForSeconds(0.25f);

    float timer = 0.8f;

    while (timer > 0f)
    {
        timer -= Time.deltaTime;

        float radius = 1.0f;

        // Shift the attack origin forward so it never starts inside an enemy
        Vector3 attackOrigin = attackOriginTransform.position + attackOriginTransform.forward * 0.4f;
        Vector3 attackDirection = attackOriginTransform.forward;

        Debug.DrawRay(attackOrigin, attackDirection * attackRange, Color.red, 0.05f);

        // Close-range detection
        Collider[] closeHits = Physics.OverlapSphere(attackOrigin, 0.6f, attackMask);
        foreach (var col in closeHits)
        {
            if (col.TryGetComponent(out IDamageable dmg))
            {
                dmg.TakeDamage(attackDamage);
                yield break;
            }
        }

        // Mid-range detection
        if (Physics.SphereCast(
            attackOrigin,
            radius,
            attackDirection,
            out RaycastHit hit,
            attackRange,
            attackMask))
        {
            if (hit.collider.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(attackDamage);
                yield break;
            }
        }

        yield return null;
    }
}


    #endregion

    #region Movement

    private void HandleMovement(float dt)
    {
        Vector3 moveDirection = GetCameraRelativeDirection(inputMove);
        bool grounded = controller.isGrounded;

        Vector3 targetVelocity = moveDirection * moveSpeed;
        float accel = moveDirection.sqrMagnitude > 0f ? acceleration : deceleration;

        planarVelocity = Vector3.MoveTowards(planarVelocity, targetVelocity, accel * dt);

        if (grounded)
        {
            if (verticalVelocity < 0f)
                verticalVelocity = groundedSnapVelocity;

            if (inputJump)
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        else
        {
            verticalVelocity += gravity * dt;
        }

        velocity = planarVelocity + Vector3.up * verticalVelocity;
        controller.Move(velocity * dt);
    }

    #endregion

    #region Helpers

    private Vector3 GetCameraRelativeDirection(Vector2 input)
    {
        if (input.sqrMagnitude == 0f)
            return Vector3.zero;

        Vector3 forward = cameraRoot.forward;
        Vector3 right = cameraRoot.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        return (forward * input.y + right * input.x).normalized;
    }

    #endregion
}
