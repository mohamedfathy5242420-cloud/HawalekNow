param([string]$Root = (Split-Path $PSScriptRoot -Parent), [string]$StatePath = 'docs/CURRENT_STATE.md')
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
    Require-Closure ($record.tests.passed -eq 1001 -and
         $record.tests.architecture -eq 55 -and
         $record.tests.integration -eq 603 -and
         $record.tests.unit -eq 343 -and
         $record.tests.failed -eq 0 -and
         $record.tests.skipped -eq 0 -and
         $record.tests.fixtureFailures -eq 0) 'Full1001 tests, including8 layout cases, required without fixture failures or skips.'
    $test = @($record.checks | Where-Object name -eq 'Tests')[0]
    Require-Closure ($test.command -notmatch '(?i)--filter|\s-Filter\s' -and
         $test.command -match 'HawalekNow\.slnx') 'A filtered run cannot prove closure.'
    Require-Closure ($record.audit.projectsAudited -eq 7 -and $record.audit.directAndTransitive -and $record.audit.moderateHighCritical -eq 0 -and $record.audit.low -eq 0 -and $record.audit.freshForcedLockedRestore -and $record.audit.sourceFailureRejected) 'Fresh seven-project direct/transitive audit with no findings is required.'
}
function Successful-ClosureCI($ci, $head, $event) {
    Require-Closure ($ci.headSha -eq $head -and
         $ci.event -eq $event -and
         $ci.status -eq 'completed' -and
         $ci.conclusion -eq 'success' -and
         $ci.jobs.Count -eq 3 -and
         @($ci.jobs | Where-Object { $_.status -ne 'completed' -or
         $_.conclusion -ne 'success' }).Count -eq 0) 'Exact-head successful CI is required.'
    foreach ($name in @('Documentation and Git rules','Restore, build, tests and format','API and SQL image builds')) {
        $jobs = @($ci.jobs | Where-Object name -eq $name)
        Require-Closure ($jobs.Count -eq 1) 'All original workflow jobs are required.'
        Require-Closure (@($jobs[0].steps | Where-Object { $_.status -ne 'completed' -or $_.conclusion -ne 'success' }).Count -eq 0) 'Skipped or unrun CI steps cannot prove closure.'
    }
    foreach ($pair in @(@('Architecture',55),@('Unit',343),@('Integration',603))) {
        $lines = @($ci.testLines | Where-Object { $_ -match ('HawalekNow\.' + $pair[0] + 'Tests\.dll') })
        Require-Closure ($lines.Count -eq 1) 'Full CI summaries must be present.'
        $m = [regex]::Match($lines[0],'Failed:\s*(\d+), Passed:\s*(\d+), Skipped:\s*(\d+), Total:\s*(\d+)')
        Require-Closure ($m.Success -and [int]$m.Groups[1].Value -eq 0 -and [int]$m.Groups[3].Value -eq 0 -and [int]$m.Groups[2].Value -eq $pair[1] -and [int]$m.Groups[4].Value -eq $pair[1]) 'Full1001 actual log counts required without failures or skips.'
    }
}
function Successful-ClosureDocker($record, $head) {
    Require-Closure ($record.dockerBinding.workflowHead -eq $head -and $record.dockerBinding.treeMatch -and $record.dockerBinding.checkoutHead -eq $record.docker.sourceHead) 'Docker checkout must bind to the exact source tree.'
    Require-Closure ($record.docker.sourceHead -match '^[a-f0-9]{40}$' -and
         $record.docker.status -eq 'Passed' -and
         $record.docker.context -eq 'Passed' -and
         $record.docker.artifacts -eq 'Passed' -and
         @($record.docker.forbidden).Count -eq 0 -and
         @($record.docker.missing).Count -eq 0 -and
         @($record.docker.unexpected).Count -eq 0 -and
         $record.docker.allowedCount -eq 762 -and
         $record.docker.forbiddenCount -ge 82) 'Actual archived-source Docker proof required.'
    Require-Closure ($record.storage.sourceHead -eq $record.docker.sourceHead -and
         $record.storage.status -eq 'Passed' -and
         $record.storage.hostRestart -eq 'Passed' -and
         $record.storage.restart -eq 'Passed' -and
         $record.storage.recreate -eq 'Passed' -and
         $record.storage.volumePreserved -eq $true -and
         $record.storage.imageProfiles.Count -eq 3 -and
         $record.storage.permissions -like 'Passed:*' -and
         $record.storage.initialContainerId -ne $record.storage.recreatedContainerId) 'Actual image persistence/permissions proof required.'
    Require-Closure ($record.docker.runtime.status -eq 'Passed' -and @($record.docker.runtime.shared | Where-Object { $_ -match '^(Microsoft.NETCore.App|Microsoft.AspNetCore.App) 10\.0\.16 ' }).Count -eq 2) 'Actual patched shared runtimes required.'
    foreach ($package in @('Microsoft.AspNetCore.Identity.EntityFrameworkCore/10.0.16','Microsoft.Bcl.Cryptography/10.0.16')) { Require-Closure ($package -in $record.docker.runtime.publishedSecurityPackages) 'Published security package patch missing.' }
}
$state = Read-Closure $StatePath
$decision = [regex]::Match((Read-Closure 'docs/DECISIONS.md'), '(?ms)^## D032 .*?(?=^## |\z)').Value
$reviewed = '5e3adfb3203368379a61f22e9f6c10629fddc329'
foreach ($pair in @(@('Status','Approved'), @('ReviewedHead',$reviewed), @('AcceptanceBasis','ExplicitTechnicalEvidence'), @('PhaseUserApproval','Approved'), @('ClosureAuthorization','Approved'), @('MergeAuthorization','Approved'), @('MergeMethod','Squash'), @('P08Execution','NotAuthorized'), @('P08Handoff','ConditionalOnPostMergeGate'))) { Expect-Closure $decision $pair[0] $pair[1] }
foreach ($text in @($decision, (Read-Closure 'planning/phase-07/CLOSURE.md'))) {
    foreach ($field in @('UserScalarReview','UserPostmanReview','EducationalWalkthrough')) { Expect-Closure $text $field 'Deferred' }
    Expect-Closure $text 'HumanLearningReview' 'Pending'
    foreach ($pair in @(@('ProductionCertification','NotGranted'),@('MailVerification','DevelopmentMailpitOnly'),@('ProductionMail','NotVerified'),@('ExternalEmailGuarantee','NotExactlyOnce'),@('ReportRetentionPolicy','SeparateDecisionPending'))) { Expect-Closure $text $pair[0] $pair[1] }
}
foreach ($pair in @(@('AcceptanceDecision','D032'), @('ReviewedHead',$reviewed), @('AcceptanceBasis','ExplicitTechnicalEvidence'))) { Expect-Closure $state $pair[0] $pair[1] '- ' }
$closure = Read-Closure 'planning/phase-07/closure-verification.json' | ConvertFrom-Json
Require-Closure ($closure.phase -eq 'P07' -and
     $closure.acceptance -eq 'D032' -and
     $closure.reviewedHead -eq $reviewed -and
     $closure.acceptanceBasis -eq 'ExplicitTechnicalEvidence' -and
     $closure.userPersonalReview -eq 'Deferred' -and
     $closure.educationalWalkthrough -eq 'Deferred' -and
     $closure.humanLearningReview -eq 'Pending' -and
     $closure.p08Execution -eq 'NotAuthorized') 'Closure identity/acceptance/Deferred scope mismatch.'
