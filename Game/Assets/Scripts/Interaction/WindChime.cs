using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Wind chime (Level 3): hangs from a branch on a rope. While lit, the player catches it when touching
// the bell, swings with it (left / right to pump) and jumps off with the swing's speed.
// - Starts Lit: the first chime of a row, always lit, does not use the player's light.
// - Otherwise the player lends the light with E. Once the player has moved away, the light flies
//   back on its own, so the next chime can be lit straight away.
//
// Prefab layout:
//   WindChime (this script, placed at the point where the rope hangs from the branch)
//     Pivot          (rotated by the script)
//       Rope         (thin sprite, stretched by the script)
//       Bells        (optional decoration: the stacked little bells along the rope; they swing with the Pivot)
//       Sparkles     (optional Particle System: glowing dots that fall while the chime swings)
//       Bell         (the hook at the bottom the player holds: SpriteRenderer + CircleCollider2D trigger for E).
//                    Move it down to make the chime longer.
public class WindChime : LightReceiver
{
    [Header("Parts")]
    [SerializeField] private Transform pivot;
    [SerializeField] private Transform rope;
    [SerializeField] private Transform bell;

    [Header("Light")]
    [Tooltip("First chime of a row: lit from the start and never needs the player's light.")]
    [SerializeField] private bool startsLit = false;
    [Tooltip("Lent light returns once the player is this far from the bell (tiles). Keep it above PlayerLight's Interact Range.")]
    [SerializeField] private float returnDistance = 2.5f;
    [Tooltip("If the player never comes close after lending the light, it still returns after this many seconds.")]
    [SerializeField] private float unusedReturnTime = 4f;

    [Header("Catching")]
    [SerializeField] private float grabRadius = 0.7f;    // How close to the bell the player gets caught
    [SerializeField] private float hangBelowBell = 0.6f; // Player hangs this far under the bell
    [SerializeField] private float regrabDelay = 0.4f;   // After letting go, cannot catch the same chime for a moment
    [Tooltip("Light flies to a chime this much faster than usual (0.3 = 3 times faster), so it is lit before the player falls past.")]
    [SerializeField] private float lightArrivalScale = 0.3f;
    [Tooltip("Right after being lit, the chime catches the player from further away and pulls them in.")]
    [SerializeField] private float arrivalGrabRadius = 1.8f;
    [SerializeField] private float arrivalGrabTime = 0.6f; // Seconds the bigger catch range lasts after lighting up
    [SerializeField] private float pullInSpeed = 18f;      // How fast a caught player is pulled to the hook (tiles per second)

    [Header("Swing")]
    [SerializeField] private float swingGravity = 20f;   // Higher = faster swing
    [SerializeField] private float pumpStrength = 12f;   // How much left / right adds to the swing
    [SerializeField] private float damping = 0.6f;       // How quickly the swing calms down
    [SerializeField] private float maxAngle = 70f;       // Degrees from straight down
    [SerializeField] private float windSway = 3f;        // Small idle sway in degrees

    [Header("Weight of the player")]
    [Tooltip("Degrees the chime leans towards the side the player grabbed from, while the player hangs on it.")]
    [SerializeField] private float weightLean = 12f;
    [Tooltip("Extra swing when the player grabs it, towards the side they came from.")]
    [SerializeField] private float catchKick = 1.5f;
    [Tooltip("How far the chime dips down for a moment when caught (tiles).")]
    [SerializeField] private float catchDip = 0.3f;
    [Tooltip("How far it stays stretched down while the player hangs (tiles).")]
    [SerializeField] private float hangingSag = 0.1f;
    [SerializeField] private float sagSpring = 60f;      // How springy the dip is
    [SerializeField] private float sagDamping = 7f;      // How quickly the bounce settles

