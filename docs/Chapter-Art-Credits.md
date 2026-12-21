# Passing Light · 三关精修素材来源

> 新版实际使用清单与回退范围见 [三关场景替换记录](Scene-Replacements.md)。以下为原精修版的来源记录。

本轮新增的 21 张贴图位于 Game/Assets/Resources/Grove。原始图片直接来自下列公开发布的附件，未用生成图替代。Unity 运行时按场景裁切、缩放、分层和调色。每张贴图的 SHA-256 见下表，可与原始文件比对。

| 作品与原始下载 | 作者 | 文件和用途 | 授权及处理 |
| --- | --- | --- | --- |
| [Seamless Parallax Cave Background](https://opengameart.org/content/seamless-parallax-cave-background) · [ZIP](https://opengameart.org/sites/default/files/Seamless%20Parallax%20Cave%20Background.zip) | JonathanPalmerGD，基于 PWL 的 [Seamless Cave Background](https://opengameart.org/content/seamless-cave-background) | Cave Back / Far / Mid / Front.png，第一关地底洞穴 | CC0，四层视差、冷色调和入洞即显示 |
| [Large forest background](https://opengameart.org/content/large-forest-background) · [PNG](https://opengameart.org/sites/default/files/forest-background.png) | © 2012-2013 Julien Jorge <julien.jorge@stuff-o-matic.com> | forest-background.png，第三关林间与树心背景 | [CC BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0/)，保留署名。该背景的调色和视差改编同样以 CC BY-SA 3.0 发布 |
| [Handpainted Platform Tileset](https://opengameart.org/content/handpainted-platform-tileset) · [ZIP](https://opengameart.org/sites/default/files/free_flat_tileset.zip) | Franco Giachetti / LudicArts | Tile_10/11/12.png 为三关平台边缘。Object_2/6/8/13/14.png 为石块、草丛和灌木 | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)，裁去空白，分段拼接，按章节调色 |
| [Foliage Branches and Leafs (Toon)](https://opengameart.org/content/foliage-branches-and-leafs-toon) · [ZIP](https://opengameart.org/sites/default/files/JungleLeafs.zip) | Scraphead | Branch3_Grad_1.png、Branch2_Grad_1.png，三关平台垂叶、第一关柳藤和第三关树枝剪影 | CC0，翻转与调色 |
| [Leaf Masked Texture](https://opengameart.org/content/leaf-masked-texture) · [PNG](https://opengameart.org/sites/default/files/leaf_texture.png) | YCbCr | leaf_texture.png，第三关叶片与风柱 | CC0，缩放与着色 |
| [Fish Pack 2.0](https://opengameart.org/content/fish-pack-0) · [ZIP](https://opengameart.org/sites/default/files/kenney_fish-pack_2.0.zip) | Kenney.nl | PNG/Double/fish_grey_long_a.png、fish_grey_long_b.png，第二关两只巡逻电鳗的外观 | CC0，裁去边距、拼接并调成预警黄 |
| [Mossy Rock](https://polyhaven.com/a/mossy_rock) · [JPG](https://dl.polyhaven.org/file/ph-assets/Textures/jpg/1k/mossy_rock/mossy_rock_diff_1k.jpg) | Rob Tuytel | mossy_rock.jpg，第一关洞穴岩壁 | CC0，1K Diffuse，平铺调色 |
| [Mossy Sandstone](https://polyhaven.com/a/mossy_sandstone) · [JPG](https://dl.polyhaven.org/file/ph-assets/Textures/jpg/1k/mossy_sandstone/mossy_sandstone_diff_1k.jpg) | Dimitrios Savva | mossy_sandstone.jpg，第二关礁壁 | CC0，1K Diffuse，平铺调色 |
| [Bark Willow](https://polyhaven.com/a/bark_willow) · [JPG](https://dl.polyhaven.org/file/ph-assets/Textures/jpg/1k/bark_willow/bark_willow_diff_1k.jpg) | Dimitrios Savva（摄影）、Dario Barresi（处理） | bark_willow.jpg，第三关树干、倒木和枝条 | CC0，1K Diffuse，平铺调色 |

[CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) · [Poly Haven 授权说明](https://polyhaven.com/license)。如转发试玩包或工程，请一并保留本页、作者、作品链接、授权链接和改动说明。

## 工程内复用

气泡、流光和树心使用项目已有 Game/Assets/UI/PassingLight/Resources/WorldArt 下的 Ring.png、SoftCircle.png 和 Sprout.png。第一关地表、第二关海底原画、角色和原有机关等仍沿用团队版本。历史美术记录见 Game/Assets/Art/ASSET_SOURCES.md，其中未确认的项目仍待原作者补齐。本页仅记录此次精修新增和直接调用的素材。

## 原始文件核对

| 文件 | SHA-256 |
| --- | --- |
| bark_willow.jpg | C7DE3072C2320934A3D9F5BC6C9CB58819952C0B3BD04F4E71B24CF89DBB6AD6 |
| Branch2_Grad_1.png | 9EF9087DCBBEA30249B312F52195755D71C0E9F6DC4D457F49B15AF98CF7F172 |
| Branch3_Grad_1.png | 97C63D6505F9DB0D3558D10AB9FB0456E5B009BD6B6D25C93C51F4B8F3038C49 |
| Cave Back.png | 245D9AD033FF9888AB9086BE3395C26B5D80F3097AE939F53BFEBC404BB08E44 |
| Cave Far.png | 004254AE881F84ACB17E6368BAE4F46B7D3E356B7D5481FC2D7B5BF7343DE7E8 |
| Cave Front.png | 7D313E6C3B95D4DBFAA06DA0A0B7EC413D6D132D2BE11E5D346731481906A209 |
| Cave Mid.png | 40944A78E95A4A63F1F69EEFA5A5C9B8B95B6701C99408D380A5ECA2A429D3C7 |
| fish_grey_long_a.png | 13FC15E18F842347B73AD26FAFBFF95CB75F94D682571FADF9D5F4FBAE58A9F9 |
| fish_grey_long_b.png | 77BA161ECA1BE4D3C80A0340731C2A5C1824A120EF43FDE677AFD41AF40DCE67 |
| forest-background.png | 2443D2111DBB1936F604B42C9B15F7CF5A26A64FD597D83FBC8C86DC6DF9F887 |
| leaf_texture.png | 04C359436F353AD97BCA32937F417E459F5FBC5F178892B735E48C52B9DFBE5B |
| mossy_rock.jpg | 4DBF37F1B0465C9C8914213163923BE159716F5B97FB6946437B6C5E143EF540 |
| mossy_sandstone.jpg | 61CCD3B5EC1F8D27CEEE79BEF9CED8064C7555570EA53D86EBAC35FC337E2997 |
| Object_13.png | 20768DECD7CB4DC116C4DCFC0C00DA0580F21A2714A6D9C3A9B1BFC11D9D4AC7 |
| Object_14.png | 962686B3969266DA42E6958E0C5E9D4D589373258BD54B390514C73182842197 |
| Object_2.png | 4525AE816F6E56E0E906872C47A68E93BDEFBE4FA09E83F3830CEBCDE4986A6C |
| Object_6.png | 46BA727E40230B9E6B1B5DF397C2945270C874A801CF3D6B8B91BAD0420C3724 |
| Object_8.png | 8C2856D98AFE3F7663EC916E464F783FDF41C453ED2949931BFD9762618A4D76 |
| Tile_10.png | 9C82B3200FCFB2DDA4D5EE852D22E29FD7B00D09404E62CCECFB2A82FB5BED96 |
| Tile_11.png | DB863D95F78B35A74DF5DCF37692B96D1DA619E0F8B46E8D8368BA8FCB559BD1 |
| Tile_12.png | 9FDD2BEB10A85A4FC6621D3E45C9B34BDF6E66E9DA9E4D92CB62DF69560DA88C |
