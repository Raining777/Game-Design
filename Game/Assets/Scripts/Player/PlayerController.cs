using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 10f;
    public int maxJumps = 2;          // 2 = double jump

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundRadius = 0.15f;
    public LayerMask groundLayer;

    Rigidbody2D rb;
    bool isGrounded;
    float moveInput;
    int jumpsLeft;

    void Awake() { rb = GetComponent<Rigidbody2D>(); }

    public void ResetJumps() { jumpsLeft = maxJumps; }

    void Update()
    {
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
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            jumpsLeft--;
        }
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
    }
}