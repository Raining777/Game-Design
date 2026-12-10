# 风铃花藤（Level 1 摆荡点）— E

替换 Pit2 三个 WindChime（风铃）的外观。脚本 `WindChime.cs` **不用改**：它照常绕顶点转动 Pivot，这里的帧只负责“弯”。

## 文件

| 文件 | 说明 |
| --- | --- |
| `BellVine_Sheet.png` | 29 帧（14 列 × 3 行），每帧 278×671，PPU 103.682，轴心 (0.5396, 0.8927) = 挂点 |
| `BellVineArt.prefab` | SpriteRenderer（Order 0）+ `BellVineBend`，帧已全部拖好 |
| `Scripts/Art/BellVineBend.cs` | 只换图：没人抓 → 12 帧微风循环；抓住后按摆动速度在 Hold 和 SwingL/R 0–7 之间平滑切换，越快越弯 |
| `Art/Trees/Level01/Level01_BellBranches.prefab` | 三根挂花的细树枝（Order -2，世界坐标，和 MidTrees 一样放在根上） |

帧：`Idle_00–11`（微风，8fps 循环，每朵铃铛各自错开摆动）、`SwingR_0–7`（底部往右荡，藤身和铃铛往左拖）、`SwingL_0–7`、`Hold`。

**抓点**：挂点正下方 5.5 格，正好等于场景里三个 Bell 的 local y = -5.5，碰撞和主角挂的位置都不变。

**钩子**：花藤顶上那段绕过树枝的弯茎画在树枝图里（不跟着转），所以荡的时候钩子一直挂在树枝上。三根树枝的挂点对准：
WindChime_1 (34.8, 6.5)、WindChime_Mid (45, 8.5)、WindChime_3 (54.8, 9.5)。如果 D 移动了风铃，树枝也要跟着移。

## C 要做的（WindChime 预制体，归 C）

1. 把 `BellVineArt.prefab` 拖到 `WindChime/Pivot` 下面，位置 (0, 0, 0)，旋转 0，缩放 1。
2. 关掉 `Rope`、`Bells` 下几个 `Triangle`、`Bell` 的 **SpriteRenderer**（只关渲染器）。`Bell` 的 CircleCollider2D、脚本引用都保留。
3. Sparkles 不动。

## D 要做的（关卡场景，归 D）

1. 把 `Art/Trees/Level01/Level01_BellBranches.prefab` 拖进 Level 1 场景，位置 (0,0,0)。
2. 三个风铃的位置和 Bell y = -5.5 保持现状即可。
