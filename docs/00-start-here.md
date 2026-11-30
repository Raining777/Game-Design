# 新成员开始步骤

目标是让五个人都能拿到同一份工程、完成自己的任务，并把成果交进同一个游戏。下面每一步都有成功标志。

第一次使用 GitHub Desktop，先看 [安装、添加工程与同步教程](05-github-desktop.md)。日常开发按 [完整工作流](12-team-workflow.md) 执行；编辑公共文件前查看 [归属与占用规则](13-file-ownership.md)。

## 第一次由全组一起做

1. 打开 [成员分工](02-team-roles.md)，确定 A–E 对应谁，填写经成员确认的 GitHub 账号。
2. 打开 [任务目标](01-assignment-goals.md)，一起确认至少三关、完整 UI、独立运行版本及个人贡献要求。
3. 使用 [设计决定模板](../templates/decisions.md)，确定游戏概念、主要规则、按键、失败恢复、Unity 版本和主要发布平台。
4. 查看 Moodle，确认演示日期是否需要提前内部排期。
5. 在 [任务看板](../TASKS.md) 确认每个任务的负责人、检查人和时间。

成功标志：五个人对第一版做什么有同样理解，每项近期任务都有人负责。

## 仓库所有者先做

仓库所有者账号是 `Raining777`；当前发起人已确认自己担任 A。其余角色与账号仍需本人确认。

1. 收集其他成员的 GitHub 用户名。
2. 在仓库打开 `Settings → Collaborators → Add people`，逐个添加正确的账号。
3. 各成员接受邀请，使用自己的账号登录 GitHub Desktop。

邀请方式依据 [GitHub 官方说明](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/repository-access-and-collaboration/inviting-collaborators-to-a-personal-repository)。邀请需要正确用户名，本次资料初始化未代发邀请。

成功标志：每个成员能用自己的账号上传一个任务分支。

## 每个人在自己电脑上做

1. 安装并登录 [GitHub Desktop](https://desktop.github.com/)。
2. 电脑没有仓库：按 [操作教程](05-github-desktop.md) Clone `https://github.com/Raining777/Game-Design.git`。已有 Git 仓库：用 Add Local Repository 添加外层 `Game-Design`，不用再下载。
3. 核对 Desktop 对应正确仓库，再阅读本文件和自己的职责。若只有网页 ZIP，先保留未上传成果，按教程另行 Clone，不直接覆盖或创建另一套仓库。
4. 同步最新 `main`，通过 Unity Hub 添加仓库内的 `Game` 文件夹。Desktop 选择外层仓库，Hub 选择内层工程；以后接收更新继续打开同一份。
5. 安装并选用 **2022.3.62f1**（老师要求 f1），打开 `Assets/Scenes/Sandbox/Sandbox_自己的角色.unity`。不要选择 f3 保存共享工程。
6. 首次导入后按 Play，确认 Console 没有红色编译错误，再开始任务。

`Game/Assets`、`Game/Packages`、`Game/ProjectSettings` 已建立。场景目前只包含官方模板的摄像机；蓝色空白画面是预期状态。完整启动和交接见 [A 的清单](11-a-startup.md)。

成功标志：第二位成员能在自己的电脑上打开同一工程并运行基础场景。

第一次 Clone，以后只在原仓库 Fetch/Pull 接收更新；无需每天重新下载 ZIP、Clone 或在 Hub 添加。提交到任务分支的成果经过 PR 合并后，队友 Pull main 才能在共同版本里使用。

## 第一轮合作

五个人共同做出一个小测试区域：角色能移动和跳跃，能进行一次核心互动，能拾取物品，HUD 会变化，能到出口并重试。这个流程通过后，再扩大成三个正式关卡。

每个人先认领一项小任务，走完“建立分支 → 修改 → 运行 → 提交 → PR → 队友检查 → 合并”的完整流程。

第一次不熟悉同步，可先按 [Desktop 教程第 10 节](05-github-desktop.md#10-第一次全组演练)，在各自 Sandbox 放一个方块，上传、检查、合并后全员 Pull，确认另一台电脑也能看到。
