# Codex Provider Switcher

一个面向 Windows 10/11 x64 的 Provider 管理工具，提供独立桌面应用和旧版 Codex 插件兼容层。

它可以在 OpenAI/ChatGPT 与 OpenCode Go 之间切换，管理 Provider 配置、模型和推理强度，创建配置备份，并在 OpenCode Go 激活时查看用量状态。API Key 不会写入仓库、`config.toml`、命令行参数或日志。

## 下载与安装

从 [GitHub Releases](https://github.com/suyu5757-lab/codex-provider-switcher/releases/latest) 下载最新版：

```text
CodexProviderSwitcher-1.0.0-win-x64-Setup.exe
```

安装器默认以当前用户权限安装到：

```text
%LOCALAPPDATA%\Programs\Codex Provider Switcher
```

安装后可以从开始菜单启动，也可以选择创建桌面快捷方式。安装时若检测到已安装的旧版本，会静默自动卸载旧版（`/SILENT /SUPPRESSMSGBOXES /NORESTART`，仅删除程序目录，不触碰用户数据）；卸载时默认也只删除程序文件，不删除 Codex 配置、备份、用户环境变量或 Windows Credential Manager 中的凭据。

## 主要功能

- 查看当前 Provider、模型、配置路径和运行状态。
- 快速切换 OpenAI/ChatGPT 与 OpenCode Go。
- 为 `opencode_go` 选择 Go Plan 模型。
- 新增、编辑、复制、删除和激活 Provider 配置。
- 配置 Base URL、Responses API、凭据环境变量和说明。
- 使用 Windows Credential Manager 或用户环境变量保存、清除凭据。
- 修改配置前自动创建带时间戳的 `config.toml` 备份。
- 查看、恢复和管理配置备份。
- 可选安装现有 Codex 插件兼容层。
- OpenCode Go 模型端点不可用时使用内置离线模型列表。
- OpenCode Go 用量组件支持配额、余额、Token 统计、诊断状态和刷新倒计时。

## 安全与数据位置

- Codex 配置使用 `CODEX_HOME\config.toml`；未设置时使用 `%USERPROFILE%\.codex\config.toml`。
- 应用数据、模型映射和日志位于 `%LOCALAPPDATA%\CodexProviderSwitcher\`。
- 写入配置时使用临时文件并在修改前创建备份。
- API Key 不写入 `config.toml`、项目文件、命令行参数或日志。
- 日志会对疑似敏感内容进行脱敏。
- 卸载和升级不会主动删除用户配置和凭据；新版安装包会在启动向导前静默卸载已安装的旧版（仅删 `%LOCALAPPDATA%\Programs\Codex Provider Switcher` 程序文件）。

建议将凭据保存为用户环境变量，例如：

```powershell
[Environment]::SetEnvironmentVariable('OPENCODE_GO_API_KEY', 'YOUR_KEY_HERE', 'User')
```

设置或修改用户环境变量后，请重新启动应用。

## 从源码运行

要求：

- Windows 10/11 x64。
- .NET 8 Windows Desktop SDK。
- 如果要生成安装包，还需要 Inno Setup 7。

构建独立应用和安装器：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File ".\scripts\Build-Release.ps1" -Version "1.0.0"
```

当前构建脚本默认查找以下本地工具路径：

```text
.buildtools\dotnet8\dotnet.exe
.buildtools\inno\ISCC.exe
```

构建产物：

```text
artifacts\publish\1.0.0\win-x64\
dist\installer\CodexProviderSwitcher-1.0.0-win-x64-Setup.exe
```

构建输出、编译缓存和本地工具链默认被 `.gitignore` 排除，不应提交到源码仓库。安装包通过 GitHub Release 作为发布附件提供。

## 旧版插件兼容层

旧版 PowerShell/Codex 插件位于 `plugins\codex-provider-switcher`。独立应用不依赖插件即可完成 Provider 切换；如果仍需要旧工作流，可以运行：

```powershell
& ".\plugins\codex-provider-switcher\Setup Codex Provider Switcher.cmd"
```

可用入口包括：

- `Codex Provider Switcher.cmd`：旧版 Provider 切换窗口。
- `Manage Providers.cmd`：Provider 管理窗口。
- `Launch OpenCode Usage Widget.cmd`：独立用量窗口。
- `Setup Codex Provider Switcher.cmd`：初始化 OpenCode Go Provider。

首次启动独立应用时，会读取已有的 Codex 配置和 Provider 设置；需要旧工作流时，可以在主窗口安装 Codex 集成。

## 测试

运行插件的数据层测试：

```powershell
Invoke-Pester -Path ".\plugins\codex-provider-switcher\tests" -PassThru
```

Windows UI Smoke 项目位于 `tests\CodexProviderSwitcher.App.Smoke`，用于验证桌面应用基本启动和交互流程。

## 仓库结构

```text
app\CodexProviderSwitcher.App\        独立 WinForms 桌面应用
plugins\codex-provider-switcher\      旧版插件、技能脚本和数据测试
tests\CodexProviderSwitcher.App.Smoke\ 桌面应用 Smoke 测试
installer\CodexProviderSwitcher.iss   Inno Setup 安装器脚本
scripts\Build-Release.ps1             发布构建脚本
.agents\plugins\marketplace.json      本地 Codex 插件市场清单
```

## 发布说明

当前版本为 `1.0.0`，目标平台为 Windows x64。升级无需手动卸载，安装器启动时会自动静默清理旧版程序文件（保留配置、备份与凭据），实现覆盖式更新；当前暂不包含在线更新服务和代码签名。
