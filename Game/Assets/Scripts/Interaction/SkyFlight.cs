using UnityEngine;

// Flight for testing Level 5. Goes on the player; B can replace it with the final flight.
// Free: she flies where the arrow keys point; let go and she slows down and floats.
// Steer: always moving forward like a glider. She turns towards the arrow keys, dives fast, climbs slowly; Space flaps the wings.
// Simple: hold jump to rise, let go to glide, down to dive.
// On a branch she walks and jumps as usual; leaving it starts the flight again.
[DefaultExecutionOrder(100)] // After PlayerController
[RequireComponent(typeof(PlayerController))]
public class SkyFlight : MonoBehaviour
{
    public enum Style { Steer, Free, Simple }

    [SerializeField] private Style style = Style.Steer;

    [Header("Free")]
    [SerializeField] private float freeSpeed = 8f;
    [SerializeField] private float freeDiveSpeed = 11f;   // Straight down is faster
    [SerializeField] private float freeAcceleration = 40f; // Higher = sharper turns
    [SerializeField] private float freeBrake = 16f;       // How quickly she stops after letting go
    [SerializeField] private float floatDown = 0.8f;      // Slow sinking while floating

    [Header("Steer")]
    [SerializeField] private float cruiseSpeed = 7f;
    [SerializeField] private float diveAcceleration = 8f;
    [SerializeField] private float turnSpeed = 280f;    // Degrees per second
    [SerializeField] private float settle = 0.6f;       // How quickly the speed goes back to cruising
    [SerializeField] private float slowest = 3f;
    [SerializeField] private float fastest = 16f;
    [SerializeField] private float flapSpeed = 3.5f;    // Upward speed added by one flap

    [Header("Simple")]
    [SerializeField] private float riseSpeed = 6f;
    [SerializeField] private float glideSpeed = 2.5f;
    [SerializeField] private float diveSpeed = 9f;

    [Header("Help with circles (Free and Steer)")]
    [Tooltip("Near a sleeping flower, a key pressed roughly the right way follows the circle.")]
    [SerializeField] private bool circleHelp = true;
    [Tooltip("How far off the key may be, in degrees.")]
    [SerializeField] private float helpAngle = 75f;
    [SerializeField] private float helpSpeed = 5.5f; // She does not get slower than this while circling

    public Style Current
    {
        get { return style; }
        set { style = value; if (style == Style.Simple) Walk(); }
    }
    public bool IsFlying { get; private set; }

    private const float TakeOffDelay = 0.15f;

