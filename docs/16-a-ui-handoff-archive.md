> Archived December 2 UI prototype. See [current integration guide](16-a-journey-integration.md) for the playable project.

# A01 / A02 - English UI and flow handoff

This branch contains A's UI and presentation flow for internal team review.
Use Unity **2022.3.62f1**, 2D Built-In, and the existing Input Manager.
The story, title and UI wording follow the team's current story discussion draft;
they remain editable proposals until the team confirms them.

## Scope and review status

- A01: English menu, controls, prologue, chapter title, pause, confirmations,
  retry presentation, completion and scene-loading flow.
- A02: HUD rendering for seed count, light owner, interaction prompts and notices.
- `Sandbox_A` contains a **UI-only sample state source** for review. It has no
  player movement, physics, collection, plant interaction or level geometry.
- The production menu targets `Level01`. The level UI prefab targets `Level02`
  after completion by default; D configures the next scene for each level.
- B/C's authoritative adapter and D's formal level integration remain pending.
  A01/A02 are not marked complete on the shared task board: independent review,
  merge and main-branch integration still have to happen.

No B/C/D/E systems are replaced. `Level01`, `Level02`, `Level03`, the other four
Sandboxes, `Player`, `Interaction`, `Art`, `Animation`, `Audio`, `Packages`, and
`ProjectSettings` are excluded from this change. No standalone build, ZIP,
unitypackage, Library, IDE file or previous valley playtest is part of the PR.

## Open and inspect

1. Check out `a/ui-english` and open the repository's `Game` folder in Unity f1.
2. Open `Assets/Scenes/Sandbox/Sandbox_A.unity` and press Play.
3. Use **Begin Journey**, **Next** / **Skip Story**, then **Enter the Valley**.
   This preview stays in Sandbox_A; it shows HUD over a plain review background.
4. Open **Passing Light > UI > Review Controls**. Publish sample seed counts,
   light ownership, a prompt, notice, recovery or exit request from that window.
   Set three seeds before sending the exit request.
5. Use the in-game pause button or Esc. Check Continue, cancel/confirm Restart,
   Return to Checkpoint, and Main Menu. A canceled action preserves sample state.
6. Inspect `Assets/Scenes/MainMenu.unity` separately. Its Begin Journey loads the
   team's actual `Level01`, which is still an empty base scene on this main.
   A playable formal first level is not supplied by this UI branch.

The real UI layout is serialized and editable at:

- `Assets/Prefabs/UI/PassingLight/PassingLightUI.prefab`
- `Assets/Prefabs/UI/PassingLight/PassingLightLevelUI.prefab`

The Canvas uses a 1280 x 720 reference and Scale With Screen Size. All displayed
game text is English. Button focus supports keyboard navigation. The scene and
original scene `.meta` GUIDs are preserved.

## Connect B/C/D's real level

1. Arrange the formal scene handoff with D before saving changes to a Level scene.
2. Place **PassingLightLevelUI.prefab** in that level. Use one EventSystem with
   StandaloneInputModule; keep exactly one active Camera AudioListener.
3. B/C implement `PassingLight.ILevelSession` on a MonoBehaviour adapter. Assign
   that component to **A Level UI and Flow > Level Adapter**. Do not add
   `UIReviewSession` to a real level and do not maintain a second HUD seed counter.
4. Leave **Is Menu** and **Preview In Place** off in a real level. Set **Next Scene**
   to the following level; leave it empty on the last level to show the end UI.
   The first-chapter copy can be replaced for later chapters during that handoff.
5. Keep the team's existing Build Settings. This branch does not change them.

The adapter contract is:

| Member | Responsibility |
| --- | --- |
| `Snapshot` | Publish seedCount, lightOwner, interaction, checkpoint and canExit. Use `Player` for light carried by the player. |
| `Changed` | Notify UI after authoritative state changes, including reset/recovery. |
| `Notice` | Request an English transient notice. |
| `RecoveryRequested` | Request the recovery presentation while playing. |
| `ExitReached` | Request completion; UI checks canExit. Gameplay should publish the final snapshot first. |
| `SetInputLocked(bool)` | Block player movement and interaction while menus or overlays are active. |
| `RestoreCheckpoint()` | Perform B/C's agreed recovery rule, then publish the resulting snapshot. UI only handles the fade and request. |
| `RestartLevel()` | Perform the real level reset and publish zeroed/reset progress. |

Pause sets `Time.timeScale` to zero and locks the adapter. Unscaled timers keep
UI confirmations and fades responsive. On scene teardown, normal time is restored.
The production adapter must implement the actual gameplay consequences.

## Ownership and files

Occupancy confirmation:
[A01/A02 registration](https://github.com/Raining777/Game-Design/issues/1#issuecomment-7339369971).
The branch is based on main `ba467161bf472619fd469a199c1c2e93412f6da4`.

Only `MainMenu.unity` and `Sandbox_A.unity` change among existing tracked files.
New files are scoped to A's `Scripts/UI/PassingLight`, `Scripts/Flow/PassingLight`,
`Prefabs/UI/PassingLight`, `UI/PassingLight`, their required parent `.meta` files,
and this handoff. The six UI PNGs are panel, button, menu fade, menu illustration,
seed icon and light icon. No external font is redistributed; the prefab uses
Unity's built-in LegacyRuntime font. There are no game-world sprites or sounds.

The UI rebuild command warns before overwriting A's two scenes and two prefabs.
It does not edit formal Level scenes, packages or project settings.

## Validation

Actual local validation on 2026-12-02, Unity 2022.3.62f1 on macOS:

- Original team Packages and ProjectSettings were retained. A fresh import and
  scene generation completed successfully with the team's dependencies.
- **30 Play Mode checks passed**, with no runtime errors in the UI check run:
  menu/controls, quit and cancel, English prologue and skip, title-to-HUD,
  externally published seed/light/prompt/notice state, pause/input lock, canceled
  restart, continue, unmet exit conditions, checkpoint request/fade, recovery
  event/fade, eligible completion, chapter-end preview, replay and menu return.
- All serialized UI text was checked as English ASCII. Sandbox_A was checked to
  contain no Rigidbody2D player or Collider2D gameplay objects.
- An incremental Editor launch hit pre-existing Rider/Visual Studio package
  `UnityEditor.TestTools` reference errors. Rebuilding the local Library allowed
  the same unchanged team manifest to compile and the 30 checks to pass. No
  package edits or Library files are included in this PR.
- The one-off automation harness and full machine logs remain local. They are
  excluded from the UI branch. Review Controls remains available for teammates.

These checks exercise UI against explicit sample adapter events. They do not
validate B/C gameplay, a playable formal level, another teammate's computer,
Windows, WebGL, independent review, merge or main-branch integration.

## Review and contribution records

B should check menu/pause/retry behavior; C should check the adapter and HUD state
contract. The specific reviewer account and their actual results must be supplied
by those teammates. Keep the files occupied until review, merge and main testing
are recorded. No teammate approvals or personal contribution records are claimed.

This implementation was produced with coding-agent assistance for internal review.
The repository records that AI-generated materials must not be submitted as
assessed work. Follow the course rules for final work; do not describe these
generated files or automated checks as work independently authored/tested by a
human teammate.

