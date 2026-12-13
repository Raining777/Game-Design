using System.Collections;
using UnityEngine;

namespace PassingLight
{
    /// <summary>
    /// A's decoration-only wayfinding wisp: a small firefly light that appears
    /// when the player has made no forward progress for a while, and drifts
    /// toward the next goal before fading. Also appears briefly after the
    /// player reaches the locked flower gate and turns back. Pure guidance;
    /// it never touches gameplay and hides the moment the player moves on.
    /// </summary>
    public sealed class WispGuide : MonoBehaviour
    {
        [Tooltip("Goal waypoints in world space, in level order.")]
        public Vector3[] waypoints = new Vector3[0];
        public float idleSeconds = 8f;
        public float moveSpeed = 3.5f;
        public SpriteRenderer sprite;
        public Transform player;

        private float idleTimer;
        private float lastProgressX;
        private int nextWaypoint;
        private bool guiding;
        private bool waitingAtGoal;
        private float waitTimer;
        private float timeOffset;

        private void Awake()
        {
            if (sprite == null) sprite = GetComponent<SpriteRenderer>();
            if (player == null)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null) player = playerObject.transform;
            }
            timeOffset = Random.value * 10f;
            if (sprite != null) sprite.enabled = false;
        }

        private void Start()
        {
            if (player != null) lastProgressX = player.position.x;
            LevelProgress progress = LevelProgress.Current;
            if (progress != null) progress.ExitReached += OnExitReached;
        }

        private void OnDestroy()
        {
            LevelProgress progress = LevelProgress.Current;
            if (progress != null) progress.ExitReached -= OnExitReached;
        }

        private void OnExitReached()
        {
            LevelProgress progress = LevelProgress.Current;
            if (progress != null && !progress.CanExit && !guiding)
            {
                BeginGuiding(); // The locked gate sent the player back: show the way.
            }
        }

        private void Update()
        {
            if (player == null || waypoints == null || waypoints.Length == 0) return;

            // The long cave doubles back underneath the forest.
            if (player.position.y < -3f && player.position.x > 65f && waypoints.Length == 14)
            {
                float y=player.position.y, x=player.position.x;
                nextWaypoint = x>97f ? 12 : x>89f ? 11 : y>-8f && x>76f && x<87f ? 9 : 10;
            }
            if (!guiding)
            {
                // Track forward progress (only forward counts as progress).
                float x = player.position.x;
                if (x > lastProgressX + 0.5f)
                {
                    lastProgressX = x;
                    idleTimer = 0f;
                    // The player passes waypoints by walking past them.
                    while (player.position.y >= -3f && nextWaypoint < waypoints.Length && x > waypoints[nextWaypoint].x + 0.5f)
                    {
                        nextWaypoint++;
                    }
                }
                else
                {
                    idleTimer += Time.deltaTime;
                    if (idleTimer >= idleSeconds) BeginGuiding();
                }
                return;
            }

            // Guiding: drift toward the next waypoint, wait there a moment, then hide.
            if (waitingAtGoal)
            {
                waitTimer -= Time.deltaTime;
                if (waitTimer <= 0f) StopGuiding();
                Pulse();
                return;
            }

            if (nextWaypoint >= waypoints.Length) { StopGuiding(); return; }
            Vector3 target = waypoints[nextWaypoint];
            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, target) < 0.15f)
            {
                waitingAtGoal = true;
                waitTimer = 2.5f;
            }

            // The player started moving: politely leave.
            if (player.position.x > lastProgressX + 1.2f)
            {
                lastProgressX = player.position.x;
                StopGuiding();
            }
            Pulse();
        }

        private void BeginGuiding()
        {
            if (nextWaypoint >= waypoints.Length) return;
            guiding = true;
            waitingAtGoal = false;
            if (player != null)
            {
                transform.position = player.position + Vector3.up * 1.4f;
            }
            if (sprite != null) sprite.enabled = true;
        }

        private void StopGuiding()
        {
            guiding = false;
            waitingAtGoal = false;
            idleTimer = 0f;
            if (player != null) lastProgressX = player.position.x;
            if (sprite != null) sprite.enabled = false;
        }

        private void Pulse()
        {
            if (sprite == null) return;
            float pulse = 0.5f + 0.5f * Mathf.Sin((Time.time + timeOffset) * 4f);
            Color c = sprite.color;
            sprite.color = new Color(c.r, c.g, c.b, 0.35f + 0.45f * pulse);
        }
    }
}
