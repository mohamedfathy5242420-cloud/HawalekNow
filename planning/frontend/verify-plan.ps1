[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$frontendPlanDir = $PSScriptRoot
$frontendRepoDir = [System.IO.Path]::GetFullPath((Join-Path $frontendPlanDir '../..'))
$frontendExpectedSteps = [ordered]@{
    P10 = 7
    P11 = 7
    P12 = 7
    P13 = 6
    P14 = 7
    P15 = 5
    P16 = 7
    P17 = 6
}
$frontendTotalSteps = 0
$frontendTotalLinks = 0

foreach ($frontendPhase in $frontendExpectedSteps.Keys) {
    $frontendNumber = $frontendPhase.Substring(1)
    $frontendPhaseFile = Join-Path $frontendPlanDir "phase-$frontendNumber/PLAN.md"
    if (-not (Test-Path -LiteralPath $frontendPhaseFile -PathType Leaf)) {
        throw "Missing phase plan: $frontendPhaseFile"
    }

    $frontendPhaseText = [System.IO.File]::ReadAllText($frontendPhaseFile)
    $frontendStepRows = [regex]::Matches(
        $frontendPhaseText,
        '(?m)^\|\s*(P\d{2}-S\d{2})\s*\|'
    )
    $frontendExpectedCount = $frontendExpectedSteps[$frontendPhase]
    if ($frontendStepRows.Count -ne $frontendExpectedCount) {
        throw "Unexpected step count in $frontendPhase"
    }

    for ($frontendIndex = 0; $frontendIndex -lt $frontendExpectedCount; $frontendIndex++) {
        $frontendExpectedId = '{0}-S{1:00}' -f $frontendPhase, ($frontendIndex + 1)
        if ($frontendStepRows[$frontendIndex].Groups[1].Value -ne $frontendExpectedId) {
            throw "Missing, reordered or repeated step: $frontendExpectedId"
        }
    }

    foreach ($frontendSection in @(
        '## Validation',
        '## Scripts',
        '## Definition of Done',
        '## Handoff',
        '## رحلتك أنت كيوزر'
    )) {
        if (-not $frontendPhaseText.Contains($frontendSection)) {
            throw "Missing section in ${frontendPhase}: $frontendSection"
        }
    }
    if ($frontendPhaseText -notmatch '(?m)^\|\s*P\d{2}-U\d{2}\s*\|') {
        throw "Missing user journeys in $frontendPhase"
    }
    $frontendTotalSteps += $frontendStepRows.Count
}

$frontendRoadmapText = [System.IO.File]::ReadAllText((Join-Path $frontendPlanDir 'ROADMAP.md'))
if ($frontendRoadmapText -notmatch '(?m)^PlannedPhases: 8\r?$' -or
    $frontendRoadmapText -notmatch '(?m)^PlannedSteps: 52\r?$' -or
    $frontendTotalSteps -ne 52) {
    throw 'Roadmap totals disagree with phase plans.'
}

$frontendMarkdownFiles = @(Get-ChildItem -LiteralPath $frontendPlanDir -Recurse -File -Filter '*.md')
$frontendMarkdownFiles += Get-Item -LiteralPath (Join-Path $frontendRepoDir 'docs/frontend/SCREEN_MAP.md')
foreach ($frontendMarkdownFile in $frontendMarkdownFiles) {
    $frontendMarkdownText = [System.IO.File]::ReadAllText($frontendMarkdownFile.FullName)
    if ($frontendMarkdownText -match '(?m)[\t ]+$' -or
        $frontendMarkdownText -match '(?m)^(<<<<<<< |=======|>>>>>>> )' -or
        -not $frontendMarkdownText.EndsWith("`n")) {
        throw "Whitespace, conflict marker or final newline issue: $($frontendMarkdownFile.FullName)"
    }

    foreach ($frontendLink in [regex]::Matches($frontendMarkdownText, '\]\((?<target><[^>]+>|[^)\s]+)\)')) {
        $frontendTarget = $frontendLink.Groups['target'].Value.Trim([char[]]'<>')
        if ($frontendTarget -match '^(https?://|mailto:|#)') {
            continue
        }
        $frontendLocalTarget = [System.Uri]::UnescapeDataString(($frontendTarget -split '#', 2)[0])
        $frontendResolvedTarget = Join-Path $frontendMarkdownFile.DirectoryName $frontendLocalTarget
        if (-not (Test-Path -LiteralPath $frontendResolvedTarget)) {
            throw "Broken link in $($frontendMarkdownFile.Name): $frontendTarget"
        }
        $frontendTotalLinks++
    }
}

Write-Output "Frontend plan verified: 8 phases; $frontendTotalSteps ordered steps; $frontendTotalLinks local links."
Write-Output 'This validates planning only; it does not verify frontend implementation or user acceptance.'
