using System.Collections.Generic;
using UnityEngine;

// D sandbox PROTOTYPE, temporary: the official version from B / C will replace it. Level 5: dive for speed, draw loops with a firefly tail.
// Sits on B's Player: B's PlayerController walks on branches, this takes over in the air.
[DefaultExecutionOrder(50)]
public class ProtoFlight : MonoBehaviour
{
    [Header("Flight")]
    public float cruise = 7f;
    public float gravity = 8f;
    public float turnSpeed = 5f;      // Radians per second
    public float speedUp = 0.6f;      // Pull back to cruise when slower
    public float airDrag = 0.12f;     // Pull back to cruise when faster
    public float flapLift = 2.6f;
    public float flapTop = 4f;        // Flapping alone never climbs faster than this
    public float flapDelay = 0.25f;
    public float maxSpeed = 22f;

    [Header("Tail")]
    public float tail = 10f;
    public float minTail = 10f;
    public float closeDistance = 1.2f; // How near the head must come to the tail to close a loop
    public float forgive = 2f;         // A gap this long between head and tail end still counts

    [Header("Scene")]
    public float cloudTop = 3f;
    public float cloudFrom = 26f;
    public Sprite dot;

    public bool Flying { get; private set; }
    public string Message { get; private set; } = "";
    public float Speed => body.velocity.magnitude;

    // Test hook: a direction to steer instead of the keyboard
    [System.NonSerialized] public Vector2? autoSteer;

    PlayerController walk;
    Rigidbody2D body;
    float groundGravity, airTime, flapTimer, lockTimer, hurtTimer, messageTimer;
    bool flapQueued;
    readonly List<Vector2> path = new List<Vector2>(); // Oldest first
    readonly List<SpriteRenderer> dots = new List<SpriteRenderer>();
    LineRenderer line;

    class Stray { public Vector2 at; public float length; public GameObject go; }
    readonly List<Stray> strays = new List<Stray>();
    public int StrayCount => strays.Count;

    const float Step = 0.15f, Longest = 45f;

