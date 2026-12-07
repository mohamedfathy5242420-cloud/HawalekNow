param([string]$Root = (Split-Path $PSScriptRoot -Parent), [string]$StatePath = 'docs/CURRENT_STATE.md', [switch]$AllowAuthorizedP06)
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
$state = Read-P05 $StatePath
$accepted = $state -match '(?m)^- AcceptanceDecision: D026\r?$'
$approval = if ($accepted) { 'Approved' } else { 'Pending' }
foreach ($pair in @(@('Phase','P05'), @('ExecutionAuthorization','D023'), @('ExecutionMode','Phase'), @('UserApproval',$approval), @('ReviewStatus',$approval), @('V4',$approval), @('P06Status','NotStarted'), @('BaseMain','01dc8f631add967852cc134cb0113967845a75e3'), @('UserScalarReview','Deferred'), @('UserPostmanReview','Deferred'), @('EducationalWalkthrough','Deferred'))) { P05-Expect $state $pair[0] $pair[1] '- ' }
$stepId = P05-Field $state 'Step' '- '
P05-Require ($stepId -match '^P05-S0[1-9]$') 'Only P05 S01 through S09 are authorized.'
$number = [int]$stepId.Substring(5)
$status = P05-Field $state 'Status' '- '
P05-Require ($status -in @('InProgress','InReview') -or ($accepted -and $status -eq 'Done')) 'P05 has no closure or merge approval.'
P05-Expect $state 'ActiveStepFile' ("planning/phase-05/steps/S{0:d2}.md" -f $number) '- '
$evidence = Read-P05 'planning/phase-05/verification.json' | ConvertFrom-Json
P05-Require ($evidence.phase -eq 'P05' -and $evidence.authorization -eq 'D023' -and $evidence.baseMain -eq '01dc8f631add967852cc134cb0113967845a75e3') 'P05 evidence identity mismatch.'
P05-Require ($evidence.userApproval -eq 'Pending' -and $evidence.v4 -eq 'Pending' -and $evidence.p06Handoff -eq 'Draft') 'Historical D023 delivery evidence must retain Pending approval/V4 and Draft handoff; current D026 acceptance is checked separately.'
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
    foreach ($pair in @(@('Phase','P05'), @('ExecutionMode','Phase'), @('UserApproval',$approval), @('ReviewStatus',$approval), @('V4',$approval))) { P05-Expect $step $pair[0] $pair[1] }
    P05-Expect $step 'PreviousStep' $(if ($index -eq 1) { 'P04-S07' } else { 'P05-S{0:d2}' -f ($index - 1) })
    P05-Expect $step 'NextStep' $(if ($index -eq 9) { 'PhaseReview' } else { 'P05-S{0:d2}' -f ($index + 1) })
    $execution = P05-Field $step 'ExecutionStatus'; $verified = P05-Field $step 'VerificationStatus'; $stepStatus = P05-Field $step 'Status'
    P05-Require (($stepStatus -in @('InProgress','InReview') -or ($accepted -and $stepStatus -eq 'Done')) -and $execution -in @('InProgress','Verified') -and $verified -in @('Pending','Failed','Passed','Unavailable')) 'Invalid P05 step state.'
    P05-Require (($execution -eq 'Verified') -eq ($verified -eq 'Passed')) 'Verified requires Passed.'
    foreach ($heading in [regex]::Matches($template, '(?m)^## .+$')) { P05-Require ($step.Contains($heading.Value.Trim())) "Missing heading $id" }
    $block = [regex]::Match($map, '(?ms)^### P05-' + $id + ' .*?(?=^### |\z)').Value
    P05-Require ($block -match ('(?m)^- Status: ' + $stepStatus + '؛')) "Roadmap differs for $id"
    if ($index -lt $number -or $execution -eq 'Verified') {
        P05-Expect $step 'Status' $(if ($status -eq 'Done') { 'Done' } else { 'InReview' }); P05-Expect $step 'ExecutionStatus' 'Verified'
        foreach ($kind in @('Build','Tests','Sql')) { P05-Require ($checks.ContainsKey("$id$kind") -and $checks["$id$kind"].status -eq 'Passed') "Missing $id$kind evidence" }
        if ($index -lt 9) {
            $handoff = Read-P05 ("planning/phase-05/handoffs/$id-to-S{0:d2}.md" -f ($index + 1))
            foreach ($pair in @(@('Status','InternalReady'), @('UserApproval',$approval), @('ReviewStatus',$approval))) { P05-Expect $handoff $pair[0] $pair[1] }
        }
    }
}
if ($number -eq 9 -and $execution -eq 'Verified') {
    foreach ($kind in @('FormatVerification','Postman','Migration')) { P05-Require ($checks.ContainsKey("S09$kind") -and $checks["S09$kind"].status -eq 'Passed') "Missing S09$kind evidence" }
    $handoff = Read-P05 'planning/phase-05/handoffs/S09-to-P06.md'
    foreach ($pair in @(@('Status',$(if ($accepted -and (P05-Field $handoff 'TransitionGate') -eq 'Passed') { 'Ready' } else { 'Draft' })), @('UserApproval',$approval), @('ReviewStatus',$approval), @('V4',$approval), @('P06Authorization','NotAuthorized'), @('TransitionGate',$(if ($accepted -and (P05-Field $handoff 'Status') -eq 'Ready') { 'Passed' } else { 'Pending' })))) { P05-Expect $handoff $pair[0] $pair[1] }
}
if ($status -in @('InReview','Done')) {
    P05-Require ($number -eq 9 -and $execution -eq 'Verified') 'Phase review requires nine verified steps.'
    foreach ($kind in @('LockedRestore','Build','Tests','Format','Roadmap','Git','NegativeGates','Docker','Storage','CI','Postman','Preservation','PR')) {
        P05-Require ($checks.ContainsKey("Final$kind") -and $checks["Final$kind"].status -eq 'Passed') "Missing final full-phase $kind evidence"
    }
    $full = $checks['FinalTests']
    P05-Require ($full.failed -eq 0 -and $full.skipped -eq 0 -and $full.architecture -gt 0 -and $full.integration -gt 0 -and $full.unit -gt 0 -and $full.passed -eq ($full.architecture + $full.integration + $full.unit)) 'Final tests must cover all three suites without failures or skips.'
    P05-Require ($full.command -notmatch '(?i)--filter|\s-Filter\s') 'A filtered run cannot prove full phase tests.'
    P05-Require ($full.command -match '(?i)backend[/\\]test-p02\.ps1|dotnet test.*HawalekNow\.slnx') 'Final tests must use the whole solution runner.'
    P05-Require ($evidence.deliverySourceHead -match '^[0-9a-f]{40}$') 'Final tested source head is required.'
    foreach ($kind in @('Docker','Storage','CI','PR')) { P05-Require ($checks["Final$kind"].sourceHead -eq $evidence.deliverySourceHead) "Final $kind is attributed to a different source head." }
    $docker = Read-P05 $checks['FinalDocker'].receipt | ConvertFrom-Json
    P05-Require ($docker.status -eq 'Passed' -and $docker.context -eq 'Passed' -and $docker.artifacts -eq 'Passed' -and $docker.sourceHead -eq $evidence.deliverySourceHead) 'Final Docker context/artifacts/source receipt is incomplete.'
    $storage = Read-P05 $checks['FinalStorage'].receipt | ConvertFrom-Json
    P05-Require ($storage.status -eq 'Passed' -and $storage.sourceHead -eq $evidence.deliverySourceHead -and $storage.restart -eq 'Passed' -and $storage.recreate -eq 'Passed' -and $storage.hostRestart -eq 'Passed' -and $storage.volumePreserved -eq $true -and $storage.imageProfiles.Count -eq 3 -and $storage.permissions -like 'Passed:*' -and $storage.initialContainerId -match '^[0-9a-f]{64}$' -and $storage.recreatedContainerId -match '^[0-9a-f]{64}$' -and $storage.initialContainerId -ne $storage.recreatedContainerId) 'Final storage restart/recreation/permissions/three profiles/retained volume receipt is incomplete.'
    $ci = Read-P05 $checks['FinalCI'].receipt | ConvertFrom-Json
    P05-Require ($ci.status -eq 'completed' -and $ci.conclusion -eq 'success' -and $ci.headSha -eq $evidence.deliverySourceHead -and $ci.jobs.Count -eq 3 -and @($ci.jobs | Where-Object { $_.status -ne 'completed' -or $_.conclusion -ne 'success' }).Count -eq 0) 'Final source CI requires all three completed successful jobs.'
    $pr = $checks['FinalPR']
    P05-Require ($pr.number -eq 12 -and $pr.draft -eq $true -and $pr.merged -eq $false -and $pr.state -eq 'open') 'Historical D023 delivery snapshot must identify the original open Draft PR12.'
    foreach ($path in @('planning/phase-05/PHASE_REVIEW.md','planning/phase-05/DELIVERY_REPORT.md')) {
        $document = Read-P05 $path
        foreach ($pair in @(@('Status',$status), @('UserApproval',$approval), @('ReviewStatus',$approval), @('V4',$approval), @('UserScalarReview','Deferred'), @('UserPostmanReview','Deferred'), @('EducationalWalkthrough','Deferred'))) { P05-Expect $document $pair[0] $pair[1] }
    }
}
if ($accepted -or $status -eq 'Done') { & (Join-Path $PSScriptRoot 'verify-p05-closure.ps1') -Root $Root -StatePath $StatePath -AllowAuthorizedP06:$AllowAuthorizedP06 }
$future = Join-Path $Root 'planning/phase-06'
if ($AllowAuthorizedP06) {
    P05-Require ($accepted -and $status -eq 'Done') 'P06 requires approved and closed P05.'
    & (Join-Path $PSScriptRoot 'verify-p06-predecessor.ps1') -Root $Root
} else {
    P05-Require (-not (Test-Path $future) -or @(Get-ChildItem $future -File -Recurse).Count -eq 0) 'P06 execution is not authorized.'
}
Write-Output "PASS: historical D023/P05 $stepId $status; approval/V4 $approval; authorized P06 continuation=$AllowAuthorizedP06. Recorded evidence only."
