param(
    [ValidateSet("Silent","Visible","All")]
    [string]$Mode = "Silent",
    [switch]$Force
)

$ErrorActionPreference = "Stop"
[System.Diagnostics.Process]::GetCurrentProcess().PriorityClass = [System.Diagnostics.ProcessPriorityClass]::BelowNormal

$sdkDotnet = Join-Path $env:USERPROFILE '.dotnet-sdk8/dotnet.exe'
if (Test-Path $sdkDotnet) {
    if (-not $env:DOTNET_ROOT) { $env:DOTNET_ROOT = Join-Path $env:USERPROFILE '.dotnet-sdk8' }
    $dotnet = $sdkDotnet
} elseif (Get-Command dotnet -ErrorAction SilentlyContinue) {
    $dotnet = 'dotnet'
} else {
    throw 'dotnet not found'
}

$results = @()

Write-Host "=== Build ==="
& $dotnet build WinFormsApp2.sln -v minimal
if ($LASTEXITCODE -ne 0) { throw "Build failed" }

Write-Host "=== Unit Tests ==="
& $dotnet test WinFormsApp2.Tests/WinFormsApp2.Tests.csproj --no-build
$results += [pscustomobject]@{ Step='UnitTests'; Exit=$LASTEXITCODE }
if ($LASTEXITCODE -ne 0) { throw "Unit tests failed" }

if ($Mode -eq "Silent" -or $Mode -eq "All") {
    Write-Host "=== Silent UI Tests ==="
    & $dotnet test WinFormsApp2.UiSilent/WinFormsApp2.UiSilent.csproj --no-build
    $results += [pscustomobject]@{ Step='UiSilent'; Exit=$LASTEXITCODE }
    if ($LASTEXITCODE -ne 0) { throw "Silent UI tests failed" }
}

if ($Mode -eq "Visible" -or $Mode -eq "All") {
    if (-not $Force) {
        Write-Warning "Visible mode will use the real screen, mouse and keyboard."
        $ans = Read-Host "Continue? (y/N)"
        if ($ans -ne 'y') { throw "Cancelled by user." }
    }
    $uiConn = $env:AP_TEST_CONNECTION
    if ([string]::IsNullOrWhiteSpace($uiConn)) {
        throw "AP_TEST_CONNECTION not set; cannot run visible UI tests."
    }
    $b = New-Object System.Data.SqlClient.SqlConnectionStringBuilder($uiConn)
    if ($b.InitialCatalog -ne "AP_Project_Test") {
        throw "Visible UI tests refused: InitialCatalog must be AP_Project_Test."
    }
    Write-Host "=== Visible UI Tests ==="
    & $dotnet test WinFormsApp2.UiTests/WinFormsApp2.UiTests.csproj --no-build --filter "Mode=Visible"
    $results += [pscustomobject]@{ Step='UiVisible'; Exit=$LASTEXITCODE }
    if ($LASTEXITCODE -ne 0) { throw "Visible UI tests failed" }
}

$results | Format-Table -AutoSize
Write-Host "=== QA complete (Mode=$Mode) ==="