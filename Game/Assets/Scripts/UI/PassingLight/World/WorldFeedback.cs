using System.Collections;
using UnityEngine;

namespace PassingLight
{
    /// <summary>
    /// A's decoration-only "light language" for the world. One instance per
    /// level, placed by the Level01Builder. Listens to C's public events and
    /// adds visual feedback without touching any gameplay file:
    ///   - every LightReceiver gets a halo that glows gold while awake and
    ///     dims to faint sleep-mist while asleep (SoftGlowPulse)
    ///   - LightReceiver.Woke     -> warm burst
    ///   - LightReceiver.Slept    -> gray sleep motes
    ///   - Seed.Collected         -> gold sparkle burst + expanding ring
    ///   - ExitFlower.Opened      -> big petal burst + expanding ring
    ///   - BounceFlower.Bounced   -> small gold puff
    ///   - HazardEvents.PlayerHit -> soft dust wisp at the nearest pit mouth
    /// All effects are additive sprites / Shuriken particles created at
    /// runtime from A's WorldArt sprites, so E's final art replaces this
    /// cleanly. Turn the component off to disable every effect.
    /// </summary>
    public sealed class WorldFeedback : MonoBehaviour
    {
        public bool visualsEnabled = true;

        private Sprite softSprite;
        private Sprite ringSprite;

        private void Awake()
        {
            softSprite = Resources.Load<Sprite>("WorldArt/SoftCircle");
            ringSprite = Resources.Load<Sprite>("WorldArt/Ring");
        }

        private void Start()
        {
            if (!visualsEnabled) return;

            foreach (LightReceiver receiver in FindObjectsOfType<LightReceiver>())
            {
                receiver.Woke += OnWoke;
                receiver.Slept += OnSlept;
                AttachHalo(receiver);
            }
            foreach (Seed seed in FindObjectsOfType<Seed>())
            {
                seed.Collected += OnSeedCollected;
            }
            foreach (ExitFlower flower in FindObjectsOfType<ExitFlower>())
            {
                flower.Opened += OnDoorOpened;
            }
            foreach (BounceFlower flower in FindObjectsOfType<BounceFlower>())
            {
                flower.Bounced += OnBounced;
            }
            HazardEvents.PlayerHit += OnPlayerHit;
        }

        private void OnDestroy()
        {
            foreach (LightReceiver receiver in FindObjectsOfType<LightReceiver>())
            {
                if (receiver == null) continue;
                receiver.Woke -= OnWoke;
                receiver.Slept -= OnSlept;
            }
            foreach (Seed seed in FindObjectsOfType<Seed>())
            {
                if (seed == null) continue;
                seed.Collected -= OnSeedCollected;
            }
            foreach (ExitFlower flower in FindObjectsOfType<ExitFlower>())
            {
                if (flower == null) continue;
                flower.Opened -= OnDoorOpened;
            }
            foreach (BounceFlower flower in FindObjectsOfType<BounceFlower>())
            {
                if (flower == null) continue;
                flower.Bounced -= OnBounced;
            }
            HazardEvents.PlayerHit -= OnPlayerHit;
        }

        // ------------------------------------------------------------------
        // Halo per receiver
        // ------------------------------------------------------------------

        private void AttachHalo(LightReceiver receiver)
        {
            Vector3 point = receiver.LightPoint;
            GameObject halo = new GameObject("Awake Halo");
            halo.transform.position = new Vector3(point.x, point.y, point.z + 0.1f);

            bool isBridge = receiver is VineBridge;
            halo.transform.localScale = isBridge ? new Vector3(12.5f, 2.2f, 1f) : new Vector3(2.1f, 2.1f, 1f);

            SpriteRenderer renderer = halo.AddComponent<SpriteRenderer>();
            renderer.sprite = softSprite;
            renderer.color = Color.white;
            renderer.sortingOrder = 1;
            renderer.sharedMaterial = new Material(Shader.Find("Legacy Shaders/Particles/Additive"));

            SoftGlowPulse pulse = halo.AddComponent<SoftGlowPulse>();
            pulse.receiver = receiver;
            pulse.followReceiver = true;
            pulse.awakeAlpha = isBridge ? 0.16f : 0.35f;
            pulse.sleepAlpha = 0.05f;
        }

        // ------------------------------------------------------------------
        // Event effects
        // ------------------------------------------------------------------

