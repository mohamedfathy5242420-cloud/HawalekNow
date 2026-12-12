param([string]$Root = (Split-Path $PSScriptRoot -Parent), [string]$StatePath = 'docs/CURRENT_STATE.md', [switch]$AllowAuthorizedP07)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
function Read-Closure($path) { Get-Content -LiteralPath (Join-Path $Root $path) -Raw }
function Require-Closure([bool]$condition, $message) { if (-not $condition) { throw $message } }
function Field-Closure($text, $name, $prefix = '') {
    $values = [regex]::Matches($text, '(?m)^' + [regex]::Escape($prefix + $name) + ': ([^\r\n]+)\r?$')
    Require-Closure ($values.Count -eq 1) "Closure requires exactly one $name"
    $values[0].Groups[1].Value
}
function Expect-Closure($text, $name, $expected, $prefix = '') { Require-Closure ((Field-Closure $text $name $prefix) -eq $expected) "Closure invalid $name" }
function Successful-ClosureChecks($record, $names) {
    foreach ($name in $names) {
        $checks = @($record.checks | Where-Object name -eq $name)
        Require-Closure ($checks.Count -eq 1 -and
             $checks[0].status -eq 'Passed' -and
             $checks[0].exitCode -eq 0 -and
             -not [string]::IsNullOrWhiteSpace($checks[0].command)) "Missing actual closure $name"
    }
    Require-Closure ($record.tests.passed -eq 890 -and
         $record.tests.architecture -eq 55 -and
         $record.tests.integration -eq 561 -and
         $record.tests.unit -eq 274 -and
         $record.tests.failed -eq 0 -and
         $record.tests.skipped -eq 0 -and
         $record.tests.fixtureFailures -eq 0) 'Full890 tests, including8 layout cases, required without fixture failures or skips.'
    $test = @($record.checks | Where-Object name -eq 'Tests')[0]
    Require-Closure ($test.command -notmatch '(?i)--filter|\s-Filter\s' -and
         $test.command -match 'HawalekNow\.slnx') 'A filtered run cannot prove closure.'
}
function Successful-ClosureCI($ci, $head, $event) {
    Require-Closure ($ci.headSha -eq $head -and
         $ci.event -eq $event -and
         $ci.status -eq 'completed' -and
         $ci.conclusion -eq 'success' -and
         $ci.jobs.Count -eq 3 -and
         @($ci.jobs | Where-Object { $_.status -ne 'completed' -or
         $_.conclusion -ne 'success' }).Count -eq 0) 'Exact-head successful CI is required.'
}
function Successful-ClosureDocker($record, $head) {
    Require-Closure ($record.docker.sourceHead -eq $head -and
         $record.docker.status -eq 'Passed' -and
         $record.docker.context -eq 'Passed' -and
         $record.docker.artifacts -eq 'Passed' -and
         @($record.docker.forbidden).Count -eq 0 -and
         @($record.docker.missing).Count -eq 0 -and
         @($record.docker.unexpected).Count -eq 0 -and
         $record.docker.allowedCount -eq 669 -and
         $record.docker.forbiddenCount -ge 82) 'Actual archived-source Docker proof required.'
    Require-Closure ($record.storage.sourceHead -eq $head -and
         $record.storage.status -eq 'Passed' -and
         $record.storage.hostRestart -eq 'Passed' -and
         $record.storage.restart -eq 'Passed' -and
         $record.storage.recreate -eq 'Passed' -and
         $record.storage.volumePreserved -eq $true -and
         $record.storage.imageProfiles.Count -eq 3 -and
         $record.storage.permissions -like 'Passed:*' -and
         $record.storage.initialContainerId -ne $record.storage.recreatedContainerId) 'Actual image persistence/permissions proof required.'
}
$state = Read-Closure $StatePath
$decision = [regex]::Match((Read-Closure 'docs/DECISIONS.md'), '(?ms)^## D028 .*?(?=^## |\z)').Value
$reviewed = '8532bae75b6d862242e280fa8fe986333e7984ce'
foreach ($pair in @(@('Status','Approved'), @('ReviewedHead',$reviewed), @('AcceptanceBasis','ExplicitTechnicalEvidence'), @('PhaseUserApproval','Approved'), @('ClosureAuthorization','Approved'), @('MergeAuthorization','Approved'), @('MergeMethod','Squash'), @('P07Execution','NotAuthorized'), @('P07Handoff','ConditionalOnPostMergeGate'))) { Expect-Closure $decision $pair[0] $pair[1] }
foreach ($text in @($decision, (Read-Closure 'planning/phase-06/CLOSURE.md'))) {
    foreach ($field in @('UserScalarReview','UserPostmanReview','EducationalWalkthrough')) { Expect-Closure $text $field 'Deferred' }
    Expect-Closure $text 'HumanLearningReview' 'Pending'
}
foreach ($pair in @(@('AcceptanceDecision','D028'), @('ReviewedHead',$reviewed), @('AcceptanceBasis','ExplicitTechnicalEvidence'))) { Expect-Closure $state $pair[0] $pair[1] '- ' }
$closure = Read-Closure 'planning/phase-06/closure-verification.json' | ConvertFrom-Json
Require-Closure ($closure.phase -eq 'P06' -and
     $closure.acceptance -eq 'D028' -and
     $closure.reviewedHead -eq $reviewed -and
     $closure.acceptanceBasis -eq 'ExplicitTechnicalEvidence' -and
     $closure.userPersonalReview -eq 'Deferred' -and
     $closure.educationalWalkthrough -eq 'Deferred' -and
     $closure.humanLearningReview -eq 'Pending' -and
     $closure.p07Execution -eq 'NotAuthorized') 'Closure identity/acceptance/Deferred scope mismatch.'
