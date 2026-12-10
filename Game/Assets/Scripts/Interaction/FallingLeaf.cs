using System.Collections.Generic;
using UnityEngine;

// One leaf drifting down in a falling-leaf stream (Level 3 climb). The player can stand on it and is
// carried down with it, so the way up is to keep hopping to the next leaf above.
// Spawned by FallingLeafStream; put this on the leaf prefab.
//
// Leaf prefab: this script + Rigidbody2D (set to Kinematic by the script) + BoxCollider2D, Layer Ground,
// plus a Platform Effector 2D (Use One Way, collider "Used By Effector") so the player can jump up through it.
[RequireComponent(typeof(Rigidbody2D))]
public class FallingLeaf : MonoBehaviour
{
    private Rigidbody2D body;
    private readonly HashSet<Rigidbody2D> riders = new HashSet<Rigidbody2D>();

    private Vector2 start;
    private float fallSpeed;
    private float swayAmount;
    private float swaySpeed;
    private float tiltAngle;
    private float fallDistance;
    private float fadeTime;
    private float phase;
    private float travelled;
    private SpriteRenderer visual;
    private Color baseColour;

    public void Launch(float speed, float sway, float swayFrequency, float tilt, float distance, float fade)
    {
        body = GetComponent<Rigidbody2D>();
        body.isKinematic = true;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        visual = GetComponentInChildren<SpriteRenderer>();
        if (visual != null) baseColour = visual.color;

        start = body.position;
        fallSpeed = speed;
        swayAmount = sway;
        swaySpeed = swayFrequency;
        tiltAngle = tilt;
        fallDistance = distance;
        fadeTime = fade;
        phase = Random.Range(0f, Mathf.PI * 2f);
    }

    // For pre-filling the stream: start as if it had already been falling for a while
    public void Skip(float distance)
    {
        travelled = Mathf.Clamp(distance, 0f, fallDistance);
        Vector2 target = Position(travelled);
        body.position = target;
        transform.position = target;
    }

    private Vector2 Position(float down)
    {
        float wave = down / Mathf.Max(0.01f, fallSpeed) * swaySpeed + phase;
        return start + new Vector2(Mathf.Sin(wave) * swayAmount, -down);
    }

    private void FixedUpdate()
    {
        if (body == null) return;

        travelled += fallSpeed * Time.fixedDeltaTime;
        Vector2 next = Position(travelled);
        Vector2 step = next - body.position;
        body.MovePosition(next);

        // Rocks as it sways, like a real leaf
        float wave = travelled / Mathf.Max(0.01f, fallSpeed) * swaySpeed + phase;
        body.MoveRotation(Mathf.Cos(wave) * tiltAngle);

        // Carry whoever stands on it
        foreach (Rigidbody2D rider in riders)
        {
            if (rider != null) rider.position += step;
        }

        // Fade out near the bottom, then disappear
        float left = fallDistance - travelled;
        if (visual != null && fadeTime > 0f)
        {
            Color c = baseColour;
            c.a = baseColour.a * Mathf.Clamp01(left / (fallSpeed * fadeTime));
            visual.color = c;
        }
        if (left <= 0f) Destroy(gameObject);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        Rigidbody2D other = collision.rigidbody;
        if (other == null || !collision.collider.CompareTag("Player")) return;

        // Only counts as standing if the player is on top of the leaf
        bool onTop = false;
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y < -0.5f) { onTop = true; break; }
        }
        if (onTop) riders.Add(other);
        else riders.Remove(other);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.rigidbody != null) riders.Remove(collision.rigidbody);
    }
}
