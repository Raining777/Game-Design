using System;
using UnityEngine;

// The door flower at the end of a level: closed until every seed is collected.
// Entering it always reports to LevelProgress; A's UI decides between "complete" and "find more seeds".
[RequireComponent(typeof(Collider2D))]
public class ExitFlower : MonoBehaviour
{
    [Header("Placeholder colours (E will replace these with final art)")]
    [SerializeField] private Color closedColor = new Color(0.55f, 0.2f, 0.3f);
    [SerializeField] private Color openColor = new Color(1f, 0.6f, 0.9f);
    [SerializeField] private SpriteRenderer visual;

    public bool IsOpen { get; private set; }

    // E hooks the opening animation and sound here
    public event Action<ExitFlower> Opened;

    private LevelProgress progress;

    private void Awake()
    {
        if (visual == null) visual = GetComponentInChildren<SpriteRenderer>();
        GetComponent<Collider2D>().isTrigger = true;
    }

    // Subscribed in Start (not OnEnable) so LevelProgress.Current is already set in its Awake
    private void Start()
    {
        progress = LevelProgress.Current;
        if (progress == null)
        {
            Debug.LogWarning("ExitFlower needs a LevelProgress in the scene.", this);
            return;
        }
        progress.SeedCountChanged += OnSeedCountChanged;
        SetOpen(progress.CanExit, false);
    }

    private void OnDestroy()
    {
        if (progress != null) progress.SeedCountChanged -= OnSeedCountChanged;
    }

    private void OnSeedCountChanged(int current, int required)
    {
        SetOpen(current >= required, true);
    }

    private void SetOpen(bool open, bool notify)
    {
        bool wasOpen = IsOpen;
        IsOpen = open;
        if (visual != null) visual.color = open ? openColor : closedColor;
        if (notify && open && !wasOpen) Opened?.Invoke(this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (progress == null || !other.CompareTag("Player")) return;
        progress.ReachExit();
    }
}