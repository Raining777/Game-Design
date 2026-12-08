using UnityEngine;

// Jellyfish (Level 2): a bounce flower that floats. Asleep it rests low and still;
// touched, it glows, drifts up a little and bobs gently, and bounces the player like a bounce flower.
[RequireComponent(typeof(Rigidbody2D))]
public class Jellyfish : BounceFlower
{
    [SerializeField] private float riseHeight = 1f;   // How far it floats up when woken (tiles). Give to D.
    [SerializeField] private float riseSpeed = 1.5f;  // How fast it rises and sinks (tiles per second)
    [SerializeField] private float bobAmount = 0.15f; // Gentle up-and-down while awake (tiles)
    [SerializeField] private float bobSpeed = 2f;

    private Rigidbody2D body;
    private Vector2 restPoint;
    private float currentLift; // 0 = resting, riseHeight = fully floated

    protected override void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic; // Moved by this script, not by gravity
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        restPoint = transform.position;
        base.Awake(); // BounceFlower and LightReceiver set up the bounce and the starting (asleep) state
    }

    // Rises smoothly when woken, sinks smoothly when the light is taken back.
    // FixedUpdate stops while Time.timeScale is 0 (A's pause menu).
    private void FixedUpdate()
    {
        float targetLift = IsAwake ? riseHeight : 0f;
        currentLift = Mathf.MoveTowards(currentLift, targetLift, riseSpeed * Time.fixedDeltaTime);

        float bob = IsAwake ? Mathf.Sin(Time.time * bobSpeed) * bobAmount : 0f;
        body.MovePosition(restPoint + Vector2.up * (currentLift + bob));
    }

    // Return to checkpoint: snap straight back to the resting spot
    protected override void OnReset()
    {
        base.OnReset(); // BounceFlower forgets the player's touch
        currentLift = 0f;
        body.position = restPoint;
        transform.position = restPoint;
    }
}