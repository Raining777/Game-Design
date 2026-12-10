# 主角跳跃 + 抓风铃帧 — E

和 `FireflyWalk.png` 同一套画：每帧 320×320，PPU 128，轴心 (0.5, 0.1)（脚底），朝右画（朝左照旧用 scale.x 翻转）。

## `FireflyJumpGrab.png`（11 帧，一行）

| 帧 | 用途 |
| --- | --- |
| `Firefly_Jump_0_Crouch` | 起跳前下蹲，手往后摆 |
| `Firefly_Jump_1_Takeoff` | 离地拉伸，手往前带 |
| `Firefly_Jump_2_Rise` / `Jump_3_Apex` | 上升、最高点，手微微抬起（不过头） |
| `Firefly_Jump_4_Fall` | 下落，翅膀上扬 |
| `Firefly_Jump_5_Land` | 落地压扁 |
| `Firefly_Grab` | 被风铃吸住的一瞬间，手完全举起 |
| `Firefly_Hang_0/1` | 挂着，腿轻轻晃 |
| `Firefly_Swing_Fwd` / `Swing_Back` | 往前荡 / 往后荡（身体倾斜，腿往反方向甩） |

## 动画片段（同一文件夹）

`FireflyJump`（4 帧不循环）、`FireflyFall`（循环）、`FireflyLand`、`FireflyGrab`（Grab→Hang_0）、`FireflyHang`（循环）、`FireflySwingFwd`、`FireflySwingBack`。

## B 要接的（Animator 归 B）

- 地面起跳 → `FireflyJump`；`velocity.y < 0` → `FireflyFall`；落地 → `FireflyLand` → 回行走。
- 被风铃抓住（`WindChime.IsHolding == true`）→ `FireflyGrab` → `FireflyHang`；荡得快时按水平速度方向切 `FireflySwingFwd` / `FireflySwingBack`（朝向前进方向 = Fwd）。
- 手只有在抓风铃时完全举起，跳跃时只是微微抬起。

## C 要调的一个数（WindChime 归 C）

悬挂帧里手在轴心正上方 **1.25 格**（未缩放）。主角现在挂在铃铛下 `hangBelowBell = 0.6`；要让手正好抓在花苞上，改成 **1.25 × 主角的缩放**（例如缩放 0.85 → 约 1.06）。如果主角的 SpriteRenderer 在子物体上有偏移，也要减掉那段偏移。
