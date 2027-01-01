using System;
using System.Collections.Generic;
using UnityEngine;

// Attached to the player
public class PlayerLight : MonoBehaviour
{
    [SerializeField] private int maxLight = 1;           // Kept as a variable so it can be extended later
    [SerializeField] private float interactRange = 1.5f; // Interaction range in tiles; tune with D
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private KeyCode debugResetKey = KeyCode.T; // Sandbox testing only.

    [Header("Light orb (leave empty for instant give / take)")]
    [SerializeField] private LightOrb orbPrefab;
    [SerializeField] private float orbFlightTime = 0.35f; // Seconds for the light to fly one way

    [Header("When E cannot do anything")]
    [Tooltip("How far towards a refusing object the light gets before it bounces back (1 = all the way).")]
    [Range(0.3f, 1f)] [SerializeField] private float refuseReach = 0.8f;
    [Tooltip("Speed of the small spark that shows where the light is, in tiles per second.")]
    [SerializeField] private float hintSpeed = 10f;
    [Tooltip("Size of that spark compared with the real light.")]
    [SerializeField] private float hintSize = 0.9f;

    public int LightCount { get; private set; }
    public int MaxLight => maxLight;

    // True while the light is flying to or from an object
    public bool IsLightTravelling => blockingFlights > 0;

    // Raised whenever the amount of light held changes (current, max).
    public event Action<int, int> LightCountChanged;

    private readonly List<LightOrb> activeOrbs = new List<LightOrb>();
    private int blockingFlights;
    private Collider2D playerCollider;
    private LightReceiver holder; // The object that has the light right now
    private LightOrb hint;

    private void Awake()
    {
        playerCollider = GetComponent<Collider2D>();
    }

    private void OnEnable()
    {
        LightReceiver.LightAutoReturned += OnLightAutoReturned;
    }

    private void OnDisable()
    {
        LightReceiver.LightAutoReturned -= OnLightAutoReturned;
    }

    // A withered object gave the light back on its own: it flies home
    private void OnLightAutoReturned(LightReceiver receiver)
    {
        if (holder == receiver) holder = null;
        SendOrb(receiver, true, false, () => SetLightCount(LightCount + 1));
    }

    private void Start()
    {
        SetLightCount(maxLight);
    }

    private void Update()
    {
        if (Input.GetKeyDown(interactKey)) TryInteract();
#if UNITY_EDITOR
        if (gameObject.scene.name == "Sandbox_C" && Input.GetKeyDown(debugResetKey)) ResetAllLight();
#endif
    }

    private void TryInteract()
    {
        if (blockingFlights > 0) return; // Wait until the light has landed

        LightReceiver target = FindNearestReceiver();

        if (target != null && target.IsAwake)
        {
            // Some objects keep the light for good (the tree heart), or return it by themselves
            if (!target.CanTakeBack)
            {
                target.Nudge();
                return;
            }

            // Object is awake: it goes to sleep now, and the light flies back to the player
            holder = null;
            target.Sleep();
            SendOrb(target, true, true, () => SetLightCount(LightCount + 1));
        }
        else if (LightCount <= 0)
        {
            // No light in hand: show where it is
            if (target != null) target.Nudge();
            ShowWhereLightIs();
        }
        else if (target != null)
        {
            // Some objects only accept the light once a condition is met
            if (!target.CanReceiveLight)
            {
                BounceOff(target);
                return;
            }

            // The player dims now, and the object wakes when the light reaches it
            holder = target;
            SetLightCount(LightCount - 1);
            SendOrb(target, false, true, () => { if (target != null) target.Wake(); });
        }
    }

    // Sends the light between the player and a receiver, then runs onArrive.
    private void SendOrb(LightReceiver receiver, bool toPlayer, bool blocking, Action onArrive)
    {
        if (orbPrefab == null || receiver == null)
        {
            onArrive();
            return;
        }

        Func<Vector3> receiverPoint = PointOf(receiver);
        Func<Vector3> start = toPlayer ? receiverPoint : PlayerPoint;
        Func<Vector3> end = toPlayer ? PlayerPoint : receiverPoint;
        Fly(start, end, orbFlightTime * receiver.OrbTimeScale, 1f, 1f, blocking, onArrive);
    }

