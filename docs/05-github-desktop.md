# GitHub Desktop 操作教程

整体流程先看 [完整工作流](12-team-workflow.md)，公共场景/Prefab/脚本修改前看 [文件交接规则](13-file-ownership.md)。本页按按钮操作，不要求先学习命令行。每个人使用自己的账号和本地副本；上传到同一个 `Raining777/Game-Design` 仓库。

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

## 1 安装与下载

1. 安装 [GitHub Desktop](https://desktop.github.com/)，登录自己的 GitHub 账号。
2. 接受仓库所有者发送的协作邀请。
3. 在 Desktop 选择 `File → Clone repository`。
4. 选择 `URL`，输入 `https://github.com/Raining777/Game-Design.git`。
5. 在 `Local Path` 选择本地存放位置，点击 `Clone`。
6. 完成后通过 `Repository → Show in Finder` 或 `Show in Explorer` 查看文件。

成功标志：看到 README、docs、templates、TASKS 和实际 `Game` 工程。Unity Hub 添加 `Game`，使用 2022.3.62f1。

依据：[GitHub 官方克隆教程](https://docs.github.com/en/desktop/adding-and-cloning-repositories/cloning-and-forking-repositories-from-github-desktop)。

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

依据：[GitHub 官方分支教程](https://docs.github.com/en/desktop/making-changes-in-a-branch/managing-branches-in-github-desktop)。

## 3 保存并上传自己的成果

1. 在 Unity 运行自己的功能，保存场景、资源和项目，等待文件处理完成后退出 Editor。
2. 回到 Desktop 的 `Changes`，逐个查看修改文件是否符合本次任务。
3. 确认相关 `.meta` 与资源一起提交；确认没有误改队友场景或公共设置。
4. 在 Summary 写清具体变化，如“完成玩家跳跃与地面判断”。
5. 点击 `Commit to 当前分支`。
6. 首次上传点击 `Publish branch`；已经发布的分支点击 `Push origin`。

成功标志：GitHub 网页切换到这个分支后，可以看到自己的新提交和文件。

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
| 出现大量 Library 文件 | 停止本次提交，检查忽略规则；已经被追踪的文件需由整合人处理追踪状态 |
| GitHub 提示大文件 | 暂停上传，参照 Unity 文件规则确认使用 LFS 或受控外部存储 |

## 9 只改计划文档时

公共任务表和成员表由 A 汇总维护，成员在任务 Issue/PR 报告变动。需要修改自己的文档时，可以在 GitHub 网页打开 Markdown 文件，点击编辑按钮，修改后选择创建一个新分支并提出 PR。工程、场景和素材制作使用本地副本。文档编辑也需要检查链接、表格和任务状态。
