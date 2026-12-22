# 美术素材来源（E）

> **当前三关运行时替换** 见 [场景素材、作者、许可及校验值](../../../docs/Scene-Replacements.md)。原文件继续保留，下表记录历史美术来源。

按 `templates/asset-credits.md` 填写。以下素材都是 E 用 AI 图像工具生成后再处理的原创素材，没有使用外部图库。
各平台的使用与分发条款**待核对**：提交报告前请在各平台的服务条款页确认商用 / 公开仓库分发是否允许，并把链接补进表格。

| 素材或文件 | 使用位置 | 作者 | 生成与处理 | 许可名称及依据 | 署名要求 | 是否允许仓库公开分发 | 记录人 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `Backgrounds/Level01/BG_Level01_Forest.png` | 第一关远景 | E | Leonardo.ai（Lucid Origin）生成森林，ChatGPT 向右扩图；拼接、裁成 3:1、调色 | 待核对平台条款 | 待核对 | 待核对 | E |
| `Terrain/Level01/Terrain_Level01_01~06.png` | 第一关地形 | E | ChatGPT 生成一张草坡过渡样图；抠图后按关卡坐标切块重拼（平地、两级下坡、坑底、上坡、土包、悬崖、屋顶） | 待核对平台条款 | 待核对 | 待核对 | E |
| `Trees/Level01/Tree_Level01_A_Seed2.png`、`Tree_Level01_B_Seed3.png` | 第一关中景树 / 高台 | E | 以原有 Seedream 5.0 Flash 树木为参考，用 ChatGPT 重绘，在 Unity 中分离白底、清理边缘并对齐跳台 | 待核对平台条款 | 待核对 | 待核对 | E |
| `Plants/`、`Underwater/` 下的图片与音效 | 互动物体外观 | E | 待填写生成工具与处理方式 | 待核对 | 待核对 | 待核对 | E |
| `ArtPreviews/` | 展示与报告用 | E | 同上，为动画预览与过程图 | 待核对 | 待核对 | 待核对 | E |
| `../Resources/Level01Trial/Level01_Trial_LedgeA.png`、`Level01_Trial_LedgeB.png` | 第一关高台（备用，找不到 E 的树时才显示） | E 原图，C 处理 | 取自 E 的 `Terrain/Level01/Terrain_Level01_02.png`，由 C 在 Claude 协助下用脚本裁切、调整形状，没有另外生成图片 | 同 E 原图 | 同 E 原图 | 同 E 原图 | C |
| `../Resources/Level01Trial/Level01_Trial_Wall.png` | 第一关洞口上方的草墙 | E 原图，C 处理 | 取自 E 的 `Terrain_Level01_04/05.png` 和 `Level01_CaveFill_04.png`，由 C 在 Claude 协助下用脚本裁切、拼接，没有另外生成图片 | 同 E 原图 | 同 E 原图 | 同 E 原图 | C |
| `../Resources/Level02Trial/Level02_Trial_Far.png`、`Level02_Trial_Mid.png` | 第二关远景、珊瑚中景 | C | C 用 ChatGPT 生成；在 Claude 协助下去白底、处理左右接缝、压暗调色 | 待核对平台条款 | 待核对 | 待核对 | C |
| `../Resources/Level02Trial/Level02_Trial_GroundTop.png`、`Level02_Trial_GroundRock.png`、`Level02_Trial_LedgeS/M/L.png`、`Level02_Trial_Cliff.png` | 第二关地面、浮台、岩壁 | E 原图，C 处理 | 取自 E 的 `Terrain/Level02/` 礁石图，由 C 在 Claude 协助下用脚本裁切、拼接、调色，没有另外生成图片 | 同 E 原图 | 同 E 原图 | 同 E 原图 | C |

处理脚本（抠图、拼接、切图）由 E 在 Claude 协助下编写，只用于处理上述 E 自己生成的图片。
