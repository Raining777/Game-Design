# 3 Level Design

## 3.1 Design goals and difficulty curve

All three levels are built around one rule: the firefly carries a single light. Pressing E near a sleeping object gives the light to it and wakes it. Pressing E again takes the light back, and the object goes back to sleep. Because only one object can be awake at a time, every puzzle is about where to spend the light and when to take it back. Each level hides three seeds. The exit only opens when all three have been collected. Failing (falling into a pit or being knocked out of the route) returns the player to the last checkpoint. There are no lives and no game-over screen.

We wanted the three levels to feel different and also to build on each other. The direction changes from level to level: Level 1 is a horizontal walk through a forest valley, Level 2 is a horizontal walk along the sea floor, and Level 3 is a vertical climb inside the old tree. Each level introduces new objects but keeps the same light rule, so the player learns one idea and then meets it in harder combinations. We also changed which objects need the light. In all three levels, bounce flowers and jellyfish are "always awake" environment objects. The light is saved for the objects that carry the puzzle (wind chimes in Level 1; the crab, seaweed and anemone in Level 2; growing roots and bark doors in Level 3). This keeps the number of light decisions small and readable.

| Level | Theme | Layout and length (Unity units) | New mechanics | Mechanics combined | Hazards | Checkpoints | Difficulty |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 Vine Valley | Forest at dawn | Horizontal, start x = -5 to exit flower x = 119 | Give/take light, bounce flower, vine bridge, wind chime, dark cave | Light + wind chimes over a pit; light + cave vision | Pits (fall back to checkpoint) | 2 | Introductory |
| 2 Sleeping Sea | Sea floor | Horizontal, start x = -5 to pearl clam x = 107 (clam on an upper reef, y ≈ 17) | Underwater vent, crab platform, water current, eel, grabbing anemone, growing seaweed, jellyfish | Crab ride under an eel; current over a gap; anemone and seaweed in the same pit | Eel shocks, anemone grab, currents pushing back, falls | 4 | Medium: timing and positioning |
| 3 Night of the Old Tree | Inside the old tree at night | Vertical, ground y ≈ 0 up to the heart chamber floor y ≈ 74.8 | Wind column, growing root, bark door, dry-leaf stairs, bending branch, breakable spider-web maze | One light shared between a root and a door; a root pillar and a second bark door; the web maze | Falls, sap pit, crumbling leaves | 6 (Checkpoint_0–5) | Hard: long climb, a choice-based maze |

*[Figure 3.1: Side-by-side overview of the three levels, showing the horizontal → horizontal (underwater) → vertical progression – to be added]*

## 3.2 Level 1 – Vine Valley

**Purpose.** Level 1 teaches the light rule without a separate tutorial. The player starts with the light. The first seed sits on a low ledge right after the start and only needs a normal jump. The first gap (Pit 1) is crossed by a vine bridge nine units wide. This shows the idea that the world reacts to the player's light before the player has to make any real choice.

**Layout and challenges.**

- **Opening (x ≈ -5 to 20).** A jump-teaching ledge with Seed 1, then the vine bridge over Pit 1. A step-back platform in the pit lets a player who falls climb back without losing much progress. Checkpoint 1 sits right after the bridge (x = 20.5).
- **Bounce flowers (x ≈ 22 and 67).** Bounce flowers are always awake and launch the player high. Each of the other two seeds sits on a high ledge that can only be reached from a bounce flower (Seed 2 at x = 28.5, Seed 3 at x = 73). The player learns that some objects work on their own.
- **The chime pit (x ≈ 35 to 55).** Three wind chimes hang over a wide pit (WindChime_1, WindChime_Mid, WindChime_3). The player gives a chime the light, catches it in mid-air, swings across, and the light comes back by itself. A third bounce flower on the pit floor gives a way back up to the middle chime, so missing a chime does not end the attempt. This is the first section where timing and the light have to work together. Checkpoint 2 (x = 66.5) follows it.
- **Dark cave (x ≈ 85 to 100).** Inside the cave the screen goes dark except for a circle around the player. The circle is larger while the player holds the light and shrinks after the light is given away. A shaft at the end leads up to the house and the exit flower (x = 119), which opens once all three seeds are collected.

**Difficulty.** Level 1 has only falls as hazards, every pit has a step-back platform, and only two checkpoints are needed. The main skill tested is reading which objects need the light.

