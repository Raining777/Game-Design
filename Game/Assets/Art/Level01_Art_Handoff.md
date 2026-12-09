# 第一关美术交接记录（E → D）

按 `templates/handoff.md` 填写。

- 任务编号 / Issue：待填写（第一关美术）
- 交付人、默认文件负责人、检查人：交付 E；`Art/` 负责人 E；关卡场景负责人 D；检查人待填写
- 工作分支、PR 与最新提交：`art/e-character-underwater`，PR 待开
- 基础 main commit：美术按 main `d8b97a5`（D 第一关最新布局，第二个坑 31 格宽）对齐；分支开 PR 前需合入该 main
- 协作登记的确认评论链接：美术文件在 `Art/` 下，为 E 的独立文件，不适用。放进关卡场景时由 D 操作，或 E 在 Issue #1 申请占用后操作
- 新增或修改的精确路径（均含 .meta）：
  - `Game/Assets/Art/Backgrounds/`（`BackgroundParallax.cs`、`BackgroundPreviewPan.cs`、`Level01/`）
  - `Game/Assets/Art/Terrain/Level01/`
  - `Game/Assets/Art/Trees/Level01/`
- 公共接口/参数变化及受影响角色：没有改任何脚本接口或场景。新增排序约定：背景 -3、中景树 -2、草坡 -1、玩家与互动物体 0（影响 D 摆关卡，C 的互动物体保持 0 即可）
- Prefab 是否 Apply、是否有场景实例 Override：三个 prefab 都已保存，没有场景实例
- 需要的对象、脚本、依赖与 Inspector 配置：`BG_Level01_Forest` 上的 `BackgroundParallax` 会自动找主摄像机；`Camera Min` (-9,-3)、`Camera Max` (112,9)
- 入口场景、操作步骤与预期结果：
  1. 打开 `Art/Terrain/Level01/Level01_Art_Preview.unity` 按 Play，方向键 / WASD 走全关。
  2. 预期：背景始终盖满屏幕；草面贴着 D 的地块顶边；两根树枝顶面在 y 4.8，和高台重合。
- 放进第一关的步骤（D）：
  1. 打开第一关场景（目前是 `Scenes/Sandbox/Sandbox_D_WillowTest.unity`，之后是 `Scenes/Level01.unity`）。
  2. 把 `BG_Level01_Forest.prefab`、`Level01_TerrainArt.prefab`、`Level01_MidTrees.prefab` 拖进根目录，后两个 Position 设 (0,0,0)。
  3. 灰盒地块和两个 HighLedge 只取消勾选 Sprite Renderer，碰撞体保留。
  4. 可选：`DarkCover_0` 顶边降到 y -3，让隧道顶 x 86~94 的草露出来。
- 自己实际执行的检查与结果：用 D 场景里的地块坐标逐块对齐，并在合成预览图里核对（草面、两级下坡、Seed1 土包、两根树枝都和碰撞体重合）。在 Unity 里打开预览场景的检查待在合并前复测
- 检查人实际执行的版本、检查与结果：待填写
- 已知问题与未完成内容：
  - 隧道内部、竖井、屋内没有美术。
  - 悬崖用草坡素材拼接，之后可单独替换。
  - 树枝靠树干约半格比碰撞体高约 0.3，主角会略陷进苔藓（有意保留的视觉倾斜）。
  - 地块位置再改，草坡要 E 重新生成；高台移动，对应的树跟着移动同样距离。
- 证据链接：`ArtPreviews/` 与 PR 截图，待补
- 下一位接手者及操作说明：D，按上面「放进第一关的步骤」
- 合并到 main 的 commit、A 的联测结果：待填写
- A 确认释放/交接的评论链接：待填写