        private void OnWoke(LightReceiver receiver)
        {
            if (receiver == null) return;
            Burst(receiver.LightPoint, 12, new Color(1f, 0.85f, 0.45f, 1f), 1.2f, 2.5f, 0.5f, 0.8f, 0.08f, -0.5f);
        }

        private void OnSlept(LightReceiver receiver)
        {
            if (receiver == null) return;
            Burst(receiver.LightPoint, 6, new Color(0.55f, 0.58f, 0.57f, 1f), 0.2f, 0.5f, 0.6f, 0.8f, 0.06f, -0.2f);
        }

        private void OnSeedCollected(Seed seed)
        {
            if (seed == null) return;
            Vector3 point = seed.transform.position;
            Burst(point, 12, new Color(1f, 0.83f, 0.4f, 1f), 1f, 2f, 0.4f, 0.6f, 0.07f, -0.4f);
            Ring(point, 0.5f, 1.6f, 0.35f, new Color(1f, 0.83f, 0.4f, 0.8f));
        }

        private void OnDoorOpened(ExitFlower flower)
        {
            if (flower == null) return;
            Vector3 point = flower.transform.position + Vector3.up * 0.7f;
            Burst(point, 26, new Color(1f, 0.83f, 0.42f, 1f), 1.5f, 3.5f, 0.5f, 1.0f, 0.09f, -0.6f);
            Ring(point, 0.4f, 4.5f, 0.5f, new Color(1f, 0.83f, 0.42f, 0.9f));
        }

        private void OnBounced(BounceFlower flower)
        {
            if (flower == null) return;
            Burst(flower.transform.position + Vector3.up * 0.4f, 5, new Color(1f, 0.85f, 0.5f, 1f), 0.8f, 1.6f, 0.3f, 0.5f, 0.06f, -0.3f);
        }

        private void OnPlayerHit(GameObject source)
        {
            // Gentle failure: soft dust rising from the nearest pit mouth.
            Vector3 playerPos = source != null ? source.transform.position : Vector3.zero;
            Vector3 mouth = playerPos.x < 28f ? new Vector3(16f, -0.2f, -2f) : new Vector3(40f, -0.2f, -2f);
            Burst(mouth, 8, new Color(0.97f, 0.95f, 0.9f, 1f), 0.3f, 0.6f, 1.0f, 1.3f, 0.12f, 0.5f);
        }

        // ------------------------------------------------------------------
        // Runtime effect builders
        // ------------------------------------------------------------------

        private void Burst(Vector3 point, int count, Color color, float minSpeed, float maxSpeed, float minLife, float maxLife, float size, float gravity)
        {
            GameObject go = new GameObject("Burst");
            go.transform.position = point;
            ParticleSystem system = go.AddComponent<ParticleSystem>();

            var main = system.main;
            main.loop = false;
            main.playOnAwake = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(minLife, maxLife);
            main.startSpeed = new ParticleSystem.MinMaxCurve(minSpeed, maxSpeed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
            main.startColor = new ParticleSystem.MinMaxGradient(color, new Color(color.r, color.g, color.b, 0.2f));
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = count;

            var emission = system.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.4f;

            var sizeOverLifetime = system.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f,
                new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f)));

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Legacy Shaders/Particles/Additive"));
            renderer.sortingOrder = 12;

            Destroy(go, Mathf.Max(minLife, maxLife) + 0.5f);
        }

        private void Ring(Vector3 point, float from, float to, float duration, Color color)
        {
            StartCoroutine(RingAnimation(point, from, to, duration, color));
        }

        private IEnumerator RingAnimation(Vector3 point, float from, float to, float duration, Color color)
        {
            GameObject ring = new GameObject("Ring");
            ring.transform.position = point;
            SpriteRenderer renderer = ring.AddComponent<SpriteRenderer>();
            renderer.sprite = ringSprite;
            renderer.color = color;
            renderer.sortingOrder = 12;
            renderer.sharedMaterial = new Material(Shader.Find("Legacy Shaders/Particles/Additive"));

            float timer = 0f;
            while (timer < duration)
            {
                timer += Time.deltaTime;
                float t = Mathf.Clamp01(timer / duration);
                float scale = Mathf.Lerp(from, to, t);
                ring.transform.localScale = Vector3.one * scale;
                renderer.color = new Color(color.r, color.g, color.b, color.a * (1f - t));
                yield return null;
            }
            Destroy(ring);
        }
    }
}
