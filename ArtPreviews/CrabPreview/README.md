# 第二关 · 胖螃蟹

在 Unity 菜单选择 `Tools → Level 02 → Play from Crab Reef` 即可从蟹背试玩。按 E 给光和收光。普通 Play 仍从原出生点开始。

- `Crab-Unity.gif` 是第二关试玩场景的相机录制。白色方块为当前玩家占位图。
- `Crab-Full.gif` 用关卡背景和石子路做近景演示。出壳、横走、回壳拆分为 Emerge、Walk 和 Retract 三个 GIF。
- `Crab-Original.png` 是青背紫壳原画。动画的眼柄向外移，给背上的玩家留出空间。
- `Source` 保存内置 image_gen 的提示词、分件原图和关节动画源文件。在 macOS 运行 `bash Source/render.sh` 会在新的临时文件夹中重新生成透明帧表和四份预览，不会覆盖工程。

游戏使用 `Game/Assets/Art/Underwater/Crab/CrabMotion.png`，共 8 列 × 6 行，单帧 384 × 256 像素。按左上到右下排序，00 为静止，00–11 出壳，12–35 循环横走，36–47 回壳。Animator 读取 Awake，转身只翻转画面。试玩场景中蟹背碰撞体保留宽 2 格、高 1.5 格。
