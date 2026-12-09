# 第一关森林背景（E）

- 图片：`BG_Level01_Forest.png`，3072×1024（3:1）。第二版错落森林：原图 1792×1024 加 ChatGPT 向右扩图，对齐拼接后统一调色（提亮暗部、偏暖、绿色饱和度 +15%）。
- 导入：Sprite (Single)，无 mipmap，压缩 None，Bilinear，Clamp，PPU 64（原尺寸 = 48 × 16 格），最大尺寸 4096。
- 预制体：`BG_Level01_Forest.prefab`，SpriteRenderer 排序 Default / Order -2，带 `BackgroundParallax`。
- 预览：打开 `BG_Level01_Preview.unity` 按 Play，用方向键/WASD 移动摄像机。

## 放进第一关（D 操作，或 D 同意后由 E 操作）

1. 打开第一关场景（目前是 `Scenes/Sandbox/Sandbox_D.unity`）。
2. 把 `BG_Level01_Forest.prefab` 拖进 Hierarchy 根目录，位置随便（运行时脚本会自己摆）。
3. `Camera Min / Camera Max` 填摄像机中心能走到的范围。默认值 (-9,-3) ~ (60,7) 按第一关现状（地面 y=0、坑底 -4、高台 4.8、关卡 x -9~60）。关卡改长了就改这两个数。
4. 地形、植物等如果有 Order 小于 -2 的，会被背景挡住，改成 -1 或以上。
5. 不需要改摄像机或 CameraFollow。

`Cover Height` 越大，背景放得越大、左右/上下移动越明显；默认 1.15。