    private Rigidbody2D body;
    private PlayerController controller;
    private float walkGravity;
    private float airTime;
    private bool flap;
    private SpriteRenderer left, right;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        controller = GetComponent<PlayerController>();
        walkGravity = body.gravityScale;
        Color wing = new Color(1f, 0.95f, 0.7f, 0.75f);
        left = SoftGlow.Add(transform, 1f, wing, -1);
        right = SoftGlow.Add(transform, 1f, wing, -1);
        left.transform.localPosition = new Vector3(-0.6f, 0.3f, 0f);
        right.transform.localPosition = new Vector3(0.6f, 0.3f, 0f);
    }

    private void OnDisable()
    {
        if (body == null || controller == null) return;
        Walk();
        if (left != null) left.enabled = false;
        if (right != null) right.enabled = false;
    }

    // Flowers and the clouds throw her up with this
    public void Launch(Vector2 velocity)
    {
        body.velocity = velocity;
        if (style != Style.Simple) Fly();
    }

    // Thorns: slows her for a moment
    public void SlowDown(float share) { body.velocity *= share; }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) flap = true;

        left.enabled = right.enabled = true;
        float beat = Input.GetKey(KeyCode.Space) || body.velocity.y > 2f ? 0.5f + 0.35f * Mathf.Sin(Time.time * 25f) : 0.8f;
        left.transform.localScale = right.transform.localScale = new Vector3(1.1f, beat, 1f);
    }

    private void FixedUpdate()
    {
        if (!body.simulated) return; // The ending is playing
        bool supported = controller.HasSupport();
        airTime = supported ? 0f : airTime + Time.fixedDeltaTime;

        if (style == Style.Simple) FlySimple(supported);
        else if (IsFlying)
        {
            if (supported && body.velocity.y < 0.5f) Walk();
            else if (style == Style.Free) FlyFree();
            else FlySteer();
        }
        else if (airTime > TakeOffDelay) Fly();
        flap = false;
    }

    private void Fly()
    {
        if (IsFlying) return;
        IsFlying = true;
        controller.enabled = false;
        body.gravityScale = 0f;
    }

    private void Walk()
    {
        IsFlying = false;
        body.gravityScale = walkGravity;
        controller.enabled = true;
        controller.ResetJumps();
    }

    private void FlyFree()
    {
        Vector2 keys = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (Input.GetKey(KeyCode.Space)) keys.y = 1f; // Space also goes up

        bool steering = keys != Vector2.zero;
        if (steering) keys = FollowCircle(keys, body.velocity, out _);
        Vector2 target = new Vector2(0f, -floatDown);
        if (steering) target = keys.normalized * (keys.y < 0f && Mathf.Abs(keys.x) < 0.01f ? freeDiveSpeed : freeSpeed);

        // Thrown up by a flower: let her enjoy it before the keys take over
        bool thrown = body.velocity.y > freeSpeed + 0.5f;
        float change = steering && !thrown ? freeAcceleration : freeBrake;
        body.velocity = Vector2.MoveTowards(body.velocity, target, change * Time.fixedDeltaTime);
        Face(body.velocity.x);
    }

    private void FlySteer()
    {
        float dt = Time.fixedDeltaTime;
        Vector2 v = body.velocity; // Read back, so sliding along a branch works
        if (v.magnitude < 0.5f) v = new Vector2(Mathf.Sign(transform.localScale.x) * slowest, 0f);
        if (flap) v.y += flapSpeed;

        float speed = Mathf.Clamp(v.magnitude, slowest, fastest);
        float heading = Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;

        Vector2 keys = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        bool circling = false;
        if (keys != Vector2.zero) keys = FollowCircle(keys, v, out circling);
        if (keys != Vector2.zero)
            heading = Mathf.MoveTowardsAngle(heading, Mathf.Atan2(keys.y, keys.x) * Mathf.Rad2Deg, turnSpeed * dt);

        // Diving gains speed, climbing loses it
        float climb = Mathf.Sin(heading * Mathf.Deg2Rad);
        speed += (-diveAcceleration * climb + (cruiseSpeed - speed) * settle) * dt;

        // Too slow to climb: the nose drops until she has speed again, or flaps
        if (circling) speed = Mathf.Max(speed, helpSpeed);
        else if (speed <= slowest && climb > 0.2f)
            heading = Mathf.MoveTowardsAngle(heading, v.x >= 0f ? 0f : 180f, turnSpeed * 1.5f * dt);

        speed = Mathf.Clamp(speed, slowest, fastest);
        float rad = heading * Mathf.Deg2Rad;
        body.velocity = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * speed;
        Face(body.velocity.x);
    }

    // Near a sleeping flower: turns the pressed direction into the direction of the circle, if they are close enough
    private Vector2 FollowCircle(Vector2 keys, Vector2 velocity, out bool circling)
    {
        circling = false;
        SkyFlower flower = circleHelp ? SkyFlower.CircledFrom(body.position) : null;
        if (flower == null) return keys;

        Vector2 outward = body.position - (Vector2)flower.transform.position;
        float distance = outward.magnitude;
        outward /= distance;
        float turn = outward.x * velocity.y - outward.y * velocity.x >= 0f ? 1f : -1f; // + = anticlockwise
        Vector2 along = new Vector2(-outward.y, outward.x) * turn;
        float radius = flower.Circle / 2f;
        float off = Mathf.Clamp((distance - radius) / radius * 1.5f, -1f, 1f); // Back towards the drawn circle
        Vector2 wanted = (along - outward * off).normalized;

        if (Vector2.Angle(keys, wanted) > helpAngle) return keys; // She wants to leave
        circling = true;
        return wanted;
    }

    private void FlySimple(bool supported)
    {
        if (supported || airTime < TakeOffDelay) return;
        float vy = body.velocity.y;
        float target;
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) target = -diveSpeed;
        else if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) target = riseSpeed;
        else target = -glideSpeed;

        if (vy > riseSpeed) return; // Thrown up by a flower: normal gravity slows her
        vy = Mathf.MoveTowards(vy, target, 45f * Time.fixedDeltaTime);
        vy -= Physics2D.gravity.y * body.gravityScale * Time.fixedDeltaTime;
        body.velocity = new Vector2(body.velocity.x, vy);
    }

    private void Face(float x)
    {
        if (Mathf.Abs(x) < 0.5f) return;
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * Mathf.Sign(x);
        transform.localScale = s;
    }
}
