using UnityEngine;

// Only the painted child moves. The gameplay object owns contact, timing and light.
public sealed class AnemoneMotion : MonoBehaviour
{
    [SerializeField] SpriteRenderer rose, blue;
    [SerializeField] Material armPaint;
    Anemone animal;
    const int Steps = 32;
    readonly Mesh[] arms = new Mesh[5];
    readonly MeshRenderer[] layers = new MeshRenderer[5];
    readonly Vector3[] vertices = new Vector3[2 * (Steps + 1)];
    readonly Vector2[] path = new Vector2[Steps + 1];
    float grip, calm, spring, time;
    Vector2 target;

    void Awake()
    {
        animal = GetComponentInParent<Anemone>();
        var indices = new int[Steps * 6];
        var uv = new Vector2[vertices.Length];
        var colors = new Color32[vertices.Length];
        for (int j = 0; j <= Steps; j++)
        {
            int k = j * 2;
            // The right-hand strip of the watercolor sheet has the full rounded tip.
            float v = (104f + Mathf.Min(j,24) * 688f / 24 + Mathf.Max(0,j-24) * 144f / 8) / 1024f;
            uv[k] = new Vector2(1306f / 1536f, v);
            uv[k+1] = new Vector2(1440f / 1536f, v);
            colors[k] = colors[k+1] = new Color32(255,255,255,255);
            if (j == Steps) break;
            int t = j * 6;
            indices[t] = k; indices[t+1] = k+2; indices[t+2] = k+1;
            indices[t+3] = k+1; indices[t+4] = k+2; indices[t+5] = k+3;
        }
        for (int i = 0; i < arms.Length; i++)
        {
            var segment = new GameObject("Watercolor arm " + i, typeof(MeshFilter), typeof(MeshRenderer));
            segment.layer = gameObject.layer;
            segment.transform.SetParent(transform, false);
            var mesh = new Mesh { name = segment.name };
            mesh.MarkDynamic();
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.colors32 = colors;
            mesh.triangles = indices;
            segment.GetComponent<MeshFilter>().sharedMesh = arms[i] = mesh;
            var renderer = layers[i] = segment.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = armPaint;
            renderer.sortingLayerID = rose.sortingLayerID;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }
    }

    void OnEnable() { animal.PlayerReleased += Release; }
    void OnDisable() { animal.PlayerReleased -= Release; }
    void OnDestroy() { foreach (var arm in arms) if (arm) Destroy(arm); }
    void Release(Anemone source, bool escaped) { spring = escaped ? 1f : .45f; }

    void LateUpdate()
    {
        float dt = Time.deltaTime;
        time += dt;
        bool caught = animal.HeldPlayer && !animal.IsCalmed;
        if (caught)
        {
            // A checkpoint warp can precede the next physics tick. Keep the painted tips local.
            Vector2 local = transform.InverseTransformPoint(animal.HeldPlayer.transform.position);
            if (local.sqrMagnitude <= 2.6f * 2.6f) target = local;
            else caught = false;
        }
        grip = Mathf.MoveTowards(grip, caught ? 1f : 0f, dt * 5.5f);
        calm = Mathf.MoveTowards(calm, animal.IsCalmed ? 1f : 0f, dt * 3f);
        spring = Mathf.MoveTowards(spring, 0f, dt * 2.6f);
        float mix = Mathf.SmoothStep(0f, 1f, calm);
        float breath = .026f * Mathf.Sin(time * 3.3f);
        float push = .05f * grip + .06f * spring - breath;
        rose.transform.localScale = new Vector3(1f+push, 1f-push, 1f);
        blue.transform.localScale = new Vector3(1f-breath, 1f+breath, 1f);
        rose.color = new Color(1,1,1,1-mix*mix);
        blue.color = new Color(1,1,1,1-(1-mix)*(1-mix));
        for (int i = 0; i < arms.Length; i++) Bend(i);
    }

