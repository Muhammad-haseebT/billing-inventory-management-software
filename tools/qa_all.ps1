param()

$ErrorActionPreference = "Stop"

Write-Host "=== Build ==="
$sdkDotnet = Join-Path $env:USERPROFILE '.dotnet-sdk8/dotnet.exe'
if (Test-Path $sdkDotnet) {
    if (-not $env:DOTNET_ROOT) { $env:DOTNET_ROOT = Join-Path $env:USERPROFILE '.dotnet-sdk8' }
    $dotnet = $sdkDotnet
} elseif (Get-Command dotnet -ErrorAction SilentlyContinue) {
    $dotnet = 'dotnet'
} else {
    throw 'dotnet not found'
}
& $dotnet build WinFormsApp2.sln -v minimal
if ($LASTEXITCODE -ne 0) { throw "Build failed" }

Write-Host "=== Unit Tests ==="
& $dotnet test WinFormsApp2.Tests/WinFormsApp2.Tests.csproj --no-build
if ($LASTEXITCODE -ne 0) { throw "Unit tests failed" }

$uiConn = $env:AP_TEST_CONNECTION
if ([string]::IsNullOrWhiteSpace($uiConn)) {
    Write-Host "AP_TEST_CONNECTION not set; skipping UI tests."
} else {
    $b = New-Object System.Data.SqlClient.SqlConnectionStringBuilder($uiConn)
    if ($b.InitialCatalog -ne "AP_Project_Test") {
        throw "UI tests refused: InitialCatalog must be AP_Project_Test (got $($b.InitialCatalog))."
    }
    Write-Host "=== UI Tests ==="
    & $dotnet test WinFormsApp2.UiTests/WinFormsApp2.UiTests.csproj --no-build
    if ($LASTEXITCODE -ne 0) { throw "UI tests failed" }
}

Write-Host "=== QA complete ==="