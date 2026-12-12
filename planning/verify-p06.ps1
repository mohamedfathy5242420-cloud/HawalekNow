param([string]$Root = (Split-Path $PSScriptRoot -Parent), [string]$StatePath = 'docs/CURRENT_STATE.md', [switch]$AllowAuthorizedP07)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
function Read-P06([string]$path) { Get-Content -LiteralPath (Join-Path $Root $path) -Raw }
function Require-P06([bool]$condition, [string]$message) { if (-not $condition) { throw $message } }
function Field-P06([string]$text, [string]$name, [string]$prefix = '') {
    $values = [regex]::Matches($text, '(?m)^' + [regex]::Escape($prefix + $name) + ': ([^\r\n]+)\r?$')
    Require-P06 ($values.Count -eq 1) "P06 requires exactly one field: $name"
    $values[0].Groups[1].Value
}
function Expect-P06($text, $name, $expected, $prefix = '') { Require-P06 ((Field-P06 $text $name $prefix) -eq $expected) "Invalid P06 $name" }
& (Join-Path $PSScriptRoot 'verify-p06-predecessor.ps1') -Root $Root
$state = Read-P06 $StatePath
$accepted = $state -match '(?m)^- AcceptanceDecision: D028\r?$'
$approval = if ($accepted) { 'Approved' } else { 'Pending' }
$nextHandoff = if ($accepted) { Field-P06 $state 'P07Handoff' '- ' } else { 'Draft' }
Require-P06 ($nextHandoff -in @('Draft','Ready')) 'Invalid P07 transition gate.'
foreach ($entry in @(@('Phase', 'P06'), @('ExecutionAuthorization', 'D027'), @('ExecutionMode', 'Phase'), @('UserApproval', $approval), @('ReviewStatus', $approval), @('V4', $approval), @('P07Status', 'NotStarted'), @('P07Handoff', $nextHandoff), @('BaseMain', '86fba9366d14586dac956b280168929559603d30'))) {
    Expect-P06 $state $entry[0] $entry[1] '- '
}
foreach ($name in @('UserScalarReview', 'UserPostmanReview', 'EducationalWalkthrough')) { Expect-P06 $state $name 'Deferred' '- ' }
$status = Field-P06 $state 'Status' '- '
Require-P06 ($status -in @('InProgress', 'InReview') -or ($accepted -and $status -eq 'Done')) 'P06 closure requires explicit D028 acceptance.'
$current = Field-P06 $state 'Step' '- '
Require-P06 ($current -match '^P06-S(0[1-9]|10)$') 'Only P06 S01 through S10 are authorized.'
$number = [int]$current.Substring(5)
Expect-P06 $state 'ActiveStepFile' ("planning/phase-06/steps/S{0:d2}.md" -f $number) '- '
$evidence = Read-P06 'planning/phase-06/verification.json' | ConvertFrom-Json
Require-P06 ($evidence.phase -eq 'P06' -and $evidence.authorization -eq 'D027' -and $evidence.baseMain -eq '86fba9366d14586dac956b280168929559603d30' -and $evidence.userApproval -eq 'Pending' -and $evidence.v4 -eq 'Pending' -and $evidence.p07Handoff -eq 'Draft') 'P06 evidence identity/approval mismatch.'
$checks = @{}
foreach ($check in $evidence.checks) {
    Require-P06 (-not $checks.ContainsKey($check.name)) 'Duplicate P06 check name.'
    Require-P06 ($check.status -in @('Pending', 'Passed', 'Failed', 'Unavailable')) 'Invalid P06 verification status.'
    if ($check.status -eq 'Passed') { Require-P06 ($null -ne $check.exitCode -and $check.exitCode -eq 0 -and -not [string]::IsNullOrWhiteSpace($check.command)) 'Passed requires an actual command and exit0.' }
    if ($check.status -eq 'Failed') { Require-P06 ($null -ne $check.exitCode -and $check.exitCode -ne 0) 'Failed checks require nonzero exit.' }
    $checks[$check.name] = $check
}
$map = Read-P06 'planning/ROADMAP.md'
$template = Read-P06 'planning/templates/STEP_TEMPLATE.md'
for ($index = 1; $index -le 10; $index++) {
    $id = 'S{0:d2}' -f $index
    $path = "planning/phase-06/steps/$id.md"
    if ($index -gt $number) {
        Require-P06 (-not (Test-Path -LiteralPath (Join-Path $Root $path))) 'A future P06 step started before predecessor verification.'
        continue
    }
    $step = Read-P06 $path
    foreach ($entry in @(@('Phase', 'P06'), @('Authorization', 'D027'), @('ExecutionMode', 'Phase'), @('UserApproval', $approval), @('ReviewStatus', $approval), @('V4', $approval))) { Expect-P06 $step $entry[0] $entry[1] }
    Expect-P06 $step 'PreviousStep' $(if ($index -eq 1) { 'P05-S09' } else { 'P06-S{0:d2}' -f ($index - 1) })
    Expect-P06 $step 'NextStep' $(if ($index -eq 10) { 'PhaseReview' } else { 'P06-S{0:d2}' -f ($index + 1) })
    foreach ($heading in [regex]::Matches($template, '(?m)^## .+$')) { Require-P06 ($step.Contains($heading.Value.Trim())) "Missing step heading: $id" }
    $execution = Field-P06 $step 'ExecutionStatus'
    $verification = Field-P06 $step 'VerificationStatus'
    $stepStatus = Field-P06 $step 'Status'
    Require-P06 (($stepStatus -in @('InProgress', 'InReview') -or ($accepted -and $stepStatus -eq 'Done')) -and $execution -in @('InProgress', 'Verified') -and $verification -in @('Pending', 'Failed', 'Unavailable', 'Passed')) 'Invalid P06 step status.'
    Require-P06 (($execution -eq 'Verified') -eq ($verification -eq 'Passed')) 'Verified requires Passed technical verification.'
    $block = [regex]::Match($map, '(?ms)^### P06-' + $id + ' .*?(?=^### |\z)').Value
    foreach ($value in @("Status: $stepStatus", "ExecutionStatus: $execution", "VerificationStatus: $verification", "UserApproval: $approval", "V4: $approval")) { Require-P06 ($block.Contains($value)) "Roadmap differs for $id : $value" }
    if ($index -lt $number -or $execution -eq 'Verified') {
        Expect-P06 $step 'Status' $(if ($status -eq 'Done') { 'Done' } else { 'InReview' })
        Expect-P06 $step 'ExecutionStatus' 'Verified'
        foreach ($kind in @('Build', 'Sql')) { Require-P06 ($checks.ContainsKey("$id$kind") -and $checks["$id$kind"].status -eq 'Passed') "Missing actual $id$kind evidence." }
        if ($index -lt 10) {
            $handoff = Read-P06 ("planning/phase-06/handoffs/$id-to-S{0:d2}.md" -f ($index + 1))
            foreach ($entry in @(@('Status', 'InternalReady'), @('UserApproval', $approval), @('ReviewStatus', $approval))) { Expect-P06 $handoff $entry[0] $entry[1] }
        }
    }
}
if ($number -ge 3) {
    $learning = Read-P06 'planning/phase-06/LEARNING_CHECKPOINT.md'
    foreach ($entry in @(@('EducationalWalkthrough', 'Deferred'), @('HumanLearningReview', 'Pending'), @('V4', 'Pending'))) { Expect-P06 $learning $entry[0] $entry[1] }
}
if ($status -in @('InReview','Done')) {
    Require-P06 ($number -eq 10 -and $execution -eq 'Verified') 'P06 review requires all ten verified steps.'
    foreach ($name in @('LockedRestore', 'ReleaseBuild', 'Format', 'Tests', 'Roadmap', 'GitRules', 'Gates', 'DiffCheck', 'Docker', 'DockerRuntime', 'DockerStorage', 'Postman', 'CI', 'PR')) {
        Require-P06 ($checks.ContainsKey("Final$name") -and $checks["Final$name"].status -eq 'Passed') "Missing full-phase Final$name evidence."
    }
    $full = $checks['FinalTests']
    Require-P06 ($full.command -match 'HawalekNow\.slnx' -and $full.command -notmatch '(?i)--filter|\s-Filter\s' -and $full.failed -eq 0 -and $full.skipped -eq 0 -and $full.architecture -gt 0 -and $full.integration -gt 0 -and $full.unit -gt 0 -and $full.passed -eq ($full.architecture + $full.integration + $full.unit)) 'Full solution tests are required without failures or skips.'
    Require-P06 ($full.fixtureFailures -eq 0) 'Fixture failures cannot be hidden in a passed run.'
    Require-P06 ($evidence.deliverySourceHead -match '^[a-f0-9]{40}$') 'A tested delivery source commit is required.'
    $ci = $evidence.ci
    Require-P06 ($ci.headSha -eq $evidence.deliverySourceHead -and $ci.event -eq 'pull_request' -and $ci.status -eq 'completed' -and $ci.conclusion -eq 'success' -and $ci.url -match '^https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/\d+$') 'Exact delivery source PR CI must succeed.'
    $jobNames = @('Documentation and Git rules', 'Restore, build, tests and format', 'API and SQL image builds')
    Require-P06 ($ci.jobs.Count -eq 3 -and @($ci.jobs | Where-Object { $_.status -ne 'completed' -or $_.conclusion -ne 'success' -or $_.name -notin $jobNames }).Count -eq 0 -and @($ci.jobs.name | Sort-Object -Unique).Count -eq 3) 'All three expected CI jobs must succeed.'
    $pr = $evidence.pr
    Require-P06 ($pr.number -gt 12 -and $pr.state -eq 'open' -and $pr.draft -and -not $pr.merged -and $pr.base -eq 'main' -and $pr.branch -eq 'codex/p06-implement-local-product-search' -and $pr.sourceHead -eq $evidence.deliverySourceHead) 'P06 delivery must stay in its single open Draft PR.'
    foreach ($name in @('docker', 'storage')) {
        $proof = $evidence.$name
        Require-P06 ($proof.sourceHead -eq $evidence.deliverySourceHead -and $proof.status -eq 'Passed') 'Docker/storage must cover the delivery source commit.'
    }
    Require-P06 ($evidence.docker.context -eq 'Passed' -and $evidence.docker.artifacts -eq 'Passed' -and $evidence.storage.volumePreserved -and $evidence.protectedArtifactsUnchanged -and $evidence.featureBranchRetained) 'Context, artifacts, volume and protected history must be preserved.'
    $handoff = Read-P06 'planning/phase-06/handoffs/S10-to-P07.md'
    foreach ($entry in @(@('Status', $nextHandoff), @('UserApproval', $approval), @('ReviewStatus', $approval), @('P07Authorization', 'NotAuthorized'), @('P07Status', 'NotStarted'))) { Expect-P06 $handoff $entry[0] $entry[1] }
    foreach ($path in @('planning/phase-06/PHASE_REVIEW.md', 'planning/phase-06/DELIVERY_REPORT.md')) {
        $review = Read-P06 $path
        foreach ($entry in @(@('Status', $status), @('UserApproval', $approval), @('ReviewStatus', $approval), @('V4', $approval))) { Expect-P06 $review $entry[0] $entry[1] }
    }
}
if ($accepted) { & (Join-Path $PSScriptRoot 'verify-p06-closure.ps1') -Root $Root -StatePath $StatePath -AllowAuthorizedP07:$AllowAuthorizedP07 }
$future = Join-Path $Root 'planning/phase-07'
if ($AllowAuthorizedP07) {
    $authorization = [regex]::Match((Read-P06 'docs/DECISIONS.md'), '(?ms)^## D031 .*?(?=^## |\z)').Value
    Require-P06 ($accepted -and $nextHandoff -eq 'Ready' -and $authorization.Contains('AuthorizedPhase: P07') -and $authorization.Contains('Status: Approved')) 'Explicit P07 authorization and accepted Ready P06 required.'
}
Require-P06 ($AllowAuthorizedP07 -or -not (Test-Path -LiteralPath $future) -or @(Get-ChildItem -LiteralPath $future -File -Recurse).Count -eq 0) 'P07 implementation is not authorized.'
Write-Output "PASS: historical D027; $current $status; sequential technical gates; human phase approval/V4=$approval; captured P07 $nextHandoff/NotStarted; separate D031 exception=$AllowAuthorizedP07. Recorded evidence only."