    [Header("Falling sparkles while swinging")]
    [Tooltip("Particle System under the Pivot. Emits more the faster the chime swings with the player on it.")]
    [SerializeField] private ParticleSystem sparkles;
    [SerializeField] private float sparklesPerSwing = 30f; // Sparkles per second for each unit of swing speed
    [SerializeField] private float maxSparkles = 45f;      // Upper limit per second
    [SerializeField] private float minSwingSpeed = 0.2f;   // Below this the chime is too calm to drop any
    [SerializeField] private int catchBurst = 10;          // Extra sparkles shaken loose when caught
    [SerializeField] private int jumpOffBurst = 6;         // ...and when the player jumps off

    [Header("Jumping off")]
    [SerializeField] private float jumpOffVelocity = 9f; // Upward push when jumping off
    [SerializeField] private float swingCarry = 1.2f;    // How much of the swing speed the jump keeps
    [Tooltip("Sideways speed when jumping off while holding left / right (tiles per second).")]
    [SerializeField] private float jumpOffSideSpeed = 7f;
    [Tooltip("Seconds after jumping off before the player's own movement takes over again, so the launch is not cancelled.")]
    [SerializeField] private float launchTime = 0.3f;

    [Header("Player scripts paused while hanging")]
    [Tooltip("Movement scripts on the player, turned off while hanging. PlayerLight stays on so E still works.")]
    [SerializeField] private string[] movementScripts = { "PlayerController", "TempTestPlayer" };

    public override bool UsesPlayerLight => !startsLit;
    public override bool CanTakeBack => !startsLit;
    public override float OrbTimeScale => lightArrivalScale;
    public bool IsHolding => player != null && hanging;

    private float ropeLength;
    private float angle;          // Radians, 0 = straight down, positive = swung to the right
    private float angularVelocity;
    private float regrabTimer;
    private float arrivalTimer;    // Bigger catch range while this is above 0
    private bool playerCameClose; // Lent light only returns once the player has been here and left again
    private float lentTimer;
    private float leanSide;       // -1 = player grabbed from the left, 1 = from the right
    private float sag;            // Extra rope length from the player's weight
    private float sagVelocity;
    private float bellLocalX;
    private float bellLocalZ;

    private Rigidbody2D player;
    private Collider2D playerCollider;
    private bool hanging;
    private RigidbodyType2D playerBodyType;
    private readonly List<MonoBehaviour> pausedScripts = new List<MonoBehaviour>();
    private Transform playerTransform;

    protected override void Awake()
    {
        if (pivot == null) pivot = transform;
        ropeLength = bell != null ? Mathf.Max(0.5f, -pivot.InverseTransformPoint(bell.position).y) : 2f;
        if (bell != null)
        {
            bellLocalX = bell.localPosition.x;
            bellLocalZ = bell.localPosition.z;
        }
        FitRope(ropeLength);
        base.Awake();
    }

