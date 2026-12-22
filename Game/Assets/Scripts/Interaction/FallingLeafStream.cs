using UnityEngine;

// Falling-leaf stream (Level 3 climb)
public class FallingLeafStream : MonoBehaviour
{
    [SerializeField] private FallingLeaf leafPrefab;

    [Header("Area")]
    [SerializeField] private float width = 4f;          // Leaves start somewhere across this width (tiles)
    [SerializeField] private float fallDistance = 12f;  // How far they fall before disappearing (tiles)

    [Header("Leaves")]
    [SerializeField] private float spawnInterval = 1.1f; // Seconds between leaves
    [SerializeField] private float fallSpeed = 1.3f;     // Tiles per second
    [SerializeField] private float swayAmount = 1.2f;    // Side-to-side distance (tiles)
    [SerializeField] private float swaySpeed = 1.4f;     // How quickly it sways
    [SerializeField] private float tiltAngle = 15f;      // Rocking angle in degrees
    [SerializeField] private float fadeTime = 0.6f;      // Fades out over the last part of the fall
    [Tooltip("Leaves take turns left and right, so there is always a next step. Off = random places.")]
    [SerializeField] private bool zigzag = false;
    [Tooltip("The top of the stream is this far to the side (tiles, + = right). The leaves then drift back, like a slanted staircase.")]
    [SerializeField] private float topOffset = 0f;
    [Tooltip("Fill the stream with leaves at the start, so it is not empty when the player arrives.")]
    [SerializeField] private bool prefill = true;

    private float timer;
    private bool rightSide;

    private void Start()
    {
        if (leafPrefab == null) { Debug.LogWarning("FallingLeafStream: no leaf prefab assigned.", this); return; }

        if (prefill)
        {
            // Leaves already spread along the whole stream, as if it had been falling for a while
            float spacing = fallSpeed * spawnInterval;
            for (float d = spacing; d < fallDistance; d += spacing)
                Spawn(d);
            rightSide = true; // The next leaf goes opposite the highest one
        }
    }

    private void Update()
    {
        if (leafPrefab == null) return;
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = spawnInterval;
        Spawn(0f);
    }

    private void Spawn(float alreadyFallen)
    {
        float x = Random.Range(-width * 0.5f, width * 0.5f);
        if (zigzag)
        {
            x = (rightSide ? width : -width) * 0.5f;
            rightSide = !rightSide;
        }
        Vector3 pos = transform.position + Vector3.right * (topOffset + x);
        FallingLeaf leaf = Instantiate(leafPrefab, pos, Quaternion.identity, transform);
        leaf.Launch(fallSpeed, swayAmount, swaySpeed, tiltAngle, fallDistance, fadeTime, -topOffset);
        if (alreadyFallen > 0f) leaf.Skip(alreadyFallen);
    }

    // The area the leaves fall through
    private void OnDrawGizmos()
    {
        Vector3 top = transform.position;
        Vector3 size = new Vector3(width + swayAmount * 2f + Mathf.Abs(topOffset), fallDistance, 0f);
        Gizmos.color = new Color(0.9f, 0.7f, 0.3f, 0.5f);
        Gizmos.DrawWireCube(top + new Vector3(topOffset * 0.5f, -fallDistance * 0.5f, 0f), size);
    }
}
