using UnityEngine;

[RequireComponent(typeof(Seed))]
public class SeedPickupEffect : MonoBehaviour
{
    public GameObject effect;
    void OnEnable() => GetComponent<Seed>().Collected += Play;
    void OnDisable() => GetComponent<Seed>().Collected -= Play;
    void Play(Seed seed)
    {
        if (effect) Destroy(Instantiate(effect, transform.position, Quaternion.identity), 3f);
    }
}
