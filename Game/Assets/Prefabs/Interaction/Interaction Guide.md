# 互动对象使用说明（C 模块）

这个文件夹的所有 prefab 由 **C** 负责。D 摆关卡时可以直接拖进场景，并在 Inspector 调整下面表格列出的数值。如果要改**玩法规则**（例如弹跳花的运作方式），请交回 C。

测试场景：`Assets/Scenes/Sandbox/Sandbox_C.unity`（每个对象都有一份可以参考）

---

## 一、每一关都要有的东西

| 项目 | 说明 |
|---|---|
| `LevelProgress` | **每关放一个**。记录种子数量，决定出口能不能开。`Required Seeds` 设成这关的种子数（默认 3） |
| 玩家 | Tag 必须是 **`Player`**，身上要有 **`PlayerLight`** 组件（按 E 给光 / 收光） |
| 地面和平台 | 玩家要站的地方 Layer 设成 **`Ground`**，不然玩家跳不起来 |
| `ShockEffect` | **有电鳗的关卡**才需要，放一个就好，位置随意 |

---

## 二、基本规则

- **全游戏只有一团光**。玩家按 E 把光交给最近的对象，对象醒来；再按 E 收回。手上没光时玩家会变暗。
- 玩家要先收回光，才能交给下一个对象。所以关卡可以设计成"先用 A，再收回去用 B"。
- **互动距离**：玩家离对象的**碰撞框边缘** 1.5 以内才能按 E（在 `PlayerLight` 的 `Interact Range` 调）。
- **枯萎版**（`Withered` 开头）：醒来几秒后光会自己飞回玩家（`Awake Duration`，默认 4 秒）。
- **重来**：所有对象回到睡着的状态，光回到玩家身上，**已收集的种子保留**，螃蟹回到起点。

---

## 三、摆放时一定要注意

1. **移动时请选最外层**（Hierarchy 里蓝色、有箭头的那个）。不要只拖 `Platform`、`Body`、`Tentacles` 这些子物件，不然**看得到的画面和感应范围会分开**，按 E 会没反应。
2. 选中对象时，Scene 视图会画出**路线（青色线）或范围（圆圈）**，摆关卡时看这些就好。
3. 需要不同数值时，**改场景里那一个的 Inspector** 就好（会变粗体），**不要按 Overrides → Apply**，不然所有关卡的同一个对象都会被改。

---

## 四、可以给光的对象

所有可以给光的对象都有这些共同设定：

| 栏位 | 作用 |
|---|---|
| `Sleep Color` / `Awake Color` | 睡着 / 醒着的颜色（之后 E 换图时会改成换图片） |
| `Is Withered` | 勾起来就变成枯萎版（限时） |
| `Awake Duration` | 枯萎版醒多久，默认 4 秒 |

| Prefab | 关卡 | 睡着 | 醒着 | 可以调的数值 |
|---|---|---|---|---|
| **BounceFlower** 弹跳花 | 1、3 | 普通平台 | 踩上去弹高 | `Bounce Velocity`（弹跳力，默认 20） |
| **WitheredBounceFlower** 枯萎弹跳花 | 3 | 灰色 | 短暂可以弹，几秒后光飞回 | 同上 + `Awake Duration` |
| **VineBridge** 藤桥 | 1、3 | 淡淡的，**会掉下去** | 变成实体桥，可以走过去 | 桥的长度：改 `Platform` 的 Scale X 和外层碰撞框 Size X（要一起改） |
| **WitheredVineBridge** 枯萎藤桥 | 3 | 灰色、踩不到 | 短暂出现，几秒后消失 | `Awake Duration` |
| **Seaweed** 海藻 | 2 | 淡淡的，**踩不到** | 长高成台阶，站在顶端往上跳 | 高度：改 `Platform` 的 Scale Y 和外层碰撞框 Size Y |
| **Jellyfish** 水母 | 2 | 沉着，普通平台 | 发光、浮起，踩上去弹很高 | `Bounce Velocity`（默认 18）、`Rise Height`（浮多高，默认 1） |
| **Crab** 螃蟹 | 2 | 停住 | 横着来回走，玩家可以站在背上 | `Travel Distance`（走多远，默认 4）、`Speed`（默认 2）。收光后停在当时的位置 |
| **TreeHeart** 树心 | 3 结尾 | 暗淡 | 交出光 → 关卡结束（**不能收回**） | 种子没集齐时交不出去 |
| **GrabbingAnemone** 触手海葵 ⚠️ | 2（待确认） | 触手定时伸出抓人 | 触手变蓝、不抓人 | 见下面"危险" |

