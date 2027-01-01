using System;
using System.Collections.Generic;
using UnityEngine;

// Sleeping flower in the sky (Level 5). Fly a circle around it with the tail to wake it.
// Awake, it throws the player up, makes the tail longer and shows its seed.
public class SkyFlower : MonoBehaviour
{
    [Tooltip("Diameter of the circle to draw, in tiles. Small 3, medium 5, large 8, bud 10.")]
    [SerializeField] private float circle = 5f;
    [Tooltip("How much of the circle is enough. 1 = all of it.")]
    [Range(0.5f, 1f)] [SerializeField] private float closeEnough = 0.7f;
    [Tooltip("Easier version: flying past is enough, no circle needed.")]
    [SerializeField] private bool wakeByPassing = false;
    [Tooltip("Cannot be woken until all seeds are found (the canopy bud).")]
    [SerializeField] private bool needsSeeds = false;

    [Header("When it wakes")]
    [SerializeField] private float throwSpeed = 11f;  // 0 = does not throw the player
    [SerializeField] private float tailBonus = 4f;
    [Tooltip("Hidden until the flower wakes.")]
    [SerializeField] private GameObject seed;
    [Tooltip("These bloom with the flower and stop hurting.")]
    [SerializeField] private BloomingThorns[] thorns;

    public bool IsAwake { get; private set; }
    public event Action<SkyFlower> Woke;

    private const int CirclePoints = 48;
    private static readonly List<SkyFlower> all = new List<SkyFlower>();

    public float Circle => circle;
    // With some room, because nobody flies a perfect circle
    public float TailNeeded => Mathf.PI * circle * closeEnough * 1.15f;
    private bool WantsCircle => !IsAwake && !wakeByPassing && CanWake();

    private FireflyTail tail;
    private SkyFlight flight;
    private SpriteRenderer petals;
    private LineRenderer guide;   // Faint full circle
    private LineRenderer drawn;   // How much of it is done
    private float awakeAmount;

    private void Awake()
    {
        GameObject go = new GameObject("Petals");
        go.transform.SetParent(transform, false);
        petals = go.AddComponent<SpriteRenderer>();
        petals.sprite = BloomingThorns.FlowerSprite();
        petals.sortingOrder = 1;
        guide = MakeLine("Guide", 0.06f, new Color(1f, 1f, 1f, 0.3f));
        drawn = MakeLine("Drawn", 0.16f, new Color(1f, 0.88f, 0.4f, 0.9f));
        DrawArc(guide, 0f, 360f);
    }

    private void Start()
    {
        tail = FindObjectOfType<FireflyTail>();
        flight = FindObjectOfType<SkyFlight>();
        if (seed != null) seed.SetActive(false);
    }

    private void OnEnable() { all.Add(this); }
    private void OnDisable() { all.Remove(this); }

    // The sleeping flower the player is circling right now, or null
    public static SkyFlower CircledFrom(Vector2 point)
    {
        foreach (SkyFlower f in all)
        {
            float distance = Vector2.Distance(point, f.transform.position);
            if (f.WantsCircle && distance > f.circle * 0.2f && distance < f.circle * 0.95f) return f;
        }
        return null;
    }

    // Longest tail that a sleeping flower within this distance asks for (tests only)
    public static float TailNeededNear(Vector2 point, float distance)
    {
        float most = 0f;
        foreach (SkyFlower f in all)
            if (!f.IsAwake && Vector2.Distance(point, f.transform.position) < distance) most = Mathf.Max(most, f.TailNeeded);
        return most;
    }

    private bool CanWake()
    {
        return !needsSeeds || LevelProgress.Current == null || LevelProgress.Current.CanExit;
    }

    private void Update()
    {
        awakeAmount = Mathf.MoveTowards(awakeAmount, IsAwake ? 1f : 0f, Time.deltaTime / 0.8f);
        float open = awakeAmount + Mathf.Sin(awakeAmount * Mathf.PI) * 0.25f;
        petals.transform.localScale = Vector3.one * (circle * Mathf.Lerp(0.55f, 0.8f, open));
        petals.transform.localRotation = Quaternion.Euler(0f, 0f, awakeAmount * 72f);
        petals.color = Color.Lerp(new Color(0.5f, 0.5f, 0.62f), Color.white, awakeAmount);

        bool ready = !IsAwake && tail != null && CanWake();
        bool locked = !IsAwake && tail != null && !CanWake(); // Seeds missing: the circle is there, but dark
        guide.enabled = (ready || locked) && !wakeByPassing;
        if (locked) guide.startColor = guide.endColor = new Color(0.2f, 0.2f, 0.32f, 0.6f);
        // White = the tail is long enough, blue = too short, find more fireflies first
        else if (guide.enabled)
            guide.startColor = guide.endColor = tail.Reach >= TailNeeded ? new Color(1f, 1f, 1f, 0.35f) : new Color(0.3f, 0.45f, 1f, 0.8f);
        drawn.enabled = false;
        if (!ready) return;

        if (wakeByPassing)
        {
            if (Vector2.Distance(tail.transform.position, transform.position) < circle / 2f) Wake();
            return;
        }

        float startAngle, direction;
        float share = tail.AroundPoint(transform.position, circle * 0.3f, out startAngle, out direction);
        if (share >= closeEnough) { Wake(); return; }

        // Only while she is near, so a far away tail does not light the guide
        bool near = Vector2.Distance(tail.transform.position, transform.position) < circle * 1.2f;
        if (!near || share < 0.1f) return;
        drawn.enabled = true;
        DrawArc(drawn, startAngle, share * 360f * direction);
    }

    private void Wake()
    {
        IsAwake = true;
        if (tail != null) tail.Grow(tailBonus);
        if (seed != null) seed.SetActive(true);
        if (thorns != null)
            foreach (BloomingThorns t in thorns)
                if (t != null) t.Bloom();
        if (flight != null && throwSpeed > 0f) flight.Launch(new Vector2(0f, throwSpeed));
        Woke?.Invoke(this);
    }

    // ---------- Lines ----------

    private LineRenderer MakeLine(string name, float width, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform, false);
        LineRenderer line = go.AddComponent<LineRenderer>();
        line.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        line.useWorldSpace = true;
        line.widthMultiplier = width;
        line.startColor = line.endColor = color;
        line.positionCount = CirclePoints + 1;
        line.sortingOrder = 2;
        return line;
    }

    private void DrawArc(LineRenderer line, float from, float degrees)
    {
        for (int i = 0; i <= CirclePoints; i++)
        {
            float a = (from + degrees * i / CirclePoints) * Mathf.Deg2Rad;
            line.SetPosition(i, transform.position + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * (circle / 2f));
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0.5f, 0.7f);
        Gizmos.DrawWireSphere(transform.position, circle / 2f);
    }
}
