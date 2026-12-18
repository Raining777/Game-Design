using UnityEngine;

// Collision callbacks run on the platform, so the normal from the player points down.
internal static class LandingContact
{
    public static bool FromAbove(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            var contact = collision.GetContact(i);
            if (contact.enabled && contact.normal.y < -.55f) return true;
        }
        return false;
    }

    // Keep the authored top height and bottom pivot. Artwork and collider scales vary by chapter.
    public static void Width(Collider2D surface, float worldWidth)
    {
        if (!(surface is BoxCollider2D box)) return;
        float scale = Mathf.Abs(box.transform.lossyScale.x);
        if (scale > .001f) box.size = new Vector2(worldWidth / scale, box.size.y);
    }
}
