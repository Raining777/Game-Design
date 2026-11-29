# A 的启动与交接清单

记录日期：2026-11-28。当前发起人已确认担任 A。本文记录开发环境准备，不是游戏完成记录。

## 统一版本

五人统一 **Unity 2022.3.62f1（4af31df58517）**，使用 **2D Built-In**。A 转述老师要求 f1，因此没有采用电脑原有的 f3。两版可以同时安装；打开本工程时选 f1，不在两版之间反复保存工程。

[官方 f1 下载页](https://unity.com/releases/editor/whats-new/2022.3.62f1) 提供 Windows、Intel Mac 和 Apple Silicon Mac；各人选自己电脑对应的安装包，完整版本号保持一致。

## 已准备的内容

- 仓库中的 `Game/` 是实际 Unity 工程；添加到 Hub 时选它，不选仓库外层。
- 来源是 f1 安装包自带的官方 2D 模板；广告、内购等本阶段用不到的可选依赖已移除。
- 已准备 Scripts、Prefabs、Art、Animation、Audio、UI 目录。
- 已准备 `Assets/Scenes/MainMenu.unity`、`Level01.unity`、`Level02.unity`、`Level03.unity`。
- 已准备 `Assets/Scenes/Sandbox/Sandbox_A.unity` 至 `Sandbox_E.unity`。
- 构建入口与顺序是 MainMenu → Level01 → Level02 → Level03；Sandbox 不参与构建。
- 已设置 Force Text、Visible Meta Files、1280×720 窗口模式；保留 Input Manager。
- 忽略 Library、Temp、Logs、UserSettings、构建产物；共享时保留 Assets、Packages、ProjectSettings 与所有资源 `.meta`。

场景目前只含官方模板的摄像机。按 Play 后看到空白背景是正常现象，主菜单按钮、角色和关卡内容尚未制作。SampleScene 保留作官方模板参考，不在构建顺序内。

## 本机环境验证

| 检查 | 实际结果 | 范围 |
| --- | --- | --- |
| f1 批处理导入和编译 | 成功退出 | 2022.3.62f1 实际执行 |
| MainMenu 打开与 Play | 进入 Play 至少 5 秒，再返回编辑模式 | 空白场景启动检查 |
| Mac 开发测试包 | 构建成功，0 个错误、4 个警告 | 四个空白基础场景；非正式发布包 |
| Mac 测试包启动 | 成功启动 | 仅本机启动，非玩法或完整通关验收 |
| 第二位成员电脑打开 | 待 B 或其他成员执行 | 完成后补本人结果 |
| Windows 或 WebGL 最终交付 | 待确定平台并完成开发后执行 | Mac 测试不能替代正式提交要求 |

本机验证使用的临时 Editor 检查工具已从共享工程移除。检查只证明环境能导入、编译、进入 Play 和构建，不证明游戏已实现。警告数量按最终本机构建报告记录；正式发布前仍需根据最终工程检查。

## 其他四个人拿到工程后

1. 接受 GitHub 邀请，在自己的电脑和账号中克隆仓库。已经克隆的人先同步最新 `main`。
2. 安装 2022.3.62f1；Unity Hub → Projects → Add / Add project from disk，选择 `Game-Design/Game`。
3. 确认显示 f1，打开并等待首次导入。遇到升级/降级提示先取消并核对版本。
4. 打开自己的 Sandbox，按 Play，确认 Console 没有红色编译错误。
5. 在自己的任务分支做一个小修改、提交并发 PR，由另一人检查；不要一开始一起改同一个场景。
6. B 先在自己的电脑完成上述验证，把系统、版本、结果记录给 A；之后才能将 S05 标为完成。

如果 Hub 看不到已安装编辑器，在 Installs / 安装中使用 Locate / 选择位置，选 f1 的 Unity 应用。不要为解决版本提示直接选择 f3。

日常操作按 [完整工作流](12-team-workflow.md) 执行；本页保留首次环境准备与验证记录。正式场景、公共 Prefab、公共脚本和设置的编辑按 [文件交接规则](13-file-ownership.md) 登记，合并联测后释放。

## A 现在按顺序做什么

1. 对照 [成员分工](02-team-roles.md) 确认其余四人的角色，核对邀请均已接受。
2. 让 B 完成第二台电脑打开验证；先解决版本、导入和权限问题。
3. 与 B、C、D 确认按键、暂停、恢复、进度和切关规则，写进 [设计决定](../templates/decisions.md)。
4. 在自己的分支和 `Sandbox_A` 中制作 UI：先放标题和 Start、Quit 按钮，接好第一关入口，再完成暂停、继续和重试。
5. 与 C 对接真实进度数据后做 HUD；与 D 对接三关切换，再制作结束界面。
6. 每天下班前保存场景，检查 Console，提交改动，并确认 main 的整合版本能打开。

初期不要等待美术完成。A 先用普通按钮和文字验证操作；B 先做玩家方块；C 先做一个机关；D 先做第一关灰盒；E 先确定一套可用且许可清楚的素材样例。

## 各人的第一个交付

| 人 | 先打开 | 第一个可检查成果 |
| --- | --- | --- |
| A | Sandbox_A | 主菜单按钮可进入 Level01，暂停/继续/重试可操作 |
| B | Sandbox_B | 玩家移动、跳跃、落地稳定；给 D 跳跃范围 |
| C | Sandbox_C | 一种可重复测试的互动或机关；明确状态与重置规则 |
| D | Level01 | 方块搭建的第一关路线，给 B、C 留接入位置 |
| E | Sandbox_E | 一组风格素材和声音，来源许可记录齐全 |

第一次共同目标是第一关可玩闭环。三个空白 Level 文件只是提前建立路径，不算完成三关。
