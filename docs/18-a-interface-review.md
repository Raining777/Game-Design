# A · Interface and ending review

Internal preview based on 98db13b, Unity 2022.3.62f1, uGUI. All layout changes are runtime changes. Scene files, character animation, physics, interactions and level art stay with their owners.

## Review and action

| Observation | Change | How to check |
| --- | --- | --- |
| Paper panels covered the world and competed with the illustrated menu. | Retain the Marcellus typeface, gold focus ornament, ivory text and deep green shading across the pause, confirmation and reward pages. | Compare Pause, Return to Checkpoint and chapter completion. |
| The HUD repeated the action key, even for informational messages. | Show E once for actions and hide it when no action is available. Separate temporary notices from nearby actions. | Approach a receiver with and without light. |
| The chapter veil could interrupt the timed title transition. | Remove the full-screen raycast target. Only hovering an actual control holds the timer. | Leave the pointer away from buttons, then repeat with auto-advance off. |
| The final interaction immediately opened a summary. | Show nine seeds converging, the reef, daylight, a luminous bud and a short underwater coda before the result. | Wait about 20 seconds, or select Skip or press Esc. Check the real tally and replay. |
| No player controls for audio, text timing or frame-rate visibility. | Settings is available from the menu and pause screen. Total volume uses AudioListener. The optional meter averages unscaled frames over half a second. | Adjust with mouse or arrow keys. Leave the page and check the saved options after a scene change. |

## Scope and credits

The ending uses illustrated plates, scripted light and seed motion, and crossfades in the existing ChapterEnd view. It does not change Level03 or introduce a new gameplay scene. The coda is an illustration, not a fourth chapter. No music tracks were supplied. Independent music and effects mixing requires the audio assets and routing from E.

The 2026-12-16 preview used an ImageGen image named Bud.png. That image has been removed. The current Bud.jpg is a painting by Martin Johnson Heade. See [the current art credits](Story-Art-Credits.md). The code and design are AI-assisted. See docs/17-a-storybook.md for existing art and font credits. This is a development preview. Check the course restrictions before using any generated material for assessment.
