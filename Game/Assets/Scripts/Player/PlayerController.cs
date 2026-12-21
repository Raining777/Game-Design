using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 10f;
    public int maxJumps = 2;          // 2 = double jump

    [Header("Underwater (triggered by WaterZone)")]
    public float waterGravityScale = 2f;     // 3 on land; lighter in water, so falling is slower
    public float waterJumpForce = 9f;        // Must stay above the Lift Speed (8) of C's UnderwaterVent, or the player cannot jump out of it
    public float waterMoveMultiplier = 0.8f; // Move speed multiplier in water (a feeling of drag)
    public float waterMaxFallSpeed = 5f;     // Fastest downward speed in water (slow sinking)

    [Header("Boost (Accelerated by organ)")]
    public float boostDecay = 8f; 

    [Header("Stun (Electric eel repels)")]
    public Vector2 stunKnockback = new Vector2(6f, 5f); 
    public float stunBrake = 15f;


    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundRadius = 0.15f;
    public LayerMask groundLayer;

    Rigidbody2D rb;
    bool isGrounded;
    float moveInput;
    int jumpsLeft;
    float graceUntil = -1, bufferedUntil = -1;
    public event System.Action Jumped;
    float stunTimer;

    float normalGravityScale;
    int waterCount;                   // How many water zones the player is in (overlapping zones are handled)

    public bool IsStunned => stunTimer > 0f;
    public bool Walking => isGrounded && !InWater && !IsStunned && moveInput * rb.velocity.x > .3f && Mathf.Abs(rb.velocity.y) < .65f;
    public bool InWater => waterCount > 0;

    float CurrentSpeed     => moveSpeed * (InWater ? waterMoveMultiplier : 1f);
    float CurrentJumpForce => InWater ? waterJumpForce : jumpForce;
    readonly ContactPoint2D[] footContacts = new ContactPoint2D[16];

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        normalGravityScale = rb.gravityScale;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        // Exclude the wing tips, leaving the feet and the authored jump height unchanged.
        if (TryGetComponent<BoxCollider2D>(out var box) && Mathf.Approximately(box.size.x, 1f))
            box.size = new Vector2(.82f, box.size.y);
    }

    public bool HasSupport()
    {
        int count = rb.GetContacts(footContacts);
        for (int i=0; i<count; i++)
        {
            var c=footContacts[i];
            if (c.enabled && c.normal.y > .55f && c.point.y < rb.position.y &&
                c.collider && (groundLayer.value & (1 << c.collider.gameObject.layer)) != 0)
                return true;
        }
        return false;
    }

    void OnEnable()  { HazardEvents.PlayerStunned += OnStunned; }
    void OnDisable() { bufferedUntil = graceUntil = -1; HazardEvents.PlayerStunned -= OnStunned; }

    public void ResetJumps() { jumpsLeft = maxJumps; bufferedUntil = graceUntil = -1; }
    public void ClearStun()  { stunTimer = 0f; }

    // Called by WaterZone when the player enters or leaves water
    public void EnterWater() { waterCount++; ApplyWaterState(); }
    public void ExitWater()  { waterCount = Mathf.Max(0, waterCount - 1); ApplyWaterState(); }

    void ApplyWaterState()
    {
        rb.gravityScale = InWater ? waterGravityScale : normalGravityScale;
    }

    void OnStunned(Vector2 sourcePos, float duration, float strength)
    {
        float side = Mathf.Sign(transform.position.x - sourcePos.x);
        if (side == 0f) side = 1f;
        rb.velocity = new Vector2(stunKnockback.x * side, stunKnockback.y) * strength;
        stunTimer = duration;
    }

    void Update()
    {
        if (stunTimer > 0f)
        {
            stunTimer -= Time.deltaTime;
            moveInput = 0f;
            return;
        }
        moveInput = Input.GetAxisRaw("Horizontal");
        if (moveInput != 0)
        {
            Vector3 s = transform.localScale;
            s.x = Mathf.Abs(s.x) * Mathf.Sign(moveInput);
            transform.localScale = s;   // turn left then go left, turn right then go right
        }
        isGrounded = HasSupport();

        //reset the jump time after fall (not reset when up, aviod jump one more time when start jump)
        if (isGrounded && rb.velocity.y <= 0.1f)
        {
            jumpsLeft = maxJumps;
            graceUntil = Time.time + .085f;
        }
        // Going down the platform, counted as one time jump
        else if (!isGrounded && jumpsLeft == maxJumps && Time.time > graceUntil)
            jumpsLeft = maxJumps - 1;

        bool jumpPressed = Input.GetKeyDown(KeyCode.Space)
                || Input.GetKeyDown(KeyCode.W)
                || Input.GetKeyDown(KeyCode.UpArrow);
        if (jumpPressed) bufferedUntil = Time.time + .105f;
        if (Time.time <= bufferedUntil && jumpsLeft > 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(rb.velocity.y, CurrentJumpForce));
            jumpsLeft--;
            graceUntil = bufferedUntil = -1;
            Jumped?.Invoke();
        }
    }

    void FixedUpdate()
    {
        float speed = CurrentSpeed;
        float vx = rb.velocity.x;

        if (stunTimer > 0f)
        {
            // accelerated by electric
            vx = Mathf.MoveTowards(vx, 0f, stunBrake * Time.fixedDeltaTime);
        }
        else if (Mathf.Abs(vx) > speed &&
                 (moveInput == 0f || Mathf.Sign(moveInput) == Mathf.Sign(vx)))
        {
            // Accelerated by a mechanism
            vx = Mathf.MoveTowards(vx, Mathf.Sign(vx) * speed, boostDecay * Time.fixedDeltaTime);
        }
        else
        {
            // same as origin, speed depend by key
            vx = moveInput * speed;
        }

        float vy = rb.velocity.y;
        if (InWater) vy = Mathf.Max(vy, -waterMaxFallSpeed);   // Sinking in water is not too fast

        rb.velocity = new Vector2(vx, vy);
    }
}