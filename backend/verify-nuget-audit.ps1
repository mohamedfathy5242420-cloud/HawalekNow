param(
    [Parameter(Mandatory)][string]$ReportPath,
    [string]$Root = (Split-Path $PSScriptRoot -Parent)
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
function Require-Audit([bool]$Condition, [string]$Message) {
    if (-not $Condition) { throw $Message }
}
$report = Get-Content -LiteralPath $ReportPath -Raw | ConvertFrom-Json -AsHashtable -Depth 100
Require-Audit ($report -is [Collections.IDictionary] -and $report['version'] -eq 1) 'Unsupported or missing NuGet audit report.'
Require-Audit ($report['parameters'] -eq '--vulnerable --include-transitive') 'Audit must include direct and transitive vulnerabilities.'
Require-Audit (@($report['sources'] | Where-Object { $_ -in @('https://api.nuget.org/v3/index.json','https://data.nuget.org/v3/index.json') }).Count -gt 0) 'The official audit source is missing.'
Require-Audit (@($report['problems'] | Where-Object { $null -ne $_ }).Count -eq 0) 'Audit source/report problems cannot prove a clean graph.'
$solution = [xml](Get-Content -LiteralPath (Join-Path $Root 'backend/HawalekNow.slnx') -Raw)
$expected = @($solution.SelectNodes('//Project') | ForEach-Object {
    [IO.Path]::GetFullPath((Join-Path $Root ('backend/' + $_.Path))).Replace('\','/')
})
$projects = @($report['projects'])
Require-Audit ($projects.Count -eq $expected.Count -and $expected.Count -gt 0) 'Audit must report every solution project.'
$seen = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
$low = 0
foreach ($project in $projects) {
    Require-Audit ($project -is [Collections.IDictionary] -and -not [string]::IsNullOrWhiteSpace($project['path'])) 'Malformed audit project.'
    $path = [IO.Path]::GetFullPath($project['path']).Replace('\','/')
    Require-Audit ($path -in $expected -and $seen.Add($path)) 'Missing, duplicate or unexpected audit project.'
    Require-Audit (@($project['problems'] | Where-Object { $null -ne $_ }).Count -eq 0) 'A project audit failed.'
    foreach ($framework in @($project['frameworks'])) {
        if ($null -eq $framework) { continue }
        Require-Audit ($framework -is [Collections.IDictionary] -and $framework['framework'] -eq 'net10.0') 'Unexpected audit framework.'
        foreach ($package in @($framework['topLevelPackages']) + @($framework['transitivePackages'])) {
            if ($null -eq $package) { continue }
            Require-Audit ($package -is [Collections.IDictionary] -and
                -not [string]::IsNullOrWhiteSpace($package['id']) -and
                -not [string]::IsNullOrWhiteSpace($package['resolvedVersion']) -and
                @($package['vulnerabilities']).Count -gt 0) 'Malformed vulnerable-package report.'
            foreach ($vulnerability in @($package['vulnerabilities'])) {
                Require-Audit ($vulnerability -is [Collections.IDictionary] -and
                    $vulnerability['severity'] -in @('Low','Moderate','High','Critical') -and
                    $vulnerability['advisoryurl'] -match '^https://') 'Unknown or malformed vulnerability.'
                Require-Audit ($vulnerability['severity'] -eq 'Low') ('Blocked ' + $vulnerability['severity'] + ' vulnerability: ' + $package['id'] + ' ' + $package['resolvedVersion'])
                $low++
            }
        }
    }
}
Write-Output "PASS: audit report covers all $($expected.Count) projects, direct/transitive; no moderate/high/critical findings or source problems; low findings=$low. Fresh forced restore/source availability must also pass."
