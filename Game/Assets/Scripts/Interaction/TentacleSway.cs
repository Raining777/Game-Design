using UnityEngine;

// Decoration only: rocks a tentacle (or any plant) gently back and forth around its base,
// so the root stays attached to the body and only the tip sways.
// Works with the tentacle's starting position and rotation set in the Inspector.
[RequireComponent(typeof(SpriteRenderer))]
public class TentacleSway : MonoBehaviour
{
    [SerializeField] private float swayAngle = 12f; // Degrees each way
    [SerializeField] private float swaySpeed = 2f;

    private float startAngle;
    private float halfLength;
    private Vector3 basePoint; // The root of the tentacle, in the parent's space
    private float timeOffset;

    private void Awake()
    {
        startAngle = transform.localEulerAngles.z;

        // Half the tentacle's length, measured along its own up direction
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        halfLength = sprite.sprite.bounds.extents.y * transform.localScale.y;

        // Work out where the root is from the starting position and angle
        Vector3 startDirection = Quaternion.Euler(0f, 0f, startAngle) * Vector3.up;
        basePoint = transform.localPosition - startDirection * halfLength;

        timeOffset = Random.value * 10f; // So the tentacles do not all move in step
    }

    // Uses Time.time, which stops while the game is paused
    private void Update()
    {
        float angle = startAngle + Mathf.Sin((Time.time + timeOffset) * swaySpeed) * swayAngle;
        Vector3 direction = Quaternion.Euler(0f, 0f, angle) * Vector3.up;

        // Keep the root fixed and swing the tentacle around it
        transform.localPosition = basePoint + direction * halfLength;
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
}