# Passing Light · 三关场景替换记录

以下文件位于 `Game/Assets/Resources/Grove/`。原文件按下载内容保存，画面调整由 Unity 运行时完成。转发游戏或工程时请保留本页、作者、来源、许可、修改说明和 [原关卡署名表](Chapter-Art-Credits.md)。

| 文件 | 用途与处理 | 作者 | 作品及下载 | 授权与依据 |
| --- | --- | --- | --- | --- |
| Glade.jpg | 第一关森林远景，柔化、青绿调色和视差 | Ivan Shishkin | [Glade (Shishkin).jpg](<https://commons.wikimedia.org/wiki/File:Glade_(Shishkin).jpg>) · [原图](<https://upload.wikimedia.org/wikipedia/commons/c/c0/Glade_%28Shishkin%29.jpg>) | 公有领域，依据作品页 Licensing 栏 |
| GrassPath.jpg | 第一关地表、洞口覆盖层和洞壁，依世界坐标铺设，着色器区分地表和洞内色调 | Rob Tuytel | [Grass Path 2](https://polyhaven.com/a/grass_path_2) · [1K Diffuse](https://dl.polyhaven.org/file/ph-assets/Textures/jpg/1k/grass_path_2/grass_path_2_diff_1k.jpg) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) · [Poly Haven 授权](https://polyhaven.com/license) |
| Object_16.png | 第一关第二颗种子所在的树，缩放和调色 | Franco Giachetti / LudicArts | [Handpainted Platform Tileset](https://opengameart.org/content/handpainted-platform-tileset) · [ZIP](https://opengameart.org/sites/default/files/free_flat_tileset.zip) | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)，按作者在作品页正文所附许可，保留署名和改动说明 |
| Object_18.png | 第一关第三颗种子所在的树，缩放和调色 | Franco Giachetti / LudicArts | [Handpainted Platform Tileset](https://opengameart.org/content/handpainted-platform-tileset) · [ZIP](https://opengameart.org/sites/default/files/free_flat_tileset.zip) | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)，按作者在作品页正文所附许可，保留署名和改动说明 |
| Shore.jpg | 第二关海床与两处苔礁表面，沿用原坡度与轮廓，调整重复及水下色调 | Rob Tuytel | [Coast Sand Rocks 02](https://polyhaven.com/a/coast_sand_rocks_02) · [1K Diffuse](https://dl.polyhaven.org/file/ph-assets/Textures/jpg/1k/coast_sand_rocks_02/coast_sand_rocks_02_diff_1k.jpg) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) · [Poly Haven 授权](https://polyhaven.com/license) |
| fish_blue.png | 第二关远景小鱼，替代没有交互的装饰水母，缩放、调色和游动 | Kenney | [Fish Pack 2.0](https://opengameart.org/content/fish-pack-0) · [ZIP](https://opengameart.org/sites/default/files/kenney_fish-pack_2.0.zip) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)，包内 License.txt，PNG/Double |
| Reef.jpg | 第二关远景，降低细节对比并加入蓝绿色调和视差 | Jerry Reid / U.S. Fish and Wildlife Service | [Coral Reef.jpg](<https://commons.wikimedia.org/wiki/File:Coral_Reef.jpg>) · [原图](<https://upload.wikimedia.org/wikipedia/commons/d/de/Coral_Reef.jpg>) | 公有领域，依据作品页 Licensing 栏 |
| background_seaweed_b.png | 第二关装饰海草，按场景尺寸缩放调色，不覆盖机关 | Kenney | [Fish Pack 2.0](https://opengameart.org/content/fish-pack-0) · [ZIP](https://opengameart.org/sites/default/files/kenney_fish-pack_2.0.zip) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)，包内 License.txt |
| background_seaweed_e.png | 第二关装饰海草，按场景尺寸缩放调色，不覆盖机关 | Kenney | [Fish Pack 2.0](https://opengameart.org/content/fish-pack-0) · [ZIP](https://opengameart.org/sites/default/files/kenney_fish-pack_2.0.zip) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)，包内 License.txt |
| Sequoia.jpg | 备用巨杉画。当前第三关使用 Level03NightGrove 和 Level03Heartwood 两张背景 | Albert Bierstadt | [The Great Trees.jpg](<https://commons.wikimedia.org/wiki/File:The_Great_Trees.jpg>) · [原图](<https://upload.wikimedia.org/wikipedia/commons/e/eb/The_Great_Trees.jpg>) | 公有领域，依据作品页 Licensing 栏 |

## 保留范围与回退

- 第一关原森林和中景树保留在项目内。原地形六块及两块洞口补片仅提供透明轮廓，着色器使用 Grass Path 2 重新贴色。这些轮廓仍来自团队 AI 辅助制作的旧图。两棵树的可站立位置沿用原碰撞体，台面复用 LudicArts 的 Tile_10、Tile_11、Tile_12 及装饰。洞穴使用主分支的 Level01Cave 手绘背景，保留进出洞穴时的渐变。
- 第二关保留原海底背景、海床、装饰水母和海草资源以便回退。苔礁的透明轮廓继续来自原图。交互海草、海葵、螃蟹和水母等原机关动画与触发时机、分层及支点相连，本轮没有找到能直接匹配且许可明确的整套替代。原叙事界面沿用 [故事画作和字体署名](Story-Art-Credits.md)。
- 第三关原先的 Julien Jorge 森林远景有 CC BY-SA 3.0 许可，保留在工程内。巨杉画与原林景独立，没有混用像素。树干、枝叶、苔藓的原始署名见原关卡署名表。蛛丝沿用原对象并调整着色。
- 主角、种子、风铃花、藤桥以及其他定制逐帧动画保留。未确认来源的旧图不因本次替换取得新许可。历史登记见 [团队原始清单](../Game/Assets/Art/ASSET_SOURCES.md)。本次没有用生成式工具制作新图。
- 替换入口在 `Game/Assets/Scripts/Art/ChapterScenery.cs`，材质在 `Game/Assets/Resources/Grove/CanopyTint.shader`。原始场景引用保留。需要恢复原美术时对照基线 `2fb648d` 还原对应背景、地表或装饰映射即可，树枝组件与提示逻辑独立于美术。

## 原始文件 SHA-256

- `Glade.jpg` · `b3a0d517e5a6f2c11b0064540a7118e14643f06610e246027417ac0269204bea`
- `GrassPath.jpg` · `7f30b163739435c11f500f3818c7bb4922bab5f2734cc9ba6dd36817f0c9a8ab`
- `Object_16.png` · `5fef3cb1e158531bea1905e9ea2d1e86caa6f8a1ee81cee7bf835031d189667e`
- `Object_18.png` · `1fd7b20e5830d514ec9c59aaaa5969d48ed76cdb5e52fcbd833272ff46f01fac`
- `Shore.jpg` · `78eae8ce6209f79417a15ba863fe828f983c22f7e63a9ee3ef504a0062a05ea9`
- `fish_blue.png` · `5d1bb0ff945c4ff3eb25a61996ee17938e71f290b9689cff4d586bc5375dcc48`
- `Reef.jpg` · `11f8737b6d503bdedcf361cbc71db7d8d789f07b52bd6a26b202c85c297bf56f`
- `background_seaweed_b.png` · `0885b8b5a0588739c6d09df98514d7cf2dd1b892186c6e64ad3c9ad85c953134`
- `background_seaweed_e.png` · `bcf2a0ab60563c5f797193c8d750200778cdc9b6fcced6b56d757f5511db0789`
- `Sequoia.jpg` · `396663020f99920f073bce560eeb563a9cfa9d2d3d3b525d4318f7b0645ebbb2`
