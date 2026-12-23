param()
$ErrorActionPreference = "Stop"
$ts = Get-Date -Format "yyyyMMdd_HHmmss"
$log = "ui-audit\nightly_$ts.log"
New-Item -ItemType Directory -Force -Path "ui-audit" | Out-Null
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/qa_all.ps1 -Mode Silent *> $log
Write-Host "Nightly QA finished. Log: $log"