Require-Closure ($closure.mergeStatus -eq 'Pending' -and
     $closure.postMergeVerification -eq 'Pending' -and
     $closure.p07Handoff -eq 'Draft') 'The pre-merge closure snapshot cannot claim a future merge or Ready handoff; actual results belong in the merge receipt.'
Successful-ClosureCI $closure.reviewedHeadCi $reviewed 'pull_request'
if ((Field-Closure $state 'Status' '- ') -eq 'Done') {
    Require-Closure ($closure.closureStatus -eq 'Verified') 'Done requires fresh verified closure.'
    Successful-ClosureChecks $closure @('LockedRestore','ReleaseBuild','Tests','Format','Roadmap','GitRules','DiffCheck','Docker','DockerRuntime','DockerStorage','RejectionGates','Postman')
    Successful-ClosureDocker $closure $reviewed
}
Expect-Closure $state 'HumanLearningReview' 'Pending' '- '
$handoff = Read-Closure 'planning/phase-06/handoffs/S10-to-P07.md'
Expect-Closure $state 'P07Handoff' (Field-Closure $handoff 'Status') '- '
Expect-Closure $handoff 'P07Authorization' 'NotAuthorized'
$gate = Field-Closure $handoff 'TransitionGate'
Require-Closure ($gate -in @('Pending','Passed')) 'Invalid post-merge gate.'
if ($gate -eq 'Passed') {
    Expect-Closure $state 'Status' 'Done' '- '
    Expect-Closure $handoff 'Status' 'Ready'
    $receipt = Read-Closure 'planning/phase-06/MERGE_RECEIPT.md'
    $merge = Read-Closure 'planning/phase-06/merge-verification.json' | ConvertFrom-Json
    Require-Closure ($merge.acceptance -eq 'D028' -and
         $merge.mergeSha -match '^[a-f0-9]{40}$' -and
         $merge.closureHead -match '^[a-f0-9]{40}$' -and
         $merge.postMergeVerification -eq 'Passed' -and
         $merge.featureBranchRetained -eq $true -and
         $merge.protectedArtifactsUnchanged -eq $true -and
         $merge.mainUpdate.treeMatch -eq $true -and
         $merge.mergeMethod -eq 'squash') 'Actual retained-branch squash and matching main tree required.'
    Require-Closure ($merge.pr.number -eq 13 -and
         $merge.pr.state -eq 'closed' -and
         $merge.pr.merged -eq $true -and
         $merge.pr.mergeCommitSha -eq $merge.mergeSha) 'PR13 must actually be merged/closed at the recorded squash SHA.'
    foreach ($pair in @(@('AcceptanceDecision','D028'), @('ClosureHead',$merge.closureHead), @('MergeSha',$merge.mergeSha), @('PostMergeVerification','Passed'), @('P07Handoff','Ready'))) { Expect-Closure $receipt $pair[0] $pair[1] }
    foreach ($field in @('UserScalarReview','UserPostmanReview','EducationalWalkthrough')) { Expect-Closure $receipt $field 'Deferred' }
    Expect-Closure $receipt 'HumanLearningReview' 'Pending'
    Successful-ClosureCI $merge.closureCi $merge.closureHead 'pull_request'
    Successful-ClosureCI $merge.ci $merge.mergeSha 'push'
    Successful-ClosureChecks $merge @('LockedRestore','ReleaseBuild','Tests','Format','Roadmap','GitRules','DiffCheck','Docker','DockerRuntime','DockerStorage')
    Successful-ClosureDocker $merge $merge.mergeSha
} else { Expect-Closure $handoff 'Status' 'Draft' }
$future = Join-Path $Root 'planning/phase-07'
if ($AllowAuthorizedP07) {
    $authorization = [regex]::Match((Read-Closure 'docs/DECISIONS.md'), '(?ms)^## D031 .*?(?=^## |\z)').Value
    Require-Closure ($gate -eq 'Passed' -and $authorization.Contains('AuthorizedPhase: P07') -and $authorization.Contains('Status: Approved')) 'P07 needs Ready P06 and explicit D031.'
}
Require-Closure ($AllowAuthorizedP07 -or -not (Test-Path $future) -or @(Get-ChildItem $future -File -Recurse).Count -eq 0) 'P07 execution remains unauthorized.'
Write-Output "PASS: historical D028 acceptance and P06 closure verified as recorded; handoff gate=$gate; personal/teaching Deferred and human Learning Pending; explicit P07 exception=$AllowAuthorizedP07."
