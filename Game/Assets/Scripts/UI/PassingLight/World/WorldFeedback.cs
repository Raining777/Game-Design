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

        private Material motes;
        private Sprite softSprite;
        private Sprite ringSprite;

        private void Awake()
        {
            softSprite = LightOrb.GetSoftSprite();
            motes = new Material(Shader.Find("Sprites/Default")) { mainTexture = softSprite.texture };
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
            if (motes) Destroy(motes);
        }

        // ------------------------------------------------------------------
        // Halo per receiver
        // ------------------------------------------------------------------

        internal static Vector3 Anchor(LightReceiver receiver)
        {
            if (receiver is BounceFlower && receiver.TryGetComponent<Collider2D>(out var hit))
                return new Vector3(hit.bounds.center.x, hit.bounds.max.y - .08f, receiver.transform.position.z);
            return receiver.LightPoint;
        }

        private void AttachHalo(LightReceiver receiver)
        {
            Vector3 point = Anchor(receiver);
            GameObject halo = new GameObject("Awake Halo");
            halo.transform.position = new Vector3(point.x, point.y, point.z + 0.1f);

            bool isBridge = receiver is VineBridge;
            float width = 1.65f;
            if (isBridge && receiver.TryGetComponent<BoxCollider2D>(out var span))
                width = Mathf.Min(8.5f, span.bounds.size.x * .92f);
            halo.transform.localScale = new Vector3(width, isBridge ? .85f : 1.65f, 1f);

            SpriteRenderer renderer = halo.AddComponent<SpriteRenderer>();
            renderer.sprite = softSprite;
            renderer.color = Color.white;
            renderer.sortingOrder = -1;

            SoftGlowPulse pulse = halo.AddComponent<SoftGlowPulse>();
            pulse.receiver = receiver;
            pulse.followReceiver = true;
            pulse.awakeAlpha = isBridge ? .13f : .25f;
            pulse.sleepAlpha = .018f;
        }

        // ------------------------------------------------------------------
        // Event effects
        // ------------------------------------------------------------------

        private void OnWoke(LightReceiver receiver)
        {
            if (receiver == null) return;
            Burst(Anchor(receiver), 8, new Color(1f, 0.85f, 0.45f, 1f), 1.2f, 2.5f, 0.5f, 0.8f, 0.08f, -0.5f);
        }

        private void OnSlept(LightReceiver receiver)
        {
            if (receiver == null) return;
            Burst(Anchor(receiver), 4, new Color(0.55f, 0.58f, 0.57f, 1f), 0.2f, 0.5f, 0.6f, 0.8f, 0.06f, -0.2f);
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
            Burst(point, 16, new Color(1f, 0.83f, 0.42f, 1f), 1.5f, 3.5f, 0.5f, 1.0f, 0.09f, -0.6f);
            Ring(point, 0.4f, 2.6f, 0.46f, new Color(1f, 0.83f, 0.42f, 0.9f));
        }

        // Level 01: a collected seed reaches the gate flower.
        internal void GateSeed(Vector3 point, bool last)
        {
            if (!visualsEnabled || !motes) return;
            var gold = new Color(1f, 0.83f, 0.42f, 1f);
            Burst(point, last ? 20 : 8, gold, 1.2f, last ? 3.5f : 2f, 0.4f, last ? 1f : 0.6f, 0.08f, -0.5f);
            if (last) Ring(point, 0.4f, 2.6f, 0.46f, new Color(gold.r, gold.g, gold.b, 0.9f));
        }

        private void OnBounced(BounceFlower flower)
        {
            if (flower == null) return;
            Burst(Anchor(flower), 6, new Color(1f, 0.85f, 0.5f, 1f), 0.8f, 1.6f, 0.3f, 0.5f, 0.06f, -0.3f);
        }

        private void OnPlayerHit(GameObject source)
        {
            if (!source) return;
            Burst(source.transform.position, 6, new Color(.83f,.92f,.93f,.72f), .2f,.6f,.25f,.46f,.12f,-.12f);
        }

        private void Burst(Vector3 point, int count, Color color, float minSpeed, float maxSpeed, float minLife, float maxLife, float size, float gravity)
        {
            GameObject go = new GameObject("Burst");
            go.transform.position = point;
            ParticleSystem system = go.AddComponent<ParticleSystem>();

            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = system.main;
            main.loop = false;
            main.playOnAwake = false;
            main.duration = .1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(minLife, maxLife);
            main.startSpeed = new ParticleSystem.MinMaxCurve(minSpeed*.7f, maxSpeed*.72f);
            main.startSize = new ParticleSystem.MinMaxCurve(size, size*1.7f);
            main.startColor = new ParticleSystem.MinMaxGradient(color, new Color(color.r, color.g, color.b, 0.2f));
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = count;

            var emission = system.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = .11f;
            shape.scale = new Vector3(1f,.65f,.01f);
            var fade = system.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
                new[]{new GradientAlphaKey(.96f,0),new GradientAlphaKey(.75f,.35f),new GradientAlphaKey(0,1)});
            fade.color = gradient;

            var sizeOverLifetime = system.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f,
                new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f)));

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = motes;
            system.Play();
            renderer.sortingOrder = 5;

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
            renderer.sortingOrder = 5;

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
