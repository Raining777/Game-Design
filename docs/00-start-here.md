# 新成员开始步骤

目标是让五个人都能拿到同一份工程、完成自己的任务，并把成果交进同一个游戏。下面每一步都有成功标志。

## 第一次由全组一起做

1. 打开 [成员分工](02-team-roles.md)，确定 A–E 对应谁，填写经成员确认的 GitHub 账号。
2. 打开 [任务目标](01-assignment-goals.md)，一起确认至少三关、完整 UI、独立运行版本及个人贡献要求。
3. 使用 [设计决定模板](../templates/decisions.md)，确定游戏概念、主要规则、按键、失败恢复、Unity 版本和主要发布平台。
4. 查看 Moodle，确认演示日期是否需要提前内部排期。
5. 在 [任务看板](../TASKS.md) 确认每个任务的负责人、检查人和时间。

成功标志：五个人对第一版做什么有同样理解，每项近期任务都有人负责。

## 仓库所有者先做

仓库所有者账号是 `Raining777`，这不自动等同于分工中的 A。

1. 收集其他成员的 GitHub 用户名。
2. 在仓库打开 `Settings → Collaborators → Add people`，逐个添加正确的账号。
3. 各成员接受邀请，使用自己的账号登录 GitHub Desktop。

邀请方式依据 [GitHub 官方说明](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/repository-access-and-collaboration/inviting-collaborators-to-a-personal-repository)。邀请需要正确用户名，本次资料初始化未代发邀请。

成功标志：每个成员能用自己的账号上传一个任务分支。

## 每个人在自己电脑上做

1. 安装并登录 [GitHub Desktop](https://desktop.github.com/)。
2. 按 [操作教程](05-github-desktop.md) 克隆 `https://github.com/Raining777/Game-Design.git`。
3. 下载完成后，先阅读本文件和自己的职责。
4. A 创建并上传实际 Unity 工程后，其余成员再同步，通过 Unity Hub 添加仓库内的 `Game` 文件夹。
5. 使用团队确认的 Unity 版本打开，运行基础场景。

目前资料初始化没有创建 Unity 工程；如果还看不到 `Game/Assets`、`Game/Packages`、`Game/ProjectSettings`，先做准备任务，等负责工程的人上传后再打开。

成功标志：第二位成员能在自己的电脑上打开同一工程并运行基础场景。

## 第一轮合作

五个人共同做出一个小测试区域：角色能移动和跳跃，能进行一次核心互动，能拾取物品，HUD 会变化，能到出口并重试。这个流程通过后，再扩大成三个正式关卡。

每个人先认领一项小任务，走完“建立分支 → 修改 → 运行 → 提交 → PR → 队友检查 → 合并”的完整流程。
