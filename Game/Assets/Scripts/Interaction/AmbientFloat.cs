using UnityEngine;

// Decoration only (pale background jellyfish, fish, drifting plants): bobs and sways gently.
// Give it no collider, so the player passes through it and cannot give it the light.
public class AmbientFloat : MonoBehaviour
{
    [SerializeField] private float bobAmount = 0.2f;   // Up and down (tiles)
    [SerializeField] private float bobSpeed = 1.2f;
    [SerializeField] private float driftAmount = 0.3f; // Side to side (tiles)
    [SerializeField] private float driftSpeed = 0.5f;

    private Vector3 startPosition;
    private float timeOffset;

    private void Awake()
    {
        startPosition = transform.localPosition;
        timeOffset = Random.value * 10f; // So several decorations do not all move in step
    }

    // Uses Time.time, which stops while the game is paused, so decorations freeze in the pause menu too
    private void Update()
    {
        float t = Time.time + timeOffset;
        transform.localPosition = startPosition + new Vector3(
            Mathf.Sin(t * driftSpeed) * driftAmount,
            Mathf.Sin(t * bobSpeed) * bobAmount,
            0f);
    }
}