using UnityEngine;

// Art helper for the Level 1 bell-flower vine (E).
// Put BellVineArt (this component + a SpriteRenderer) under WindChime/Pivot at (0, 0, 0).
// WindChime still does all the swinging. This only swaps sprites so the vine bends:
//   nobody holding  -> gentle idle loop
//   held, slow      -> straight "Hold" frame
//   held, swinging  -> curved frames; faster swing = stronger bend, bells trail behind the motion
[RequireComponent(typeof(SpriteRenderer))]
public class BellVineBend : MonoBehaviour
{
    [SerializeField] private Sprite[] idleFrames;        // Idle_0..5
    [SerializeField] private Sprite[] swingLeftFrames;   // bottom moving left, weak -> strong bend
    [SerializeField] private Sprite[] swingRightFrames;  // bottom moving right, weak -> strong bend
    [SerializeField] private Sprite holdFrame;
    [SerializeField] private float idleFps = 6f;
    [SerializeField] private float[] bendSpeeds = { 25f, 60f, 100f }; // swing speed (degrees per second) for bend 0, 1, 2
    [SerializeField] private Transform pivot;            // leave empty to use the parent (WindChime/Pivot)

    private SpriteRenderer spriteRenderer;
    private WindChime chime;
    private float lastAngle;
    private float speed;      // smoothed, + = bottom moving right
    private float idleTime;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (pivot == null) pivot = transform.parent;
        chime = GetComponentInParent<WindChime>();
        lastAngle = CurrentAngle();
    }

    private float CurrentAngle()
    {
        return pivot != null ? pivot.localEulerAngles.z : 0f;
    }

    // WindChime rotates the pivot in FixedUpdate, so measure the speed there too
    private void FixedUpdate()
    {
        float angle = CurrentAngle();
        float raw = Mathf.DeltaAngle(lastAngle, angle) / Time.fixedDeltaTime;
        lastAngle = angle;
        speed = Mathf.Lerp(speed, raw, 0.35f);
    }

    private void LateUpdate()
    {
        bool holding = chime != null && chime.IsHolding;

        if (!holding)
        {
            if (idleFrames == null || idleFrames.Length == 0) return;
            idleTime += Time.deltaTime;
            spriteRenderer.sprite = idleFrames[(int)(idleTime * idleFps) % idleFrames.Length];
            return;
        }

        float s = Mathf.Abs(speed);
        if (bendSpeeds == null || bendSpeeds.Length == 0 || s < bendSpeeds[0])
        {
            if (holdFrame != null) spriteRenderer.sprite = holdFrame;
            return;
        }

        int level = 0;
        for (int i = 1; i < bendSpeeds.Length; i++)
        {
            if (s >= bendSpeeds[i]) level = i;
        }

        // Pivot turning counter-clockwise (angle going up) swings the bottom to the right
        Sprite[] frames = speed > 0f ? swingRightFrames : swingLeftFrames;
        if (frames != null && frames.Length > 0)
        {
            spriteRenderer.sprite = frames[Mathf.Min(level, frames.Length - 1)];
        }
    }
}
