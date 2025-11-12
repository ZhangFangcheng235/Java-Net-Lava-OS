JNLOS (JAVA NET LAVA OS) - 运行与测试说明

概述
---
这是一个窗口化的“操作系统”样例（WPF，.NET 9），实现了：
- 启动时检测 D 盘是否存在 *.hyc 文件来判断是否已安装。
- 安装向导会在用户指定目录写入 `JNLOS.hyc` 来标记已安装。
- FileManager 支持将主机文件拖入沙盒（复制到保存目录），并对 `.fept` 做特殊处理。
- 安装时可以选择 `.hyc` 存放位置，程序会持久化到应用配置（位于 `%APPDATA%\JNLOS\config.json`）。

如何运行
---
1. 使用 dotnet 运行（需要已安装 .NET 9 SDK 或 Runtime）：

```powershell
# 从项目目录运行（会构建并运行）
dotnet run --project f:\JNLOS\JNLOS.csproj
```

2. 或直接运行已编译的 exe：
- 在 `f:\JNLOS\bin\Debug\net9.0-windows\`（或 Release）目录双击 `JNLOS.exe`。

安装/恢复测试
---
- 第一次运行（或在 D 盘没有 `.hyc` 文件时）程序会启动安装向导。完成安装并在最后一步创建 `JNLOS.hyc`，并把 `.hyc` 路径保存到 `%APPDATA%\JNLOS\config.json`。
- 若要强制重新进入安装向导，请删除配置路径下的 `.hyc` 文件（例如 `%APPDATA%\\JNLOS\\JNLOS.hyc`），然后重启程序。
- 若想直接进入桌面，确保 D 盘任意位置或安装配置路径下存在 `.hyc` 文件。

配置文件位置
---
- 全局配置文件： `%APPDATA%\JNLOS\config.json`，里面包含 `HycPath` 与 `SaveLocation`。可以手动编辑或通过程序设置更改。

安全说明
---
- 为安全起见，拖放 `.exe` 文件会先复制到沙盒保存目录，然后询问是否运行（避免直接在宿主上下文运行未知 exe）。

接下来可以做的改进
---
- 更完整的 Windows 11 风格 UI 皮肤与图标资源替换（需要图像资源）。
- 将 `JNLOS` 打包为独立安装器与引导介质（实现双系统安装需要额外工具和步骤）。

如果你希望我继续：
- 我现在可以把安装时选择的 `.hyc` 路径完整接入 `App` 启动检测（优先级A 已部分完成），并把 SaveLocation 用在保存/恢复流程中。
- 接着我可以美化 UI（圆角、任务栏样式、鼠标指针），或调整拖放策略的细节。
