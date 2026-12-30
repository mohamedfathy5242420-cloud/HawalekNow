# Read only the row count for a freshly generated Playwright mailbox.
param([Parameter(Mandatory)][string]$Mailbox)
$ErrorActionPreference='Stop'
$PSNativeCommandUseErrorActionPreference=$true
if ($Mailbox -cnotmatch '^p11[a-f0-9]{32}@example\.test$') { throw 'Unexpected test mailbox' }
. "$PSScriptRoot/services.ps1"
$config=Get-Content "$PSScriptRoot/../../tmp/p10/private/config.json" -Raw | ConvertFrom-Json
$owner=$config.owner
if($owner -cnotmatch '^[a-f0-9]{32}$'){throw 'Invalid marker'}
$sql="hn-p10-sql-$owner"
if ((Get-P10Container $sql) -ne 'running'){throw 'Dedicated SQL required'}
$env:SQLCMDPASSWORD=$config.password
try {
  $query="SET NOCOUNT ON; SELECT COUNT(DISTINCT AccountType) FROM [identity].[Users] WHERE Email='$Mailbox' AND AccountType IN (1,2)"
  $count=docker exec --env SQLCMDPASSWORD $sql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -l 5 -h -1 -W -d "HN_P11_$owner" -Q $query
  if($count -notcontains '2'){throw 'Expected separate customer and merchant rows'}
} finally {Remove-Item Env:SQLCMDPASSWORD}
