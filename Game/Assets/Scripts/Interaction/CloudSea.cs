using UnityEngine;

// Sea of clouds under Level 5. Falling in throws the player softly back up: nobody can fail here.
[RequireComponent(typeof(BoxCollider2D))]
public class CloudSea : MonoBehaviour
{
    [SerializeField] private Vector2 size = new Vector2(100f, 6f);
    [SerializeField] private float throwSpeed = 13f;
    [SerializeField] private Color color = new Color(1f, 1f, 1f, 0.85f);

    private void Awake()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = size;
        box.offset = Vector2.zero;

        // Placeholder puffs along the top
        int count = Mathf.CeilToInt(size.x / 3.5f);
        for (int i = 0; i < count; i++)
        {
            Transform puff = SoftGlow.Add(transform, 1f, color, 6).transform;
            puff.localPosition = new Vector3(-size.x / 2f + (i + 0.5f) * size.x / count, size.y * 0.25f + Mathf.Sin(i * 2.1f), 0f);
            puff.localScale = new Vector3(9f, 7f, 1f);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        SkyFlight flight = other.GetComponent<SkyFlight>();
        if (flight == null || other.attachedRigidbody.velocity.y > throwSpeed * 0.5f) return;
        flight.Launch(new Vector2(other.attachedRigidbody.velocity.x * 0.5f, throwSpeed));
    }

    private void OnDrawGizmos()
    {
        if (Application.isPlaying) return;
        Gizmos.color = new Color(1f, 1f, 1f, 0.35f);
        Gizmos.DrawCube(transform.position, size);
    }
}
