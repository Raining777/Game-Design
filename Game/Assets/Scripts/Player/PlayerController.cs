using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 10f;
    public int maxJumps = 2;          // 2 = double jump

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
    float stunTimer;

    public bool IsStunned => stunTimer > 0f;
    void Awake() { rb = GetComponent<Rigidbody2D>(); }

    void OnEnable()  { HazardEvents.PlayerStunned += OnStunned; }
    void OnDisable() { HazardEvents.PlayerStunned -= OnStunned; }

    public void ResetJumps() { jumpsLeft = maxJumps; }
    public void ClearStun()  { stunTimer = 0f; }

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
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);

        //reset the jump time after fall (not reset when up, aviod jump one more time when start jump)
        if (isGrounded && rb.velocity.y <= 0.1f)
            jumpsLeft = maxJumps;
        // Going down the platform, counted as one time jump
        else if (!isGrounded && jumpsLeft == maxJumps)
            jumpsLeft = maxJumps - 1;

        bool jumpPressed = Input.GetKeyDown(KeyCode.Space)
                || Input.GetKeyDown(KeyCode.W)
                || Input.GetKeyDown(KeyCode.UpArrow);
        if (jumpPressed && jumpsLeft > 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(rb.velocity.y, jumpForce));
            jumpsLeft--;
        }
    }

    void FixedUpdate()
    {
        float vx = rb.velocity.x;

        if (stunTimer > 0f)
        {
            // accelerated by electric
            vx = Mathf.MoveTowards(vx, 0f, stunBrake * Time.fixedDeltaTime);
        }
        else if (Mathf.Abs(vx) > moveSpeed &&
                 (moveInput == 0f || Mathf.Sign(moveInput) == Mathf.Sign(vx)))
        {
            // Accelerated by a mechanism
            vx = Mathf.MoveTowards(vx, Mathf.Sign(vx) * moveSpeed, boostDecay * Time.fixedDeltaTime);
        }
        else
        {
            // same as origin, speed depend by key
            vx = moveInput * moveSpeed;
        }
        rb.velocity = new Vector2(vx, rb.velocity.y);
    }
}