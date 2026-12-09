# Art 目录说明（E）

更新：2026-12-09。`Art/` 默认负责人是 E（见 `docs/13-file-ownership.md`）。各子目录的细节看各自的 README。

## 第一关场景美术

| 目录 | 内容 | 排序 | 说明 |
| --- | --- | --- | --- |
| `Backgrounds/` | 森林远景 + 有边界视差脚本 | -3 | `Backgrounds/Level01/README_Level01_BG.md` |
| `Trees/Level01/` | 两棵中景树（枝条 = 两个高台的外观） | -2 | `Trees/Level01/README_Level01_Trees.md` |
| `Terrain/Level01/` | 整关草坡地形，6 张切图 | -1 | `Terrain/Level01/README_Level01_Terrain.md` |

玩家与互动物体保持 0。三个 prefab 都放在 (0,0,0)，交接步骤见 `Level01_Art_Handoff.md`。

## 互动物体外观（给 C 的 Visual 子物件用）

每个都是「图片 + 动画控制器 + `...Visual.prefab`」。参数名和 C 的 `Scripts/Interaction/AnimatorParams.cs` 约定一致，脚本找不到 Animator 或参数时什么也不做，所以没换图的物体照常能玩。

| 目录 | Visual prefab | 动画状态 | 参数 |
| --- | --- | --- | --- |
| `Plants/BounceFlower/` | `BounceFlowerVisual` | Dormant / Unfurl / Awake / Fold / Bounce | `Awake` (bool)、`Bounce` (trigger) |
| `Plants/VineBridge/` | `VineBridgeVisual` | Retracted / Extending / Extended / Retracting | `Awake` (bool) |
| `Plants/GoldenSeed/` | `GoldenSeedVisual`、`GoldenSeedPickupFX` | Ready / Collect，拾取音效 `GoldenSeedPickup.wav` | `Collect` (trigger) |
| `Plants/ValleyGateFlower/` | `ValleyGateFlowerVisual`（出口花） | Closed / Opening / Open / Closing / Bounce | `Open` (bool)、`Bounce` (trigger) |
| `Underwater/Jellyfish/` | `JellyfishInteractiveVisual` | Rest / Awake / Bounce | `Awake` (bool)、`Bounce` (trigger) |
| `Underwater/Seaweed/` | `SeaweedInteractiveVisual` | Rest / Rise / Awake / Fall | `Awake` (bool) |
| `Underwater/Jellyfish/`、`Underwater/Seaweed/` | `JellyfishDecorAnimated`、`SeaweedDecorAnimated` | 循环漂浮 / 摇摆，纯装饰 | 无 |

**还没接入**：这些 Visual prefab 目前还没放进 C 的 `Prefabs/Interaction/` 互动物体里（只有两个装饰 prefab 在 `Sandbox_E.unity` 里试过）。接入时把 Visual prefab 放到对应互动物体的 Visual 子物件下，Prefab 归 C，需要先和 C 交接。

## 其他

- `ArtPreviews/`（仓库根目录）是动画 GIF 和生成过程图，只用于展示和报告，不进 Unity。见 `ArtPreviews/README.md`。
- 素材来源与生成工具记录在 `ASSET_SOURCES.md`。
