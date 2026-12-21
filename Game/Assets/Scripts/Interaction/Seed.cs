using System;
using System.Collections;
using UnityEngine;

// A seed: collected when the player touches it, then hidden until a full level restart.
[RequireComponent(typeof(Collider2D))]
public class Seed : MonoBehaviour
{
    [Header("Idle float")]
    [SerializeField] private float floatAmount = 0.12f; // Up-and-down distance (tiles)
    [SerializeField] private float floatSpeed = 2f;
    [SerializeField] private float pulseAmount = 0.06f; // Gentle "breathing" in size

    [Header("Collect animation")]
    [SerializeField] private float collectDuration = 0.25f;
    [SerializeField] private float collectRise = 0.6f;  // How far it flies up while disappearing

    [Tooltip("E's Animator. Left empty, it is found on this object or its children automatically.")]
    [SerializeField] private Animator animator;

    // E hooks the pickup sound and particles here.
    public event Action<Seed> Collected;

    private Collider2D seedCollider;
    private Vector3 startPosition;
    private Vector3 baseScale;
    private float timeOffset;
    private bool collected;

    private void Awake()
    {
        seedCollider = GetComponent<Collider2D>();
        seedCollider.isTrigger = true; // The player passes through seeds
        startPosition = transform.position;
        baseScale = transform.localScale;
        timeOffset = UnityEngine.Random.Range(0f, 10f); // So seeds next to each other do not move in step
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (collected) return;
        float t = Time.time + timeOffset;
        transform.position = startPosition + Vector3.up * (Mathf.Sin(t * floatSpeed) * floatAmount);
        transform.localScale = baseScale * (1f + Mathf.Sin(t * floatSpeed * 1.5f) * pulseAmount);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player")) return;

        if (LevelProgress.Current == null)
        {
            Debug.LogWarning("Seed collected but there is no LevelProgress in this scene.", this);
            return;
        }

        collected = true;
        seedCollider.enabled = false;
        Collected?.Invoke(this);
        AnimatorParams.SetTrigger(animator, AnimatorParams.Collect);
        LevelProgress.Current.CollectSeed();
        StartCoroutine(CollectAnimation());
    }

    public bool Taken => collected;
    public void RestoreCollected()
    {
        if (collected) return;
        collected = true;
        seedCollider.enabled = false;
        gameObject.SetActive(false);
        LevelProgress.Current.CollectSeed();
    }

    private IEnumerator CollectAnimation()
    {
        Vector3 from = transform.position;
        float timer = 0f;
        while (timer < collectDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / collectDuration);
            transform.position = from + Vector3.up * (collectRise * t);
            transform.localScale = baseScale * (1f + 0.4f * Mathf.Sin(t * Mathf.PI) - t); // Quick puff, then gone
            yield return null;
        }
        gameObject.SetActive(false);
    }

    public void ResetSeed()
    {
        StopAllCoroutines();
        collected = false;
        transform.position = startPosition;
        transform.localScale = baseScale;
        seedCollider.enabled = true;
        gameObject.SetActive(true);
    }
}
