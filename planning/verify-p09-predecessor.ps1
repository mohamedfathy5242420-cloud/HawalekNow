param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
function Require-P09Start([bool]$condition, [string]$message) {
    if (-not $condition) { throw $message }
}
$decisionText = Get-Content (Join-Path $Root 'docs/DECISIONS.md') -Raw
$decision = [regex]::Match($decisionText, '(?ms)^## D035 .*?(?=^## |\z)').Value
foreach ($field in @('Status: Approved','AuthorizedPhase: P09','ExecutionMode: Phase','PhaseUserApproval: Pending',
    'ReviewStatus: Pending','V4: Pending','MergeAuthorization: NotAuthorized','ProductionReady: NotGranted',
    'BaseMain: 24de586ecc1ac51d88a0c33a640546e672235d16','PredecessorAcceptance: D034',
    'UserScalarReview: Deferred','UserPostmanReview: Deferred','EducationalWalkthrough: Deferred','HumanLearningReview: Pending')) {
    Require-P09Start ($decision -match ('(?m)^' + [regex]::Escape($field) + '\r?$')) "Missing P09 authorization field: $field"
}
$merge = Get-Content (Join-Path $Root 'planning/phase-09/predecessor/P08-merge-verification.json') -Raw | ConvertFrom-Json
$main = '24de586ecc1ac51d88a0c33a640546e672235d16'
Require-P09Start ($merge.sourceHead -eq $main -and $merge.mergeSha -eq $main -and $merge.acceptance -eq 'D034' -and
    $merge.postMergeVerification -eq 'Passed' -and $merge.p09Handoff -eq 'Ready' -and $merge.featureBranchRetained -and
    $merge.priorBranchesRetained -and $merge.protectedArtifactsUnchanged -and -not $merge.scheduleStaged) 'P09 requires the actual preserved P08 receipt.'
Require-P09Start ($merge.pr.number -eq 16 -and $merge.pr.state -eq 'closed' -and $merge.pr.merged -and
    $merge.pr.mergeCommitSha -eq $main -and $merge.mainUpdate.fastForwardOnly -and $merge.mainUpdate.treeMatch -and
    $merge.mainUpdate.localHead -eq $main -and $merge.mainUpdate.remoteHead -eq $main) 'P09 predecessor squash/main gate failed.'
foreach ($entry in @(@{CI=$merge.ci; Head=$main; Event='push'}, @{CI=$merge.closureCi; Head=$merge.closureHead; Event='pull_request'})) {
    Require-P09Start ($entry.CI.headSha -eq $entry.Head -and $entry.CI.event -eq $entry.Event -and
        $entry.CI.status -eq 'completed' -and $entry.CI.conclusion -eq 'success' -and $entry.CI.jobs.Count -eq 3) 'P08 CI must match its actual head and event.'
    foreach ($job in $entry.CI.jobs) {
        Require-P09Start ($job.status -eq 'completed' -and $job.conclusion -eq 'success' -and
            @($job.steps | Where-Object { $_.status -ne 'completed' -or $_.conclusion -ne 'success' }).Count -eq 0) 'P08 cannot omit, fail or skip CI jobs or steps.'
    }
}
Require-P09Start ($merge.tests.passed -eq 1077 -and $merge.tests.unit -eq 370 -and $merge.tests.architecture -eq 55 -and
    $merge.tests.integration -eq 652 -and $merge.tests.failed -eq 0 -and $merge.tests.skipped -eq 0 -and
    $merge.audit.projectsAudited -eq 7 -and $merge.audit.directAndTransitive -and $merge.audit.freshForcedLockedRestore -and
    $merge.audit.sourceFailureRejected -and $merge.audit.moderateHighCritical -eq 0 -and $merge.audit.low -eq 0) 'P08 full tests and fresh audit are required.'
$canonical = Get-Content (Join-Path $Root 'planning/phase-08/merge-verification.json') -Raw
$snapshot = Get-Content (Join-Path $Root 'planning/phase-09/predecessor/P08-merge-verification.json') -Raw
Require-P09Start ($canonical.Trim() -eq $snapshot.Trim()) 'P08 receipt snapshot differs from the canonical preserved receipt.'
Write-Output 'PASS: D035 execution only; accepted P08 exact-head merge/main CI, 1077 tests, all-project audit and preservation gate. Evidence consistency, not a new GitHub query.'
