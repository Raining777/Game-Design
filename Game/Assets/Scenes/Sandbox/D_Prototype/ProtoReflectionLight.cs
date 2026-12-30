using UnityEngine;

// D sandbox PROTOTYPE, temporary: the official version from B / C will replace it. Level 4: the light can be left on the water under the player.
// Built on C's LightReceiver, so B's and C's scripts stay untouched: E gives and takes the light as usual.
public class ProtoReflectionLight : LightReceiver
{
    public float radius = 7f;
    [Tooltip("x = left, y = right, z = water surface height")]
    public Vector3[] pools;
    public SpriteMask mask;
    public SpriteRenderer disc;
    public Collider2D rootZone; // Near the broken root, E is for the root

    PlayerController player;
    PlayerLight playerLight;
    Collider2D playerCollider;
    Rigidbody2D body;
    CircleCollider2D zone;
    float shown, target;
    bool pushOut;

    public bool Ended { get; private set; }
    public Vector2 Center => transform.position;
    public override bool UsesPlayerLight => !Ended && player != null && (IsAwake || (TryPool(player.transform.position.x, out _) && !AtRoot));
    public override bool CanReceiveLight => player != null && player.HasSupport();

    bool AtRoot => rootZone != null && playerCollider != null && rootZone.bounds.Intersects(playerCollider.bounds);

    protected override void Awake()
    {
        zone = GetComponent<CircleCollider2D>();
        zone.isTrigger = true;
        GameObject p = GameObject.FindWithTag("Player");
        player = p.GetComponent<PlayerController>();
        playerLight = p.GetComponent<PlayerLight>();
        playerCollider = p.GetComponent<Collider2D>();
        body = p.GetComponent<Rigidbody2D>();
        base.Awake();
    }

    void Start() { Follow(); Draw(0f); }

    public bool TryPool(float x, out float surface)
    {
        foreach (Vector3 w in pools)
            if (x >= w.x && x < w.y) { surface = w.z; return true; }
        surface = 0f;
        return false;
    }

    // While the player holds the light, wait on the water right under them
    public void Follow()
    {
        if (IsAwake || Ended || playerLight.IsLightTravelling) return;
        Vector2 p = player.transform.position;
        if (!TryPool(p.x, out float y)) y = p.y;
        transform.position = new Vector3(p.x, y, 0f);
        zone.radius = 1f;
        zone.offset = new Vector2(0f, p.y - y);
    }

    protected override void OnWake()
    {
        target = radius;
        zone.offset = Vector2.zero;
        zone.radius = radius; // E works from anywhere in the circle
        ApplyAll(true, radius);
        pushOut = true;
    }

    protected override void OnSleep()
    {
        target = 0f;
        ApplyAll(false, 0f);
        pushOut = true;
    }

    protected override void OnReset() { pushOut = false; shown = 0f; Draw(0f); }

    void ApplyAll(bool lit, float r)
    {
        foreach (ProtoPastPresent o in ProtoPastPresent.All) o.Apply(lit, transform.position, r);
    }

    // The broken root took the light: the whole swamp turns back to the past
    public void WakeEverything(Vector2 from)
    {
        Ended = true;
        transform.position = from;
        zone.enabled = false;
        target = 200f;
        ApplyAll(true, 200f);
        pushOut = true;
    }

    public void FixedUpdate()
    {
        if (!pushOut) return;
        pushOut = false;
        // A wall may have grown on top of the player: slide them out to the nearer side
        foreach (ProtoPastPresent o in ProtoPastPresent.All)
        {
            if (o.shape != ProtoPastPresent.Shape.Wall || !o.Box.enabled) continue;
            Bounds w = o.Box.bounds;
            Vector2 half = playerCollider.bounds.extents, p = body.position;
            if (p.x + half.x <= w.min.x || p.x - half.x >= w.max.x || p.y + half.y <= w.min.y || p.y - half.y >= w.max.y) continue;
            float x = p.x < w.center.x ? w.min.x - half.x - 0.02f : w.max.x + half.x + 0.02f;
            body.position = new Vector2(x, p.y);
        }
    }

    void LateUpdate()
    {
        Follow();
        float speed = Ended ? 30f : 45f;
        shown = Mathf.MoveTowards(shown, target, speed * Time.deltaTime);
        Draw(shown);
    }

    public void Draw(float r)
    {
        bool on = r > 0.05f;
        mask.enabled = on;
        disc.enabled = on;
        mask.transform.localScale = disc.transform.localScale = new Vector3(r * 2f, r * 2f, 1f);
    }
}
