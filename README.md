# Game-Design

SWE305 Assignment 2 五人团队协作入口。计划制作参考《花之灵》体验特点的 Unity 2D 自然题材解谜平台游戏。

**第一次用 GitHub Desktop，先看 [从安装到同步的按钮教程](docs/05-github-desktop.md)：已有仓库用 Add Local Repository，还没有仓库用 Clone；Desktop 选外层 Game-Design，Unity Hub 选里面的 Game。**

**每天先看 [操作速查卡](docs/14-daily-quickstart.md)，全员阅读 [五人协作完整工作流](docs/12-team-workflow.md) 和 [文件归属与交接](docs/13-file-ownership.md)。第一次加入团队从 [新成员开始步骤](docs/00-start-here.md) 开始。**

第一次 Clone，以后在同一份本地仓库 Fetch/Pull，不用每次重新下载整个工程。保存 → Commit → Push → PR 检查合并 → 队友 Pull；Unity 保存不会自动同步给队友。

日常顺序：认领任务 → 确认文件归属/占用 → 同步 main → 建任务分支 → Unity 制作和自测 → Commit + Push → PR → 队友检查 → A 合并联测 → 释放占用。每个人在自己的本地副本工作，统一 **Unity 2022.3.62f1**。

## 当前状态

- 已建立 `Game/` 基础工程，使用 **Unity 2022.3.62f1 / 2D Built-In**。老师要求 f1，五人统一完整版本号。
- 《Passing Light》已接入主菜单和三关。切换到 main 并 Pull 后，在 Unity Hub 打开 Game，打开 Assets/Scenes/MainMenu.unity 并点击 Play。
- 当前版本包含自动存档、已解锁章节选择、左上角提示和轻量音效。Hoa 原声的 Intro、Hoa、Underwater、Rescue、Lullaby 及两段提示音已随工程提供，无需另外导入。
- [A 的启动与交接清单](docs/11-a-startup.md) 记录本机准备、打开方法、验证结果和下一步。
- 作业文件写明提交截止为 **2026 年 12 月 18 日 23:59**。演示日期另以 Moodle 公告为准。
- 当前发起人已确认担任 A；其余 A–E 账号对应请在 [成员分工表](docs/02-team-roles.md) 中补齐。

## 文档导航

| 想知道什么 | 打开这里 |
| --- | --- |
| 每天开工、交付、检查、接手的按钮速查 | [每日操作卡](docs/14-daily-quickstart.md) |
| 每个人从认领任务到合并怎样操作 | [完整协作工作流](docs/12-team-workflow.md) |
| 谁能改哪些文件，场景怎样交接 | [文件归属与占用规则](docs/13-file-ownership.md) |
| 公共文件现在由谁修改 | [协作登记 Issue](https://github.com/Raining777/Game-Design/issues/1) |
| A 的工程启动、版本与交接 | [A 的启动清单](docs/11-a-startup.md) |
| 今天从哪一步开始 | [开始步骤](docs/00-start-here.md) |
| 老师要求、评分与游戏目标 | [任务目标与要求](docs/01-assignment-goals.md) |
| 五个人各做什么、交给谁 | [五人分工](docs/02-team-roles.md) |
| 哪天要做到什么程度 | [排期和里程碑](docs/03-schedule.md) |
| 每天怎样交接和整合 | [团队协作规则](docs/04-collaboration.md) |
| Desktop 是什么、已有工程怎样添加、首次怎样下载、以后怎样同步 | [GitHub Desktop 从安装到同步](docs/05-github-desktop.md) |
| Unity 工程放哪里、什么文件要上传 | [Unity 工程与文件规则](docs/06-unity-project.md) |
| 今天认领什么任务 | [任务看板](TASKS.md) |
| 怎样测试、保存贡献证据 | [测试与证据](docs/07-testing-evidence.md) |
| 报告、演示、最终提交怎么准备 | [报告与提交清单](docs/08-report-demo-submission.md) |
| 冲突、红色报错、素材和公开信息怎么处理 | [注意事项与常见问题](docs/09-cautions-faq.md) |
| 想一次阅读完整方案 | [完整制作计划](docs/10-full-plan.md) |

## 协作方式

同一个仓库、各自本地副本、按任务建立分支、队友检查后合入 `main`。A 维护可运行的整合版本；B 负责玩家；C 负责互动与解谜；D 负责关卡；E 负责视听整合。每个人都实际参与游戏、测试、记录和个人演示。

同一个正式场景、公共 Prefab 或公共脚本同一轮只交给一位编辑者。PR 等待检查时继续占用，A 合并并联测后明确释放；下一位从更新后的 main 接手。个人 Sandbox 由对应角色维护，公共任务表由 A 汇总。分支和登记是协作约定，不会自动强制锁定文件。

任务完成的标准是：文件已进入总工程、功能运行通过、队友检查过、证据可找到。分支和 PR 只是保存与检查工作的方法，不能代替实际测试。

## 记录模板

- [会议记录](templates/meeting-record.md) 与 [设计决定](templates/decisions.md)
- [开发日志](templates/development-log.md) 与 [模块交接](templates/handoff.md)
- [团队贡献表](templates/team-contribution.md) 与 [个人记录填写指南](templates/individual-contribution-guide.md)
- [测试记录](templates/test-record.md) 与 [素材来源表](templates/asset-credits.md)
- 新建 GitHub Issue 时可选择任务或问题模板，创建 PR 时会出现检查清单。

## 使用边界

作业原文禁止将 AI 生成材料用于提交。这些文档用于内部理解要求和组织工作；实际提交的游戏、报告和个人反思由团队自行完成。记录只填写真实执行的工作。机制例子和内部日期属于建议，正式采用时在设计决定表中确认。

仓库在本次初始化检查时为公开状态。公开文档使用角色代号或经成员确认的账号；学号、完整提交报告和受限素材放在团队受控位置，并在交作业时按要求提供。外部素材许可需要同时允许预期用途及相应分发方式。

要求依据为团队提供的 `5.1 092026 SWE 305 Assignment 2(40) (1).docx`；详细定位见 [任务目标](docs/01-assignment-goals.md)。
