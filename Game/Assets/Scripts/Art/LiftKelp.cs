using UnityEngine;

// Only the pit plant has a spring leaf. Decorative kelp keeps its sway clips.
[RequireComponent(typeof(SpriteRenderer))]
public sealed class LiftKelp : MonoBehaviour
{
    VineBridge receiver;
    SpriteRenderer leaf;
    Vector3 grown;
    float growth;

    void Start()
    {
        receiver = GetComponentInParent<VineBridge>();
        leaf = GetComponent<SpriteRenderer>();
        if (!receiver || !leaf.sprite) { enabled = false; return; }
        var platform = receiver.transform.Find("Platform").GetComponent<BoxCollider2D>();
        var top = platform.transform.TransformPoint(platform.offset + Vector2.up * platform.size.y * .5f);
        float span = platform.size.x * Mathf.Abs(platform.transform.lossyScale.x);
        // Measure the usable pad between the rolled tips. Root pivot sits on the seabed.
        var scale = transform.parent.lossyScale;
        float unit = leaf.sprite.pixelsPerUnit;
        grown = new Vector3(span * unit / (750f * scale.x),
            (top.y - receiver.transform.position.y + .04f) * unit / (1620f * scale.y), 1);
        transform.position = new Vector3(top.x, receiver.transform.position.y - .04f, transform.position.z);
        growth = receiver.IsAwake ? 1 : 0;
        LateUpdate();
    }

    void LateUpdate()
    {
        growth = Mathf.MoveTowards(growth, receiver.IsAwake ? 1 : 0, Time.deltaTime / .32f);
        float t = Mathf.SmoothStep(0, 1, growth);
        float sway = Mathf.Sin(Time.time * 2.4f);
        transform.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(5 + 2*sway, .65f*sway, t));
        transform.localScale = Vector3.Scale(grown, new Vector3(Mathf.Lerp(.96f, 1, t),
            Mathf.Lerp(.48f + .012f*sway, 1, t), 1));
        leaf.color = Color.Lerp(new Color(.82f, .94f, .97f), Color.white, t);
    }
}
