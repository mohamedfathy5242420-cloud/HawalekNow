# Change only the fresh, randomly named Customer created by the Playwright lifecycle test.
param([Parameter(Mandatory)][string]$Mailbox)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
if ($Mailbox -cnotmatch '^(p11[a-f0-9]{32})@example\.test$') { throw 'Unexpected test mailbox' }
$name = $Matches[1]
. "$PSScriptRoot/services.ps1"
$config = Get-Content "$PSScriptRoot/../../tmp/p10/private/config.json" -Raw | ConvertFrom-Json
$owner = $config.owner
if ($owner -cnotmatch '^[a-f0-9]{32}$') { throw 'Invalid marker' }
$sql = "hn-p10-sql-$owner"
if ((Get-P10Container $sql) -ne 'running') { throw 'Dedicated SQL required' }
$env:SQLCMDPASSWORD = $config.password
try {
    $query = "SET NOCOUNT ON; UPDATE [identity].[Users] SET AccessStatus=2 WHERE Email='$Mailbox' AND UserName='$name' AND AccountType=1 AND AccessStatus=1; SELECT @@ROWCOUNT;"
    $count = docker exec --env SQLCMDPASSWORD $sql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -l 5 -h -1 -W -d "HN_P11_$owner" -Q $query
    if ($count -notcontains '1') { throw 'Expected exactly one active test Customer' }
} finally {
    Remove-Item Env:SQLCMDPASSWORD
}
