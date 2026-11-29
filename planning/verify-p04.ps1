param([string]$Root = (Split-Path $PSScriptRoot -Parent), [string]$StatePath = 'docs/CURRENT_STATE.md', [switch]$AllowAuthorizedP05)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
function Read-P04($path) { Get-Content -LiteralPath (Join-Path $Root $path) -Raw }
function P04-Require([bool]$condition, $message) { if (-not $condition) { throw $message } }
function P04-Field($text, $name, $prefix = '') {
    $matches = [regex]::Matches($text, '(?m)^' + [regex]::Escape($prefix + $name) + ': ([^\r\n]+)\r?$')
    P04-Require ($matches.Count -eq 1) "P04 requires exactly one field $name"
    $matches[0].Groups[1].Value
}
function P04-Expect($text, $name, $expected, $prefix = '') { P04-Require ((P04-Field $text $name $prefix) -eq $expected) "P04 invalid $name" }
$state = Read-P04 $StatePath
$gate = 'Pending'
$accepted = $state -match '(?m)^- AcceptanceDecision: D022\r?$'
$approval = if ($accepted) { 'Approved' } else { 'Pending' }
function P04-AcceptanceFields($text, $prefix = '') {
    foreach ($pair in @(@('AcceptanceDecision', 'D022'), @('ApprovalDate', '2026-11-28'), @('ReviewedHead', '989ab77a4e6464eebef350e014fd460fb15c1508'), @('AcceptanceBasis', 'CodeTestsCI'), @('UserScalarReview', 'Deferred'), @('UserPostmanReview', 'Deferred'), @('EducationalWalkthrough', 'Deferred'))) { P04-Expect $text $pair[0] $pair[1] $prefix }
}
if ($accepted) {
    P04-AcceptanceFields $state '- '
    $decision = [regex]::Match((Read-P04 'docs/DECISIONS.md'), '(?ms)^## D022 .*?(?=^## |\z)').Value
    foreach ($pair in @(@('Status', 'Approved'), @('ApprovalDate', '2026-11-28'), @('ReviewedHead', '989ab77a4e6464eebef350e014fd460fb15c1508'), @('AcceptanceBasis', 'CodeTestsCI'), @('ClosureAuthorization', 'Approved'), @('MergeAuthorization', 'Approved'), @('P05Execution', 'ConditionalOnP04Closure'), @('P05MergeAuthorization', 'NotAuthorized'), @('P06Execution', 'NotAuthorized'), @('UserScalarReview', 'Deferred'), @('UserPostmanReview', 'Deferred'), @('EducationalWalkthrough', 'Deferred'))) { P04-Expect $decision $pair[0] $pair[1] }
    P04-AcceptanceFields (Read-P04 'planning/phase-04/CLOSURE.md')
    P04-Expect (Read-P04 'planning/phase-04/handoffs/S07-to-P05.md') 'AcceptanceDecision' 'D022'
    $gate = P04-Field (Read-P04 'planning/phase-04/handoffs/S07-to-P05.md') 'TransitionGate'
    P04-Require ($gate -in @('Pending', 'Passed')) 'Invalid P04 transition gate.'
    if ($gate -eq 'Passed') {
        P04-Expect $state 'Status' 'Done' '- '
        $receipt = Read-P04 'planning/phase-04/MERGE_RECEIPT.md'
        P04-Expect $receipt 'AcceptanceDecision' 'D022'
        P04-Expect $receipt 'ClosureHead' '9dae84a91263e378667431229506c7ac8667d565'
        P04-Expect $receipt 'MergeSha' '01dc8f631add967852cc134cb0113967845a75e3'
        P04-Expect $receipt 'PostMergeVerification' 'Passed'
        P04-Expect $receipt 'P05Handoff' 'Ready'
        foreach ($field in @('UserScalarReview', 'UserPostmanReview', 'EducationalWalkthrough')) { P04-Expect $receipt $field 'Deferred' }
        $merged = Read-P04 'planning/phase-04/merge-verification.json' | ConvertFrom-Json
        P04-Require ($merged.acceptance -eq 'D022' -and $merged.mergeSha -eq (P04-Field $receipt 'MergeSha') -and $merged.closureHead -eq (P04-Field $receipt 'ClosureHead') -and $merged.postMergeVerification -eq 'Passed') 'Verified actual P04 squash required.'
        P04-Require ($merged.mainUpdate.treeMatch -eq $true -and $merged.featureBranchRetained -eq $true -and $merged.protectedArtifactsUnchanged -eq $true) 'Matching trees, retained branch and protected artifacts required.'
        P04-Require ($merged.ci.headSha -eq $merged.mergeSha -and $merged.ci.event -eq 'push' -and $merged.ci.runId -eq 46195718006 -and $merged.ci.status -eq 'completed' -and $merged.ci.conclusion -eq 'success') 'Actual exact-main successful push CI required.'
        P04-Require (@($merged.ci.jobs).Count -eq 3 -and @($merged.ci.jobs | Where-Object { $_.status -ne 'completed' -or $_.conclusion -ne 'success' }).Count -eq 0) 'Every main CI job must succeed.'
        foreach ($name in @('LockedRestore', 'ReleaseBuild', 'Tests', 'Format', 'Roadmap', 'GitRules', 'DiffCheck', 'Docker', 'DockerRuntime', 'DockerStorage')) {
            $actual = @($merged.checks | Where-Object name -eq $name)
            P04-Require ($actual.Count -eq 1 -and $actual[0].status -eq 'Passed' -and $actual[0].exitCode -eq 0 -and -not [string]::IsNullOrWhiteSpace($actual[0].command)) "Missing actual post-merge $name"
        }
        P04-Require ($merged.tests.passed -eq 597 -and $merged.tests.failed -eq 0 -and $merged.tests.skipped -eq 0 -and $merged.tests.fixtureFailures -eq 0 -and $merged.tests.passed -eq ($merged.tests.architecture + $merged.tests.integration + $merged.tests.unit)) 'Full successful post-merge solution results required.'
        P04-Require ($merged.docker.sourceHead -eq $merged.mergeSha -and $merged.docker.status -eq 'Passed' -and $merged.docker.artifacts -eq 'Passed' -and @($merged.docker.forbidden).Count -eq 0 -and @($merged.docker.missing).Count -eq 0 -and @($merged.docker.unexpected).Count -eq 0) 'Actual exact-main Docker artifacts required.'
        P04-Require ($merged.storage.sourceHead -eq $merged.mergeSha -and $merged.storage.status -eq 'Passed' -and $merged.storage.hostRestart -eq 'Passed' -and $merged.storage.restart -eq 'Passed' -and $merged.storage.volumePreserved -eq $true) 'Actual post-merge persistence and retained volume required.'
    }
}
foreach ($pair in @(@('Phase', 'P04'), @('ExecutionMode', 'Phase'), @('ExecutionAuthorization', 'D021'), @('UserApproval', $approval), @('ReviewStatus', $approval), @('V4', $approval), @('P05Status', 'NotStarted'), @('BaseMain', '63b189618a9c856151920da7669a4e2c9af86461'))) { P04-Expect $state $pair[0] $pair[1] '- ' }
$authorization = [regex]::Match((Read-P04 'docs/DECISIONS.md'), '(?ms)^## D021 .*?(?=^## |\z)').Value
foreach ($pair in @(@('Status', 'Approved'), @('AuthorizedPhase', 'P04'), @('ExecutionMode', 'Phase'), @('PhaseUserApproval', 'Pending'), @('MergeAuthorization', 'NotAuthorized'), @('P05Execution', 'NotAuthorized'), @('BaseMain', '63b189618a9c856151920da7669a4e2c9af86461'), @('PredecessorAcceptance', 'D020'))) { P04-Expect $authorization $pair[0] $pair[1] }
$status = P04-Field $state 'Status' '- '
$closed = $status -eq 'Done'
P04-Require ($status -in @('InProgress', 'InReview', 'Done')) 'Unsupported P04 status.'
if ($closed) {
    P04-Require $accepted 'Closing P04 requires explicit D022 acceptance.'
    $closure = Read-P04 'planning/phase-04/closure-verification.json' | ConvertFrom-Json
    P04-Require ($closure.phase -eq 'P04' -and $closure.acceptance -eq 'D022' -and $closure.reviewedHead -eq '989ab77a4e6464eebef350e014fd460fb15c1508' -and $closure.closureStatus -eq 'Verified') 'Fresh verified closure evidence required.'
    P04-Require ($closure.userPersonalReview -eq 'Deferred' -and $closure.educationalWalkthrough -eq 'Deferred') 'Personal review and teaching must remain Deferred.'
    foreach ($name in @('LockedRestore', 'ReleaseBuild', 'Tests', 'Format', 'Roadmap', 'GitRules', 'DiffCheck', 'Docker', 'DockerRuntime', 'DockerStorage', 'RejectionGates')) {
        $actual = @($closure.checks | Where-Object name -eq $name)
        P04-Require ($actual.Count -eq 1 -and $actual[0].status -eq 'Passed' -and $actual[0].exitCode -eq 0 -and -not [string]::IsNullOrWhiteSpace($actual[0].command)) "Missing fresh closure check $name"
    }
    $actualTests = $closure.tests
    P04-Require ($actualTests.failed -eq 0 -and $actualTests.skipped -eq 0 -and $actualTests.passed -gt 0 -and $actualTests.passed -eq ($actualTests.architecture + $actualTests.integration + $actualTests.unit)) 'Fresh full solution closure test results required.'
    $docker = $closure.docker
    P04-Require ($docker.status -eq 'Passed' -and $docker.context -eq 'Passed' -and $docker.artifacts -eq 'Passed' -and $docker.sourceHead -eq $closure.reviewedHead -and @($docker.forbidden).Count -eq 0 -and @($docker.missing).Count -eq 0 -and @($docker.unexpected).Count -eq 0 -and $docker.forbiddenCount -ge 82) 'Actual closure Docker evidence required.'
    $ci = $closure.reviewedHeadCi
    P04-Require ($ci.headSha -eq $closure.reviewedHead -and $ci.event -eq 'pull_request' -and $ci.status -eq 'completed' -and $ci.conclusion -eq 'success' -and @($ci.jobs).Count -eq 3 -and @($ci.jobs | Where-Object conclusion -ne 'success').Count -eq 0) 'Reviewed-head CI required; subsequent closure-head CI is checked before Ready/merge.'
}
$stepId = P04-Field $state 'Step' '- '
P04-Require ($stepId -match '^P04-S0[1-7]$') 'Only P04 S01 through S07 are authorized.'
$number = [int]$stepId.Substring(5)
P04-Expect $state 'ActiveStepFile' ("planning/phase-04/steps/S{0:d2}.md" -f $number) '- '
$evidence = Read-P04 'planning/phase-04/verification.json' | ConvertFrom-Json
P04-Require ($evidence.phase -eq 'P04' -and $evidence.authorization -eq 'D021' -and $evidence.baseMain -eq '63b189618a9c856151920da7669a4e2c9af86461') 'P04 evidence identity mismatch.'
P04-Require ($evidence.predecessor.pr -eq 10 -and $evidence.predecessor.merged -eq $true -and $evidence.predecessor.acceptance -eq 'D020' -and $evidence.predecessor.mergeSha -eq $evidence.baseMain -and $evidence.predecessor.postMergeVerification -eq 'Passed' -and $evidence.predecessor.ciRun -eq 45600216946) 'Verified P03 predecessor required.'
P04-Require ($evidence.userApproval -eq 'Pending' -and $evidence.v4 -eq 'Pending' -and $evidence.p05Handoff -eq 'Draft') 'Do not fabricate phase approval or start P05.'
$checks = @{}
foreach ($check in $evidence.checks) {
    P04-Require (-not $checks.ContainsKey($check.name)) 'Duplicate P04 check.'
    P04-Require ($check.status -in @('Passed', 'Failed', 'Pending', 'Unavailable')) 'Invalid P04 check status.'
    if ($check.status -eq 'Passed') { P04-Require ($check.exitCode -eq 0 -and -not [string]::IsNullOrWhiteSpace($check.command)) 'Passed requires a real command and exit0.' }
    if ($check.status -eq 'Failed') { P04-Require ($null -ne $check.exitCode -and $check.exitCode -ne 0) 'Failed requires its nonzero exit.' }
    $checks[$check.name] = $check
}
$map = Read-P04 'planning/ROADMAP.md'
$template = Read-P04 'planning/templates/STEP_TEMPLATE.md'
foreach ($index in 1..7) {
    $id = 'S{0:d2}' -f $index
    $path = "planning/phase-04/steps/$id.md"
    if ($index -gt $number) { P04-Require (-not (Test-Path (Join-Path $Root $path))) 'A future P04 step started before its predecessor.'; continue }
    $step = Read-P04 $path
    foreach ($pair in @(@('Phase', 'P04'), @('ExecutionMode', 'Phase'), @('UserApproval', $approval), @('ReviewStatus', $approval), @('V4', $approval))) { P04-Expect $step $pair[0] $pair[1] }
    if ($accepted) { P04-AcceptanceFields $step }
    P04-Expect $step 'PreviousStep' $(if ($index -eq 1) { 'P03-S07' } else { 'P04-S{0:d2}' -f ($index - 1) })
    P04-Expect $step 'NextStep' $(if ($index -eq 7) { 'PhaseReview' } else { 'P04-S{0:d2}' -f ($index + 1) })
    $stepStatus = P04-Field $step 'Status'
    $execution = P04-Field $step 'ExecutionStatus'
    $verification = P04-Field $step 'VerificationStatus'
    P04-Require ($stepStatus -in @('InProgress', 'InReview', 'Done') -and $execution -in @('InProgress', 'Verified') -and $verification -in @('Pending', 'Failed', 'Passed', 'Unavailable')) 'Invalid P04 step state.'
    P04-Require (($stepStatus -eq 'Done') -eq $closed) 'Step closure must agree with phase closure.'
    P04-Require (($execution -eq 'Verified') -eq ($verification -eq 'Passed')) 'Verified requires Passed.'
    foreach ($heading in [regex]::Matches($template, '(?m)^## .+$')) { P04-Require ($step.Contains($heading.Value.Trim())) "Missing step heading $id" }
    $block = [regex]::Match($map, '(?ms)^### P04-' + $id + ' .*?(?=^### |\z)').Value
    P04-Require ($block -match ('(?m)^- Status: ' + $stepStatus + '؛')) "Roadmap differs for $id"
    if ($index -lt $number -or $execution -eq 'Verified') {
        P04-Expect $step 'Status' $(if ($closed) { 'Done' } else { 'InReview' })
        P04-Expect $step 'ExecutionStatus' 'Verified'
        foreach ($kind in @('Build', 'Tests', 'Sql')) { P04-Require ($checks.ContainsKey("$id$kind") -and $checks["$id$kind"].status -eq 'Passed') "Missing $id$kind evidence" }
        if ($index -lt 7) {
            $handoff = Read-P04 ("planning/phase-04/handoffs/$id-to-S{0:d2}.md" -f ($index + 1))
            foreach ($pair in @(@('Status', 'InternalReady'), @('UserApproval', 'Pending'), @('ReviewStatus', 'Pending'))) { P04-Expect $handoff $pair[0] $pair[1] }
        }
    }
}
$review = Read-P04 'planning/phase-04/PHASE_REVIEW.md'
foreach ($field in @('UserApproval', 'ReviewStatus', 'V4')) { P04-Expect $review $field $approval }
if ($accepted) { P04-AcceptanceFields $review }
P04-Expect $review 'Status' $status
if ($status -in @('InReview', 'Done')) {
    P04-Require ($number -eq 7 -and $execution -eq 'Verified') 'Final review requires all seven verified steps.'
    foreach ($name in @('LockedRestore', 'ReleaseBuild', 'Tests', 'Format', 'Roadmap', 'GitRules', 'DiffCheck', 'Docker', 'CI')) { P04-Require ($checks.ContainsKey($name) -and $checks[$name].status -eq 'Passed') "Missing final $name check" }
    P04-Require ($evidence.tests.failed -eq 0 -and $evidence.tests.skipped -eq 0 -and $evidence.tests.passed -gt 0 -and $evidence.tests.passed -eq ($evidence.tests.architecture + $evidence.tests.integration + $evidence.tests.unit)) 'Consistent full solution results required.'
    P04-Require ($evidence.ci.event -eq 'pull_request' -and $evidence.ci.headSha -match '^[a-f0-9]{40}$' -and $evidence.ci.status -eq 'completed' -and $evidence.ci.conclusion -eq 'success' -and @($evidence.ci.jobs).Count -eq 3 -and @($evidence.ci.jobs | Where-Object conclusion -ne 'success').Count -eq 0) 'Actual successful PR CI required.'
    P04-Expect (Read-P04 'planning/phase-04/handoffs/S07-to-P05.md') 'Status' $(if ($gate -eq 'Passed') { 'Ready' } else { 'Draft' })
}
$future = Join-Path $Root 'planning/phase-05'
if ($AllowAuthorizedP05) {
    P04-Require ($closed -and $gate -eq 'Passed') 'P05 requires the completed actual P04 merge gate.'
    $next = [regex]::Match((Read-P04 'docs/DECISIONS.md'), '(?ms)^## D023 .*?(?=^## |\z)').Value
    foreach ($pair in @(@('Status', 'Approved'), @('AuthorizedPhase', 'P05'), @('ExecutionMode', 'Phase'), @('PhaseUserApproval', 'Pending'), @('MergeAuthorization', 'NotAuthorized'), @('P06Execution', 'NotAuthorized'), @('BaseMain', '01dc8f631add967852cc134cb0113967845a75e3'), @('PredecessorAcceptance', 'D022'))) { P04-Expect $next $pair[0] $pair[1] }
} else { P04-Require (-not (Test-Path $future) -or @(Get-ChildItem $future -Recurse -File).Count -eq 0) 'P05 requires its execution authorization and verified predecessor.' }
Write-Output "PASS: D021/D022 with verified P03 merge; P04 $stepId $status; approval/V4 $approval; transition gate $gate; P05 execution additionally requires D023."
