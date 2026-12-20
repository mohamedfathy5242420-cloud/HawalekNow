# Dot-source this file in a PowerShell 7 terminal. No persistent environment changes.
$repo = (Resolve-Path "$PSScriptRoot/../..").Path
$node = "$repo/tmp/p10/node-v24.24.0-win-x64"
$sdk = "$repo/tmp/security-dotnet10/sdk-10.0.405"
if ($IsWindows -and (Test-Path "$node/node.exe")) {
    $env:PATH = "$node;$env:PATH"
}
if ($IsWindows -and (Test-Path "$sdk/dotnet.exe")) {
    $env:DOTNET_ROOT = $sdk
    $env:PATH = "$sdk;$env:PATH"
}
$env:NG_CLI_ANALYTICS = 'false'
$env:PLAYWRIGHT_BROWSERS_PATH = "$repo/tmp/p10/browsers"
$env:npm_config_cache = "$repo/tmp/p10/npm-cache"
$env:NG_BUILD_MAX_WORKERS = '1'
$env:P10_PWSH = (Get-Process -Id $PID).Path