    private void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            playerTransform = p.transform;
            playerCollider = p.GetComponent<Collider2D>();
        }
        if (startsLit) WakeWithoutLight();
    }

    protected override void Update()
    {
        base.Update(); // Colour fade and pop animation from LightReceiver

        if (hanging && Time.timeScale > 0f &&
            (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)))
        {
            Release(true);
        }
    }

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        if (regrabTimer > 0f) regrabTimer -= dt;
        if (arrivalTimer > 0f) arrivalTimer -= dt;

        Swing(dt);
        Sag(dt);
        UpdateSparkles();
        if (hanging) HoldPlayer();
        else
        {
            TryCatchPlayer();
            TryReturnLight(dt);
        }
    }

    // ---------- Swing ----------

    private void Swing(float dt)
    {
        // While someone hangs on it, the resting angle shifts towards their side (their weight pulls it over)
        float restAngle = hanging ? leanSide * weightLean * Mathf.Deg2Rad : 0f;
        float accel = -(swingGravity / ropeLength) * Mathf.Sin(angle - restAngle) - damping * angularVelocity;

        if (hanging)
        {
            float input = Input.GetAxisRaw("Horizontal");
            accel += input * pumpStrength / ropeLength; // Pump the swing like on a playground swing
        }
        else
        {
            // Gentle sway in the wind when nobody is on it
            float target = Mathf.Sin(Time.time * 1.3f + transform.position.x) * windSway * Mathf.Deg2Rad;
            accel += (target - angle) * 2f;
        }

        angularVelocity += accel * dt;
        angle += angularVelocity * dt;

        float limit = maxAngle * Mathf.Deg2Rad;
        if (Mathf.Abs(angle) > limit)
        {
            angle = Mathf.Sign(angle) * limit;
            angularVelocity = 0f;
        }

        pivot.localRotation = Quaternion.Euler(0f, 0f, angle * Mathf.Rad2Deg);
    }

    // More swing = more sparkles. Only while the player hangs on a lit chime.
    private void UpdateSparkles()
    {
        if (sparkles == null) return;

        float speed = Mathf.Abs(angularVelocity);
        float rate = hanging && IsAwake && speed > minSwingSpeed
            ? Mathf.Min(maxSparkles, speed * sparklesPerSwing)
            : 0f;

        ParticleSystem.EmissionModule emission = sparkles.emission;
        emission.rateOverTime = rate;
        if (rate > 0f && !sparkles.isPlaying) sparkles.Play();
    }

    private void BurstSparkles(int count)
    {
        if (sparkles != null && count > 0) sparkles.Emit(count);
    }

    // The rope stretches a little under the player's weight and springs back
    private void Sag(float dt)
    {
        float target = hanging ? hangingSag : 0f;
        float accel = (target - sag) * sagSpring - sagVelocity * sagDamping;
        sagVelocity += accel * dt;
        sag += sagVelocity * dt;

        if (bell != null) bell.localPosition = new Vector3(bellLocalX, -(ropeLength + sag), bellLocalZ);
        FitRope(ropeLength + sag);
    }

    private Vector2 BellPoint() => bell != null ? (Vector2)bell.position : (Vector2)transform.position;

    // ---------- Catch and hold ----------

    private void TryCatchPlayer()
    {
        if (!IsAwake || regrabTimer > 0f || playerCollider == null || !playerCollider.enabled) return;

        Vector2 bellPoint = BellPoint();
        float radius = arrivalTimer > 0f ? Mathf.Max(grabRadius, arrivalGrabRadius) : grabRadius;
        if (Vector2.Distance(bellPoint, playerCollider.ClosestPoint(bellPoint)) > radius) return;

        player = playerCollider.attachedRigidbody;
        if (player == null) return;

        // Carry the player's speed into the swing, then a little extra pull from their weight
        Vector2 tangent = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        angularVelocity = Vector2.Dot(player.velocity, tangent) / ropeLength;
        leanSide = player.position.x < bellPoint.x ? -1f : 1f;
        angularVelocity += leanSide * catchKick;
        sagVelocity -= catchDip * sagSpring * 0.25f; // Quick dip down, then springs back

        // Pause the movement scripts and move the player ourselves
        pausedScripts.Clear();
        foreach (MonoBehaviour script in player.GetComponents<MonoBehaviour>())
        {
            if (script.enabled && System.Array.IndexOf(movementScripts, script.GetType().Name) >= 0)
            {
                script.enabled = false;
                pausedScripts.Add(script);
            }
        }
        playerBodyType = player.bodyType;
        player.bodyType = RigidbodyType2D.Kinematic;
        player.velocity = Vector2.zero;
        hanging = true;
        playerCameClose = true;
        PunchVisual(new Vector2(0.15f, -0.15f), 0.3f);
        BurstSparkles(catchBurst);
    }

    private void HoldPlayer()
    {
        if (player == null) { hanging = false; return; }

        Vector2 target = BellPoint() + Vector2.down * hangBelowBell;

        // Something else moved the player far away (e.g. respawn): let go
        if (Vector2.Distance(player.position, target) > 3f) { Release(false); return; }

        player.velocity = Vector2.zero;
        // Pulled in smoothly (matters when caught from further away), then follows the hook
        player.MovePosition(Vector2.MoveTowards(player.position, target, pullInSpeed * Time.fixedDeltaTime));
    }

    // jumped: true when the player jumps off, false when dropped (light taken, reset, respawn)
    private void Release(bool jumped)
    {
        if (!hanging) return;
        hanging = false;
        regrabTimer = regrabDelay;
        if (jumped) BurstSparkles(jumpOffBurst);

        if (player != null)
        {
            player.bodyType = playerBodyType;
            Vector2 swingVelocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (angularVelocity * ropeLength);
            if (jumped)
            {
                float vx = swingVelocity.x * swingCarry;

                // Holding left / right decides the direction: jump towards the next chime
                float input = Input.GetAxisRaw("Horizontal");
                if (input != 0f)
                {
                    float sameWay = Mathf.Sign(vx) == Mathf.Sign(input) ? Mathf.Abs(vx) : 0f;
                    vx = Mathf.Sign(input) * Mathf.Max(sameWay, jumpOffSideSpeed);
                }

                float vy = Mathf.Max(swingVelocity.y * swingCarry, 0f) + jumpOffVelocity;
                player.velocity = new Vector2(vx, vy);
            }
            else
            {
                player.velocity = Vector2.zero;
            }
            StartCoroutine(ResumeScripts(player.gameObject, jumped ? launchTime : 0f));
        }
        player = null;
    }

    // Turn movement back on a little later: after a jump, wait so the movement script does not
    // cancel the launch speed; otherwise wait one frame so the same key press is not used twice.
    private IEnumerator ResumeScripts(GameObject playerObject, float delay)
    {
        List<MonoBehaviour> scripts = new List<MonoBehaviour>(pausedScripts);
        pausedScripts.Clear();
        if (delay > 0f) yield return new WaitForSeconds(delay);
        else yield return null;
        foreach (MonoBehaviour script in scripts)
        {
            if (script != null) script.enabled = true;
        }
        // B's PlayerController: give the jumps back after letting go (ignored if the method does not exist)
        if (playerObject != null) playerObject.SendMessage("ResetJumps", SendMessageOptions.DontRequireReceiver);
    }

    // ---------- Lent light ----------

    // The light comes back once the player has been at this chime and then moved away.
    // (Not straight after lending it: the player may still be on the way up to it.)
    private void TryReturnLight(float dt)
    {
        if (startsLit || !IsAwake || playerTransform == null) return;

        lentTimer += dt;
        Vector2 bellPoint = BellPoint();
        Vector2 playerPoint = playerCollider != null ? (Vector2)playerCollider.ClosestPoint(bellPoint) : (Vector2)playerTransform.position;
        bool near = Vector2.Distance(bellPoint, playerPoint) <= returnDistance;
        if (near) playerCameClose = true;

        bool leftAfterUse = playerCameClose && !near;
        bool neverUsed = !playerCameClose && lentTimer > unusedReturnTime;
        if (leftAfterUse || neverUsed) ReturnLightToPlayer();
    }

    protected override void OnWake()
    {
        playerCameClose = false;
        lentTimer = 0f;
        if (!startsLit) arrivalTimer = arrivalGrabTime; // Just lit: catch a falling player more easily
    }

    protected override void OnSleep()
    {
        if (hanging) Release(false); // Light taken back while hanging: drop the player
    }

    protected override void OnReset()
    {
        Release(false);
        angle = 0f;
        angularVelocity = 0f;
        sag = 0f;
        sagVelocity = 0f;
        if (startsLit) WakeWithoutLight(); // The first chime is lit again after a reset
    }

    // ---------- Rope ----------

    private void FitRope(float length)
    {
        if (rope == null) return;
        rope.localPosition = new Vector3(0f, -length * 0.5f, 0f);
        Vector3 s = rope.localScale;
        rope.localScale = new Vector3(s.x, length, s.z);
    }

    private void OnValidate()
    {
        if (bell == null || pivot == null) return;
        ropeLength = Mathf.Max(0.5f, -pivot.InverseTransformPoint(bell.position).y);
        FitRope(ropeLength);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 b = bell != null ? bell.position : transform.position;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(b, grabRadius);
        if (!startsLit)
        {
            Gizmos.color = new Color(1f, 0.9f, 0.3f, 0.35f);
            Gizmos.DrawWireSphere(b, returnDistance);
        }
    }
}