Require-Closure ($closure.mergeStatus -eq 'Pending' -and
     $closure.postMergeVerification -eq 'Pending' -and
     $closure.p08Handoff -eq 'Draft') 'The pre-merge closure snapshot cannot claim a future merge or Ready handoff; actual results belong in the merge receipt.'
foreach ($pair in @(@('mailVerification','DevelopmentMailpitOnly'),@('productionMail','NotVerified'),@('externalEmailGuarantee','NotExactlyOnce'),@('reportRetentionPolicy','SeparateDecisionPending'))) { Require-Closure ($closure.($pair[0]) -eq $pair[1]) 'Closure delivery limits cannot change.' }
Successful-ClosureCI $closure.reviewedHeadCi $reviewed 'pull_request'
foreach ($name in @('UserScalarReview','UserPostmanReview','EducationalWalkthrough')) { Expect-Closure $state $name 'Deferred' '- ' }
foreach ($pair in @(@('UserApproval','Approved'),@('ReviewStatus','Approved'),@('V4','Approved'),@('P08Status','NotStarted'))) { Expect-Closure $state $pair[0] $pair[1] '- ' }
if ((Field-Closure $state 'Status' '- ') -eq 'Done') {
    Require-Closure ($closure.closureStatus -eq 'Verified') 'Done requires fresh verified closure.'
    Successful-ClosureChecks $closure @('LockedRestore','Audit','AuditGateFixtures','ReleaseBuild','Tests','Format','Roadmap','GitRules','DiffCheck','Docker','DockerRuntime','DockerStorage','RejectionGates','Postman')
    Successful-ClosureDocker $closure $reviewed
    Successful-ClosureCI $closure.ci $reviewed 'workflow_dispatch'
    Require-Closure ($closure.ci.id -ne $closure.reviewedHeadCi.id) 'Fresh closure checks cannot reuse delivery CI.'
    foreach ($path in @('planning/phase-07/PHASE_REVIEW.md','planning/phase-07/DELIVERY_REPORT.md')) {
        $text = Read-Closure $path
        foreach ($pair in @(@('UserApproval','Approved'),@('V4','Approved'))) { Expect-Closure $text $pair[0] $pair[1] }
    }
    for ($i=1; $i -le 6; $i++) { Expect-Closure (Read-Closure ('planning/phase-07/steps/S{0:d2}.md' -f $i)) 'Status' 'Done' }
}
Expect-Closure $state 'HumanLearningReview' 'Pending' '- '
$handoff = Read-Closure 'planning/phase-07/handoffs/S06-to-P08.md'
Expect-Closure $state 'P08Handoff' (Field-Closure $handoff 'Status') '- '
Expect-Closure $handoff 'P08Authorization' 'NotAuthorized'
$gate = Field-Closure $handoff 'TransitionGate'
Require-Closure ($gate -in @('Pending','Passed')) 'Invalid post-merge gate.'
if ($gate -eq 'Passed') {
    Expect-Closure $state 'Status' 'Done' '- '
    Expect-Closure $handoff 'Status' 'Ready'
    Expect-Closure $state 'MergeStatus' 'Merged' '- '
    Expect-Closure $state 'PostMergeVerification' 'Passed' '- '
    $receipt = Read-Closure 'planning/phase-07/MERGE_RECEIPT.md'
    $merge = Read-Closure 'planning/phase-07/merge-verification.json' | ConvertFrom-Json
    Require-Closure ($merge.acceptance -eq 'D032' -and
         $merge.mergeSha -match '^[a-f0-9]{40}$' -and
         $merge.closureHead -match '^[a-f0-9]{40}$' -and
         $merge.postMergeVerification -eq 'Passed' -and
         $merge.featureBranchRetained -eq $true -and
         $merge.protectedArtifactsUnchanged -eq $true -and
         $merge.mainUpdate.treeMatch -eq $true -and
         $merge.mergeMethod -eq 'squash') 'Actual retained-branch squash and matching main tree required.'
    Require-Closure ($merge.pr.number -eq 15 -and
         $merge.pr.state -eq 'closed' -and
         $merge.pr.merged -eq $true -and
         $merge.pr.mergeCommitSha -eq $merge.mergeSha) 'PR15 must actually be merged/closed at the recorded squash SHA.'
    foreach ($pair in @(@('AcceptanceDecision','D032'), @('ClosureHead',$merge.closureHead), @('MergeSha',$merge.mergeSha), @('PostMergeVerification','Passed'), @('P08Handoff','Ready'))) { Expect-Closure $receipt $pair[0] $pair[1] }
    foreach ($field in @('UserScalarReview','UserPostmanReview','EducationalWalkthrough')) { Expect-Closure $receipt $field 'Deferred' }
    Expect-Closure $receipt 'HumanLearningReview' 'Pending'
    foreach ($pair in @(@('MailVerification','DevelopmentMailpitOnly'),@('ProductionMail','NotVerified'),@('ExternalEmailGuarantee','NotExactlyOnce'),@('ReportRetentionPolicy','SeparateDecisionPending'),@('ProductionCertification','NotGranted'))) { Expect-Closure $receipt $pair[0] $pair[1] }
    Successful-ClosureCI $merge.closureCi $merge.closureHead 'pull_request'
    Successful-ClosureCI $merge.ci $merge.mergeSha 'push'
    Successful-ClosureChecks $merge @('LockedRestore','Audit','AuditGateFixtures','ReleaseBuild','Tests','Format','Roadmap','GitRules','DiffCheck','Docker','DockerRuntime','DockerStorage')
    Successful-ClosureDocker $merge $merge.mergeSha
} else {
    Expect-Closure $handoff 'Status' 'Draft'
    Expect-Closure $state 'MergeStatus' 'Pending' '- '
    Expect-Closure $state 'PostMergeVerification' 'Pending' '- '
}
$future = Join-Path $Root 'planning/phase-08'
Require-Closure (-not (Test-Path $future)) 'P08 execution remains unauthorized.'
Write-Output "PASS: D032 technical acceptance and P07 closure; handoff gate=$gate; personal/teaching Deferred and human Learning Pending; no P08 execution."
