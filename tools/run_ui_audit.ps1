$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
if (-not $root) { $root = (Get-Location).Path }

$conn = $env:AP_TEST_CONNECTION
if ([string]::IsNullOrWhiteSpace($conn)) { throw "AP_TEST_CONNECTION is not set." }
if ($conn -notmatch "AP_Project_Test") { throw "AP_TEST_CONNECTION must name AP_Project_Test." }
if ($conn -match "Database=AP_Project;") { throw "Refusing AP_Project." }

$dotnet = if ($env:DOTNET_ROOT) { Join-Path $env:DOTNET_ROOT "dotnet.exe" } else { "dotnet" }

Push-Location $root
try {
    & $dotnet build WinFormsApp2.sln -c Debug -v minimal
    if ($LASTEXITCODE -ne 0) { throw "Build failed." }

    & $dotnet build WinFormsApp2.Seed/WinFormsApp2.Seed.csproj -c Debug -v minimal
    if ($LASTEXITCODE -ne 0) { throw "Seed build failed." }

    & $dotnet run --project WinFormsApp2.Seed/WinFormsApp2.Seed.csproj -c Debug --no-build
    if ($LASTEXITCODE -ne 0) { throw "Seed failed." }

    & $dotnet test WinFormsApp2.UiTests/WinFormsApp2.UiTests.csproj -c Debug --no-build
    $testExit = $LASTEXITCODE

    Write-Host "UI audit report path: $root\ui-audit\REPORT.md"
    exit $testExit
}
finally {
    Pop-Location
}