    void Awake()
    {
        walk = GetComponent<PlayerController>();
        body = GetComponent<Rigidbody2D>();
        groundGravity = body.gravityScale;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        line = new GameObject("Tail").AddComponent<LineRenderer>();
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startWidth = 0.3f; line.endWidth = 0.12f;
        line.startColor = new Color(1f, 0.8f, 0.3f, 0.55f);
        line.endColor = new Color(1f, 0.8f, 0.3f, 0.2f);
        line.sortingOrder = 18;
        path.Add(body.position);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) flapQueued = true;
    }

    public void Flap() { flapQueued = true; }

    public void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        if (hurtTimer > 0f) hurtTimer -= dt;
        if (messageTimer > 0f && (messageTimer -= dt) <= 0f) Message = "";

        if (!Flying)
        {
            flapQueued = false;
            airTime = walk.HasSupport() ? 0f : airTime + dt;
            if (airTime > 0.12f) SetFlying(true);
        }
        else if (lockTimer <= 0f && body.velocity.y <= 0.5f && walk.HasSupport()) SetFlying(false);
        if (Flying) Fly(dt);

        Record();
        PickUpStrays();
    }

    void SetFlying(bool on)
    {
        Flying = on;
        airTime = 0f;
        walk.enabled = !on;
        body.gravityScale = on ? 0f : groundGravity;
        if (!on) walk.ResetJumps();
    }

    void Fly(float dt)
    {
        Vector2 v = body.velocity;
        float s = v.magnitude;
        Vector2 h = s > 0.05f ? v / s : new Vector2(Mathf.Sign(transform.localScale.x), 0f);

        Vector2 steer = autoSteer ?? new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (lockTimer > 0f) { lockTimer -= dt; steer = Vector2.zero; }

        s += -gravity * h.y * dt;
        s += (s < cruise ? speedUp : airDrag) * (cruise - s) * dt;
        s = Mathf.Clamp(s, 0f, maxSpeed);

        if (steer.sqrMagnitude > 0.01f) h = Turn(h, steer, turnSpeed * dt);
        else if (lockTimer <= 0f) h = Turn(h, new Vector2(Mathf.Sign(h.x), -0.15f), 0.8f * dt);

        v = h * s;
        v.y -= gravity * (1f - Mathf.Clamp01((s - 1f) / 3f)) * dt; // Too slow: the wings stop holding

        flapTimer -= dt;
        if (flapQueued && flapTimer <= 0f)
        {
            v.y = Mathf.Min(v.y + flapLift, Mathf.Max(v.y, flapTop));
            flapTimer = flapDelay;
            flapQueued = false;
        }

        Vector2 p = body.position;
        if (p.x > cloudFrom && p.y < cloudTop && v.y < 8f)
            v = new Vector2(v.x * 0.98f, Mathf.MoveTowards(v.y, 9f, 60f * dt)); // The clouds push back softly

        body.velocity = v;
        if (Mathf.Abs(v.x) > 0.5f)
        {
            Vector3 k = transform.localScale;
            k.x = Mathf.Abs(k.x) * Mathf.Sign(v.x);
            transform.localScale = k;
        }
    }

    static Vector2 Turn(Vector2 from, Vector2 to, float radians)
    {
        float a = Mathf.Clamp(Vector2.SignedAngle(from, to) * Mathf.Deg2Rad, -radians, radians);
        float c = Mathf.Cos(a), n = Mathf.Sin(a);
        return new Vector2(from.x * c - from.y * n, from.x * n + from.y * c);
    }

    // ---------- Tail and loops ----------

    void Record()
    {
        Vector2 p = body.position;
        if (Vector2.Distance(p, path[path.Count - 1]) < Step) return;
        path.Add(p);
        float sum = 0f;
        for (int i = path.Count - 1; i > 0; i--)
        {
            sum += Vector2.Distance(path[i], path[i - 1]);
            if (sum > Longest) { path.RemoveRange(0, i - 1); break; }
        }
        if (Flying) FindLoop(p);
    }

    void FindLoop(Vector2 head)
    {
        foreach (ProtoFlower flower in ProtoFlower.All)
        {
            if (flower.Circled || Vector2.Distance(head, flower.transform.position) > flower.loopDiameter * 1.6f) continue;
            float length = 0f;
            for (int i = path.Count - 1; i > 0; i--)
            {
                length += Vector2.Distance(path[i], path[i - 1]);
                if (length < 4f || Vector2.Distance(head, path[i - 1]) > closeDistance) continue;
                if (!Encloses(i - 1, flower)) continue;
                if (length > tail + forgive || tail < flower.TailNeeded) Say($"尾巴还不够长：这朵花要 {flower.TailNeeded:0} 格", 2f);
                else if (!flower.CanCircle) Say("还差种子，集齐 3 颗再来", 2f);
                else { flower.Circle(this); return; }
                break;
            }
        }
    }

    bool Encloses(int from, ProtoFlower flower)
    {
        Vector2 c = flower.transform.position;
        float turn = 0f, near = flower.loopDiameter * 0.4f;
        Vector2 last = path[path.Count - 1] - c;
        for (int i = from; i < path.Count; i++)
        {
            Vector2 d = path[i] - c;
            if (d.magnitude < near) return false; // Cutting through the petals does not count
            turn += Vector2.SignedAngle(last, d);
            last = d;
        }
        return Mathf.Abs(turn) > 300f;
    }

    public void Bloomed(Vector2 launch, float gain)
    {
        tail += gain;
        if (launch == Vector2.zero) return;
        if (!Flying) SetFlying(true);
        body.velocity = launch;
        lockTimer = 0.35f;
    }

    public void Say(string text, float seconds) { Message = text; messageTimer = seconds; }

    // ---------- Thorns ----------

    void OnTriggerEnter2D(Collider2D other)
    {
        ProtoThorn thorn = other.GetComponentInParent<ProtoThorn>();
        if (thorn == null || thorn.Bloomed || hurtTimer > 0f) return;
        hurtTimer = 1f;
        float lost = Mathf.Min(4f, tail - minTail);
        if (lost < 0.1f) { Say("碰到荆棘了", 1.5f); return; }

        Stray stray = new Stray { at = PointOnTail(tail - lost * 0.5f), length = lost, go = new GameObject("Stray fireflies") };
        stray.go.transform.position = stray.at;
        for (int i = 0; i < 8; i++)
        {
            SpriteRenderer d = NewDot(stray.go.transform);
            d.transform.localPosition = Quaternion.Euler(0f, 0f, i * 45f) * Vector3.right * (0.5f + 0.4f * (i % 2));
            d.transform.localScale = Vector3.one * 0.3f;
        }
        strays.Add(stray);
        tail -= lost;
        Say($"碰到荆棘，散掉 {lost:0} 格尾巴。飞过去接回来", 2.5f);
    }

    void PickUpStrays()
    {
        if (hurtTimer > 0f) return;
        for (int i = strays.Count - 1; i >= 0; i--)
        {
            if (Vector2.Distance(strays[i].at, body.position) > 1.6f) continue;
            tail += strays[i].length;
            Destroy(strays[i].go);
            strays.RemoveAt(i);
            Say("萤火虫回来了", 1.5f);
        }
    }

    Vector2 PointOnTail(float distance)
    {
        Vector2 from = transform.position;
        for (int i = path.Count - 1; i >= 0; i--)
        {
            float d = Vector2.Distance(from, path[i]);
            if (d >= distance && d > 0f) return Vector2.Lerp(from, path[i], distance / d);
            distance -= d;
            from = path[i];
        }
        return from;
    }

    // ---------- Picture ----------

    SpriteRenderer NewDot(Transform parent)
    {
        SpriteRenderer r = new GameObject("Firefly").AddComponent<SpriteRenderer>();
        r.transform.SetParent(parent, false);
        r.sprite = dot;
        r.color = new Color(1f, 0.78f, 0.15f, 1f);
        r.sortingOrder = 19;
        return r;
    }

    float given = -1f;
    public void GiveTailAway() { given = 0f; }

    void LateUpdate()
    {
        int want = given >= 0f ? dots.Count : Mathf.FloorToInt(tail / 0.6f);
        while (dots.Count < want) dots.Add(NewDot(line.transform));
        if (given >= 0f)
        {
            // Every firefly flies off in its own direction
            given += Time.deltaTime;
            line.enabled = false;
            for (int i = 0; i < dots.Count; i++)
            {
                Vector3 dir = Quaternion.Euler(0f, 0f, i * 137.5f) * Vector3.right;
                dots[i].transform.position += dir * (6f + i % 5) * Time.deltaTime;
                dots[i].color = new Color(1f, 0.78f, 0.15f, Mathf.Clamp01(1f - given / 5f));
            }
            return;
        }
        line.positionCount = want + 1;
        line.SetPosition(0, transform.position);
        for (int i = 0; i < dots.Count; i++)
        {
            bool on = i < want;
            dots[i].gameObject.SetActive(on);
            if (!on) continue;
            Vector3 p = PointOnTail((i + 1) * 0.6f);
            dots[i].transform.position = p;
            dots[i].transform.localScale = Vector3.one * Mathf.Lerp(0.34f, 0.18f, (float)i / want);
            line.SetPosition(i + 1, p);
        }
    }
}
