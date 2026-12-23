param()
$ErrorActionPreference = "Stop"
Write-Host "Foreground window handle (before): $([Console]::Title)"
$p = Start-Process -FilePath "powershell" -ArgumentList "-NoProfile","-Command","dotnet test WinFormsApp2.UiSilent/WinFormsApp2.UiSilent.csproj --no-build" -PassThru
$p.PriorityClass = [System.Diagnostics.ProcessPriorityClass]::BelowNormal
Write-Host "Process priority: $($p.PriorityClass)"
Wait-Process -Id $p.Id
Write-Host "Process exited with code $($p.ExitCode)"
Write-Host "=== grep SendInput/Mouse./Keyboard./FlaUI ==="
$hits = Select-String -Path "WinFormsApp2.UiSilent\*.cs" -Pattern "SendInput|Mouse\.|Keyboard\.|FlaUI" -ErrorAction SilentlyContinue
if ($hits) { $hits | ForEach-Object { Write-Host $_.Path:$_.LineNumber } } else { Write-Host "none" }
Write-Host "Silent proof complete"