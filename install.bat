@echo off
chcp 65001 >nul
echo ============================================
echo   反重力截图助手 (agy-screenshot) 一键安装
echo ============================================
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\build.ps1" -Install
pause
