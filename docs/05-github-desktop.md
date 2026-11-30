# GitHub Desktop 操作教程

更新：2026-11-30。适合第一次使用 GitHub Desktop 的成员，Mac 与 Windows 都按同一套协作顺序操作，部分菜单文字可能不同。

整体流程先看 [完整工作流](12-team-workflow.md)，公共场景/Prefab/脚本修改前看 [文件交接规则](13-file-ownership.md)。本页按按钮操作，不要求先学习命令行。每个人使用自己的账号和本地副本；上传到同一个 `Raining777/Game-Design` 仓库。

**先记住：第一次 Clone 下载完整仓库，以后在这一份仓库里 Fetch/Pull 接收更新。Unity 保存 → Commit → Push → PR 检查合并 → 队友 Pull，成果才到达队友电脑。**

## 0 这几个软件分别干什么

| 工具 | 用途 |
| --- | --- |
| GitHub 网站 | 网上存放团队工程，查看任务、分支和 PR，进行检查与合并 |
| GitHub Desktop | 在本机与 GitHub 之间上传、下载修改，并管理任务分支和修改记录 |
| Unity Hub | 管理 Unity 版本，把本地 Game 工程加入列表并打开 |
| Unity 编辑器 | 实际制作角色、地图、菜单和游戏功能 |

GitHub Desktop 可以理解成项目的同步工具，但要主动点击提交、上传、下载；Unity 保存不会自动把修改传给别人。

两层文件夹不要选错：

```text
Game-Design/                 ← GitHub Desktop 添加或克隆的仓库
├── README.md
├── docs/
└── Game/                   ← Unity Hub 添加并打开的工程
    ├── Assets/
    ├── Packages/
    └── ProjectSettings/
```

本地文件夹可以放在各自电脑不同的位置，五个人不需要相同的绝对路径。每个人保留自己固定使用的一份本地仓库。

## 先理解六个词

| 名称 | 在这个项目里的意思 |
| --- | --- |
| Repository 仓库 | 团队的文件和修改历史 |
| Clone 克隆 | 把仓库下载成自己电脑上的工作副本 |
| Branch 分支 | 从共同版本分出来，制作当前任务的工作版本 |
| Commit 提交 | 在本地保存一次有说明的修改记录 |
| Push 上传 | 把本地提交传到 GitHub |
| Pull Request 或 PR | 请队友检查，并把任务改动合入总版本的申请 |

`main` 是共同版本。`Commit` 后还要 `Push`，其他人才看得到；`Push` 到工作分支后，还要经过 PR 合并，改动才进入 `main`。

## 1 第一次准备：按自己电脑的情况选择一条

### 1.1 全员安装与登录

