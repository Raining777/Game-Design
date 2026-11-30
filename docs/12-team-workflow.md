# 五人协作完整工作流：从认领任务到合入游戏

更新：2026-11-29。适用仓库：`Raining777/Game-Design`。所有人使用 **Unity 2022.3.62f1 / 2D Built-In**，在各自电脑上克隆仓库，Unity Hub 添加仓库内的 `Game`。

本页是日常操作主入口。先确认 [成员对应](02-team-roles.md)，再看 [文件归属与交接](13-file-ownership.md)。A 是当前发起人；B–E 由本人确认，不能按 GitHub 昵称猜测。

第一次用 Desktop 时，先看 [安装、添加现有工程与同步按钮教程](05-github-desktop.md)。已有 Git 仓库用 Add Local Repository，没有仓库才 Clone；Desktop 添加外层 Game-Design，Unity Hub 添加内层 Game。首次 Clone 后，日常在同一份仓库 Fetch/Pull 更新，保存不会自动同步。

## 1. 先看懂整个过程

**认领小任务 → 确认文件归属 → 同步 main → 建任务分支 → Unity 制作和自测 → Commit + Push → PR → 队友实际检查 → A 逐个合并 → main 联测 → 释放占用 → 下一任务。**

```mermaid
flowchart TD
    A[认领任务并确认文件归属] --> B[同步 main 并建立任务分支]
    B --> C[在自己的场景制作和自测]
    C --> D[Commit 和 Push]
    D --> E[发起 PR 到 main]
    E --> F[队友打开分支实际检查]
    F --> G{检查通过且基于最新 main?}
    G -- 否 --> C
    G -- 是 --> H[A 逐个合并并检查整合版本]
    H --> I{相关流程正常?}
    I -- 否 --> J[保留证据并安排修复或 Revert PR]
    J --> C
    I -- 是 --> K[更新任务和交接记录并释放文件]
    K --> A
```

`main` 是共同版本；任务分支保存一个小功能；PR 是请队友检查并合并的申请。Commit 只保存在本机，Push 后队友才看得到；上传分支不等于进入 main。分支也不会自动锁住场景。下文的文件占用是团队交接约定，不是 Git 强制锁定，仍可能需要处理冲突。

## 2. 会议结束前先明确四件事

