using UnityEngine;

// D sandbox PROTOTYPE, temporary: the official version from B / C will replace it. Level 5: touching it scatters part of the tail. No respawn.
public class ProtoThorn : MonoBehaviour
{
    public bool Bloomed { get; private set; }

    public void Bloom()
    {
        Bloomed = true;
        foreach (Collider2D c in GetComponentsInChildren<Collider2D>()) c.enabled = false;
        foreach (SpriteRenderer r in GetComponentsInChildren<SpriteRenderer>()) r.color = new Color(1f, 0.62f, 0.8f);
    }
}
