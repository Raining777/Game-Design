using UnityEngine;

// Gold spider silk (D request 7). Solid while asleep. Given the light, it opens so the player can pass
// through. When the light is taken back it closes again, but only once the player is no longer inside it.
// White silk needs no script: it is just a solid strand (see the WebSilk prefab).
//
// Prefab layout:
//   GoldStrand (this script; rotate / place this object)
//     Silk     (Square sprite + BoxCollider2D, Layer Ground; drag into Visual. Scale X = strand length)
public class WebStrand : LightReceiver
{
    [SerializeField] private Collider2D silk;

    private int closedLayer;
    private Collider2D playerCollider;
    private bool waitingToClose;

    protected override void Awake()
    {
        if (silk == null) silk = GetComponentInChildren<Collider2D>();
        if (silk != null) closedLayer = silk.gameObject.layer;
        base.Awake();
    }

    private void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) playerCollider = p.GetComponent<Collider2D>();
    }

    protected override void Update()
    {
        base.Update(); // Colour fade from LightReceiver
        if (waitingToClose) TryClose();
    }

    protected override void OnWake()
    {
        waitingToClose = false;
        if (silk == null) return;
        // Becomes a trigger so the player passes through. It stays a collider so E can still find it.
        silk.isTrigger = true;
        silk.gameObject.layer = 0; // Default: an open strand must not count as ground for B's jump check
    }

    protected override void OnSleep()
    {
        waitingToClose = true;
        TryClose();
    }

    protected override void OnReset()
    {
        waitingToClose = false;
        Close();
    }

    // Closes only when the player is clear, so nobody gets stuck inside the silk
    private void TryClose()
    {
        if (silk == null) { waitingToClose = false; return; }
        if (playerCollider != null && silk.IsTouching(playerCollider)) return;
        Close();
        waitingToClose = false;
    }

    private void Close()
    {
        if (silk == null) return;
        silk.isTrigger = false;
        silk.gameObject.layer = closedLayer;
    }
}