*[Figure 3.2: Level 1 overview with seeds, checkpoints and the chime pit marked – use Game/Screenshots/Level01_1.png to Level01_5.png (existing, with HUD)]*

## 3.3 Level 2 – Sleeping Sea

**Purpose.** Level 2 moves the same rule under water. The player now walks on the sea floor, and the new objects ask for timing and positioning rather than just "where is the light". The light decision is limited to three objects: the crab, the seaweed and the anemone. The vent, the jellyfish, the currents and the eels all work without light.

**Layout and challenges.**

- **Vent (x ≈ 3).** An always-on underwater vent lifts the player to the ledge with Seed 1. It introduces vertical movement in water with no risk.
- **Crab corridor (x ≈ 15 to 47).** After Checkpoint 1, the player wakes the crab and rides it toward a rock wall, ending flush at x = 41. An electric eel (Eel_1) swims up and down over the corridor and discharges every few seconds, so the ride has to be timed. If the player takes the light back from the crab, it stops where it is. This lets the player choose a stopping point. Seed 2 sits on top of the rock wall (x = 44), and Checkpoint 2 follows.
- **Current and anemone pit (x ≈ 56 to 61).** A water current pushes left over a gap. Below it, a grabbing anemone waits in a pit. If it catches the player, only giving it the light makes it let go. If the player has no light left to give, it still releases them after its hold time, so they can never be stuck. In the same pit, giving the light to the seaweed makes it grow into a climbable platform out of the pit. The player has to decide which of the two gets the light and in which order.
- **Jellyfish ladder (x ≈ 64 to 71).** Three always-awake jellyfish at increasing heights (Jellyfish_1 low, Jellyfish_2 mid, Jellyfish_3 high, top ≈ 9.8) form a bounce ladder up to Seed 3 (x = 71, y = 14.6). A bubble hint marks the first jellyfish. Checkpoints 3 and 4 sit at the bottom and top of the ladder.
- **Reef finale (x ≈ 86 to 107).** A floating jellyfish carries the player from the first reef to the second. A second eel swims left and right over reef 2, and a last current pushes left over the final gap. The pearl clam exit sits on top of the upper reef (x = 107, y ≈ 17.2) and opens when the three seeds are delivered.

**Difficulty.** Compared with Level 1, the hazards now move (eels discharge on a cycle, currents push continuously). The anemone pit is the first place where two light objects compete. We added two more checkpoints (four in total) so that a missed timing costs only one section.

*[Figure 3.3: Level 2 overview with the crab corridor, anemone pit and jellyfish ladder marked – to be added; take from the Level02 scene in Play mode with the HUD visible]*

## 3.4 Level 3 – Night of the Old Tree

**Purpose.** Level 3 turns the journey upward. The player climbs inside the hollow trunk from the forest floor (y ≈ 0) to the heart chamber (floor y ≈ 74.8). The level combines what the player already knows with three new ideas: one light shared between two objects that both matter, platforms that do not stay, and a maze the player has to break their way through.

**Route.** The level has a single main route with six checkpoints (Checkpoint_0 to Checkpoint_5):

1. **Prelude (x ≈ -50 to -14).** An always-on bounce flower lifts the player onto a fallen log. A growing root bridges a sap pit when given the light (a second bounce flower in the pit sends a fallen player back onto the log). A dandelion wind column then carries the player up to the high branch. The column only lifts while the player's centre is inside it, and it gusts up and down.
2. **High branch and first bark door (y ≈ 10 to 11).** Seed 1 sits on the high branch. The bark door in the trunk opening only opens while it holds the light. Inside, the player must take the light back from the door to use it on the next object. This is the first time the player has to give the light, pass through, and then reclaim it.
3. **Root bridge (P2 → P3, y ≈ 9.6).** A growing root on the trunk grows into a nine-unit bridge when given the light. Seed 2 sits above the bridge.
4. **Dry-leaf stairs (P5 → P7, y ≈ 19 to 27).** Three dry leaves form a zigzag staircase. Each leaf crumbles about one second after the player lands on it, so the stairs must be climbed without stopping.
5. **Root pillar and second bark door (P7 → P8, y ≈ 27 to 34).** A growing root on P7 grows upward as a moving pillar and carries the player up to P8. The second bark door is on P8. The player must take the light back from the pillar first and then give it to the door. This is the hardest light decision in the game.
6. **Bending branch (P8 → P9, y ≈ 33.7 to 39).** Standing still on the outer half of the branch bends it. When it is bent far enough, it launches the player up to P9, directly under the web. Checkpoint_4 is on P9.
7. **The web maze (y ≈ 41.4 to 74.7).** A round orb web fills the trunk between P9 and the heart chamber. It has eight rings and sixteen spokes, laid like bricks so that each cell has two pieces on its floor and ceiling. Every cell is sealed by thread. White threads cannot be broken. Gold threads (46 in total) snap when the player crashes into them. The light is not used in the web at all, so the challenge is purely about choosing a path. The true route breaks 21 gold threads, starting with the one directly above P9, climbing the left side of the web, and ending with the top thread of the web, which opens into the heart chamber. The other 25 gold threads open five decoy branches. Each branch starts beside the true route, goes three to seven cells deep, and ends in a dead end that can be retreated from. Checkpoint_5 sits about halfway up the true route on the left side.
8. **Heart chamber.** Seed 3 sits at the back of the chamber. The tree heart is the only object that keeps the light for good, and it only accepts it once all three seeds are collected. This is the ending of the game.

