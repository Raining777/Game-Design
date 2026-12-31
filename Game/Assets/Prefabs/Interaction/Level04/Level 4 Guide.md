# 第四关 Prefab 用法

做的人：C。例子场景：`Scenes/Sandbox/Sandbox_C_Reflection`。

**每一关放一个：** `WaterLight`（位置随便）。萤的倒影：在场景里的 Player 上加 `PlayerReflection`。

**摆放：** 拖进场景，移动位置，改 Inspector 里的 **Size**。不要改 Scale，也不要旋转（`RootThorns` 可以旋转）。没按 Play 时，Scene 窗口用颜色块显示它们；Game 窗口看不到，这是正常的。

| Prefab | 作用 |
|---|---|
| `WaterPool` | 水潭，顶边就是水面。掉下去回检查点。`Shrink Time` 是光圈变小要几秒，0 = 不变小 |
| `OldBridge` `OldBranch` `OldDoor` | 从前的东西：光圈里才有，能踩、能挡路 |
| `DeadWood` | 现在的枯木：光圈里消失 |
| `ThornsPresent` | 现在的荆棘：光圈里消失 |
| `ThornsPast` | 从前的荆棘：光圈里才有 |
| `BrokenRoot` | 断根。原点在地面。场景里有 `LevelProgress` 时，要集齐种子才能用 |
| `RootThorns` | 缠着断根的荆棘，只是装饰，不扎人，可以旋转。结局时开花 |
| `SwampFog` | 薄雾，每关放一个，位置随便，会跟着镜头。`Strength` 是浓度，结局时散开 |

**放光的条件：** 萤站在地面上，脚下 1 格以内有水面。所以木板要贴着水面放（木板顶比水面高 0.5 格）。下面没有水的泥岸不能放光。

**过关：** 断根的结局播完会呼叫 `LevelProgress.ReachExit()`，跟第三关的古树一样，所以 UI 和切换关卡不用另外接信号。

**换美术：** 换 Inspector 里的 `Sprite`，图片会自动拉到 Size 的大小，`Color` 改成白色。
