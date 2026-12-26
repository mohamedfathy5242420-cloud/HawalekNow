#requires -Version 7.4
param(
    [Parameter(Position=0)]
    [ValidateSet('start','status','stop','api-start','api-stop','web-start','web-stop','open','second','accounts')]
    [string]$Action = 'status'
)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/tools/activate.ps1"
. "$PSScriptRoot/tools/services.ps1"
Set-Location $repo
$state = "$repo/tmp/p10/private"
$env:P10_STATE = $state
$original = [Environment]::GetEnvironmentVariables()

function New-P10Secret {
    return [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
}

function Initialize-P10 {
    New-Item -ItemType Directory -Path $state | Out-Null
    if ($IsWindows) {
        $user = [Security.Principal.WindowsIdentity]::GetCurrent().User.Value
        icacls $state /inheritance:r /grant:r "*${user}:(OI)(CI)F" | Out-Null
    } else {
        chmod 700 $state
    }
    @{
        owner = [guid]::NewGuid().ToString('N')
        password = 'P10-z!' + (New-P10Secret)
        identifier = New-P10Secret
        otp = New-P10Secret
        outbox = New-P10Secret
        signing = New-P10Secret
    } | ConvertTo-Json | Set-Content "$state/config.json"
    & "$PSScriptRoot/tools/certificate.ps1" $state
}

function Get-P10StartMarker([Diagnostics.Process]$Process) {
    if (!$IsLinux) { return $Process.StartTime.ToUniversalTime().Ticks }
    # Linux converts boot-relative ticks to wall time separately in each pwsh.
    # Keep the raw kernel starttime (field 22) and boot ID across invocations.
    $stat = [IO.File]::ReadAllText("/proc/$($Process.Id)/stat")
    $fields = $stat.Substring($stat.LastIndexOf(')') + 2).Split(' ')
    $boot = [IO.File]::ReadAllText('/proc/sys/kernel/random/boot_id').Trim()
    return "$boot/$($fields[19])"
}

function Get-P10Process([string]$Name) {
    if (!(Test-Path "$state/$Name.json")) { return }
    $record = Get-Content "$state/$Name.json" -Raw | ConvertFrom-Json
    $process = Get-Process -Id $record.id -ErrorAction SilentlyContinue
    if ($process -and $record.owner -ceq $owner -and
        $process.Path -ceq [IO.Path]::GetFullPath($record.path) -and
        (Get-P10StartMarker $process) -ceq $record.started) { return $process }
}

function Start-P10Process([string]$Name, [string]$Executable, [string[]]$Arguments) {
    $port = if ($Name -eq 'web') { 4443 } else { 5743 }
    if ([Net.NetworkInformation.IPGlobalProperties]::GetIPGlobalProperties().GetActiveTcpListeners().Port -contains $port) {
        throw "Port $port already has a listener."
    }
    $options = @{
        FilePath = (Get-Command $Executable -CommandType Application | Select-Object -First 1).Source
        ArgumentList = $Arguments
        PassThru = $true
        RedirectStandardError = "$state/$Name.err.log"
        RedirectStandardOutput = "$state/$Name.log"
    }
    if ($IsWindows) { $options.WindowStyle = 'Hidden' }
    $process = Start-Process @options
    if ($process.WaitForExit(400)) { throw "Failed to launch P10 $Name" }
    $live = Get-Process -Id $process.Id
    @{id=$live.Id; started=(Get-P10StartMarker $live); path=$live.Path; owner=$owner} |
        ConvertTo-Json | Set-Content "$state/$Name.json"
}

function Stop-P10Process([string]$Name) {
    $process = Get-P10Process $Name
    if ($process) {
        $process | Stop-Process
        $process.WaitForExit(10000) | Out-Null
    }
}

function Wait-P10Url([string]$Url) {
    node frontend/tools/probe.mjs $Url
}

if (!(Test-Path $state)) {
    if ($Action -notin 'start','api-start','web-start') { Write-Host 'P10 not initialized'; return }
    Initialize-P10
}
$config = Get-Content "$state/config.json" -Raw | ConvertFrom-Json
$owner = $config.owner
if ($owner -cnotmatch '^[0-9a-f]{32}$') { throw 'Invalid P10 marker.' }
$sql = "hn-p10-sql-$owner"
$mail = "hn-p10-mail-$owner"
$volume = "hn-p10-data-$owner"
$site = 'https://127.0.0.1:4443/ar'

if ($Action -in 'open','second') { node frontend/tools/open.mjs $Action; return }
if ($Action -eq 'accounts') {
    if (!(Get-P10Process api) -or !(Get-P10Process web) -or (Get-P10Container $mail) -ne 'running') {
        throw 'Use dev.ps1 start before preparing review accounts.'
    }
    $url = "http://127.0.0.1:$(Get-P10Port $mail 8025)"
    Set-Content "$state/mailpit-url" $url
    Push-Location "$repo/frontend"
    try { node tools/prepare-accounts.mjs } finally { Pop-Location }
    return
}
if ($Action -in 'stop','web-stop') { Stop-P10Process web }
if ($Action -in 'stop','api-stop') { Stop-P10Process api }
if ($Action -eq 'stop') {
    foreach ($name in $mail,$sql) {
        if ((Get-P10Container $name) -eq 'running') { docker stop $name }
    }
    return
}
if ($Action -in 'start','api-start') {
    try { Start-P10Api }
    finally {
        # Never pass API secrets to the SSR process or the browser.
        foreach ($key in [Environment]::GetEnvironmentVariables().Keys) {
            if ($original[$key] -ne [Environment]::GetEnvironmentVariable($key)) {
                [Environment]::SetEnvironmentVariable($key, $original[$key])
            }
        }
    }
}
if ($Action -in 'start','web-start' -and !(Get-P10Process web)) {
    $env:NODE_EXTRA_CA_CERTS = "$state/ca.pem"
    Start-P10Process web node @('frontend/dist/web/server/server.mjs')
    Wait-P10Url $site
}
if ($Action -in 'start','status') {
    Write-Host "Web running: $([bool](Get-P10Process web)) $site"
    Write-Host "API running: $([bool](Get-P10Process api))"
    Write-Host "SQL: $(Get-P10Container $sql)  Mailpit: $(Get-P10Container $mail)"
    if ((Get-P10Container $mail) -eq 'running') {
        $url = "http://127.0.0.1:$(Get-P10Port $mail 8025)"
        Invoke-WebRequest "$url/readyz" | Out-Null
        Set-Content "$state/mailpit-url" $url
        Write-Host "Mailpit $url"
    }
    if (Get-P10Process api) { Wait-P10Url 'https://127.0.0.1:5743/api/v1/catalog/activities' }
    if (Get-P10Process web) { Wait-P10Url $site }
}