1. 从 [GitHub Desktop 官网](https://github.com/apps/desktop) 下载适合自己系统和芯片的版本，安装后打开。
2. 点击 `Sign in to GitHub.com`，在浏览器使用自己的 GitHub 账号登录，按提示返回 Desktop。
3. 接受仓库所有者发来的协作邀请。能查看公开仓库，不代表已经获得上传权限。
4. 如果首次启动要求填写 Git 提交姓名和邮箱，使用本人确认的身份；需要隐藏邮箱时，可使用自己 GitHub 设置里提供的 noreply 地址，不复制队友的身份。

成功标志：进入仓库选择界面或主界面，能添加、克隆仓库。

### 1.2 电脑里已经有 Git 仓库：Add Local Repository

适用于已经有完整 `Game-Design` 仓库的成员，包括 A 当前使用的本地副本。

1. 欢迎页点击 `Add an Existing Repository from your Local Drive…`；也可用 `File → Add Local Repository…`。
2. 点击 `Choose…`，选择外层 `Game-Design` 文件夹，不是里面的 `Game`。
3. 点击 `Add Repository`。
4. 核对顶部 `Current Repository` 是 `Game-Design`，`Repository → View on GitHub` 打开的是 `Raining777/Game-Design`。

成功标志：Desktop 显示仓库、当前分支、Changes 和 History。

如果提示不是 Git 仓库，不要直接创建新仓库。网页下载的 ZIP 通常不带 Git 历史；保留其中未上传的成果，按下一节 Clone 到另一个文件夹，再由 A 协助把所需修改接回。不要用 Clone 覆盖唯一的工作副本。

### 1.3 电脑里还没有仓库：Clone 一次

1. 点击 `Clone a Repository from the Internet…`，或 `File → Clone Repository…`。
2. 选择 `URL`，输入 `https://github.com/Raining777/Game-Design.git`。
3. 在 `Local Path` 选择一个固定的本地位置，点击 `Clone`。
4. 完成后，通过 `Repository → Show in Finder` 或 `Show in Explorer` 查看。

成功标志：看到 README、docs、templates、TASKS 和 Game；以后一直使用这份本地仓库。依据：[GitHub 官方克隆教程](https://docs.github.com/en/desktop/adding-and-cloning-repositories/cloning-and-forking-repositories-from-github-desktop)。

### 1.4 把同一份工程加入 Unity Hub

1. 安装并选用全组统一的 **Unity 2022.3.62f1**。
2. Hub → `项目 / Projects` → `添加 / Add` → `从磁盘添加项目 / Add project from disk`。
3. 选择本地仓库里的 **Game**，这一层包含 Assets、Packages、ProjectSettings。
4. 如果系统文件选择器只选中文件夹后无法确认，进入 Game 这一层后再点击“打开”。
5. 打开自己的 `Assets/Scenes/Sandbox/Sandbox_A.unity` 至 `Sandbox_E.unity`，使用与自己角色对应的场景。

成功标志：Hub 列表有 Game，使用 f1 打开后可以运行自己的基础场景。当前初始场景主要只有摄像机，空白画面不等于没有工程。接收更新后继续打开同一个 Game，不需要重新添加。

### 1.5 看懂 Desktop 主界面

| 界面文字 | 含义和使用时机 |
| --- | --- |
| Current Repository | 当前正在管理的仓库，应核对为 Game-Design |
| Current Branch | 当前工作分支；main 是团队共同版本，任务制作在各自的任务分支 |
| Changes | 本机还没有提交的文件改动；逐项检查后选择本次要交的文件 |
| History | 已提交的修改记录，可以查看每次改了什么 |
| Fetch origin | 检查远端有没有更新；它不会代替 Pull，也不会自动合并另一个分支 |
| Pull origin | 把当前分支的远端更新下载到本机 |
| Publish branch / Push origin | 第一次发布任务分支／上传该分支的新提交 |

## 2 开始一项新任务

1. 在 Unity 保存工作并退出 Editor，确认本地修改已经妥善提交或保存。
2. Desktop 顶部 `Current Repository` 选择 `Game-Design`。
3. `Current Branch` 选择 `main`。
4. 点击 `Fetch origin`；出现 `Pull origin` 时点击，取得最新共同版本。
5. 确认公共文件的占用已按交接规则获准，然后点击 `Current Branch → New Branch`，以 `main` 为基础创建任务分支。
6. 使用能看出内容的名字，如 `feat/b-player-jump`、`feat/c-plant-interaction`、`level/d-level-1`、`art/e-plant-feedback`、`ui/a-pause-menu`。
7. 确认当前已切到新分支，再打开 Unity 工作。

成功标志：顶部显示自己的任务分支，工程中的基础内容与最新 `main` 一致。

分支按一次可检查的任务创建。合并后，下一个任务重新从最新 `main` 创建新分支。

如果已经在 main 制作但尚未提交：先保存退出 Unity，保留重要修改的恢复副本，再从当前 main 建任务分支；若 Desktop 询问修改去向，确认把本次任务修改带到新分支。核对分支和 Changes 后再 Commit。已经提交到错误分支时先联系 A 处理，不强行重写 main。

依据：[GitHub 官方分支教程](https://docs.github.com/en/desktop/making-changes-in-a-branch/managing-branches-in-github-desktop)。

## 3 保存并上传自己的成果

1. 在 Unity 运行自己的功能，退出 Play 模式后保存场景、资源和项目，等待文件处理完成后退出 Editor。Play 模式下的临时对象修改通常不会保留，要确认成果实际存在于编辑状态。
2. 回到 Desktop 的 `Changes`，逐个查看修改文件是否符合本次任务。
3. 确认相关 `.meta` 与资源一起提交；确认没有误改队友场景或公共设置。
4. 在 Summary 写清具体变化，如“完成玩家跳跃与地面判断”。
5. 点击 `Commit to 当前分支`。
6. 首次上传点击 `Publish branch`；已经发布的分支点击 `Push origin`。

成功标志：GitHub 网页切换到这个分支后，可以看到自己的新提交和文件。

例如 A 完成开始按钮，Summary 可写“完成主菜单开始按钮并连接第一关”。这句话只在功能实际完成并测试后填写。

提交场景、脚本和资源时，保留依赖与原 `.meta`；不要随意全部勾选。仅出现 `.vscode` 等编辑器配置，不代表已经有游戏功能成果，先确认是否为团队需要的设置。本机 Library、Temp 等生成目录按现有忽略规则处理。

依据：[GitHub 官方提交与上传教程](https://docs.github.com/en/desktop/making-changes-in-a-branch/committing-and-reviewing-changes-to-your-project-in-github-desktop)。

## 4 创建 PR 交给队友检查

1. Desktop 点击 `Preview Pull Request`，或从相应菜单进入 `Create Pull Request`。
2. 确认目标 `base` 是 `main`，来源 `compare` 是自己的任务分支。
3. 阅读差异，确认只包含预期文件。
4. 使用自动出现的模板，写明任务编号、改动、运行方法、检查结果和证据。
5. 已达到检查标准时创建普通 PR；尚未完成但需要协作时可创建 Draft PR，并明确剩余工作。
6. 在团队沟通中告知检查人；能设置 Reviewer 时选择对应成员。

成功标志：仓库的 Pull requests 中存在本次请求，队友能够按说明检查。

依据：[GitHub 官方 PR 操作说明](https://docs.github.com/en/desktop/working-with-your-remote-repository-on-github-or-github-enterprise/creating-an-issue-or-pull-request-from-github-desktop)。

## 5 检查人与 A 怎样整合

1. 阅读 PR 的变更文件、运行方法和影响范围。
2. 将自己的工作提交在自己的分支并退出 Unity。Desktop → Current Branch → Pull Requests，选择待检查 PR；或从网页 PR 的 Code → Local → Checkout with GitHub Desktop 打开。
3. 使用约定版本打开 Unity，验证该功能及关联流程。
4. 有问题时写清复现步骤，由负责人修改、上传并复测。
5. 功能通过后，由 A 或当次约定的整合人检查 PR 合并状态并合并。
6. 在 `main` 同步后再次快速运行，记录整合结果。通过后 A 更新任务并在协作登记中释放文件；作者更新日志，下一位从新 main 接手。

检查 PR 分支后在 GitHub 网页写结果，检查时保持只读用途，避免保存或上传无关改动。[GitHub 官方查看 PR 分支教程](https://docs.github.com/en/desktop/working-with-your-remote-repository-on-github-or-github-enterprise/viewing-a-pull-request-in-github-desktop)。

以上为团队协作约定，文档更新本身不等于配置了强制分支保护或自动文件锁。

## 6 队友合并后自己怎样取得更新

**不用每次重新下载整个工程。**第一次 Clone 建立本地仓库，之后在原仓库 Pull 接收需要的更新；大图片、音频等资源变化较大时，同步可能仍需较多流量。下载后 Unity 会处理更新资源并重建本机所需缓存。

日常接收不用重新 Download ZIP、重新 Clone 或重新在 Hub 添加工程。只有 Push 到任务分支、尚未合并的功能，不会因为队友 Pull main 就出现在 main；检查这种功能要按第 5 节打开对应 PR 分支。

新任务：退出 Unity，切回 `main`，点击 `Fetch origin`，再按提示 `Pull origin`，然后创建新的任务分支。

当前任务尚未完成，又需要最新 `main`：

1. 先保存并提交当前分支的改动，退出 Unity。
2. 切到 `main`，Fetch 并 Pull。
3. 切回自己的工作分支。
4. 点击 `Current Branch → Choose a branch to merge into 当前分支`。
5. 选择 `main`，确认方向是把 `main` 合入自己的工作分支。
6. 处理冲突，打开 Unity 复测，再上传工作分支。

只在自己分支点击 Fetch，不会自动把 `main` 的改动合入当前分支。

依据：[GitHub 官方同步与分支合并教程](https://docs.github.com/en/desktop/working-with-your-remote-repository-on-github-or-github-enterprise/syncing-your-branch-in-github-desktop)。

## 7 出现冲突时

完整恢复步骤见 [工作流中的冲突处理](12-team-workflow.md#11-出现冲突或误操作按这个顺序处理)。先保留双方版本并联系对应负责人。文字文档可以逐段核对合并；脚本需要相关程序成员处理；场景和预制体由该文件负责人检查。初学阶段先按团队约定选择一个明确基础，再把另一人的修改重做进去并复测。

涉及 `.unity`、`.prefab`、`.meta` 时，不要随意选全部保留一边，也不要凭外观编辑不理解的引用。处理完成后在 Unity 中检查对象、组件、碰撞和关联资源。

## 8 常见情况

| 情况 | 处理方式 |
| --- | --- |
| 本地提交了，队友看不到 | 检查是否 Push，以及是否在正确分支 |
| 分支上传了，main 没变化 | 检查 PR 是否合并 |
| Fetch 之后看不到队友功能 | 确认本地 main 已 Pull；工作分支需要另行合入 main |
| 上传要求 Fork | 检查是否登录正确账号、是否接受协作邀请，不在不清楚的情况下创建另一套团队仓库 |
| 切分支出现保留修改提示 | 先取消切换，确认当前修改归属并保存，再切换 |
| Unity 做了修改，Changes 却没有预期文件 | 确认保存发生在退出 Play 之后；核对 Unity 打开的 Game 与 Desktop 的 Game-Design 是否是同一份本地副本 |
| Hub 项目列表没有 Game | 本地有工程时按 1.4 添加；Desktop 添加仓库与 Hub 添加工程是两个步骤 |
| Desktop 提示不是 Git 仓库 | 核对选的是外层 Game-Design；若来自 ZIP，先保留成果，再 Clone 到另一个文件夹 |
| 出现大量 Library 文件 | 停止本次提交，检查忽略规则；已经被追踪的文件需由整合人处理追踪状态 |
| GitHub 提示大文件 | 暂停上传，参照 Unity 文件规则确认使用 LFS 或受控外部存储 |

## 9 只改计划文档时

公共任务表和成员表由 A 汇总维护，成员在任务 Issue/PR 报告变动。需要修改自己的文档时，可以在 GitHub 网页打开 Markdown 文件，点击编辑按钮，修改后选择创建一个新分支并提出 PR。工程、场景和素材制作使用本地副本。文档编辑也需要检查链接、表格和任务状态。

## 10 第一次全组演练

1. 每个人确认 Unity 和 Desktop 使用同一份本地工程，main 已同步。
2. 各自从 main 建一条演练分支，例如 `practice/b-first-sync`，替换为自己的角色。
3. 在自己的 Sandbox 放一个简单方块或修改它的位置，退出 Play 后保存并退出 Unity。
4. Changes 中核对只包含本人测试场景和必要资源，Commit → Publish/Push → PR。
5. 队友按说明查看，A 依次合并并联测；这是同步演练，不等于完成正式游戏功能。
6. 每个人保存自己的工作、退出 Unity，切到 main，Fetch/Pull，再打开相同工程。

成功标志：全组能在更新后的 main 中分别看到五个 Sandbox 的演练修改。后续任务继续使用同一仓库，按任务创建新分支。

## 11 同步到了哪一步

| 完成的操作 | 成果在哪里 |
| --- | --- |
| Unity 保存 | 本机工程文件 |
| Commit | 本机的修改历史 |
| Publish / Push | GitHub 上的任务分支 |
| PR 检查通过并合并 | 团队共同的 main |
| 队友切到 main 并 Pull | 队友自己的电脑 |

上传后，在任务 PR 写清“入口场景、测试操作、实际结果、已知问题、需要谁接入”。A 自己的成果也由队友检查。公共文件仍以 [协作登记](https://github.com/Raining777/Game-Design/issues/1) 的占用与交接为准。
