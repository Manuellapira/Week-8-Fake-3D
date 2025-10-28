using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    // Player config
    public int maxHP = 100;
    public float regenPerSecond = 1f;
    public float damageAmount = 5f;
    public float invulTimeAfterHit = 0.6f;

    // Movement config
    public float laneWidth = 2.5f; // horizontal distance between lanes
    public float laneCenterX = 0f;
    public int laneCount = 3;
    public float laneLerpSpeed = 10f;

    // Jumping
    public float jumpSpeed = 9f;
    public float gravity = -20f;
    public float groundY = 0f; // y when grounded
    public float maxJumpHeight = 3f;

    // Internals
    private int currentLane = 1; // middle (0:left,1:middle,2:right)
    private Vector3 playerPosition;
    private float verticalVelocity = 0f;
    private bool isGrounded = true;
    private float currentHP;
    private float regenAccumulator = 0f;
    private float invulTimer = 0f;

    // Animator (optional)
    public Animator animator;

    // Exposed for GameManager
    public float PlayerZ => playerPosition.z;
    public int PlayerLane => currentLane;
    public float PlayerY => playerPosition.y;
    public bool IsVulnerable => invulTimer <= 0f;

    private void Start()
    {
        // Initialize player position (x from lane, y ground, z fixed)
        playerPosition = transform.localPosition;
        playerPosition.y = groundY;
        currentHP = maxHP;
        if (animator == null) animator = GetComponent<Animator>();
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        // Inputs (keyboard)
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            MoveLeft();
        }
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            MoveRight();
        }
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            TryJump();
        }

        // Horizontal lane movement (smooth)
        float targetX = GetLaneX(currentLane);
        // Vector math: move current x toward target using lerp-ish approach
        float newX = Mathf.Lerp(playerPosition.x, targetX, Mathf.Clamp01(dt * laneLerpSpeed));
        playerPosition.x = newX;

        // Vertical movement (jumping physics, manual)
        verticalVelocity += gravity * dt;
        playerPosition.y += verticalVelocity * dt;
        if (playerPosition.y <= groundY)
        {
            playerPosition.y = groundY;
            verticalVelocity = 0f;
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }

        // z stays as transform.localPosition.z (we let designer set it), but keep value
        playerPosition.z = transform.localPosition.z;

        // Apply to transform (we use localPosition)
        transform.localPosition = playerPosition;

        // Animator updates
        UpdateAnimator();

        // HP regen
        regenAccumulator += dt;
        if (regenAccumulator >= 1f)
        {
            float regenTicks = Mathf.Floor(regenAccumulator);
            currentHP = Mathf.Min(maxHP, currentHP + regenPerSecond * regenTicks);
            regenAccumulator -= regenTicks;
            UIManager.Instance?.SetHP(currentHP / maxHP, (int)currentHP);
        }

        // invul
        if (invulTimer > 0f) invulTimer -= dt;
    }

    private void MoveLeft()
    {
        int prev = currentLane;
        currentLane = Mathf.Max(0, currentLane - 1);
        if (currentLane != prev)
        {
            // animator triggers could be set
            if (animator != null) animator.SetTrigger("MoveLeft");
        }
    }

    private void MoveRight()
    {
        int prev = currentLane;
        currentLane = Mathf.Min(laneCount - 1, currentLane + 1);
        if (currentLane != prev)
        {
            if (animator != null) animator.SetTrigger("MoveRight");
        }
    }

    private void TryJump()
    {
        if (isGrounded)
        {
            verticalVelocity = jumpSpeed;
            isGrounded = false;
            if (animator != null) animator.SetTrigger("Jump");
        }
    }

    public float GetLaneX(int laneIndex)
    {
        // lane indices: 0..laneCount-1, center lane should be index floor(laneCount/2)
        float centerIndex = (laneCount - 1) / 2f;
        float offset = (laneIndex - centerIndex) * laneWidth + laneCenterX;
        return offset;
    }

    public void TakeDamage(float amount)
    {
        if (invulTimer > 0f) return; // currently invulnerable
        currentHP = Mathf.Max(0f, currentHP - amount);
        invulTimer = invulTimeAfterHit;
        // optional hit animation
        if (animator != null) animator.SetTrigger("Hit");
        UIManager.Instance?.SetHP(currentHP / maxHP, (int)currentHP);
    }

    private void UpdateAnimator()
    {
        if (animator == null) return;
        animator.SetBool("Grounded", isGrounded);
        animator.SetFloat("VerticalSpeed", verticalVelocity);
        animator.SetFloat("Speed", Mathf.Abs((GetLaneX(currentLane) - transform.localPosition.x)));
        // Run state if grounded and moving forward (infinite runner)
        animator.SetBool("Run", isGrounded);
    }
}
