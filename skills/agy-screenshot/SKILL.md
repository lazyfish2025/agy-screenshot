---
name: agy-screenshot
description: 打开反重力截图助手面板或立即唤起原生桌面截图（支持窗口吸附、隐藏窗口截图、自动粘贴进输入框、标注、马赛克、贴图、全局快捷键 Ctrl+Alt+A），并读取刚截取的屏幕图片给 AI 分析。当用户提到“截图”“截屏”“打开反重力截图助手”“打开截图助手”“截个图给你看”“贴图到桌面”时激活此技能。
---

# 反重力截图助手（AGY Screenshot）

本插件为 Windows 上的 Antigravity 提供原生 QQ 风格截图体验（MCP Server `agy-screenshot_capture` + 内置可视化 MCP App 面板 + 系统托盘全局热键守护）。

## 工具选择

1. **用户要打开截图控制台、查看历史截图、配置全局快捷键（默认 `Ctrl+Alt+A`）或管理贴图**：
   - 调用 `agy-screenshot_capture` 的 `open_screenshot_panel`（空参数 `{}`），在侧边栏/辅助面板打开可视化控制台。
2. **用户直接要求“帮我截图”“隐藏窗口截图”“截个图给你看”“延时 3 秒截图”“截全屏”**：
   - 调用 `agy-screenshot_capture` 的 `capture_screen`：
     - 普通框选标注（默认）：`{"mode": "region"}`
     - 隐藏反重力窗口再截图（类似 QQ 隐藏当前窗口截图）：`{"mode": "region", "hideWindow": true}`
     - 全屏截图：`{"mode": "fullscreen"}`（可搭配 `"hideWindow": true`）
     - 延时截图：`{"mode": "region", "delayMs": 3000}`
3. **截完后需要 AI 看图分析**：
   - 当 `capture_screen` 返回 `status: "ok"` 和保存的图片 `path`（或用户通过截图面板把截图路径发到对话/附加到上下文）时，立即调用 `read_file` 读取该 PNG 路径以查看图像内容，再回答用户的问题。

## QQ 风格截图快捷操作提示

- **全局热键**：默认 `Ctrl+Alt+A`（可在面板中一键改为 `Alt+Q` / `Ctrl+Shift+A` / `F1` 等，避免与本机 QQ 冲突）
- **选区**：悬停自动吸附窗口边框，单击选中窗口，拖拽自由框选；方向键 1px 微调；右键取消选区/退出
- **放大镜取色**：选区前按 `C` 一键复制光标下像素的 `#RRGGBB` 色值
- **标注工具（数字键 `1`–`8`）**：矩形、椭圆、经典箭头、画笔、荧光笔、马赛克打码、文字、序号标号（①②③）
- **常用快捷键**：`Ctrl+Z` 撤销、`Ctrl+Y` 重做、`F3` / `Ctrl+P` 贴图置顶到桌面、`Ctrl+S` 另存为、`Enter` 或双击选区完成并复制到剪贴板
