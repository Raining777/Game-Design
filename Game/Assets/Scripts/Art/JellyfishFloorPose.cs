using UnityEngine;

// The first bell wakes up from the pebble bed. Unfold with the actual rise,
// including on the way down and after a checkpoint reset. Pivot stays at the top.
[DisallowMultipleComponent]
public sealed class JellyfishFloorPose : MonoBehaviour
{
    [SerializeField, Min(.01f)] float unfoldDistance = 1f;
    [SerializeField, Min(1f)] float stretch = 1.56f;

    Vector3 folded;
    float restY;

    void Awake()
    {
        folded = transform.localScale;
        restY = transform.position.y;
    }

    void LateUpdate()
    {
        float height = (transform.position.y - restY) / unfoldDistance;
        var scale = folded;
        scale.y *= Mathf.SmoothStep(1f, stretch, height);
        transform.localScale = scale;
    }
}
