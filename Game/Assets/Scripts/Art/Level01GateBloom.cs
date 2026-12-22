using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PassingLight
{
    // Level 01 only, drawing only. The last seed is found far from the gate, so the flower waits
    // until it is on screen: every collected seed then flies over and opens it one stage further.
    // ExitFlower still decides when the gate can be used.
    [DefaultExecutionOrder(800)]
    public sealed class Level01GateBloom : MonoBehaviour
    {
        const float Gap = .24f, Flight = .52f, FrameTime = .10f;
        static readonly int[] Stage = { 0, 1, 2, 5 };

        ExitFlower gate;
        SpriteRenderer art, glow;
        DoorFlowerGlow lights;
        WorldFeedback sparks;
        Transform hero;
        Sprite seedSprite;
        float seedScale;
        readonly Sprite[] frames = new Sprite[6];
        readonly List<(SpriteRenderer seed, float born, Vector3 from)> flying = new List<(SpriteRenderer, float, Vector3)>();
        static readonly Color Waiting = new Color(1,.93f,.74f,.20f);      // A seed socket that is still empty.
        Vector3 size;
        Material light;
        Mesh lightQuad;
        float power = .42f;
        int sent, landed, frame;
        float nextSeed, nextFrame, pop = 9;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Watch()
        {
            SceneManager.sceneLoaded -= Install;
            SceneManager.sceneLoaded += Install;
        }

        static void Install(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "Level01") return;
            var flower = FindObjectOfType<ExitFlower>();
            if (!flower) return;
            foreach (var s in flower.GetComponentsInChildren<SpriteRenderer>(true))
                if (s.sprite && s.sprite.name.StartsWith("ValleyGateFlower"))
                {
                    var bloom = new GameObject("Gate bloom").AddComponent<Level01GateBloom>();
                    bloom.gate = flower;
                    bloom.art = s;
                    return;
                }
        }

        void Start()
        {
            var sheet = art.sprite.texture;
            float w = sheet.width/3f, h = sheet.height/2f;
            for (int i = 0; i < 6; i++)
            {
                frames[i] = Sprite.Create(sheet,new Rect(i%3*w,i < 3 ? h : 0,w,h),new Vector2(.5f,art.sprite.pivot.y/art.sprite.rect.height),
                    art.sprite.pixelsPerUnit,0,SpriteMeshType.FullRect);
                frames[i].name = "Gate bloom "+i;
            }
            size = art.transform.localScale;
            lights = gate.GetComponentInChildren<DoorFlowerGlow>();
            if (lights) glow = lights.GetComponent<SpriteRenderer>();
            CreateLight();
            sparks = FindObjectOfType<WorldFeedback>();
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player) hero = player.transform;
            foreach (var seed in FindObjectsOfType<Seed>(true))
                foreach (var s in seed.GetComponentsInChildren<SpriteRenderer>(true))
                    if (s.sprite && s.enabled && s.sprite.bounds.size.y > .1f && s.sprite.name.Contains("Seed"))
                    { seedSprite = s.sprite; seedScale = .62f/s.sprite.bounds.size.y; }
        }

        // Replaces the small stretched pillar picture above the gate.
        void CreateLight()
        {
            var shader = Resources.Load<Shader>("Level01Trial/GateLight");
            if (!shader) return;
            foreach (var s in gate.GetComponentsInChildren<SpriteRenderer>(true))
                if (s.name == "Pillar") s.enabled = false;
            light = new Material(shader);
            lightQuad = new Mesh
            {
                name = "Gate light",
                vertices = new[] { new Vector3(-4.6f,-1),new Vector3(-4.6f,8.6f),new Vector3(4.6f,8.6f),new Vector3(4.6f,-1) },
                uv = new[] { Vector2.zero,Vector2.up,Vector2.one,Vector2.right },
                triangles = new[] { 0,1,2,0,2,3 }
            };
            var beam = new GameObject("Gate light").AddComponent<MeshRenderer>();
            beam.gameObject.AddComponent<MeshFilter>().sharedMesh = lightQuad;
            beam.transform.SetParent(transform,false);
            beam.transform.position = art.transform.position+Vector3.forward*.05f;
            beam.sharedMaterial = light;
            beam.sortingOrder = art.sortingOrder-1;
        }

        bool Seen()
        {
            var cam = Camera.main;
            if (!cam || !hero) return false;
            var v = cam.WorldToViewportPoint(art.transform.position+Vector3.up);
            return v.x > -.05f && v.x < 1.02f && v.y > -.1f && v.y < 1.1f;
        }

        Vector3 Heart => art.transform.position+new Vector3(0,1.25f,-.1f);

        void LateUpdate()
        {
            var progress = LevelProgress.Current;
            if (!progress || !art) return;
            int have = Mathf.Min(3,progress.SeedCount);
            if (have < sent)            // Level restarted.
            {
                foreach (var f in flying) if (f.seed) Destroy(f.seed.gameObject);
                flying.Clear();
                sent = landed = have;
                frame = Stage[have];
            }
            float now = Time.time;
            if (sent < have && now >= nextSeed && Seen())
            {
                nextSeed = now+Gap;
                sent++;
                var s = new GameObject("Seed to the gate").AddComponent<SpriteRenderer>();
                s.sprite = seedSprite;
                s.sortingOrder = art.sortingOrder+3;
                flying.Add((s,now,hero.position+Vector3.up*.35f));
            }
            for (int i = flying.Count-1; i >= 0; i--)
            {
                var (s,born,from) = flying[i];
                float t = (now-born)/Flight;
                if (t >= 1)
                {
                    Destroy(s.gameObject);
                    flying.RemoveAt(i);
                    landed++;
                    pop = 0;
                    if (sparks) sparks.GateSeed(Heart,landed >= 3);
                    continue;
                }
                float e = t*t*(3-2*t);
                s.transform.position = Vector3.Lerp(from,Heart,e)+Vector3.up*(1.5f*Mathf.Sin(Mathf.PI*e));
                s.transform.rotation = Quaternion.Euler(0,0,-200*e);
                s.transform.localScale = Vector3.one*seedScale*Mathf.Lerp(.7f,1,Mathf.Min(1,t*4))*(1-.45f*Mathf.InverseLerp(.8f,1,t));
            }
            if (frame < Stage[landed] && now >= nextFrame) { frame++; nextFrame = now+FrameTime; }

            // After the Animator, which would show the open flower as soon as the last seed is picked up.
            art.sprite = frames[frame];
            pop += Time.deltaTime;
            float swell = pop < .5f ? .07f*Mathf.Sin(pop*4*Mathf.PI)*(1-pop*2) : 0;
            art.transform.localScale = Vector3.Scale(size,new Vector3(1+swell,1-swell*.8f,1));
            if (lights && lights.sockets != null)
                for (int i = 0; i < lights.sockets.Length; i++)
                    if (lights.sockets[i]) lights.sockets[i].color = i < landed ? lights.socketFilled : Waiting;
            // Brighter with every seed, full once the flower is open.
            power = Mathf.MoveTowards(power,landed >= 3 ? 1 : .42f+.14f*landed,Time.deltaTime*.9f);
            if (light) light.SetFloat("_Power",power);
            if (glow) glow.color = new Color(1,.88f,.62f,Mathf.Min(glow.color.a,.08f+.04f*landed));
        }

        void OnDestroy()
        {
            foreach (var f in frames) if (f) Destroy(f);
            if (light) Destroy(light);
            if (lightQuad) Destroy(lightQuad);
        }
    }
}
