param([Parameter(Mandatory)][string]$Image, [string]$Root = (Split-Path $PSScriptRoot -Parent), [string]$ReportPath = '')
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$Root = [IO.Path]::GetFullPath($Root)
if ($Image -notmatch '^hawaleknow/[a-z0-9-]+:[a-z0-9-]+$') { throw 'Use an explicit project-owned image tag.' }
function Invoke-StorageDocker([string[]]$Arguments) { & docker @Arguments; if ($LASTEXITCODE -ne 0) { throw 'Project storage Docker verification failed.' } }
$head = (& git -c "safe.directory=$Root" -C $Root rev-parse HEAD).Trim()
if ($LASTEXITCODE -ne 0) { throw 'Cannot determine source head.' }
& git -c "safe.directory=$Root" -C $Root diff --quiet HEAD -- backend/src docker/test-store-files.ps1 docker/verification/StoreFiles.cs
if ($LASTEXITCODE -ne 0) { throw 'Commit the tested production source before verifying its image.' }
if (@(& git -c "safe.directory=$Root" -C $Root ls-files --others --exclude-standard -- backend/src).Count) { throw 'Untracked production source cannot verify an archived image.' }
$sourceHead = (& docker image inspect --format '{{index .Config.Labels "io.hawaleknow.source-head"}}' $Image).Trim()
if ($LASTEXITCODE -ne 0 -or $sourceHead -ne $head) { throw 'The image must be built from this exact archived source head.' }
$imageUser = (& docker image inspect --format '{{.Config.User}}' $Image).Trim()
$storageUser = [regex]::Match($imageUser, '^([1-9][0-9]*)(?::[0-9]+)?$')
if (-not $storageUser.Success) { throw 'The reviewed image must have an explicit non-root numeric user.' }
$storageUid = $storageUser.Groups[1].Value
$run = [guid]::NewGuid().ToString('N')
$owned = Join-Path $Root ('tmp/store-files-' + $run)
$publish = Join-Path $owned 'publish'
[IO.Directory]::CreateDirectory($owned) | Out-Null
if (-not $ReportPath) { $ReportPath = Join-Path $owned 'verification.json' }
$volume = 'hawaleknow_p04_store_files_' + $run
$label = 'io.hawaleknow.storage-test'
$key = [guid]::NewGuid().ToString('N')
$container = 'hawaleknow-storage-restart-' + $run
$receipt = [ordered]@{ status = 'Failed'; sourceHead = $head; image = $Image; volume = $volume; owner = $run; restart = 'NotRun'; recreate = 'NotRun'; initialContainerId = ''; recreatedContainerId = ''; permissions = 'NotRun'; hostRestart = 'NotRun'; volumeCreated = $false; volumePreserved = $true; imageProfiles = @('Logo1x1','ProductDisplay1600x800','ProductThumbnail320x160') }
function Assert-StorageExit {
    for ($attempt = 0; $attempt -lt 40; $attempt++) {
        $state = (& docker container inspect --format '{{.State.Status}} {{.State.ExitCode}}' $container).Trim()
        if ($LASTEXITCODE -ne 0) { throw 'Cannot inspect the owned storage probe.' }
        if ($state -eq 'exited 0') { return }
        if ($state -match '^exited ') { throw 'Owned storage probe failed after startup.' }
        Start-Sleep -Milliseconds 250
    }
    throw 'Owned storage probe did not terminate in the bounded verification window.'
}
function Remove-OwnedStorageContainer {
    $exists = & docker container ls --all --filter ('name=^/' + $container + '$') --format '{{.ID}}'
    if ($LASTEXITCODE -ne 0) { throw 'Cannot inspect storage container ownership.' }
    if ($exists) {
        $containerOwner = (& docker container inspect --format ('{{index .Config.Labels "' + $label + '"}}') $container).Trim()
        if ($LASTEXITCODE -ne 0 -or $containerOwner -ne $run) { throw 'Refusing to remove an unowned storage container.' }
        Invoke-StorageDocker @('rm', '--force', $container) | Out-Null
    }
}
try {
    # The helper references the same committed Infrastructure project. It never loads API Program.
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'verification/StoreFiles.cs') -Destination (Join-Path $owned 'Program.cs')
    $project = Join-Path $owned 'StoreFiles.csproj'
    $reference = [Security.SecurityElement]::Escape((Join-Path $Root 'backend/src/HawalekNow.Infrastructure/HawalekNow.Infrastructure.csproj'))
    [IO.File]::WriteAllText($project, '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup><ItemGroup><ProjectReference Include="' + $reference + '" /></ItemGroup></Project>')
    & dotnet publish $project --configuration Release --output $publish --disable-build-servers -m:1 *> (Join-Path $owned 'publish.log')
    if ($LASTEXITCODE -ne 0) { throw 'Storage runtime verifier build failed; inspect its isolated publish log.' }
    $hostRoot = Join-Path $owned 'host-images'
    $hostReceipt = Join-Path $owned 'host-receipt.json'
    foreach ($mode in @('write', 'read')) {
        & dotnet (Join-Path $publish 'StoreFiles.dll') $mode $hostRoot $key $hostReceipt
        if ($LASTEXITCODE -ne 0) { throw 'Storage did not survive the host process restart.' }
    }
    $receipt.hostRestart = 'Passed'
    Invoke-StorageDocker @('volume', 'create', '--label', ($label + '=' + $run), $volume) | Out-Null
    $owner = (& docker volume inspect --format ('{{index .Labels "' + $label + '"}}') $volume).Trim()
    if ($owner -ne $run) { throw 'Refusing to initialize an unowned storage volume.' }
    $receipt.volumeCreated = $true
    $mount = 'type=volume,source=' + $volume + ',target=/storage'
    # Only the newly labeled project volume is initialized. Its contents are preserved after verification.
    Invoke-StorageDocker @('run', '--rm', '--network', 'none', '--read-only', '--user', '0', '--cap-drop', 'ALL', '--cap-add', 'CHOWN', '--cap-add', 'FOWNER',
        '--mount', $mount, '--entrypoint', 'sh', $Image, '-c', ('chown ' + $storageUid + ':' + $storageUid + ' /storage && chmod 700 /storage')) | Out-Null
    $bind = 'type=bind,source=' + $publish + ',target=/probe,readonly'
    Invoke-StorageDocker @('run', '--rm', '--network', 'none', '--read-only', '--cap-drop', 'ALL', '--security-opt', 'no-new-privileges', '--memory', '256m',
        '--mount', $mount, '--mount', $bind, '--tmpfs', '/tmp:rw,nosuid,noexec,size=64m', '--entrypoint', 'dotnet', $Image,
        '/probe/StoreFiles.dll', 'write', '/storage/images', $key, '/storage/receipt.json')
    $createArguments = @('create', '--name', $container, '--label', ($label + '=' + $run), '--network', 'none', '--read-only', '--cap-drop', 'ALL',
        '--security-opt', 'no-new-privileges', '--memory', '256m', '--mount', $mount, '--mount', $bind, '--tmpfs', '/tmp:rw,nosuid,noexec,size=64m',
        '--entrypoint', 'dotnet', $Image, '/probe/StoreFiles.dll', 'read', '/storage/images', $key, '/storage/receipt.json')
    $receipt.initialContainerId = (Invoke-StorageDocker $createArguments).Trim()
    Invoke-StorageDocker @('start', '--attach', $container)
    Assert-StorageExit
    Invoke-StorageDocker @('restart', $container) | Out-Null
    Assert-StorageExit
    $receipt.restart = 'Passed'
    Remove-OwnedStorageContainer
    $receipt.recreatedContainerId = (Invoke-StorageDocker $createArguments).Trim()
    if ($receipt.recreatedContainerId -eq $receipt.initialContainerId) { throw 'Container recreation must produce a different container ID.' }
    Invoke-StorageDocker @('start', '--attach', $container)
    Assert-StorageExit
    $receipt.recreate = 'Passed'
    Remove-OwnedStorageContainer
    $knownKeys = @($key)
    foreach ($variant in @('display','thumbnail')) {
        $knownKeys += [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::ASCII.GetBytes($key + ':' + $variant))).Substring(0,32).ToLowerInvariant()
    }
    foreach ($knownKey in $knownKeys) {
        Invoke-StorageDocker @('run', '--rm', '--network', 'none', '--read-only', '--user', '65534:65534', '--cap-drop', 'ALL', '--security-opt', 'no-new-privileges',
            '--mount', ($mount + ',readonly'), '--entrypoint', 'sh', $Image, '-c', 'test ! -r "$1" && test ! -w /storage/images', '--', ('/storage/images/' + $knownKey + '.png'))
    }
    $receipt.permissions = 'Passed: owner modes0700/0600; unrelated UID65534 denied each known logo/display/thumbnail and directory writes.'
    $receipt.status = 'Passed'
    Write-Output 'PASS: host process restart, real Docker restart and container recreation preserve logo and product display/thumbnail; unrelated Linux UID denied all three; owned volume retained.'
} finally {
    try { Remove-OwnedStorageContainer }
    finally { [IO.File]::WriteAllText($ReportPath, ($receipt | ConvertTo-Json -Depth 10) + [Environment]::NewLine) }
}
