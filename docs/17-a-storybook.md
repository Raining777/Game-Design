# Passing Light menu and transitions

A-role integration on Unity 2022.3.62f1. Play from MainMenu. The scene and prefab files are unchanged. Enter Play mode to see the runtime presentation.

## Art and type

- The current menu, four story plates, chapter screens and finale use historical paintings. See [Story art credits](Story-Art-Credits.md) for authors, links, exact filenames, source checksums and public-domain markings.
- The ImageGen illustrations used in the 2026-12-16 preview were retired. Retain that historical disclosure. The UI code and design remain AI-assisted.
- Marcellus Regular by Brian J. Bonislawsky DBA Astigmatic, distributed under the SIL Open Font License 1.1. The font and OFL.txt are from https://github.com/google/fonts/tree/main/ofl/marcellus.
- The loading animation uses the existing PassingLight seed sprite. It runs in unscaled time and stays visible until scene activation.

## Checks

Run PassingLight.Editor.Level01SmokeTest.RunJourney without -quit. The test drives menu actions, checks the four illustrations and follows all chapters using simulated travel. For manual QA try arrow keys and Enter, mouse hover and click, Esc from the story and controls, Skip Story, Next, replay and return to menu. Confirm sound, performance and traversal separately on the target machine.
