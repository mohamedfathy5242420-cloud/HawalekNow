param(
    [string]$SettingsFile = '',
    [string]$Filter = '',
    [string]$ResultsDirectory = '',
    [switch]$NoBuild
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
if ($SettingsFile) {
    $private = Get-Content -LiteralPath $SettingsFile -Raw | ConvertFrom-Json
    $env:HAWALEKNOW_TEST_SQL = $private.connection
    $env:HAWALEKNOW_TEST_SMTP_PORT = [string]$private.smtpPort
    $env:HAWALEKNOW_TEST_MAILPIT_URL = 'http://127.0.0.1:' + $private.httpPort
}
if (-not $env:HAWALEKNOW_TEST_SQL) { throw 'Set HAWALEKNOW_TEST_SQL for a dedicated test server with Database=master.' }
$connection = [System.Data.Common.DbConnectionStringBuilder]::new()
$connection.ConnectionString = $env:HAWALEKNOW_TEST_SQL
$catalog = if ($connection.ContainsKey('Database')) { $connection['Database'] } else { $connection['Initial Catalog'] }
if ($catalog -ne 'master') { throw 'Application databases are forbidden; use a dedicated test server and Database=master.' }
if (-not $env:HAWALEKNOW_TEST_SMTP_PORT -or $env:HAWALEKNOW_TEST_MAILPIT_URL -notmatch '^http://127\.0\.0\.1:\d+$') { throw 'Configure isolated local Mailpit SMTP and HTTP ports.' }
if (-not $ResultsDirectory) { $ResultsDirectory = Join-Path $root ('tmp/p06-results-' + [guid]::NewGuid().ToString('N')) }
$solution = Join-Path $root 'backend/HawalekNow.slnx'
if (-not $NoBuild) {
    & dotnet restore $solution --locked-mode
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    & dotnet build $solution -c Release --no-restore
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
$arguments = @('test', $solution, '-c', 'Release', '--no-build', '--no-restore', '--results-directory', $ResultsDirectory, '--logger', 'trx')
if ($Filter) { $arguments += @('--filter', $Filter) }
& dotnet @arguments
exit $LASTEXITCODE
