# Unity 工程与文件规则

## 工程的位置

实际 Unity 工程位于仓库下的 `Game/`。使用老师要求的 **Unity 2022.3.62f1** 和官方 **2D Built-In** 模板。f1 与 f3 可并存安装；本项目统一由 f1 打开和保存，避免旧版本读取新版本写入的数据。

```text
Game-Design/
├── README.md
├── TASKS.md
├── docs/
├── templates/
└── Game/                       Unity Hub 添加这个目录
    ├── Assets/
    │   ├── Scenes/
    │   │   ├── Sandbox/         Sandbox_A～E.unity
    │   │   ├── MainMenu.unity   构建入口（当前空白）
    │   │   ├── Level01.unity
    │   │   ├── Level02.unity
    │   │   └── Level03.unity
    │   ├── Scripts/
    │   ├── Prefabs/
    │   ├── Art/
    │   ├── Animation/
    │   ├── Audio/
    │   └── UI/
    ├── Packages/
    └── ProjectSettings/
```

## 当前工程设置

- 完整版本：2022.3.62f1（4af31df58517）。
- 模板：Unity 安装包自带 2D Built-In；没有导入第三方美术或玩法包。
- 资源序列化：Force Text；版本管理：Visible Meta Files。
- 输入：现阶段保留模板的 Input Manager；新 Input System 需全组确认后统一更改。
- 构建顺序：MainMenu → Level01 → Level02 → Level03。测试场景不进入构建。
- 分辨率：1280×720，窗口模式。
- 当前只有官方模板的摄像机；没有玩家、UI、解谜或通关流程。
- 正式发布目标仍待确认。本机 Mac 构建用于检查环境，不能代替最终 Windows/WebGL 验收。

场景分工：A 修改 Sandbox_A，B 修改 Sandbox_B，C 修改 Sandbox_C，D 修改正式 Level01～03，E 修改 Sandbox_E 并按约定交接正式场景。公共 MainMenu 与构建顺序由 A 维护。

## 其他成员第一次打开

1. 同步包含实际工程的 `main`。
2. 在 Unity Hub 使用添加现有本地项目的功能，选择 `Game` 文件夹。
3. 使用 2022.3.62f1 打开，等待首次导入。
4. 打开基础场景运行，检查 Console 是否有编译错误。
5. 遇到版本提示时先向 A 核对，确认后再改变工程版本。

## 哪些文件进入仓库

| 内容 | 处理方式 |
| --- | --- |
| Assets 及其 `.meta` | 一起提交，包含脚本、场景、预制体、可分发素材与配置 |
| Packages | 提交项目所需的依赖配置 |
| ProjectSettings | 提交公共工程设置 |
| Library、Temp、Obj、Logs、UserSettings | 自动生成或本机内容，由忽略规则排除 |
| 构建目录和压缩包 | 本仓库默认排除，放 Releases 或受控共享位置并记录链接 |
| 学号、含个人信息的报告、受限原始资料 | 放受控副本，按提交要求交老师 |

资源与 `.meta` 共同决定引用关系。移动、重命名资源优先在 Unity 的 Project 窗口中进行，确认资源与元数据一起更新。[Unity 官方版本管理说明](https://docs.unity.cn/2021.2/Documentation/Manual/ExternalVersionControlSystemSupport.html)

`.gitignore` 已覆盖工程在根目录或 `Game/` 下的常见生成目录。它只影响未追踪文件；已经被 Git 追踪的内容不能仅靠新增忽略规则消除。

## 公共对象与场景

公共文件的默认负责人、申请占用、PR 待检查期间的保留、联测后的释放，统一按 [文件归属与交接](13-file-ownership.md) 执行。分支不锁文件；交接必须以最新 main 的实际 commit 为基础。

玩家、植物、收集物、检查点等做成可复用的 Prefab 后，由负责人维护。正式场景主要负责摆放和参数配置。修改 Prefab 时确认是否影响所有关卡；改变脚本字段时检查已有对象是否需要重新配置。

建议 B、C 分别在自己的 Sandbox 场景中验证功能；D 在正式场景中使用通过验证的对象；E 与场景负责人交接后布置视听。

## 导出与测试

12-02 前就完成一次 Editor 外运行。选 Windows 时在 Windows 电脑验证完整目录；选 WebGL 时尽早验证实际托管链接。构建菜单名称随 Unity 版本可能显示为 Build Settings 或 Build Profiles，按团队所选版本操作。

构建场景顺序、默认入口与最终结束流程由 A 维护。每次正式打包记录版本或 commit、测试人、目标机器和结果。

## 大文件与素材许可

普通 Git 上传会警告超过 50 MiB 的文件，并阻止超过 100 MiB 的单文件；网页上传有更小限制。遇到大型原始素材时先与 A、E 确认是否使用 Git LFS，或在允许的共享位置保存；本次未自动启用 LFS。运行版本可通过 Releases 或共享盘分发。[GitHub 官方大文件说明](https://docs.github.com/en/repositories/working-with-files/managing-large-files/about-large-files-on-github)

确认素材许可允许相应用途与公开分发。仅允许用于游戏的资源，不一定允许原始素材公开放仓库。E 记录作者、来源、许可和使用位置，受限制的资源按许可要求受控保存。

## 手动交付资源包时

在 Unity 选择本次需要交付的对象或资源，使用 Export Package 或对应版本中的导出资源包功能，检查依赖清单。公共脚本和队友文件可能被依赖规则包含，导出和导入双方都要核对。资源包不能代替整个项目的 Packages 与 ProjectSettings 管理。[Unity 官方导出说明](https://docs.unity.com/en-us/engine/6000.0/manual/assets-and-media/asset-packages/create)
