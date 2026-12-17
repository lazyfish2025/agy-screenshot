@echo off
chcp 65001 >nul
echo 正在停止反重力截图助手守护进程并移除插件目录...
powershell -NoProfile -ExecutionPolicy Bypass -Command "Get-Process -Name 'AgyScreenshot' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue; Start-Sleep -Milliseconds 300; $p = Join-Path $env:USERPROFILE '.gemini\config\plugins\agy-screenshot'; if (Test-Path $p) { Remove-Item $p -Recurse -Force; Write-Host '已卸载反重力截图助手插件。' -ForegroundColor Green } else { Write-Host '未检测到已安装的插件目录。' -ForegroundColor Yellow }"
pause
