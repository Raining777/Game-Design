using System.Collections;
using UnityEngine;

// The broken root (end of Level 4). Takes the light for good once the seeds are found:
// the whole swamp turns back to the past, thorns bloom, the fog lifts, the firefly sinks, and a cocoon forms.
public class BrokenRoot : LightReceiver
{
    [SerializeField] private float clearTime = 3f;
    [SerializeField] private float sinkDistance = 0.8f;
    [SerializeField] private float cocoonTime = 2.5f;

    private Rigidbody2D body; // Set only while the ending plays
    private PlayerController controller;
    private SpriteRenderer cocoon;

    public override bool CanTakeBack => false;
    public override bool CanReceiveLight => base.CanReceiveLight && SeedsFound;

    // A scene without LevelProgress has no seeds to find
    private static bool SeedsFound => LevelProgress.Current == null || LevelProgress.Current.CanExit;

    protected override void OnWake()
    {
        StartCoroutine(Ending());
    }

    // Back to a checkpoint in the middle of the ending
    protected override void OnReset()
    {
        LightCircle.Clear();
        if (body == null) return;
        StopAllCoroutines();
        if (cocoon != null) Destroy(cocoon.gameObject);
        body.simulated = true;
        controller.enabled = true;
        body = null;
    }

    private IEnumerator Ending()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p == null) yield break;
        body = p.GetComponent<Rigidbody2D>();
        controller = p.GetComponent<PlayerController>();
        controller.enabled = false;
        body.velocity = Vector2.zero;
        body.simulated = false; // Lets her sink through the ground

        // The past spreads over the swamp; thorns bloom where it passes and the fog lifts
        LightCircle.Restored = true;
        Vector3 from = p.transform.position;
        for (float t = 0f; t < 1f; t += Time.deltaTime / clearTime)
        {
            p.transform.position = from + Vector3.down * (sinkDistance * t);
            LightCircle.Centre = LightPoint;
            LightCircle.Radius = Mathf.Lerp(1f, 140f, t * t);
            yield return null;
        }

        cocoon = SoftGlow.Add(transform, 0f, new Color(1f, 0.92f, 0.65f, 0.95f), 40);
        cocoon.transform.position = p.transform.position;
        for (float t = 0f; t < 1f; t += Time.deltaTime / cocoonTime)
        {
            cocoon.transform.localScale = Vector3.one * Mathf.Lerp(0f, 5f, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        // Level finished, the same signal as the tree heart in Level 3. A's game flow takes over from here.
        if (LevelProgress.Current != null) LevelProgress.Current.ReachExit();
    }
}
