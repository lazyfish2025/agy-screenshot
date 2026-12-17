param(
  [switch]$Install
)

$ErrorActionPreference = "Stop"
$RepoRoot = Split-Path -Parent $PSScriptRoot
$CscPath = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$WpfDir = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF"

if (-not (Test-Path $CscPath)) {
  throw "未找到 Windows 内置 C# 编译器: $CscPath"
}

Write-Host "[1/3] 编译原生 Windows 截图引擎 bin\AgyScreenshot.exe ..." -ForegroundColor Cyan
New-Item -ItemType Directory -Force -Path "$RepoRoot\bin" | Out-Null

# Stop running daemon if overwriting local bin
Get-Process -Name "AgyScreenshot" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 250

& $CscPath /nologo /optimize+ /target:winexe /platform:anycpu `
  /out:"$RepoRoot\bin\AgyScreenshot.exe" `
  /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
  /r:"$WpfDir\UIAutomationClient.dll" `
  /r:"$WpfDir\UIAutomationTypes.dll" `
  /r:"$WpfDir\WindowsBase.dll" `
  "$RepoRoot\src\native\AgyScreenshot.cs"
if ($LASTEXITCODE -ne 0) { throw "C# 编译失败 (exit=$LASTEXITCODE)" }

Write-Host "[2/3] 安装依赖并打包 MCP App 单文件前端 ..." -ForegroundColor Cyan
Push-Location $RepoRoot
try {
  if (-not (Test-Path "$RepoRoot\node_modules")) {
    npm install --no-audit --no-fund
    if ($LASTEXITCODE -ne 0) { throw "npm install 失败" }
  }
  npm run build
  if ($LASTEXITCODE -ne 0) { throw "npm run build 失败" }
} finally {
  Pop-Location
}

if ($Install) {
  $TargetDir = Join-Path $env:USERPROFILE ".gemini\config\plugins\agy-screenshot"
  Write-Host "[3/3] 部署插件到 $TargetDir ..." -ForegroundColor Cyan
  Get-Process -Name "AgyScreenshot" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
  Start-Sleep -Milliseconds 250

  New-Item -ItemType Directory -Force -Path `
    "$TargetDir\bin", `
    "$TargetDir\dist\app", `
    "$TargetDir\src\native", `
    "$TargetDir\src\server", `
    "$TargetDir\src\app", `
    "$TargetDir\scripts", `
    "$TargetDir\skills\agy-screenshot", `
    "$TargetDir\assets" | Out-Null

  Copy-Item "$RepoRoot\plugin.json" "$TargetDir\plugin.json" -Force
  Copy-Item "$RepoRoot\mcp_config.json" "$TargetDir\mcp_config.json" -Force
  Copy-Item "$RepoRoot\package.json" "$TargetDir\package.json" -Force
  Copy-Item "$RepoRoot\README.md" "$TargetDir\README.md" -Force
  Copy-Item "$RepoRoot\LICENSE" "$TargetDir\LICENSE" -Force
  Copy-Item "$RepoRoot\assets\logo.svg" "$TargetDir\assets\logo.svg" -Force
  Copy-Item "$RepoRoot\bin\AgyScreenshot.exe" "$TargetDir\bin\AgyScreenshot.exe" -Force
  Copy-Item "$RepoRoot\dist\app\index.html" "$TargetDir\dist\app\index.html" -Force
  Copy-Item "$RepoRoot\src\native\AgyScreenshot.cs" "$TargetDir\src\native\AgyScreenshot.cs" -Force
  Copy-Item "$RepoRoot\src\server\index.mjs" "$TargetDir\src\server\index.mjs" -Force
  Copy-Item "$RepoRoot\src\app\main.ts" "$TargetDir\src\app\main.ts" -Force
  Copy-Item "$RepoRoot\src\app\template.html" "$TargetDir\src\app\template.html" -Force
  Copy-Item "$RepoRoot\scripts\inline-app.mjs" "$TargetDir\scripts\inline-app.mjs" -Force
  Copy-Item "$RepoRoot\skills\agy-screenshot\SKILL.md" "$TargetDir\skills\agy-screenshot\SKILL.md" -Force

  Push-Location $TargetDir
  try {
    npm install --omit=dev --no-audit --no-fund
    if ($LASTEXITCODE -ne 0) { throw "插件目录安装运行依赖失败" }
  } finally {
    Pop-Location
  }

  Write-Host "`n安装完成！请刷新 Antigravity 插件或重启客户端，即可看到「反重力截图助手」与对话框下侧截图按钮。" -ForegroundColor Green
} else {
  Write-Host "`n构建完成！可执行 .\scripts\build.ps1 -Install 一键安装到 Antigravity。" -ForegroundColor Green
}
