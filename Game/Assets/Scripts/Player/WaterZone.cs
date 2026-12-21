using UnityEngine;

// Water zone: put this on an object with a Collider 2D. While the player is inside,
// gravity, jump force and move speed use the underwater values from PlayerController.
// For a level that is fully underwater, place one large zone that covers the whole level.
[RequireComponent(typeof(Collider2D))]
public class WaterZone : MonoBehaviour
{
    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;   // Ticks Is Trigger automatically when the component is added
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerController player))
            player.EnterWater();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerController player))
            player.ExitWater();
    }
}
