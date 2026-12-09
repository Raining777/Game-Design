# 第一关草坡地形（E）

更新：2026-12-09，第 4 版。按 D 最新第一关布局（main `d8b97a5`，`Sandbox_D_WillowTest.unity`）逐块对齐，覆盖整关 x -10 ~ 125。

## 文件

| 文件 | 说明 |
| --- | --- |
| `Terrain_Level01_01.png` ~ `_06.png` | 整关草坡切成 6 张（每张最宽 2048 px），PPU 87.5，左上角为轴心，最大尺寸 4096 |
| `Level01_TerrainArt.prefab` | 6 个 SpriteRenderer，Order in Layer **-1**，位置已摆好 |
| `Level01_Art_Preview.unity` | 背景 + 草坡 + 中景树的合成预览，Play 后方向键 / WASD 走全关 |

## 对齐的地块（碰撞体顶边 = 草面）

| 区段 | x 范围 | 草面高度 |
| --- | --- | --- |
| Ground_Start（含 Seed1 小土包 x 3~5） | -8 ~ 10 | 0（土包 1.2） |
| 第一个坑：两级下坡 + 坑底 | 10 ~ 19 | -1.5 → -4 |
| Ground_Middle | 19 ~ 34 | 0 |
| 第二个坑：两级下坡 + 坑底 | 34 ~ 65 | -1.5 → -4 |
| Ground_End | 65 ~ 84 | 0 |
| 隧道口 | 84 ~ 86 | 草边下卷进洞 |
| 隧道顶 TunnelCeiling | 86 ~ 94 | 0 |
| 悬崖 Cliff | 94 ~ 98 | 12 |
| 屋顶 House_Ceiling | 94 ~ 112 | 10 |
| 出口平台 HouseBase | 104 ~ 125 | 5.6 |

## 放进关卡（D 操作，或交接后 E 操作）

1. 把 `Level01_TerrainArt.prefab` 拖进场景，Position 设 (0, 0, 0)。
2. 灰盒地块只取消勾选 **Sprite Renderer**，碰撞体保留。
3. D 如果移动了地块，草坡需要 E 重新生成，不要单独拖动某一张图。

## 已知问题

- `DarkCover_0`（x 84~98，y -12~0）也盖住了隧道顶 x 86~94 那段草。若这段地面要露出来，把遮罩顶边降到 y -3。
- 悬崖是用现有草坡素材拼接的，之后可单独生成悬崖图替换。
- 隧道内部、竖井和屋内还没有美术。