**Difficulty.** Level 3 is the longest level and the only vertical one. A fall can drop the player a long way, so we placed six checkpoints, more than in either earlier level. Difficulty rises inside the level: it goes from a single light object (root bridge), to two objects sharing the light (bark door and root), to timed platforms (dry leaves, bending branch), and finally to the web maze. There, the player has to explore, recognise dead ends and back out of them.

*[Figure 3.4: Level 3 full climb (ground to heart chamber), vertical screenshot or composite – to be added]*
*[Figure 3.5: Level 3 web maze close-up, true route vs decoy branches – to be added; a top-down map of the web can be exported from the scene]*

## 3.5 Playtesting and iterations

The levels changed several times after playtesting. The main changes were:

- **Level 1.** We removed the house roof so the sky stays open at the end of the level. We also replaced the willow swing with wind chimes that use the same swing but have bells instead of leaves, and then removed the willow entirely. Finally, we added an invisible wall over the cave mouth so the player cannot skip the cave from above.
- **Level 2.** The background jellyfish were too hard to tell apart from the interactive ones. They were made bigger, opaque and teal (with a gradient material), and the background was zoomed out. The jellyfish ladder was made easier to read, the seaweed art was matched to its platform height, and the final current and gap were weakened so the end is reliably passable. The anemone rule was changed so that only light frees a grabbed player, with a time-out fallback so nobody can get stuck.
- **Level 3.** The dry-leaf stairs were rearranged into a zigzag to the right of P7, because jumps were hitting the underside of the next leaf. The crumble delay was also set to one second. The bending branch on P8 did not bend at all at first, because it pointed at the lower branch's script. After fixing that, we added optional launch-speed settings so it reliably reaches P9. The spider web went through the largest redesign. It started as a decorative web with three breakable threads. It then became a large web with many breakable threads. After playtests showed that the player could walk around it, it was rebuilt so that every cell is sealed and the route has to be broken through. A later playtest found half-broken threads impossible to jump through and decoys that were blocked from the start. We then rebuilt the web from whole threads only, removed all decorative threads, and gave every decoy branch a passable entrance.

For the final web maze, we did not rely on hand playtests alone. We checked every move of the true route and every decoy branch in Unity's own 2D physics, using the player's real collider size and jump values, on a copy of the project. The full route was then replayed in order from an unbroken web to confirm it reaches the heart chamber, and we checked that the player can never get stuck in the web whatever threads are broken. Playtests of all three levels were carried out by D. After the final change, D played through Level 3 and confirmed that the web maze can be completed.

## 3.6 Reflection on difficulty balancing

The hardest part of balancing was keeping the light rule meaningful without making it tedious. Early drafts gave light to every object, which meant constant back-and-forth with E. Making bounce flowers and jellyfish always awake reduced the number of light decisions. The decisions that remain (the crab's stopping point, anemone versus seaweed, pillar versus bark door) became more important. We also learned that a puzzle the player cannot read is not hard, just unfair. Several fixes were about readability rather than numbers: background jellyfish that looked interactive, leaves whose underside blocked jumps, and web threads that looked passable but were not. Finally, checkpoint density turned out to matter more than raw difficulty. Increasing checkpoints from two to four to six across the levels let each level be harder than the last without long repeats after a failure.
