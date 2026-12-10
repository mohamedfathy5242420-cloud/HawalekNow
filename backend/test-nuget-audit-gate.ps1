param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$owned = Join-Path $Root ('tmp/nuget-audit-fixtures-' + [guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($owned) | Out-Null
$solution = [xml](Get-Content -LiteralPath (Join-Path $Root 'backend/HawalekNow.slnx') -Raw)
$projects = @($solution.SelectNodes('//Project') | ForEach-Object {
    @{ path = [IO.Path]::GetFullPath((Join-Path $Root ('backend/' + $_.Path))) }
})
$baseline = @{ version = 1; parameters = '--vulnerable --include-transitive'; sources = @('https://api.nuget.org/v3/index.json'); projects = $projects }
$passed = 0
$rejected = 0
function Copy-AuditFixture { $baseline | ConvertTo-Json -Depth 20 | ConvertFrom-Json -AsHashtable -Depth 20 }
function Check-AuditFixture([string]$Name, $Value, [bool]$Accept) {
    $path = Join-Path $owned ($Name + '.json')
    $Value | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $path -Encoding utf8
    $accepted = $false
    try {
        & (Join-Path $Root 'backend/verify-nuget-audit.ps1') -ReportPath $path -Root $Root | Out-Null
        $accepted = $true
    } catch { }
    if ($accepted -ne $Accept) { throw "Audit fixture expectation failed: $Name" }
    if ($Accept) { $script:passed++ } else { $script:rejected++ }
}
Check-AuditFixture 'clean-all-projects' (Copy-AuditFixture) $true
foreach ($severity in @('Low','Moderate','High','Critical','Unknown')) {
    $value = Copy-AuditFixture
    $value.projects[0].frameworks = @(@{ framework = 'net10.0'; transitivePackages = @(@{
        id = 'Fixture.Dependency'; resolvedVersion = '1.0.0'; vulnerabilities = @(@{ severity = $severity; advisoryurl = 'https://github.com/advisories/fixture' })
    }) })
    Check-AuditFixture ('transitive-' + $severity) $value ($severity -eq 'Low')
}
$value = Copy-AuditFixture
$value.problems = @(@{ severity = 'warning'; text = 'Unable to load vulnerability data' })
Check-AuditFixture 'unavailable-source' $value $false
$value = Copy-AuditFixture
$value.projects = @($value.projects | Select-Object -Skip 1)
Check-AuditFixture 'missing-project' $value $false
$value = Copy-AuditFixture
$value.projects[1] = $value.projects[0]
Check-AuditFixture 'duplicate-project' $value $false
$value = Copy-AuditFixture
$value.parameters = '--vulnerable'
Check-AuditFixture 'direct-only' $value $false
$value = Copy-AuditFixture
$value.sources = @('https://invalid.example/audit')
Check-AuditFixture 'missing-official-source' $value $false
$value = Copy-AuditFixture
$value.projects[0].problems = @(@{ text = 'Project restore/audit failed' })
Check-AuditFixture 'project-error' $value $false
Write-Output "PASS: NuGet audit gate accepted $passed clean/low-only fixtures and rejected $rejected vulnerable/incomplete/unavailable-source reports. Isolated fixtures retained in tmp."