---

## 五、收集物与出口

| Prefab | 关卡 | 说明 | 可以调的数值 |
|---|---|---|---|
| **Seed** 种子 | 全部 | 碰到就收集 | 无 |
| **ExitFlower** 门花 | 1 | 种子集齐后打开，玩家碰到就过关 | `Closed Color` / `Open Color` |
| **ExitAnemone** 门花海葵版 | 2 | 同上，海葵造型 | 同上 |
| **TreeHeart** 树心 | 3 | 第 3 关的出口，要把光交给它 | — |

种子数量由 `LevelProgress` 的 `Required Seeds` 决定，**要跟场景里种子的数量一样**。

---

## 六、水下环境（不用给光，一直生效）

| Prefab | 作用 | 可以调的数值 |
|---|---|---|
| **WaterCurrent** 暗流 | 把玩家往一个方向推，不会造成失败 | `Direction`（方向）、`Strength`（力度，默认 3）。范围用外层碰撞框 Size 调 |
| **UnderwaterVent** 水下喷口 | 把玩家往上吹，在顶端上下漂浮，按跳可以跳出去 | `Lift Speed`（默认 8）、`Hover Depth`（漂在顶端下方多深，默认 0.6）、`Bob Amount` / `Bob Speed`（漂浮幅度和速度）。高度用碰撞框 Size Y 调 |
| **JellyfishDecor** 装饰水母 | 背景装饰，没有碰撞，玩家碰不到 | 透明度、Order in Layer |

---

## 七、危险（不会送回检查点，只会暂时不能动）

⚠️ 这两个是故事文档以外新增的玩法，**等 D 确认**是否放进第 2 关。

### GrabbingAnemone 触手海葵

触手会定时伸出，靠近会被抓住、拖住几秒。**连按跳跃**可以挣脱。给它光的话触手变蓝，不会抓人。

D 常用的设定：`Hold Time`（抓住多久，默认 4 秒）、`Escape Presses`（连按几次跳跃能挣脱，默认 4）。抓人范围是 `Tentacles` 子物件的碰撞框 Size。

### Eel 电鳗

来回游动，每隔几秒**先闪烁警告，再放电**。碰到身体最严重；放电时内圈中等、外圈轻微；圈外没影响。

D 常用的设定：
- `Travel Distance` / `Speed`：游多远、多快
- `Time Between Discharges`：每隔几秒放一次电（默认 3）
- `Inner Radius` / `Outer Radius`：危险范围（默认 1.5 / 3）
- `Start Delay`：同一关有好几条电鳗时设不同的值，就不会同时放电
- `Keep Swimming While Charging`：放电时继续游，比较难，适合后面的关卡

其他栏位在 Inspector 上把滑鼠停在名字上会显示说明，一般不用改。

---

## 八、测试用按键（正式版会拿掉或交给 A / B）

| 按键 | 作用 | 在哪里 |
|---|---|---|
| T | 所有对象回到睡着、光回到玩家 | `PlayerLight` 的 `Debug Reset Key` |
| Y | 重开关卡进度（种子清零） | `LevelProgress` 的 `Debug Restart Key`，prefab 里是 None，只在 Sandbox_C 设成 Y |

---

有问题或想要新的对象，找 C。
