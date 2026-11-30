# 每个人每天照着做：操作速查卡

统一 **Unity 2022.3.62f1**，Unity Hub 打开本地仓库的 `Game`。第一次下载看 [新成员开始](00-start-here.md)，完整解释看 [完整工作流](12-team-workflow.md)。

## 第一次设置只做一遍

安装 GitHub Desktop 并登录自己的账号 → 接受协作邀请 → 已有 Git 仓库用 Add Local Repository 选外层 Game-Design，没有仓库才 Clone → Unity Hub 添加里面的 Game → 用 f1 打开。详细按钮见 [Desktop 入门教程](05-github-desktop.md)。

第一次 Clone，以后 Fetch/Pull 更新同一份本地仓库。Unity 保存只在本机，Commit 保存本地记录，Push 上传分支，PR 合并后队友 Pull main 才接收到共同版本。

## 开始一个新任务

1. 认领任务编号，确定另一位检查人。先查 [文件归属](13-file-ownership.md)，公共文件在 [协作登记](https://github.com/Raining777/Game-Design/issues/1) 申请并等 A 确认。
2. 保存并退出 Unity；旧修改先提交在正确分支。Desktop → Current Branch → main → Fetch origin → 如有提示再 Pull origin。
3. Current Branch → New Branch，从 main 建任务分支；确认当前分支正确，再打开 Unity。
4. 只改自己的 Sandbox 或获准文件；制作、自测、保存。需要扩大文件范围时先补交接。

## 交出一个小功能

1. 退出 Play 后保存并退出 Unity → Desktop Changes 逐项检查，资源和原 `.meta` 一起保留；只提交本次任务所需内容。
2. 写清成果 → Commit to 当前任务分支 → 第一次 Publish branch，之后 Push origin。
3. Preview Pull Request / Create Pull Request → **base: main，compare: 自己分支**。
4. 填模板：任务、精确文件、占用确认、入口场景、操作、实际结果、已知问题、接入办法，交检查人。
5. 有问题就在原分支修复并 Push。公共文件保持占用，直到 A 合并联测后确认释放。

## 收到检查任务

保存自己的工作并退出 Unity → Desktop 的 Current Branch → Pull Requests → 选择 PR → 用 f1 实测 → 在 GitHub PR 写检查的 commit、步骤和结果。检查时保持文件只读用途，不保存无关场景或上传队友分支的额外变化。

## 接手或继续工作

| 情况 | 操作 |
| --- | --- |
| 接手别人交付的公共场景 | 等 A 记录合并联测与释放 → 同步该 main commit → 建新任务分支 → 登记下一轮占用 |
| 旧任务跨天没完成 | 继续原任务分支；需要更新时先提交进度并退出 Unity，再同步 main、切回任务分支，把 main 合入它，复测后 Push |
| 出现冲突或不明的修改携带提示 | 先停止当前切换/编辑，保留恢复副本和分支，请 A 与文件负责人按完整工作流处理 |
| PR 合并后开始新任务 | 退出 Unity → main → Fetch/Pull → 从最新 main 建新任务分支 |

## 每个人的工作位置和交接

| 人 | 先做 | 工作位置 | 交给谁检查/接入 |
| --- | --- | --- | --- |
| A | 主菜单进入第一关，再做暂停/继续/重试、HUD | Sandbox_A、获准的 MainMenu、UI/Flow 模块 | B/C 检查；与 D 的关卡连接 |
| B | 第二台电脑打开验证；玩家移动、跳跃、摄像机 | Sandbox_B、Player 模块 | D 检查与接入；通知实际跳跃范围 |
| C | 一种核心互动，再做收集与出口条件 | Sandbox_C、Interaction 模块 | B/A 检查；D 接入，A 连接进度 |
| D | 第一关方块地图，接入已合并的 B/C 对象 | Sandbox_D、获准的 Level01～03 | A/B/C 检查；合并联测释放后交 E |
| E | 风格素材样例，实际接入动画/声音反馈 | Sandbox_E、Art/Animation/Audio/Feedback | D/C 检查；正式场景或他人 Prefab 需先交接 |

Sandbox 场景都在 `Game/Assets/Scenes/Sandbox/`；正式场景在 `Game/Assets/Scenes/`。模块子目录需要时在 Unity 中创建。角色账号对应看 [成员表](02-team-roles.md)。

## 收工前每人报告三句话

今天完成什么、证据在哪；下一份交付是什么、预计何时展示；现在卡在哪里、需要谁提供什么。A 汇总 TASKS 和交接状态。个人记录由本人真实填写，空白模板不算完成。

这套操作减少冲突和覆盖，不是自动文件锁。对同一公共文件，PR 待检查期间继续占用，下一位从已释放的最新 main 接手。
