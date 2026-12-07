param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
function Require-P06Predecessor([bool]$condition, [string]$message) {
    if (-not $condition) { throw $message }
}
$decisions = Get-Content -LiteralPath (Join-Path $Root 'docs/DECISIONS.md') -Raw
$authorization = [regex]::Match($decisions, '(?ms)^## D027 .*?(?=^## |\z)').Value
foreach ($field in @('Status: Approved', 'AuthorizedPhase: P06', 'ExecutionMode: Phase', 'PhaseUserApproval: Pending', 'MergeAuthorization: NotAuthorized', 'P07Execution: NotAuthorized', 'PredecessorAcceptance: D026', 'BaseMain: 86fba9366d14586dac956b280168929559603d30')) {
    Require-P06Predecessor ($authorization -match ('(?m)^' + [regex]::Escape($field) + '\r?$')) "Missing P06 authorization: $field"
}
$merge = Get-Content -LiteralPath (Join-Path $Root 'planning/phase-06/predecessor/P05-merge-verification.json') -Raw | ConvertFrom-Json
$recheck = Get-Content -LiteralPath (Join-Path $Root 'planning/phase-06/predecessor-recheck.json') -Raw | ConvertFrom-Json
$head = '86fba9366d14586dac956b280168929559603d30'
Require-P06Predecessor ($merge.acceptance -eq 'D026' -and $merge.mergeSha -eq $head -and $merge.postMergeVerification -eq 'Passed' -and $merge.featureBranchRetained -and $merge.protectedArtifactsUnchanged -and $merge.mainUpdate.treeMatch) 'P06 requires the actual preserved P05 merge gate.'
Require-P06Predecessor ($merge.pr.number -eq 12 -and $merge.pr.state -eq 'closed' -and $merge.pr.merged -and $merge.pr.mergeCommitSha -eq $head) 'P05 PR12 merge identity mismatch.'
foreach ($entry in @(@{ CI = $merge.closureCi; Head = $merge.closureHead; Event = 'pull_request' }, @{ CI = $merge.ci; Head = $head; Event = 'push' })) {
    $ci = $entry.CI
    Require-P06Predecessor ($ci.headSha -eq $entry.Head -and $ci.event -eq $entry.Event -and $ci.status -eq 'completed' -and $ci.conclusion -eq 'success' -and $ci.jobs.Count -eq 3 -and @($ci.jobs | Where-Object { $_.status -ne 'completed' -or $_.conclusion -ne 'success' }).Count -eq 0) 'P05 requires successful closure and exact-main CI.'
}
Require-P06Predecessor ($merge.tests.passed -eq 835 -and $merge.tests.failed -eq 0 -and $merge.tests.skipped -eq 0 -and $merge.tests.fixtureFailures -eq 0) 'P05 post-merge full test evidence is incomplete.'
foreach ($name in @('LockedRestore', 'ReleaseBuild', 'Tests', 'Format', 'Roadmap', 'GitRules', 'DiffCheck', 'Docker', 'DockerRuntime', 'DockerStorage')) {
    $checks = @($merge.checks | Where-Object name -eq $name)
    Require-P06Predecessor ($checks.Count -eq 1 -and $checks[0].status -eq 'Passed' -and $checks[0].exitCode -eq 0 -and $checks[0].command) "Missing predecessor check: $name"
}
Require-P06Predecessor ($merge.docker.sourceHead -eq $head -and $merge.docker.status -eq 'Passed' -and $merge.docker.context -eq 'Passed' -and $merge.docker.artifacts -eq 'Passed' -and $merge.storage.sourceHead -eq $head -and $merge.storage.status -eq 'Passed' -and $merge.storage.volumePreserved) 'P05 Docker/storage evidence is incomplete.'
Require-P06Predecessor ($recheck.mergeSha -eq $head -and $recheck.receiptHead -eq '6de8c6e0511d5dda15c013daa3888b93a09f83e9' -and $recheck.pr.merged -and $recheck.pr.state -eq 'closed' -and $recheck.ci.head_sha -eq $head -and $recheck.ci.conclusion -eq 'success' -and $recheck.jobs.Count -eq 3 -and @($recheck.jobs | Where-Object conclusion -ne 'success').Count -eq 0) 'P06 start recheck must cover the actual predecessor and receipt.'
$handoff = Get-Content -LiteralPath (Join-Path $Root 'planning/phase-06/predecessor/P05-handoff.md') -Raw
foreach ($field in @('Status: Ready', 'TransitionGate: Passed', 'AcceptanceDecision: D026')) {
    Require-P06Predecessor ($handoff -match ('(?m)^' + [regex]::Escape($field) + '\r?$')) 'Captured P05 handoff must be Ready after its gate.'
}
Write-Output 'PASS: D027 execution authorization and captured actual P05 merge/main CI/835 tests/Docker/storage gate. Historical evidence, separately rechecked before branch creation.'
