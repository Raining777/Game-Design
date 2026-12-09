# Level 1 mid-ground trees (E)

Level01_MidTrees.prefab holds the two mossy-branch trees. Put it at (0,0,0) in the level scene.

| Tree | Branch top | Matches collider |
|---|---|---|
| Tree_Level01_A_Seed2 | y 4.8, tip at x 25.75 | HighLedge_Seed2 (x 26–31) |
| Tree_Level01_B_Seed3 | y 4.8, tip at x 70.8 | HighLedge_Seed3 (x 71–76) |

Sorting: background -3, trees -2, terrain grass -1 (hides the roots), player 0.
The trees are art only. The HighLedge colliders stay; untick only their Sprite Renderer.
If D moves a ledge, move the matching tree by the same amount.
