# 反重力截图助手（agy-screenshot）

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](./LICENSE)
[![Platform: Windows](https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D6.svg)](#环境要求)
[![Antigravity Plugin](https://img.shields.io/badge/Google%20Antigravity-MCP%20Plugin-1EA7FF.svg)](#安装使用)

为 **Google Antigravity** 打造的零侵入原生 Windows 截图插件（参考 QQ 截图交互体验）：无需修改客户端 `app.asar`，提供对话框下侧悬浮截图组合按钮、截完自动落入输入框（不立刻发送）、隐藏窗口截图、标注打码、桌面贴图与侧边栏历史画廊。

---

## 效果预览

<table>
  <tr>
    <td width="50%" align="center">
      <img src="./docs/images/01-capture-toolbar.png" alt="类 QQ 原生截图遮罩与标注工具栏" /><br />
      <sub><b>原生截图与全套标注工具</b>：智能窗口吸附、实时放大镜取色、马赛克打码、经典箭头、序号标号与贴图</sub>
    </td>
    <td width="50%" align="center">
      <img src="./docs/images/02-dock-and-panel.png" alt="对话框下侧停靠按钮与侧边栏面板" /><br />
      <sub><b>对话框集成与 MCP App 面板</b>：截完自动粘贴入框（不发送）、隐藏窗口截图与历史画廊管理</sub>
    </td>
  </tr>
</table>

---

## 核心特性

* **对话框下侧悬浮截图按钮（`⋮⋮ ✂ 截图 | ▾`）**
  * 无焦点 Win32 停靠胶囊，实时跟随反重力主窗口底部，点击不抢输入框焦点；切到其他软件或最小化时自动隐藏。
  * 支持按住左侧 `⋮⋮` 把手自由拖拽微调位置并记忆偏移；点击右侧 `▾` 展开快捷菜单（区域截图 / 隐藏窗口截图 / 延时 3 秒 / 全屏截图 / 开关项）。
* **截完自动放入输入框，不立刻发送**
  * 截图确认后自动写入标准 Win32 `CF_BITMAP / CF_DIB` 剪贴板，通过 Windows UI Automation 精准定位并聚焦 Antigravity 聊天输入框，自动粘贴图片预览（**绝不自动回车发送**），支持最大化与非最大化窗口。
* **隐藏窗口截图（原尺寸无损回归）**
  * 支持一键或默认开启「截图时隐藏反重力窗口」，瞬间隐藏无动画残影、直接吸附并截取背后窗口；完成后按原最大化/普通尺寸精准恢复。
* **类 QQ 原生高速截图引擎（C# / Per-Monitor V2 DPI / 多显示器）**
  * **智能窗口吸附**：悬停自动识别顶层窗口边框，单击选中整个窗口，拖拽自由框选；支持 8 方向手柄与方向键 1px 微调。
  * **实时 5× 像素放大镜与取色器**：显示坐标、选区尺寸、`HEX` / `RGB` 色值，按 **`C`** 一键复制 `#RRGGBB` 色值。
  * **全套标注工具（数字键 `1`–`8` 切换）**：矩形、椭圆、经典实心箭头、画笔、半透明荧光笔、真实像素马赛克打码、文字标注、序号标号（①②③），配 6 色调色板与 3 档线宽/字号，支持 `Ctrl+Z` / `Ctrl+Y` 撤销重做。
  * **📌 桌面贴图置顶（`F3` / `Ctrl+P`）**：将截图作为无边框置顶浮窗钉在桌面，支持拖拽移动、滚轮缩放（25%–400%）、半透明切换、双击或 `Esc` 关闭。
* **全局快捷键托盘守护 & MCP App 侧边栏面板**
  * 后台默认监听 **`Ctrl+Alt+A`**（与本机 QQ 冲突时可在面板一键改 `Alt+Q` / `Ctrl+Shift+A` / `F1` 等）。
  * 内置 Antigravity 原生 MCP App 面板（侧边栏 / 辅助面板 `+` 菜单），可管理历史截图、一键放入输入框、重新复制或贴图到桌面。

---

## 环境要求

* **操作系统**：Windows 10 / Windows 11（64 位，内置 .NET Framework 4.x `csc.exe`，无需额外安装 .NET SDK）
* **Node.js**：Node.js 18+（推荐 20+）
* **客户端**：Google Antigravity 桌面端

---

## 安装使用

### 方式一：Windows 一键双击安装（推荐）

1. 克隆或下载本仓库：
   ```bash
   git clone https://github.com/lazyfish2025/agy-screenshot.git
   cd agy-screenshot
   ```
2. 双击运行 **`install.bat`**（或在 PowerShell 中运行 `.\scripts\build.ps1 -Install`）。
3. 脚本会自动编译 `bin\AgyScreenshot.exe`、打包 MCP App 前端并将完整插件部署至：
   ```text
   %USERPROFILE%\.gemini\config\plugins\agy-screenshot
   ```
4. 刷新 Antigravity 插件或重启客户端，即可在左侧边栏看到 **「反重力截图助手」**，并在对话框下侧看到 **`⋮⋮ ✂ 截图 | ▾`** 按钮。

### 卸载

双击运行 **`uninstall.bat`** 即可停止守护进程并清理插件目录（不会改动任何 Antigravity 客户端核心文件）。

---

## 快捷键速查

| 按键 | 功能 |
| :--- | :--- |
| `Ctrl+Alt+A` | 全局唤起截图（可在面板自定义） |
| `1` – `8` | 依次切换：矩形 / 椭圆 / 箭头 / 画笔 / 荧光笔 / 马赛克 / 文字 / 序号 |
| `C` | 选区前复制光标处像素的 `#RRGGBB` 色值 |
| `方向键` / `Shift+方向键` | 1px / 5px 微调选区位置 |
| `Ctrl+Z` / `Ctrl+Y` | 撤销 / 重做标注 |
| `F3` / `Ctrl+P` | 贴图置顶到桌面 |
| `Ctrl+S` | 另存为 PNG / JPG |
| `Enter` / 双击选区 | 完成截图，复制到剪贴板并自动放入反重力输入框 |
| `右键` / `Esc` | 取消当前工具 → 取消选区 → 退出截图 |

---

## 目录结构

```text
agy-screenshot/
├── plugin.json                 # Antigravity 插件清单
├── mcp_config.json             # MCP Server 启动配置
├── package.json                # Node.js 依赖与前端打包脚本
├── install.bat                 # Windows 一键编译安装脚本
├── uninstall.bat               # Windows 一键卸载脚本
├── assets/
│   └── logo.svg                # 插件矢量图标
├── scripts/
│   ├── build.ps1               # C# 原生引擎编译 + 前端打包 + 插件部署脚本
│   └── inline-app.mjs          # 单文件 MCP App HTML 内联构建器
├── skills/agy-screenshot/
│   └── SKILL.md                # Antigravity 对话技能说明
└── src/
    ├── native/AgyScreenshot.cs # 原生 WinForms/GDI+/UIA 截图引擎与悬浮停靠栏
    ├── server/index.mjs        # MCP Server（工具与 MCP App 资源服务）
    └── app/
        ├── template.html       # 可视化控制台页面模板
        └── main.ts             # MCP App 前端逻辑（@modelcontextprotocol/ext-apps）
```

---

## 开源协议

本项目基于 [MIT License](./LICENSE) 开源。
