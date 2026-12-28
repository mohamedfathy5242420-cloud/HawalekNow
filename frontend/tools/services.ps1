# Only named, labelled resources here qualify for start/stop. No compose or shared .env.
function Get-P10Container([string]$Name) {
    $id = docker ps --all --filter "name=^/$Name$" --format '{{.ID}}'
    if (!$id) { return }
    $metadata = docker inspect --format '{{index .Config.Labels "hn.p10"}} {{.State.Status}}' $id
    if (!$metadata.StartsWith("$owner ")) { throw "Foreign resource: $Name" }
    return $metadata.Split(' ')[1]
}

function Start-P10Resources {
    if ((docker info --format '{{.OSType}}') -ne 'linux') { throw 'Linux Docker required.' }
    $sqlState = Get-P10Container $sql
    $mailState = Get-P10Container $mail
    if (!$sqlState) {
        $existing = docker volume ls --filter "name=^$volume$" --format '{{.Name}}'
        if ($existing) { throw 'Existing SQL volume without its original container. Inspect before restoring.' }
        $image = 'hawaleknow/sql-fts:17.0.5015.4-s06'
        if (!(docker image ls --quiet $image)) {
            docker build --platform linux/amd64 --tag $image docker/sql
        }
        docker volume create --label "hn.p10=$owner" $volume | Out-Null
        $env:MSSQL_SA_PASSWORD = $config.password
        try {
            docker run --detach --name $sql --label "hn.p10=$owner" --env ACCEPT_EULA=Y --env MSSQL_PID=EnterpriseDeveloper `
                --env MSSQL_MEMORY_LIMIT_MB=2048 --env MSSQL_SA_PASSWORD --mount "type=volume,source=$volume,target=/var/opt/mssql" `
                --publish 127.0.0.1::1433 $image | Out-Null
        } finally { Remove-Item Env:MSSQL_SA_PASSWORD }
    } elseif ($sqlState -ne 'running') {
        docker start $sql | Out-Null
    }
    if (!$mailState) {
        docker run --detach --name $mail --label "hn.p10=$owner" --env MP_DISABLE_VERSION_CHECK=true `
            --env MP_BLOCK_REMOTE_CSS_AND_FONTS=true --env MP_SMTP_DISABLE_RDNS=true `
            --publish 127.0.0.1::1025 --publish 127.0.0.1::8025 `
            axllent/mailpit:v1.31.6@sha256:23fe39e81bde596a918000b3135c0f85dc8bb4c9ea6be274b051143f3e300387 | Out-Null
    } elseif ($mailState -ne 'running') {
        docker start $mail | Out-Null
    }
    $env:SQLCMDPASSWORD = $config.password
    try {
        for ($i = 0; $i -lt 60; $i++) {
            try {
                $fts = docker exec --env SQLCMDPASSWORD $sql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -l 2 -h -1 -W `
                    -Q "SET NOCOUNT ON; SELECT FULLTEXTSERVICEPROPERTY('IsFullTextInstalled')" 2>$null
                if ($fts -contains '1') { return }
            } catch { if ($i -eq 59) { throw 'SQL unavailable.' } }
            Start-Sleep 2
        }
        throw 'Full Text not available.'
    } finally { Remove-Item Env:SQLCMDPASSWORD }
}

function Get-P10Port([string]$Name, [int]$Port) {
    $mapping = docker port $Name "$Port/tcp"
    if ($mapping -notmatch '^127\.0\.0\.1:(\d+)$') { throw 'Expected a loopback port.' }
    return [int]$Matches[1]
}

function Start-P10Api {
    if (Get-P10Process 'api') { return }
    Start-P10Resources
    $port = Get-P10Port $sql 1433
    $env:ConnectionStrings__Application = "Server=127.0.0.1,$port;Database=HN_P11_$owner;User ID=sa;Password=$($config.password);Encrypt=True;TrustServerCertificate=True"
    $env:DOTNET_ENVIRONMENT = $env:ASPNETCORE_ENVIRONMENT = 'Development'
    $env:ASPNETCORE_URLS = 'https://127.0.0.1:5743'
    $env:Kestrel__Certificates__Default__Path = "$state/localhost.pem"
    $env:Kestrel__Certificates__Default__KeyPath = "$state/localhost.key"
    $env:AllowedHosts = 'localhost;127.0.0.1'
    $env:Identity__IdentifierKey = $config.identifier
    $env:Identity__OtpKey = $config.otp
    $env:Outbox__EncryptionKey = $config.outbox
    $env:Jwt__SigningKey = $config.signing
    $env:Jwt__Issuer = $owner
    $env:Jwt__Audience = "$owner-client"
    $env:Security__KeyRingPath = "$state/keys"
    $env:FileStorage__Root = "$state/files"
    # Only the dedicated P11 database uses the email and deletion workers.
    $env:Background__Enabled = 'true'
    $env:DOTNET_gcServer = '0'
    $env:Email__SmtpHost = '127.0.0.1'
    $env:Email__SmtpPort = Get-P10Port $mail 1025
    $api = 'backend/src/HawalekNow.Api/bin/Release/net10.0/HawalekNow.Api.dll'
    $identityMaintenance = "$repo/tmp/customer-registration-maintenance"
    if (Test-Path "$identityMaintenance/.git") {
        # Run the reviewed local Backend source independently from the frontend branch.
        $backendHead = git -c "safe.directory=$($identityMaintenance.Replace('\','/'))" -C $identityMaintenance rev-parse HEAD
        if ($backendHead -ne 'a79c48f29926a7bcb1faa538b70e0511486b8642') {
            throw 'Review the local Customer maintenance revision before running it.'
        }
        $api = "$identityMaintenance/$api"
        if (!(Test-Path -LiteralPath $api -PathType Leaf)) {
            throw 'Build the Customer maintenance API in Release before starting this preview.'
        }
        Write-Host "API source: Customer maintenance $backendHead"
    }
    if (!(Test-Path "$state/seeded-p11")) {
        dotnet tool run dotnet-ef database update --project backend/src/HawalekNow.Infrastructure --configuration Release --no-build *> "$state/migrate.log"
        dotnet $api --seed-reference-data
        Set-Content "$state/seeded-p11" $owner
    }
    # Store only generated development credentials inside the owner-only state directory.
    $accessFile = "$state/p11-admin.json"
    if (!(Test-Path $accessFile)) {
        $id = [guid]::NewGuid().ToString('N')
        @{ username = "admin-$id"; email = "admin-$id@example.test"; password = New-P10Secret } |
            ConvertTo-Json | Set-Content $accessFile
    }
    if (!(Test-Path "$state/admin-p11")) {
        $admin = Get-Content $accessFile -Raw | ConvertFrom-Json
        $env:Identity__AdminSeed__Username = $admin.username
        $env:Identity__AdminSeed__Email = $admin.email
        $env:Identity__AdminSeed__Password = $admin.password
        try {
            dotnet $api --seed-admin *> "$state/admin-bootstrap.log"
            Set-Content "$state/admin-p11" $owner
        } finally {
            Remove-Item Env:Identity__AdminSeed__Username,Env:Identity__AdminSeed__Email,Env:Identity__AdminSeed__Password
        }
    }
    Start-P10Process api dotnet @($api)
    Wait-P10Url 'https://127.0.0.1:5743/api/v1/catalog/activities'
}
