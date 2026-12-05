using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpMeasure : MonoBehaviour
{
    PlayerController pc;
    bool wasGrounded = true;
    float startX, startY, maxY, startTime;

    void Awake() { pc = GetComponent<PlayerController>(); }

    void Update()
    {
        bool grounded = Physics2D.OverlapCircle(
            pc.groundCheck.position, pc.groundRadius, pc.groundLayer);

        if (wasGrounded && !grounded)
        {
            startX = transform.position.x;
            startY = transform.position.y;
            maxY = startY;
            startTime = Time.time;
        }
        if (!grounded) maxY = Mathf.Max(maxY, transform.position.y);

        if (!wasGrounded && grounded)
        {
            Debug.Log($"Height {maxY - startY:F2}  Horizontal distance {Mathf.Abs(transform.position.x - startX):F2}  滞空 {Time.time - startTime:F2}s");
        }
        wasGrounded = grounded;
    }
}
