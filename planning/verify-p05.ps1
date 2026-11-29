param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
function Read-P05($path) { Get-Content -LiteralPath (Join-Path $Root $path) -Raw }
function P05-Require([bool]$condition, $message) { if (-not $condition) { throw $message } }
function P05-Field($text, $name, $prefix = '') {
    $values = [regex]::Matches($text, '(?m)^' + [regex]::Escape($prefix + $name) + ': ([^\r\n]+)\r?$')
    P05-Require ($values.Count -eq 1) "P05 requires exactly one field $name"
    $values[0].Groups[1].Value
}
function P05-Expect($text, $name, $expected, $prefix = '') { P05-Require ((P05-Field $text $name $prefix) -eq $expected) "Invalid P05 $name" }
$state = Read-P05 'docs/CURRENT_STATE.md'
foreach ($pair in @(@('Phase','P05'), @('ExecutionAuthorization','D023'), @('ExecutionMode','Phase'), @('UserApproval','Pending'), @('ReviewStatus','Pending'), @('V4','Pending'), @('P06Status','NotStarted'), @('BaseMain','01dc8f631add967852cc134cb0113967845a75e3'), @('UserScalarReview','Deferred'), @('UserPostmanReview','Deferred'), @('EducationalWalkthrough','Deferred'))) { P05-Expect $state $pair[0] $pair[1] '- ' }
$stepId = P05-Field $state 'Step' '- '
P05-Require ($stepId -match '^P05-S0[1-9]$') 'Only P05 S01 through S09 are authorized.'
$number = [int]$stepId.Substring(5)
$status = P05-Field $state 'Status' '- '
P05-Require ($status -in @('InProgress','InReview')) 'P05 has no closure or merge approval.'
P05-Expect $state 'ActiveStepFile' ("planning/phase-05/steps/S{0:d2}.md" -f $number) '- '
$evidence = Read-P05 'planning/phase-05/verification.json' | ConvertFrom-Json
P05-Require ($evidence.phase -eq 'P05' -and $evidence.authorization -eq 'D023' -and $evidence.baseMain -eq '01dc8f631add967852cc134cb0113967845a75e3') 'P05 evidence identity mismatch.'
P05-Require ($evidence.userApproval -eq 'Pending' -and $evidence.v4 -eq 'Pending' -and $evidence.p06Handoff -eq 'Draft') 'P05 approval/V4 must remain Pending and P06 Draft.'
$checks = @{}
foreach ($check in $evidence.checks) {
    P05-Require (-not $checks.ContainsKey($check.name)) 'Duplicate P05 check.'
    P05-Require ($check.status -in @('Pending','Passed','Failed','Unavailable')) 'Invalid P05 check status.'
    if ($check.status -eq 'Passed') { P05-Require ($check.exitCode -eq 0 -and -not [string]::IsNullOrWhiteSpace($check.command)) 'Passed requires an actual command and exit0.' }
    if ($check.status -eq 'Failed') { P05-Require ($null -ne $check.exitCode -and $check.exitCode -ne 0) 'Failed requires nonzero exit.' }
    $checks[$check.name] = $check
}
$map = Read-P05 'planning/ROADMAP.md'
$template = Read-P05 'planning/templates/STEP_TEMPLATE.md'
for ($index = 1; $index -le 9; $index++) {
    $id = 'S{0:d2}' -f $index; $path = "planning/phase-05/steps/$id.md"
    if ($index -gt $number) { P05-Require (-not (Test-Path (Join-Path $Root $path))) 'Future P05 step started before its predecessor.'; continue }
    $step = Read-P05 $path
    foreach ($pair in @(@('Phase','P05'), @('ExecutionMode','Phase'), @('UserApproval','Pending'), @('ReviewStatus','Pending'), @('V4','Pending'))) { P05-Expect $step $pair[0] $pair[1] }
    P05-Expect $step 'PreviousStep' $(if ($index -eq 1) { 'P04-S07' } else { 'P05-S{0:d2}' -f ($index - 1) })
    P05-Expect $step 'NextStep' $(if ($index -eq 9) { 'PhaseReview' } else { 'P05-S{0:d2}' -f ($index + 1) })
    $execution = P05-Field $step 'ExecutionStatus'; $verified = P05-Field $step 'VerificationStatus'; $stepStatus = P05-Field $step 'Status'
    P05-Require ($stepStatus -in @('InProgress','InReview') -and $execution -in @('InProgress','Verified') -and $verified -in @('Pending','Failed','Passed','Unavailable')) 'Invalid P05 step state.'
    P05-Require (($execution -eq 'Verified') -eq ($verified -eq 'Passed')) 'Verified requires Passed.'
    foreach ($heading in [regex]::Matches($template, '(?m)^## .+$')) { P05-Require ($step.Contains($heading.Value.Trim())) "Missing heading $id" }
    $block = [regex]::Match($map, '(?ms)^### P05-' + $id + ' .*?(?=^### |\z)').Value
    P05-Require ($block -match ('(?m)^- Status: ' + $stepStatus + '؛')) "Roadmap differs for $id"
    if ($index -lt $number -or $execution -eq 'Verified') {
        P05-Expect $step 'Status' 'InReview'; P05-Expect $step 'ExecutionStatus' 'Verified'
        foreach ($kind in @('Build','Tests','Sql')) { P05-Require ($checks.ContainsKey("$id$kind") -and $checks["$id$kind"].status -eq 'Passed') "Missing $id$kind evidence" }
        if ($index -lt 9) {
            $handoff = Read-P05 ("planning/phase-05/handoffs/$id-to-S{0:d2}.md" -f ($index + 1))
            foreach ($pair in @(@('Status','InternalReady'), @('UserApproval','Pending'), @('ReviewStatus','Pending'))) { P05-Expect $handoff $pair[0] $pair[1] }
        }
    }
}
if ($status -eq 'InReview') { P05-Require ($number -eq 9 -and $execution -eq 'Verified') 'Phase review requires nine verified steps.' }
$future = Join-Path $Root 'planning/phase-06'
P05-Require (-not (Test-Path $future) -or @(Get-ChildItem $future -File -Recurse).Count -eq 0) 'P06 execution is not authorized.'
Write-Output "PASS: D023 and verified P04 merge; P05 $stepId $status; approval/V4 Pending; P06 not started. Recorded evidence only."
