using System.Collections;
using UnityEngine;

// The canopy bud (end of Level 5 and of the game). Circle it once with the long tail, then press E:
// all the fireflies fly in, it opens, and the sun comes up.
[RequireComponent(typeof(SkyFlower))]
public class CanopyBud : LightReceiver
{
    [SerializeField] private float sendTime = 3f;
    [SerializeField] private float dawnTime = 3f;
    [SerializeField] private float glowSize = 45f;
    [SerializeField] private Color dawnColor = new Color(1f, 0.88f, 0.68f);

    private SkyFlower flower;
    private Rigidbody2D body; // Set only while the ending plays
    private FireflyTail tail;
    private SpriteRenderer sun;
    private Camera cam;
    private Color nightColor;

    public override bool CanTakeBack => false;
    public override bool CanReceiveLight => base.CanReceiveLight && flower.IsAwake; // Circled first

    protected override void Awake()
    {
        flower = GetComponent<SkyFlower>();
        base.Awake();
    }

    protected override void OnWake() { StartCoroutine(Ending()); }

    // Only in tests: Level 5 has no checkpoint return of its own
    protected override void OnReset()
    {
        if (body == null) return;
        StopAllCoroutines();
        body.simulated = true;
        body = null;
        if (sun != null) Destroy(sun.gameObject);
        if (cam != null) cam.backgroundColor = nightColor;
        if (tail != null) tail.ResetTail();
    }

    private IEnumerator Ending()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p == null) yield break;
        body = p.GetComponent<Rigidbody2D>();
        body.velocity = Vector2.zero;
        body.simulated = false; // She stays in the air and watches

        tail = p.GetComponent<FireflyTail>();
        if (tail != null) tail.SendTo(transform.position, sendTime);
        yield return new WaitForSeconds(sendTime);

        cam = Camera.main;
        if (cam != null) nightColor = cam.backgroundColor;
        sun = SoftGlow.Add(transform, 0f, new Color(1f, 0.9f, 0.6f, 0.9f), -10);
        for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(0.01f, dawnTime))
        {
            float s = Mathf.SmoothStep(0f, 1f, t);
            sun.transform.localScale = Vector3.one * (glowSize * s);
            if (cam != null) cam.backgroundColor = Color.Lerp(nightColor, dawnColor, s);
            yield return null;
        }

        // Level finished, the same signal as every other level
        if (LevelProgress.Current != null) LevelProgress.Current.ReachExit();
    }
}
