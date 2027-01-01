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
    private SpriteRenderer[] seedLamps; // One per seed, lit when it has been found
    private SpriteRenderer ready;       // Pulses when it is time to press E

    public override bool CanTakeBack => false;
    public override bool CanReceiveLight => base.CanReceiveLight && flower.IsAwake; // Circled first

    protected override void Awake()
    {
        flower = GetComponent<SkyFlower>();
        base.Awake();
        ready = SoftGlow.Add(transform, 10f, Color.clear, 0); // Behind the petals, so it shines around them
    }

    protected override void Update()
    {
        base.Update();
        ShowSeeds();

        // Circled and waiting for the light: a slow golden pulse
        bool waiting = flower.IsAwake && !IsAwake;
        float beat = 0.5f + 0.5f * Mathf.Sin(Time.time * 4f);
        ready.color = new Color(1f, 0.9f, 0.45f, waiting ? 0.55f + 0.45f * beat : 0f);
        ready.transform.localScale = Vector3.one * Mathf.Lerp(11f, 17f, beat);
    }

    private void ShowSeeds()
    {
        LevelProgress progress = LevelProgress.Current;
        if (progress == null) return;
        if (seedLamps == null)
        {
            seedLamps = new SpriteRenderer[progress.RequiredSeeds];
            for (int i = 0; i < seedLamps.Length; i++)
            {
                seedLamps[i] = SoftGlow.Add(transform, 0.9f, Color.clear, 4);
                float a = (90f + (i - (seedLamps.Length - 1) / 2f) * -30f) * Mathf.Deg2Rad; // A small arc on top
                seedLamps[i].transform.localPosition = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * 2.2f;
            }
        }
        for (int i = 0; i < seedLamps.Length; i++)
        {
            bool found = i < progress.SeedCount;
            seedLamps[i].enabled = !flower.IsAwake;
            seedLamps[i].color = found ? new Color(1f, 0.85f, 0.35f, 1f) : new Color(0.15f, 0.15f, 0.25f, 0.9f);
        }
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
