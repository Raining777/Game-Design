using UnityEngine;

// Art helper for the Level 1 bell-flower vine (E).
// Put BellVineArt (this component + a SpriteRenderer) under WindChime/Pivot at (0, 0, 0).
// WindChime still does all the swinging. This only swaps sprites so the vine bends softly:
//   nobody holding  -> 12-frame breeze loop (each bell sways on its own)
//   held            -> picks one of 8 bend frames per side from the swing speed,
//                      so the bend grows and relaxes smoothly instead of jumping
[RequireComponent(typeof(SpriteRenderer))]
public class BellVineBend : MonoBehaviour
{
    [SerializeField] private Sprite[] idleFrames;        // Idle_00..11
    [SerializeField] private Sprite[] swingLeftFrames;   // bottom moving left, weak -> strong bend
    [SerializeField] private Sprite[] swingRightFrames;  // bottom moving right, weak -> strong bend
    [SerializeField] private Sprite holdFrame;
    [SerializeField] private float idleFps = 8f;
    [SerializeField] private float maxBendSpeed = 110f;  // swing speed (degrees per second) that shows the strongest bend
    [SerializeField] private float speedSmoothing = 10f; // higher = reacts faster, lower = softer
    [SerializeField] private Transform pivot;            // leave empty to use the parent (WindChime/Pivot)

    private SpriteRenderer spriteRenderer;
    private WindChime chime;
    private float lastAngle;
    private float rawSpeed;   // + = bottom moving right
    private float speed;      // smoothed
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
        rawSpeed = Mathf.DeltaAngle(lastAngle, angle) / Time.fixedDeltaTime;
        lastAngle = angle;
    }

    private void LateUpdate()
    {
        speed = Mathf.Lerp(speed, rawSpeed, 1f - Mathf.Exp(-speedSmoothing * Time.deltaTime));
        bool holding = chime != null && chime.IsHolding;

        if (!holding)
        {
            if (idleFrames == null || idleFrames.Length == 0) return;
            idleTime += Time.deltaTime;
            spriteRenderer.sprite = idleFrames[(int)(idleTime * idleFps) % idleFrames.Length];
            return;
        }

        // Pivot turning counter-clockwise (angle going up) swings the bottom to the right
        Sprite[] frames = speed > 0f ? swingRightFrames : swingLeftFrames;
        int count = frames != null ? frames.Length : 0;
        int step = count > 0 ? Mathf.RoundToInt(Mathf.Clamp01(Mathf.Abs(speed) / maxBendSpeed) * count) : 0;

        if (step == 0)
        {
            if (holdFrame != null) spriteRenderer.sprite = holdFrame;
            return;
        }
        spriteRenderer.sprite = frames[step - 1];
    }
}
