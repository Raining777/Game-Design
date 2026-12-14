using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PassingLight
{
    public sealed class SmokeDriver : MonoBehaviour
    {
        public bool autoExitPlayMode;
        public bool ExitEditorWhenDone;
        public bool Finished { get; private set; }
        public int Failures => failures;
        public string FailureSummary => string.Join(" | ", failuresList.ToArray());
        int step;
        float sinceAction;
        int passes;
        int failures;
        readonly List<string> failuresList = new List<string>();

        PassingLightGame flow;
        LevelSessionAdapter adapter;
        LevelProgress progress;
        PlayerLight playerLight;
        PlayerRespawn respawn;
        Transform player;
        VineBridge bridge;

        void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
            if (player != null)
            {
                playerLight = player.GetComponent<PlayerLight>();
                respawn = player.GetComponent<PlayerRespawn>();
            }
            progress = LevelProgress.Current;
            flow = PassingLightGame.Active;
            adapter = flow != null ? flow.levelAdapter as LevelSessionAdapter : null;
            foreach (var candidate in Object.FindObjectsOfType<VineBridge>())
                if (candidate.name.StartsWith("VineBridge_1")) bridge=candidate;
            Debug.Log("SMOKE_START: Level01 smoke test begins.");
        }

        void Update()
        {
            sinceAction += Time.unscaledDeltaTime;
            if (sinceAction < 0.25f) return; // let the scene settle

            switch (step)
            {
                case 0: Check("player exists", player != null); break;
                case 1: Check("PlayerLight on player", playerLight != null); break;
                case 2: Check("LevelProgress in scene", progress != null); break;
                case 3: Check("flow controller active", flow != null); break;
                case 4: Check("level adapter assigned", adapter != null); break;
                case 5: Check("EventSystem exists", EventSystem.current != null); break;
                case 6: Check("title card shows first", flow.Current == PassingLightGame.View.Title); break;
                case 7: Check("input locked during title", player.GetComponent<PlayerController>().enabled == false); break;
                case 8: flow.EnterPlay(); step++; sinceAction = 0; break;
                case 9: Check("playing after EnterPlay", flow.Current == PassingLightGame.View.Playing); break;
                case 10: Check("input unlocked while playing", player.GetComponent<PlayerController>().enabled); break;
                case 11: Check("HUD seed count starts 0 / 3", flow.ui.seedText.text == "0 / 3"); break;
                case 12: Check("objective line shown", !string.IsNullOrEmpty(flow.ui.objectiveText.text)); break;
                case 13: progress.CollectSeed(); step++; sinceAction = 0; break;
                case 14: Check("HUD shows 1 / 3 after collect", flow.ui.seedText.text == "1 / 3"); break;
                case 15: progress.CollectSeed(); progress.CollectSeed(); step++; sinceAction = 0; break;
                case 16: Check("HUD shows 3 / 3", flow.ui.seedText.text == "3 / 3"); break;
                case 17: Check("objective announces open gate", flow.ui.objectiveText.text.Contains("opened")); break;
                case 18: player.position = new Vector3(9.45f, 0.55f, 0f); step++; sinceAction = 0; break; // stand by bridge 1
                case 19: Check("prompt appears near sleeping bridge", flow.ui.context.activeSelf); break;
                case 20: Check("prompt offers to share light", flow.ui.contextVerb.text.Contains("Share your light")); break;
                case 21: bridge.Wake(); step++; sinceAction = 0; break; // light arrives
                case 22: Check("HUD light owner = vine bridge", flow.ui.lightText.text.Contains("vine bridge")); break;
                case 23: bridge.Sleep(); step++; sinceAction = 0; break; // light taken back
                case 24: Check("HUD light owner back with player", flow.ui.lightText.text.Contains("with you")); break;
                case 25: flow.Pause(); step++; sinceAction = 0; break;
                case 26: Check("pause stops time", Time.timeScale == 0f); break;
                case 27: Check("input locked while paused", player.GetComponent<PlayerController>().enabled == false); break;
                case 28: flow.Resume(); step++; sinceAction = 0; break;
                case 29: Check("resume restores time", Time.timeScale == 1f); break;
                case 30: HazardEvents.HitPlayer(gameObject); step++; sinceAction = 0; break; // fall into pit
                case 31: // wait for the recovery presentation to finish (fade in/out ~0.7s)
                    if (flow.Current == PassingLightGame.View.Playing)
                    {
                        Check("recovery presentation runs", true);
                    }
                    else if (flow.Current == PassingLightGame.View.Restoring && sinceAction < 4f)
                    {
                        return; // still fading; keep waiting
                    }
                    else
                    {
                        Check("recovery presentation runs", false);
                    }
                    break;
                case 32: Check("seeds survive recovery", progress.SeedCount == 3); break;
                case 33: progress.ReachExit(); step++; sinceAction = 0; break;
                case 34: Check("complete screen on open gate", flow.Current == PassingLightGame.View.Complete); break;
                case 35: flow.AskRestart(); step++; sinceAction = 0; break; // opens the confirm dialog
                case 36: Check("restart asks for confirmation", flow.Current == PassingLightGame.View.Confirm); break;
                case 37: flow.Accept(); step++; sinceAction = 0; break;
                case 38: Check("restart returns to title", flow.Current == PassingLightGame.View.Title); break;
                case 39: Check("restart clears seeds", progress.SeedCount == 0); break;
                case 40: Check("light back with player after restart", flow.ui.lightText.text.Contains("with you")); break;
                default:
                    Debug.Log("SMOKE_RESULT: passes=" + passes + " failures=" + failures +
                              (failuresList.Count > 0 ? " FAILED: " + string.Join(" | ", failuresList.ToArray()) : " ALL PASSED"));
                    StartCoroutine(Finish());
                    enabled = false;
                    break;
            }
        }

        void Check(string label, bool condition)
        {
            if (condition) { passes++; Debug.Log("SMOKE_PASS: " + label); }
            else { failures++; failuresList.Add(label); Debug.LogWarning("SMOKE_FAIL: " + label); }
            step++;
        }

        IEnumerator Finish()
        {
            yield return null;
            Finished = true;
            if (autoExitPlayMode || ExitEditorWhenDone)
            {
                yield return new WaitForSecondsRealtime(0.5f);
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
                if (ExitEditorWhenDone)
                {
                    UnityEditor.EditorApplication.Exit(failures == 0 ? 0 : 1);
                }
#endif
            }
        }
    }
}
