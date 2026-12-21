using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace PassingLight
{
    /// <summary>
    /// A's authoritative ILevelSession adapter for the real game.
    /// Connects B/C gameplay state (PlayerLight, LevelProgress, LightReceiver,
    /// PlayerRespawn, HazardEvents) to A's UI flow without modifying B/C files.
    ///
    /// Place on the same GameObject as PassingLightGame and assign it to
    /// "Level Adapter". One per level scene.
    ///
    /// All hint copy follows the team's teaching design: prompts appear only
    /// where a mechanic is usable, toasts carry one idea each, and failure is
    /// always phrased as "you wake at the checkpoint".
    /// </summary>
    [DefaultExecutionOrder(-90)] // After PassingLightGame.Awake (-100), before gameplay
    public sealed class LevelSessionAdapter : MonoBehaviour, ILevelSession
    {
        [Header("References (auto-found when empty)")]
        [SerializeField] private PlayerController playerController;
        [SerializeField] private PlayerLight playerLight;
        [SerializeField] private PlayerRespawn playerRespawn;
        [SerializeField] private Transform player;

        [Header("Teaching hints (A)")]
        [Tooltip("Distance in world units used to detect nearby interactables for the E prompt. Keep in sync with PlayerLight's Interact Range (1.5).")]
        [SerializeField] private float promptRange = 1.5f;
        [SerializeField] private float promptRefreshSeconds = 0.1f;
        [Tooltip("How close the player must be to the door flower to see its prompt.")]
        [SerializeField] private float gatePromptRange = 2.2f;

        private LevelSnapshot state;
        public LevelSnapshot Snapshot => state;

        public event Action<LevelSnapshot> Changed;
        public event Action<string> Notice;
        public event Action RecoveryRequested;
        public event Action ExitReached;

        private readonly List<LightReceiver> receivers = new List<LightReceiver>();
        private LightReceiver awakeReceiver;      // The object currently holding the light (if any)
        private string checkpointName = "Entrance";
        private int requiredSeeds = 3;
        private int chapter;
        private float promptTimer;
        private string currentPrompt = "";
        private string lightOwner = "Player";
        private readonly HashSet<string> onceHints = new HashSet<string>();
        private bool inputLocked;
        private Vector3 spawnPosition;
        private ExitFlower exitFlower;
        private float doorLockedToastCooldown;

        // ------------------------------------------------------------------
        // Lifecycle
        // ------------------------------------------------------------------

        private void Awake()
        {
            chapter = PassingLightGame.ChapterOf(gameObject.scene.name);
            FindReferences();
            if (player != null) spawnPosition = player.position;

            state = new LevelSnapshot
            {
                seedCount = 0,
                lightOwner = "Player",
                interaction = "",
                checkpoint = checkpointName,
                objective = ObjectiveFor(0),
                canExit = false,
            };
        }

        private void Start()
        {
            // LevelProgress.Current is set in its own Awake; subscribe after that.
            LevelProgress progress = LevelProgress.Current;
            if (progress != null)
            {
                progress.SeedCountChanged += OnSeedCountChanged;
                progress.ExitReached += OnExitReached;
                SyncFromProgress(progress);
            }
            else
            {
                Debug.LogWarning("LevelSessionAdapter: no LevelProgress found in this scene.", this);
            }

            if (playerLight != null)
            {
                playerLight.LightCountChanged += OnLightCountChanged;
            }

            receivers.Clear();
            receivers.AddRange(FindObjectsOfType<LightReceiver>());
            foreach (LightReceiver receiver in receivers)
            {
                receiver.Woke += OnReceiverWoke;
                receiver.Slept += OnReceiverSlept;
                receiver.LightRefused += OnReceiverRefused;
            }

            foreach (BounceFlower flower in FindObjectsOfType<BounceFlower>())
            {
                flower.Bounced += OnBounced;
            }

            exitFlower = FindObjectOfType<ExitFlower>();

            HazardEvents.PlayerHit += OnPlayerHit;
            CheckpointNotifier.Activated += OnCheckpointActivated;

            Publish();
        }

        private void OnDestroy()
        {
            LevelProgress progress = LevelProgress.Current;
            if (progress != null)
            {
                progress.SeedCountChanged -= OnSeedCountChanged;
                progress.ExitReached -= OnExitReached;
            }
            if (playerLight != null) playerLight.LightCountChanged -= OnLightCountChanged;

            foreach (LightReceiver receiver in receivers)
            {
                if (receiver == null) continue;
                receiver.Woke -= OnReceiverWoke;
                receiver.Slept -= OnReceiverSlept;
                receiver.LightRefused -= OnReceiverRefused;
            }
            foreach (BounceFlower flower in FindObjectsOfType<BounceFlower>())
            {
                if (flower == null) continue;
                flower.Bounced -= OnBounced;
            }

            HazardEvents.PlayerHit -= OnPlayerHit;
            CheckpointNotifier.Activated -= OnCheckpointActivated;
        }

        private void Update()
        {
            if (doorLockedToastCooldown > 0f) doorLockedToastCooldown -= Time.deltaTime;

            // Cheap periodic scan for the E interaction prompt. Mirrors the range
            // PlayerLight uses to find targets, so the prompt appears exactly when
            // E would do something.
            promptTimer -= Time.deltaTime;
            if (promptTimer > 0f) return;
            promptTimer = promptRefreshSeconds;
            RefreshPrompt();
        }

        private void FindReferences()
        {
            if (player == null)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null) player = playerObject.transform;
            }
            if (player != null)
            {
                if (playerController == null) playerController = player.GetComponent<PlayerController>();
                if (playerLight == null) playerLight = player.GetComponent<PlayerLight>();
                if (playerRespawn == null) playerRespawn = player.GetComponent<PlayerRespawn>();
            }
        }

        // ------------------------------------------------------------------
        // ILevelSession
        // ------------------------------------------------------------------

        public void SetInputLocked(bool locked)
        {
            inputLocked = locked;
            if (playerController == null && playerLight == null) return;

            FindReferences();
            if (playerController != null) playerController.enabled = !locked;
            if (playerLight != null) playerLight.enabled = !locked;

            if (locked)
            {
                // Stop any residual motion so the player does not drift while menus are open.
                Rigidbody2D body = player != null ? player.GetComponent<Rigidbody2D>() : null;
                if (body != null) body.velocity = Vector2.zero;
                SetPrompt("");
            }
        }

        public void RestoreCheckpoint()
        {
            FindReferences();
            if (playerRespawn != null) playerRespawn.Respawn();
            // Respawn calls PlayerLight.ResetAllLight(), which publishes
            // LightCountChanged and updates the HUD through this adapter.
            Publish();
        }

        public void RestartLevel()
        {
            FindReferences();

            LevelProgress progress = LevelProgress.Current;
            if (progress != null) progress.RestartProgress(); // Seeds come back, count returns to zero

            if (playerLight != null) playerLight.ResetAllLight(); // All plants asleep, light with the player

            if (playerRespawn != null)
            {
                playerRespawn.respawnPoint = spawnPosition; // Next checkpoint is the start again
                playerRespawn.Respawn();
            }
            else if (player != null)
            {
                player.position = spawnPosition;
            }

            foreach (CheckpointNotifier checkpoint in FindObjectsOfType<CheckpointNotifier>())
            {
                checkpoint.ResetForRestart();
            }

            awakeReceiver = null;
            checkpointName = "Entrance";
            SetPrompt("");
            Publish();
        }

        // ------------------------------------------------------------------
        // Gameplay event handlers
        // ------------------------------------------------------------------

        private void OnLightCountChanged(int current, int max)
        {
            UpdateLightOwner(current);
            Publish();
        }

        private void OnReceiverWoke(LightReceiver receiver)
        {
            // Touch-lit flowers and jellyfish never borrow the player's light.
            if (!receiver.UsesPlayerLight) return;
            awakeReceiver = receiver;
            lightOwner = FriendlyName(receiver);
            Publish();
            // Wait for arrival so we know which object the player actually lit.
            if (chapter == 1 && !(receiver is WindChime) && receiver.CanTakeBack &&
                playerLight && playerLight.LightCount == 0 && onceHints.Add("first-give"))
                Notice?.Invoke("It wakes. Press E again to take your light back.");
        }

        private void OnReceiverSlept(LightReceiver receiver)
        {
            if (awakeReceiver != receiver) return;
            awakeReceiver = null;
            lightOwner = (playerLight != null && playerLight.LightCount > 0) ? "Player" : "flying";
            Publish();
        }

        private void OnReceiverRefused(LightReceiver receiver)
        {
            Notice?.Invoke("It cannot take the light yet.");
        }

        private void OnBounced(BounceFlower flower)
        {
            if (onceHints.Add("bounce"))
            {
                Notice?.Invoke("The flower tosses you skyward. Land on it again to bounce.");
            }
        }

        private void OnPlayerHit(GameObject source)
        {
            // Gentle failure: the UI fades out, B's respawn restores the player,
            // then the UI fades back in with a reassuring notice.
            RecoveryRequested?.Invoke();
        }

        private void OnCheckpointActivated(CheckpointNotifier checkpoint)
        {
            checkpointName = checkpoint.DisplayName;
            Publish();
            if (onceHints.Add("checkpoint:" + checkpointName))
            {
                bool first = checkpointName == "First glade";
                Notice?.Invoke(first
                    ? "A checkpoint. If you fall, you will wake here. R brings you back."
                    : "Another checkpoint. Your seeds are safe.");
            }
        }

        private void OnSeedCountChanged(int current, int required)
        {
            state.seedCount = current;
            state.canExit = current >= required;
            state.objective = ObjectiveFor(current);
            Publish();

            if(chapter>1)
            {
                if(current>0) Notice?.Invoke(ObjectiveFor(current));
                return;
            }
            switch (current)
            {
                case 1:
                    Notice?.Invoke("A seed! Two more will open the flower gate.");
                    break;
                case 2:
                    Notice?.Invoke("Another seed. One more will open the flower gate.");
                    break;
                default:
                    if (current >= required)
                    {
                        Notice?.Invoke("All three seeds. The flower gate opens ahead.");
                    }
                    break;
            }
        }

        private void OnExitReached()
        {
            Publish();
            if (state.canExit)
            {
                ExitReached?.Invoke();
            }
            else if (doorLockedToastCooldown <= 0f)
            {
                int missing = requiredSeeds - state.seedCount;
                string seedWord = missing == 1 ? "seed" : "seeds";
                Notice?.Invoke("The exit needs " + missing + " more " + seedWord + ".");
                doorLockedToastCooldown = 15f;
            }
        }

        private void SyncFromProgress(LevelProgress progress)
        {
            requiredSeeds = progress.RequiredSeeds;
            state.seedCount = progress.SeedCount;
            state.canExit = progress.CanExit;
            state.objective = ObjectiveFor(progress.SeedCount);
        }

        // ------------------------------------------------------------------
        // Prompt (E interaction hint)
        // ------------------------------------------------------------------

        private void RefreshPrompt()
        {
            if (inputLocked || player == null)
            {
                SetPrompt("");
                return;
            }

            // The light is flying: E presses are ignored for a moment.
            if (playerLight != null && playerLight.IsLightTravelling)
            {
                SetPrompt("The light is on its way…");
                return;
            }

            LightReceiver nearest = FindNearestReceiverInRange();
            if (nearest != null)
            {
                SetPrompt(BuildPrompt(nearest));
                return;
            }

            // Door flower prompt (not a light receiver; touch-only).
            if (exitFlower != null && NearExitFlower())
            {
                LevelProgress progress = LevelProgress.Current;
                int missing = requiredSeeds - (progress != null ? progress.SeedCount : 0);
                SetPrompt(progress != null && progress.CanExit
                    ? (chapter==2 ? "Wait for the clam to open. Step inside." : "The gate is open. Step inside.")
                    : "The exit needs " + missing + " more seed" + (missing == 1 ? "" : "s") + " to open.");
                return;
            }

            SetPrompt("");
        }

        private bool NearExitFlower()
        {
            if (exitFlower == null) return false;
            Collider2D collider = exitFlower.GetComponent<Collider2D>();
            if (collider == null) return false;
            Vector3 closest = collider.ClosestPoint(player.position);
            return Vector2.Distance(player.position, closest) <= gatePromptRange;
        }

        private LightReceiver FindNearestReceiverInRange()
        {
            Vector2 origin = player.position;
            Collider2D[] hits = Physics2D.OverlapCircleAll(origin, promptRange);

            LightReceiver nearest = null;
            float bestDistance = float.MaxValue;

            foreach (Collider2D hit in hits)
            {
                LightReceiver receiver = hit.GetComponentInParent<LightReceiver>();
                if (receiver == null || !receiver.UsesPlayerLight) continue; // Touch-activated objects are not E targets

                float distance = Vector2.Distance(origin, hit.ClosestPoint(origin));
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    nearest = receiver;
                }
            }
            return nearest;
        }

        private string BuildPrompt(LightReceiver receiver)
        {
            int light = playerLight != null ? playerLight.LightCount : 0;

            if (receiver is WindChime && receiver.IsAwake) return "";
            if (receiver is Anemone anemone && anemone.HeldPlayer)
                return light > 0 ? "E — Offer light to loosen the tentacles." : "Hold on — the tentacles will release you.";
            if(receiver is TreeHeart)
                return !receiver.CanReceiveLight ? "Find all three seeds first." :
                    light>0 ? "E — Give your light to the tree heart." : "Bring your light back to the heart.";
            if(!(receiver is VineBridge) || chapter!=1)
            {
                if(receiver.IsAwake) return receiver.CanTakeBack ? "E — Take back your light." : "The light will return on its own.";
                if(light<=0) return "Retrieve your light first.";
                if(!receiver.CanReceiveLight) return "It cannot take the light yet.";
                return "E — Share your light. Wake the "+FriendlyName(receiver)+".";
            }
            if (receiver.IsAwake)
            {
                if (!receiver.CanTakeBack) return "The light stays here.";

                // Standing ON the awake bridge: taking the light back would drop
                // the player into the pit. The prompt must warn about the
                // consequence, and a once-only toast teaches the safe way.
                if (StandingOnReceiver(receiver))
                {
                    if (onceHints.Add("on-bridge:" + FriendlyName(receiver)))
                    {
                        Notice?.Invoke("The bridge sleeps when you take your light — reach solid ground first.");
                    }
                    return "E — Take back your light (the bridge will sleep).";
                }

                return "E — Take back your light. The bridge will sleep.";
            }

            if (light <= 0)
            {
                return "Retrieve your light first.";
            }

            if (!receiver.CanReceiveLight)
            {
                return "It cannot take the light yet.";
            }

            if (onceHints.Add("first-give:" + FriendlyName(receiver)))
            {
                Notice?.Invoke("Press E to give your light and wake it.");
            }
            return "E — Share your light. The bridge will grow solid.";
        }

        private bool StandingOnReceiver(LightReceiver receiver)
        {
            if (player == null) return false;
            Collider2D solid = FindSolidCollider(receiver);
            if (solid == null) return false;

            Collider2D playerCollider = player.GetComponent<Collider2D>();
            float feetY = playerCollider != null ? playerCollider.bounds.min.y : player.position.y - 0.5f;

            Bounds b = solid.bounds;
            bool aboveX = player.position.x > b.min.x - 0.2f && player.position.x < b.max.x + 0.2f;
            bool nearTop = Mathf.Abs(feetY - b.max.y) < 0.35f;
            return aboveX && nearTop;
        }

        private Collider2D FindSolidCollider(LightReceiver receiver)
        {
            foreach (Collider2D collider in receiver.GetComponentsInChildren<Collider2D>())
            {
                if (!collider.isTrigger) return collider;
            }
            return null;
        }

        // ------------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------------

        private string ObjectiveFor(int seeds)
        {
            if(chapter==2) return seeds>=requiredSeeds ? "Approach the pearl clam on the right." : "Find three seeds in the reef.";
            if(chapter==3) return seeds>=requiredSeeds ? "Give your light to the tree heart." : "Climb the tree. Find three seeds.";
            if (seeds >= requiredSeeds) return "The gate flower has opened — head right!";
            if (seeds == requiredSeeds - 1) return "One more seed to wake the gate flower.";
            if (seeds == requiredSeeds - 2) return "Two more seeds to wake the gate flower.";
            return "Follow the stream. Find three seeds.";
        }

        private void UpdateLightOwner(int lightCount)
        {
            if (lightCount > 0)
            {
                lightOwner = "Player";
                awakeReceiver = null;
                return;
            }

            // No light in hand: it is either flying or sitting in an awake object.
            if (awakeReceiver != null)
            {
                lightOwner = FriendlyName(awakeReceiver);
            }
            else
            {
                lightOwner = "flying";
            }
        }

        private void SetPrompt(string prompt)
        {
            if (prompt == currentPrompt) return;
            currentPrompt = prompt;
            state.interaction = prompt;
            Publish();
        }

        // "VineBridge_1 (over Pit1, 9 wide)" -> "vine bridge"
        public static string FriendlyName(LightReceiver receiver)
        {
            return FriendlyName(receiver != null ? receiver.name : "");
        }

        public static string FriendlyName(string rawName)
        {
            if (string.IsNullOrEmpty(rawName)) return "the plant";

            // Strip scene instance suffixes: "VineBridge_1 (over Pit1, 9 wide)"
            int paren = rawName.IndexOf('(');
            string baseName = paren > 0 ? rawName.Substring(0, paren).Trim() : rawName;

            // Strip a trailing "_N" instance number: "VineBridge_1" -> "VineBridge"
            int underscore = baseName.LastIndexOf('_');
            if (underscore > 0 && underscore == baseName.Length - 2 && char.IsDigit(baseName[underscore + 1]))
            {
                baseName = baseName.Substring(0, underscore);
            }

            // "VineBridge" -> "vine bridge"
            StringBuilder builder = new StringBuilder(baseName.Length + 4);
            for (int i = 0; i < baseName.Length; i++)
            {
                char c = baseName[i];
                if (i > 0 && char.IsUpper(c) && !char.IsUpper(baseName[i - 1]))
                {
                    builder.Append(' ');
                }
                builder.Append(char.ToLowerInvariant(c));
            }
            return builder.ToString();
        }

        private void Publish()
        {
            state.lightOwner = lightOwner;
            state.checkpoint = checkpointName;
            Changed?.Invoke(state);
        }
    }
}