    void Bend(int i)
    {
        bool front = i == 1 || i == 3;
        float side = i < 2 ? -1 : 1;
        float wave = Mathf.Sin(time * 2.25f + i * 1.55f);
        float extension = Mathf.SmoothStep(0,1,animal.Reach);
        float hold = Mathf.SmoothStep(0,1,grip);
        float spread = Mathf.Lerp(extension,1,hold) * (1-calm);
        var renderer = layers[i];
        renderer.enabled = spread > .015f;
        if (!renderer.enabled) return;
        renderer.sortingOrder = front && grip > .25f ? 2 : -2;
        // A cubic centreline per arm. The two near tips curl over the player's sides.
        Vector2 root = new Vector2((i-2)*.225f, .39f + (front ? .17f*hold : 0));
        // Keep the final bulb straight along the tangent. This prevents the wide
        // tip from folding over itself when the arm changes direction sharply.
        float height = (i == 2 ? 1.44f : front ? 1.04f : 1.25f) + .11f*wave + .13f*spring;
        float width = i == 2 ? -.06f : front ? .36f : .5f;
        Vector2 neck = new Vector2(side*width + wave*.105f, height);
        Vector2 shoulder = new Vector2(root.x + (i==2 ? -.61f : side*.28f), .99f);
        Vector2 aim = new Vector2(i == 2 ? 1f : -side, .12f + .22f*wave).normalized;
        Vector2 center = new Vector2(target.x, Mathf.Max(.64f,target.y));
        float tug = .055f * Mathf.Sin(time * 10) * (1+animal.EscapePressesSoFar);
        Vector2 elbow = neck - aim*(front ? .21f : .26f);
        if (hold > 0f)
        {
            // Approach the far edge around the back of the player. Keep the
            // tangent pointing into the bend even when grabbing from the left.
            float across = Mathf.Clamp01(-side * center.x * 1.8f);
            float near = Mathf.Clamp01(side * center.x * 1.8f);
            Vector2 end = center + new Vector2(side * (front ? .35f : .41f), (front ? -.05f : .29f)+tug);
            Vector2 tangent = new Vector2(-side * (1f - near), front ? .48f : -.8f).normalized;
            Vector2 start = new Vector2(root.x + side*.44f,.57f + (front ? -.28f : .75f));
            if (i == 2)
            {
                end = center + new Vector2(0,.62f+tug);
                tangent = new Vector2(center.x,-.3f).normalized;
                start = new Vector2(0,1.55f);
            }
            Vector2 baseOfTip = end - tangent * (front ? .24f : .29f);
            shoulder = Vector2.Lerp(shoulder,start,hold);
            elbow = Vector2.Lerp(elbow,baseOfTip-tangent*(.32f+.15f*across),hold);
            neck = Vector2.Lerp(neck,baseOfTip,hold);
            aim = Vector2.Lerp(aim,tangent,hold).normalized;
        }
        float size = Mathf.SmoothStep(0f,1f,spread);
        for (int j=0; j<=Steps; j++)
        {
            float t = Mathf.Min(j,24)/24f, u = 1-t;
            Vector2 point = u*u*u*root + 3*u*u*t*shoulder + 3*u*t*t*elbow + t*t*t*neck;
            if (j>24) point += aim * ((j-24)/8f * (front ? .22f : .28f));
            path[j] = Vector2.Lerp(root, point, size);
        }
        for (int j=0; j<=Steps; j++)
        {
            Vector2 direction = j>=24 ? aim : (path[Mathf.Min(j+4,25)]-path[Mathf.Max(j-4,0)]).normalized;
            float radius = Mathf.Sqrt(size) * (front ? .155f : .18f);
            Vector2 normal = new Vector2(direction.y,-direction.x) * radius;
            vertices[2*j] = path[j]-normal;
            vertices[2*j+1] = path[j]+normal;
        }
        arms[i].vertices = vertices;
        arms[i].RecalculateBounds();
    }
}
