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

    public int LightCount { get; private set; }
    public int MaxLight => maxLight;

    // True while the light is flying to or from an object
    public bool IsLightTravelling => blockingFlights > 0;

    // Raised whenever the amount of light held changes (current, max).
    public event Action<int, int> LightCountChanged;

    private readonly List<LightOrb> activeOrbs = new List<LightOrb>();
    private int blockingFlights;
    private Collider2D playerCollider;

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
        if (target == null) return; // Nothing to interact with in range

        if (target.IsAwake)
        {
            // Some objects keep the light for good (the tree heart)
            if (!target.CanTakeBack) return;

            // Object is awake: it goes to sleep now, and the light flies back to the player
            target.Sleep();
            SendOrb(target, true, true, () => SetLightCount(LightCount + 1));
        }
        else if (LightCount > 0)
        {
            // Some objects only accept the light once a condition is met
            if (!target.CanReceiveLight)
            {
                target.RefuseLight();
                return;
            }

            // The player dims now, and the object wakes when the light reaches it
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

        Vector3 lastReceiverPoint = receiver.LightPoint;
        Func<Vector3> receiverPoint = () =>
        {
            if (receiver != null) lastReceiverPoint = receiver.LightPoint;
            return lastReceiverPoint;
        };
        Func<Vector3> playerPoint = () => playerCollider != null ? playerCollider.bounds.center : transform.position;

        Func<Vector3> start = toPlayer ? receiverPoint : playerPoint;
        Func<Vector3> end = toPlayer ? playerPoint : receiverPoint;

        LightOrb orb = Instantiate(orbPrefab, start(), Quaternion.identity);
        activeOrbs.Add(orb);
        if (blocking) blockingFlights++;

        orb.Launch(start, end, orbFlightTime * receiver.OrbTimeScale, () =>
        {
            activeOrbs.Remove(orb);
            if (blocking) blockingFlights = Mathf.Max(0, blockingFlights - 1);
            onArrive();
        });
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