1. 在成员表确定 A–E 与本人确认的账号，每项任务有执行人和另一位检查人。
2. 在 [设计决定](../templates/decisions.md) 确定按键、一种核心互动、收集与出口条件、失败和重试保留的状态，以及主要发布平台。
3. 每人从 [任务看板](../TASKS.md) 认领一个可演示的小任务，写清文件范围、验收方法与约定时间。
4. 由 A 维护任务看板的状态；成员在自己的任务 Issue/PR 中报告进展。公共文件占用统一在 [协作登记 Issue](https://github.com/Raining777/Game-Design/issues/1) 追加评论，由 A 确认。同一份 TASKS、README 和成员表由 A 汇总更新，减少多人同时编辑。

协作登记的请求、确认和释放格式见 [交接规则](13-file-ownership.md)。个人 Sandbox 默认只由本人修改；正式场景、公共 Prefab、公共脚本和工程设置，在编辑前登记并取得确认。

## 3. 第一次加入：每个人都做一遍

1. 登录自己的 GitHub 账号，接受仓库邀请。成功标志是能向团队仓库发布自己的任务分支。
2. GitHub Desktop → `File → Clone repository → URL`，填写 `https://github.com/Raining777/Game-Design.git`，选择自己的本地目录并 Clone。只克隆一次，后续通过同步更新。
3. 安装 Unity **2022.3.62f1**。Hub → Projects → Add / Add project from disk，选择 `Game-Design/Game`。
4. 等首次导入，打开 `Assets/Scenes/Sandbox/Sandbox_自己的角色.unity`，按 Play，检查 Console。当前基础场景为空白，只验证启动，不代表玩法完成。
5. B 优先在第二台电脑记录系统、完整版本、能否打开/Play 和问题，交给 A 更新 S05；其他成员也分别验证。
6. 做一个小任务并走完分支、PR、检查、合并流程。个人信息和受限素材保持受控保存，贡献只记真实执行结果。

首次下载和按钮说明见 [Desktop 教程](05-github-desktop.md)。各自打开本地副本，网盘只用于约定的备份和交付。

## 4. 开始新任务：照着点击

| 顺序 | 操作 | 成功标志 |
| --- | --- | --- |
| 1 | 保存 Unity 中的场景和资源，退出 Editor；在 Desktop 检查 Changes | 上一任务的修改已在正确分支妥善提交；没有不明修改等待携带到别处 |
| 2 | Current Repository 选择 `Game-Design`，Current Branch 选择 `main` | 当前显示 main |
| 3 | 点击 Fetch origin；出现 Pull origin 时再点击 | 本地 main 与远端 main 同步 |
| 4 | 在协作登记中确认本次涉及的公共文件已获准使用 | 没有另一人仍在制作或等待合并的同一文件 |
| 5 | Current Branch → New Branch，以 main 为基础建立下面约定的任务分支 | 当前显示自己的新分支 |
| 6 | 打开 Unity，确认版本、场景和任务范围后制作 | 只改本任务负责的文件 |

建议分支例子：A `feat/a-a01-menu`，B `feat/b-b01-player`，C `feat/c-c01-plant`，D `feat/d-d01-level01`，E `feat/e-e01-art-sample`。一个分支对应一个可检查的任务，不把整个学期的工作都放在一个长期个人分支。

切分支时出现保留或携带本地修改的提示，先取消切换，确认修改归属；不要让上一任务的未保存修改混入 main 或队友分支。

## 5. 五个人分别怎么做

路径从 `Game/Assets/` 开始。下面的模块子目录是命名约定，需要时在 Unity Project 窗口创建；目前不代表已有对应脚本或 Prefab。

| 角色 | 制作位置与负责文件 | 第一份交付与检查人 |
| --- | --- | --- |
| A | `Scenes/Sandbox/Sandbox_A.unity`；`Scenes/MainMenu.unity`；`Scripts/UI/`、`Scripts/Flow/`、`Prefabs/UI/` | A01：菜单进入 Level01，暂停/继续/重试可操作；B 实测，C 核对状态 |
| B | `Scenes/Sandbox/Sandbox_B.unity`；`Scripts/Player/`、`Prefabs/Player/`；玩家、摄像机、检查点与恢复 | B01/B02：玩家移动跳跃和跟随；D 实测并记录可用跳跃范围 |
| C | `Scenes/Sandbox/Sandbox_C.unity`；`Scripts/Interaction/`、`Prefabs/Interaction/` | C01：一种互动可触发和重置；B 实测。C02 进度与出口条件由 A 检查连接 |
| D | `Scenes/Sandbox/Sandbox_D.unity`；`Scenes/Level01.unity` 至 `Level03.unity`；`Prefabs/Level/` | D01：第一关灰盒路线，接入 B/C 已合并对象；A 检查流程，B/C 核对关卡使用 |
| E | `Scenes/Sandbox/Sandbox_E.unity`；`Art/`、`Animation/`、`Audio/`；`Scripts/Feedback/`、`Prefabs/Feedback/`（需要时） | E01：风格样例，实际接入一个动画或声音反馈；D/C 检查，来源表完整 |

D 在 B/C 制作期间可以搭地图；E 可以准备素材；A 可以制作菜单。大家能同时推进，不需要五个人依次等待。

B/C 先把功能做成可复用对象并合并，D 再从更新后的 main 接入关卡；C 定义收集和出口条件，A 负责 HUD 和加载场景，D 配置场景中的对象，避免两个模块各自执行一次切关。B 负责玩家恢复，A/B/C 共同确认恢复时进度状态。E 修改 B/C 的 Prefab 或 D 的关卡前，要取得这些具体文件的交接确认。

## 6. 制作和自测

1. 一次完成一个小功能，优先在自己的 Sandbox 验证，再按交接安排接入正式关卡。
2. 先与受影响成员说清接口：需要引用什么对象、谁发起事件、何时刷新/重置、哪些参数可以调整。接口决定写进任务 Issue 或交接记录；本页不预设已实现的代码接口。
3. 移动、重命名资源在 Unity Project 窗口操作，资源与原有 `.meta` 同行。Prefab 的 Inspector 改动可能只属于场景实例，交接时说明是否 Apply 到公共 Prefab。
4. 按任务验收标准实际运行，记录入口场景、操作、预期和结果。测试当前功能，也测试一次暂停、重试或关卡接入中受影响的流程。
5. 保存并退出 Unity，再查看 Desktop Changes。发现无关场景、公共配置或依赖大量变化时，先找原因和负责人；不要随意丢弃未知修改，也不要把它们混入本任务。

`.meta` 的 ID 和导入设置关系见 [Unity 2022.3 资源元数据说明](https://docs.unity3d.com/cn/2022.3/Manual/AssetMetadata.html)。

## 7. 提交、上传、创建 PR

1. Desktop Changes 逐项核对；资源和 `.meta` 成对，新增文件夹的 `.meta` 也保留。Library、Temp、Logs、UserSettings、构建缓存由忽略规则排除。
2. Summary 写具体成果，例如 `B01：完成移动跳跃和地面判断`。勾选本次关联文件，Commit to 当前任务分支。
3. 第一次点 Publish branch，之后点 Push origin。确认远端正确分支出现该提交。
4. Preview Pull Request → Create Pull Request；确认 **base 是 main，compare 是自己的分支**。
5. 填写 PR 模板：任务编号、修改文件、测试场景、复现步骤、实际结果、已知问题、文件占用确认和接入方法。写清需要谁检查。
6. 未完成时用 Draft PR，并保持公共文件占用；准备好以后再交检查。收到问题就在原分支修改、Commit、Push，原 PR 会随之更新。

PR 必须便于别人实际打开检查；截图不能替代可运行文件。Unity 开发不通过网页直接覆盖上传整个 Assets 文件夹，也不把另一个本地工程的目录直接覆盖到总工程。

## 8. 检查人怎样打开 PR

1. 先将自己的工作提交在自己的分支并退出 Unity。
2. Desktop → Current Branch → Pull Requests，选择要检查的 PR；或 GitHub PR 的 Code → Local → Checkout with GitHub Desktop。
3. 确认当前是待检查分支，使用 f1 打开 PR 指定的场景，按作者步骤测试，再检查受影响的连接。
4. 在 GitHub PR 中写测试版本/commit、操作、结果和问题。通过后给出明确确认；能使用 Review 时选择 Approve。发现问题时请作者修改，在新提交后复测。
5. 检查期间保持文件为只读用途，避免保存场景或给队友分支上传无关改动；产生本地变化时先辨认来源并与负责人确认，再切回自己的分支。

检查分支的按钮依据 [GitHub 官方查看 PR 教程](https://docs.github.com/en/desktop/working-with-your-remote-repository-on-github-or-github-enterprise/viewing-a-pull-request-in-github-desktop)。

## 9. A 怎样合并，大家怎样接回更新

1. A 维护一个待合并顺序，一次处理一个 PR。作者先把最新 main 合入任务分支，并复测关联流程；较早的检查不能替代更新后的检查。
2. 有依赖时先合并基础对象，再合并使用它的关卡，最后接入对应视听和总流程。A 的独立 UI 工作也可先合并，不必等待全部模块完成。
3. A 查看 Files changed，确认范围、另一位检查人的结果和占用登记；检查通过后在 GitHub 合并 PR。A 自己的功能也要交另一位成员检查。
4. A 退出 Unity，本地切 main → Fetch → Pull，再打开 f1 进行整合测试。若下一个 PR 依赖本次结果，先完成这次联测再处理它。
5. 在 PR 记录实际通过的项目和未具备条件而尚未测试的项目。第一关闭环形成后检查：菜单、移动跳跃、互动、收集/HUD、暂停/重试、出口/后续流程。
6. 联测通过后，A 更新 TASKS，确认共享文件释放并写明 main 的 commit。负责人保存自己的日志与证据；下一个编辑者同步此 commit 后才接手。
7. 发现回归时暂停后续合并，由原负责人修复。必要时 A 用 GitHub Revert 生成恢复 PR，检查后合并；保留历史，避免强制改写共享 main。

成员开始下一任务：退出 Unity → main → Fetch/Pull → 新建任务分支。旧任务分支在 PR 合并且证据保存后再按约定清理。

## 10. 任务没做完，main 已更新怎么办

1. 在自己的任务分支保存并 Commit 当前进度，必要时 Push 备份；退出 Unity。
2. 切到 main，Fetch/Pull，拿到最新总版本。
3. 切回自己的任务分支，选择 Current Branch → Choose a branch to merge into 当前分支，选择 main。
4. 确认方向是 **main → 自己的任务分支**，再执行合并。仅在自己分支点 Fetch/Pull，不会自动把 main 的新功能带进来。
5. 若出现冲突，按下一节处理。完成后在 f1 重新测试并 Push；检查人基于新提交确认结果。

本组日常使用普通合并，保留成员提交历史；遇到 rebase、force push、重置或丢弃提示时先停下来找 A。同步按钮依据 [GitHub 官方分支同步教程](https://docs.github.com/en/desktop/working-with-your-remote-repository-on-github-or-github-enterprise/syncing-your-branch-in-github-desktop)。

## 11. 出现冲突或误操作，按这个顺序处理

先停止继续编辑冲突文件，保留工作，不靠“全部选我的/对方的”猜结果。把当前分支、冲突路径、涉及的两个版本和截图交给 A 与文件负责人。

- **尚未 Commit 的内容**：先在受控位置复制本机 `Game/Assets`、`Packages`、`ProjectSettings` 作恢复副本；备份只用于恢复，包含受限内容时不公开上传。已提交内容可另建备份分支并 Push，保留对应 commit。
- **文字文档**：负责人逐段核对，保留双方有效内容，删去冲突标记后检查链接和表格。
- **脚本**：两位改动者一起核对接口和调用，再编译、运行受影响流程；不能只确认冲突标记消失。
- **场景、Prefab、动画或 `.meta`**：由该文件负责人协调处理。优先保留已验证的完整基础版本，把另一方必要修改在 Unity 中重新应用；资源和原 `.meta` 成对处理，不能混配或随意生成新 GUID。
- **图片、音频等二进制文件**：保留两份源文件，由 E 与对象负责人选定正式版本，需要时用不同资源名分别保存，再接回引用。
- **Packages 或 ProjectSettings**：交 A 核对版本、依赖、输入、层级和构建设置，统一一次修改后全组同步。

不熟悉当前合并状态时，先保持冲突窗口和恢复副本，找 A 协助取消/处理这次合并。解决后由负责人标记完成并提交，重新在 Unity 检查 Missing Script、Missing 引用、碰撞、动画和原功能，再上传 PR。复杂冲突的机制见 [GitHub 官方冲突说明](https://docs.github.com/en/pull-requests/reference/merge-conflicts)。

误在 main 开始、尚未提交：保存并退出 Unity，在当前提交基础上新建自己的任务分支，让修改归入正确分支后再提交。若已提交但还未 Push，先保留恢复分支并找 A 协助；若已 Push 到 main，及时记录和评估，通过正常修复/Revert PR 恢复，保留其他成员提交。

## 12. 每日收工与阶段完成

每人报告“今天完成/证据、下一份交付、阻碍与需要谁”。A 汇总任务和占用；跨天未完成的任务继续原分支，保持占用直到明确交接，不每天新建一份重复分支。

第一阶段目标是第一关小样。完成三关和视听整合后，全组在实际目标平台的 Editor 外版本完整通关，再准备报告、演示和最终链接。当前空白场景与本机 Mac 环境检查不计作完整游戏验收。日期按 [排期](03-schedule.md) 与 Moodle 的实际要求核对。

本次工作流采用任务分支、PR、人工检查和文件交接。没有在本次文档更新中配置服务器强制分支保护、自动构建或 Git LFS 文件锁；“无 Git 冲突”也不等于“游戏逻辑正确”，合并后仍需联测。
