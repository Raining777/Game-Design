using UnityEngine;

// Vine bridge: a solid platform only while awake.
public class VineBridge : LightReceiver
{
    [SerializeField] private Collider2D platformCollider; // The solid collider on the Platform child

    protected override void Awake()
    {
        if (platformCollider == null)
        {
            Debug.LogWarning("VineBridge needs its Platform collider assigned in the Inspector.", this);
        }
        // The withered bridge was on Default, so it blocked falls but never restored jumps.
        int ground = LayerMask.NameToLayer("Ground");
        if (platformCollider && ground >= 0) platformCollider.gameObject.layer = ground;
        var art = transform.Find("VineBridgeVisual");
        if (art && platformCollider is BoxCollider2D box)
        {
            // Extended vine lies around row 120 of a 1152x300 frame, with transparent ends.
            float span = box.size.x * Mathf.Abs(box.transform.lossyScale.x);
            Vector3 top = box.transform.TransformPoint(box.offset + Vector2.up * box.size.y * .5f);
            float height = Mathf.Min(1.22f, span*.24f);
            var scale = art.localScale;
            art.localScale = new Vector3(scale.x * 1.116f, scale.y * height / (span*300f/1152f), scale.z);
            art.position = new Vector3(top.x+span*.022f, top.y-height*.50f, art.position.z);
        }
        base.Awake(); // Sets the starting (asleep) state, which turns the platform off
    }

    protected override void OnWake()
    {
        if (platformCollider != null) platformCollider.enabled = true;
    }

    protected override void OnSleep()
    {
        if (platformCollider != null) platformCollider.enabled = false;
    }
}