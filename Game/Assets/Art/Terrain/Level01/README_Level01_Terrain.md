# 第一关地形美术（E）

- 对应关卡：`Scenes/Sandbox/Sandbox_D_WillowTest.unity` 的森林地面段（x -10 到 71）。
- 4 张贴图 `Terrain_Level01_01~04.png`：PPU 87.5，轴心左上角，无 mipmap，不压缩，Bilinear，Clamp。
- 预制体 `Level01_TerrainArt.prefab`：子物体已按世界坐标摆好，SpriteRenderer 排序 Default / Order -1（在背景 -2 前面、玩家 0 后面）。没有碰撞体，碰撞仍然用 D 的灰盒方块。
- 预览：打开 `Level01_Art_Preview.unity` 按 Play，方向键/WASD 移动镜头。

## 接入第一关（D 操作，或 D 同意后由 E 操作）

1. 打开 `Sandbox_D_WillowTest`，把 `Level01_TerrainArt` 拖进 Hierarchy 根目录，Position 设为 (0, 0, 0)。
2. 把 `Art/Backgrounds/Level01/BG_Level01_Forest` 也拖进去（位置随意）。
3. 选中 Terrain 下的灰盒方块（Ground_Start、Ground_Middle、Ground_End、Pit1/2_Floor、Pit1/2_StepBack、Ledge_Seed1），**只取消勾选 Sprite Renderer**，不要删物体、不要动 Box Collider。
4. 以后地形布局改了，告诉 E 新坐标，E 重新生成这 4 张图。

注意：种子 1 的小台子（Ledge_Seed1）画成了地面隆起的小坡；坑左边的台阶画成了两段下坡中间的小平台。

## v4 (2026-12-09) – whole level, D's latest layout (main @ d8b97a5)
- Rebuilt for the new layout: Pit 2 is now x 34–65, everything after it moved +14.
- Art now covers the whole level up to x 125: Ground_End (65–84), tunnel mouth (84–86),
  TunnelCeiling top (86–94), Cliff (94–98, top 12), House_Ceiling roof (94–112, top 10),
  HouseBase / exit platform (104–125, top 5.6).
- 6 chunks (Terrain_Level01_01…06), PPU 87.5, top-left pivot, maxTextureSize 4096.
- Note for D: DarkCover_0 (x 84–98, y -12..0) also hides the grass on top of TunnelCeiling
  (x 86–94, y -3..0). If that ground should be visible, start DarkCover_0 at y -3 there.
- Tunnel interior, shaft and the house interior are not painted yet (separate cave/interior pass).
