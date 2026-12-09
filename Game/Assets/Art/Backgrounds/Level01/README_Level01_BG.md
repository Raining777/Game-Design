# 第一关森林背景（E）

更新：2026-12-09，对齐 D 最新第一关布局（main `d8b97a5`，`Sandbox_D_WillowTest.unity`）。

## 文件

| 文件 | 说明 |
| --- | --- |
| `BG_Level01_Forest.png` | 3072×1024（3:1）。错落森林第二版：生成原图 + 向右扩图，拼接后统一调色（提亮、偏暖、绿色更鲜明） |
| `BG_Level01_Forest.prefab` | SpriteRenderer，Order in Layer **-3**，带 `BackgroundParallax` |
| `BG_Level01_Preview.unity` | 只看背景的预览场景 |
| `../BackgroundParallax.cs` | 有边界的视差：摄像机在 Camera Min~Max 之间移动时，背景只在自己的富余范围内平移，任何位置都盖满屏幕 |
| `../BackgroundPreviewPan.cs` | 预览场景用：方向键 / WASD 移动摄像机（只在预览场景里用，关卡不要挂） |

导入设置：Sprite (Single)，PPU 64（原尺寸 48×16 格），无 mipmap，压缩 None，Bilinear，Clamp，最大尺寸 4096。

## 当前参数

- `Camera Min` = (-9, -3)，`Camera Max` = (112, 9)：摄像机中心在第一关能到的范围（起点到出口平台）。
- `Cover Height` = 1.15：越大背景放得越大、移动越明显。
- 排序：背景 -3 → 中景树 -2 → 草坡 -1 → 玩家与互动物体 0。

## 放进关卡

1. 把 `BG_Level01_Forest.prefab` 拖进场景根目录，位置随意（运行时脚本自己摆）。
2. 关卡长度改了，就改 `Camera Min / Camera Max`。
3. 不需要改摄像机或 CameraFollow。
