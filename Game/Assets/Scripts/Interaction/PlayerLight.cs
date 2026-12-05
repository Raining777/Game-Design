using System;
using UnityEngine;

// Attached to the player: tracks how much light the player holds,
// and gives or takes back the light when E is pressed
public class PlayerLight : MonoBehaviour
{
    [SerializeField] private int maxLight = 1;           // Kept as a variable so it can be extended later
    [SerializeField] private float interactRange = 1.5f; // Interaction range in tiles; tune with D
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private KeyCode debugResetKey = KeyCode.T; // Sandbox testing only. In the real game, B's respawn event calls ResetAllLight()

    public int LightCount { get; private set; }
    public int MaxLight => maxLight;

    // Raised whenever the amount of light held changes (current, max).
    // E listens to this to brighten or dim the player.
    public event Action<int, int> LightCountChanged;

        private void OnEnable()
    {
        LightReceiver.LightAutoReturned += OnLightAutoReturned;
    }

    private void OnDisable()
    {
        LightReceiver.LightAutoReturned -= OnLightAutoReturned;
    }

    // A withered object gave the light back on its own
    private void OnLightAutoReturned(LightReceiver receiver)
    {
        SetLightCount(LightCount + 1);
    }
    
    private void Start()
    {
        SetLightCount(maxLight);
    }

    private void Update()
    {
        if (Input.GetKeyDown(interactKey)) TryInteract();
        if (Input.GetKeyDown(debugResetKey)) ResetAllLight();
    }

    private void TryInteract()
    {
        LightReceiver target = FindNearestReceiver();
        if (target == null) return; // Nothing to interact with in range

        if (target.IsAwake)
        {
            // Some objects keep the light for good (the tree heart)
            if (!target.CanTakeBack) return;

            // Object is awake: take the light back
            target.Sleep();
            SetLightCount(LightCount + 1);
        }
        else if (LightCount > 0)
        {
            // Some objects only accept the light once a condition is met (the tree heart needs all seeds)
            if (!target.CanReceiveLight)
            {
                target.RefuseLight();
                return;
            }

            // Object is asleep and the player holds light: give the light
            target.Wake();
            SetLightCount(LightCount - 1);
        }
    }

    // Every change to the light count goes through here, so the event is never missed
    private void SetLightCount(int value)
    {
        LightCount = Mathf.Clamp(value, 0, maxLight);
        LightCountChanged?.Invoke(LightCount, maxLight);
    }

    // Finds the nearest receiver in range. Distance is measured to the closest point
    // on its collider, so the player can reach a long vine bridge from either end.
    private LightReceiver FindNearestReceiver()
    {
        Vector2 origin = transform.position;
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, interactRange);

        LightReceiver nearest = null;
        float bestDistance = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            LightReceiver receiver = hit.GetComponentInParent<LightReceiver>();
            if (receiver == null) continue;

            float distance = Vector2.Distance(origin, hit.ClosestPoint(origin));
            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = receiver;
            }
        }
        return nearest;
    }

    // Return to checkpoint: every object falls asleep and the light goes back to the player
    public void ResetAllLight()
    {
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