    // The light flies to the object, is refused, and bounces back in a high arc.
    // The player never loses it, so the light count does not change.
    private void BounceOff(LightReceiver receiver)
    {
        if (orbPrefab == null)
        {
            receiver.RefuseLight();
            return;
        }

        Func<Vector3> receiverPoint = PointOf(receiver);
        Func<Vector3> touch = () => Vector3.Lerp(PlayerPoint(), receiverPoint(), refuseReach);
        Fly(PlayerPoint, touch, orbFlightTime * 0.7f, 1f, 0.5f, true, () =>
        {
            if (receiver != null) receiver.RefuseLight();
            Fly(touch, PlayerPoint, orbFlightTime * 1.2f, 1f, 2.2f, true, () => { });
        });
    }

    // A small spark flies from the player to the object that has the light
    private void ShowWhereLightIs()
    {
        if (holder == null || hint != null || orbPrefab == null) return;
        LightReceiver shown = holder;
        float time = Mathf.Clamp(Vector2.Distance(PlayerPoint(), shown.LightPoint) / Mathf.Max(1f, hintSpeed), 0.35f, 1.5f);
        hint = Fly(PlayerPoint, PointOf(shown), time, hintSize, 1f, false, () => { if (shown != null) shown.Nudge(); });
    }

    private Vector3 PlayerPoint()
    {
        return playerCollider != null ? playerCollider.bounds.center : transform.position;
    }

    // Follows the receiver, and keeps its last place if it is removed
    private static Func<Vector3> PointOf(LightReceiver receiver)
    {
        Vector3 last = receiver.LightPoint;
        return () =>
        {
            if (receiver != null) last = receiver.LightPoint;
            return last;
        };
    }

    private LightOrb Fly(Func<Vector3> start, Func<Vector3> end, float time, float size, float arc, bool blocking, Action onArrive)
    {
        LightOrb orb = Instantiate(orbPrefab, start(), Quaternion.identity);
        activeOrbs.Add(orb);
        if (blocking) blockingFlights++;

        orb.Shape(size, arc);
        orb.Launch(start, end, time, () =>
        {
            activeOrbs.Remove(orb);
            if (blocking) blockingFlights = Mathf.Max(0, blockingFlights - 1);
            onArrive();
        });
        return orb;
    }

    // Every change to the light count goes through here, so the event is never missed
    private void SetLightCount(int value)
    {
        LightCount = Mathf.Clamp(value, 0, maxLight);
        LightCountChanged?.Invoke(LightCount, maxLight);
    }

    // Finds the nearest receiver in range.
    readonly List<Collider2D> nearby = new List<Collider2D>(16);
    public LightReceiver FindNearestReceiver()
    {
        Vector2 origin = transform.position;
        Physics2D.OverlapCircle(origin, interactRange, new ContactFilter2D().NoFilter(), nearby);

        LightReceiver nearest = null;
        float bestDistance = float.MaxValue;

        foreach (Collider2D hit in nearby)
        {
            LightReceiver receiver = hit.GetComponentInParent<LightReceiver>();
            if (receiver == null || !receiver.UsesPlayerLight) continue; // Touch-activated objects are not E targets

            float distance = Vector2.Distance(origin, hit.ClosestPoint(origin));
            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = receiver;
            }
        }
        return nearest;
    }

    // Return to checkpoint
    public void ResetAllLight()
    {
        foreach (LightOrb orb in activeOrbs.ToArray())
        {
            if (orb != null) orb.Cancel();
        }
        activeOrbs.Clear();
        blockingFlights = 0;
        holder = null;

        foreach (LightReceiver receiver in FindObjectsOfType<LightReceiver>())
        {
            receiver.ResetToSleep();
        }
        SetLightCount(maxLight);
    }

    // Draws the interaction range as a yellow circle when the player is selected in the Scene view
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}
