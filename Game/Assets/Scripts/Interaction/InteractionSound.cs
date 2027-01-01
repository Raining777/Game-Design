using UnityEngine;
using UnityEngine.SceneManagement;

// Sounds for the light and the plants. Made by itself in every scene that has a player; nothing to place.
// Clips are in Resources/InteractionSound. To change a sound, replace the file and keep its name.
public class InteractionSound : MonoBehaviour
{
    private const float HearDistance = 16f; // Tiles; objects further away are silent
    private const float SettleTime = 0.5f;  // Silent after loading and after a checkpoint, while objects reset

    private AudioSource source;
    private AudioClip give, take, wake, refuse, bounce, checkpoint;
    private PlayerLight playerLight;
    private PlayerRespawn respawn;
    private LightReceiver[] receivers;
    private int lastLight;
    private int lastRecovery;
    private float quietUntil;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Begin()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (FindObjectOfType<PlayerLight>() != null && FindObjectOfType<InteractionSound>() == null)
            new GameObject("Interaction Sound").AddComponent<InteractionSound>();
    }

    private void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        give = Load("Give");
        take = Load("Take");
        wake = Load("Wake");
        refuse = Load("Refuse");
        bounce = Load("Bounce");
        checkpoint = Load("Checkpoint");

        playerLight = FindObjectOfType<PlayerLight>();
        respawn = playerLight.GetComponent<PlayerRespawn>();
        lastLight = playerLight.MaxLight;
        if (respawn != null) lastRecovery = respawn.RecoveryCount;
        quietUntil = Time.time + SettleTime;

        playerLight.LightCountChanged += OnLightCount;
        receivers = FindObjectsOfType<LightReceiver>(true);
        foreach (LightReceiver r in receivers)
        {
            r.Woke += OnWoke;
            r.LightRefused += OnRefused;
            BounceFlower flower = r as BounceFlower;
            if (flower != null) flower.Bounced += OnBounced;
        }
    }

    private void OnDestroy()
    {
        if (playerLight != null) playerLight.LightCountChanged -= OnLightCount;
        if (receivers == null) return;
        foreach (LightReceiver r in receivers)
        {
            if (r == null) continue;
            r.Woke -= OnWoke;
            r.LightRefused -= OnRefused;
            BounceFlower flower = r as BounceFlower;
            if (flower != null) flower.Bounced -= OnBounced;
        }
    }

    private static AudioClip Load(string name) { return Resources.Load<AudioClip>("InteractionSound/" + name); }

    private void LateUpdate()
    {
        if (respawn == null || respawn.RecoveryCount == lastRecovery) return;
        lastRecovery = respawn.RecoveryCount;
        quietUntil = 0f;
        Play(checkpoint, 0.3f);
        quietUntil = Time.time + SettleTime;
    }

    private void OnLightCount(int now, int max)
    {
        // At a checkpoint the light is reset, not taken back by hand
        bool reset = respawn != null && respawn.RecoveryCount != lastRecovery;
        if (!reset)
        {
            if (now < lastLight) Play(give, 0.28f);
            else if (now > lastLight) Play(take, 0.28f);
        }
        lastLight = now;
    }

    private void OnWoke(LightReceiver r)
    {
        // Plants that wake by touch already have the bounce sound
        if (r.UsesPlayerLight && Near(r)) Play(wake, 0.3f);
    }

    private void OnRefused(LightReceiver r) { Play(refuse, 0.45f); }

    private void OnBounced(BounceFlower flower) { Play(bounce, 0.3f); }

    private bool Near(LightReceiver r)
    {
        return playerLight != null && Vector2.Distance(r.LightPoint, playerLight.transform.position) < HearDistance;
    }

    private void Play(AudioClip clip, float volume)
    {
        if (clip == null || Time.timeScale == 0f || Time.time < quietUntil) return;
        source.pitch = Random.Range(0.97f, 1.03f); // Never exactly the same twice
        source.PlayOneShot(clip, volume);
        Played?.Invoke(clip.name);
    }

    // For tests: the name of every sound that is played
    public static event System.Action<string> Played;
}
