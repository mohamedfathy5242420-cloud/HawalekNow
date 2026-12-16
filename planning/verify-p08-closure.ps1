param([string]$Root = (Split-Path $PSScriptRoot -Parent), [string]$StatePath = 'docs/CURRENT_STATE.md', [switch]$AllowAuthorizedP09)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
function Read-P08Closure($path) { Get-Content -LiteralPath (Join-Path $Root $path) -Raw }
function Require-P08Closure([bool]$condition, $message) { if (-not $condition) { throw $message } }
function Field-P08Closure($text, $name, $prefix = '') {
    $values = [regex]::Matches($text, '(?m)^' + [regex]::Escape($prefix + $name) + ': ([^\r\n]+)\r?$')
    Require-P08Closure ($values.Count -eq 1) "P08 closure requires exactly one $name"
    $values[0].Groups[1].Value
}
function Expect-P08Closure($text, $name, $value, $prefix = '') {
    Require-P08Closure ((Field-P08Closure $text $name $prefix) -eq $value) "Invalid P08 closure field: $name"
}
function Successful-P08ClosureCI($ci, $head, $event) {
    Require-P08Closure ($head -match '^[a-f0-9]{40}$' -and $ci.id -gt 0 -and $ci.url -eq "https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/$($ci.id)" -and $ci.headSha -eq $head -and $ci.event -eq $event -and
        $ci.status -eq 'completed' -and $ci.conclusion -eq 'success' -and $ci.jobs.Count -eq 3 -and $ci.testLines.Count -eq 3) 'P08 requires exact-head complete CI with all three actual summaries.'
    foreach ($name in @('Documentation and Git rules','Restore, build, tests and format','API and SQL image builds')) {
        $jobs = @($ci.jobs | Where-Object name -eq $name)
        Require-P08Closure ($jobs.Count -eq 1 -and $jobs[0].status -eq 'completed' -and $jobs[0].conclusion -eq 'success' -and
            @($jobs[0].steps | Where-Object { $_.status -ne 'completed' -or $_.conclusion -ne 'success' }).Count -eq 0) 'P08 closure cannot omit, fail or skip a workflow job/step.'
    }
    foreach ($pair in @(@('Unit',370),@('Architecture',55),@('Integration',652))) {
        $lines = @($ci.testLines | Where-Object { $_ -match ('HawalekNow\.' + $pair[0] + 'Tests\.dll') })
        Require-P08Closure ($lines.Count -eq 1) 'P08 full-solution project summary missing or duplicated.'
        $summary = [regex]::Match($lines[0], 'Failed:\s*(\d+), Passed:\s*(\d+), Skipped:\s*(\d+), Total:\s*(\d+)')
        Require-P08Closure ($summary.Success -and [int]$summary.Groups[1].Value -eq 0 -and [int]$summary.Groups[3].Value -eq 0 -and
            [int]$summary.Groups[2].Value -eq $pair[1] -and [int]$summary.Groups[4].Value -eq $pair[1]) 'P08 requires actual 1077-test counts without failures, skips or no-match runs.'
    }
}
function Successful-P08ClosureChecks($record, $head) {
    foreach ($name in @('LockedRestore','Audit','AuditGateFixtures','ReleaseBuild','Tests','Format','Roadmap','GitRules','PhaseGateFixtures','DiffCheck','Docker','DockerRuntime','DockerStorage')) {
        $checks = @($record.checks | Where-Object name -eq $name)
        Require-P08Closure ($checks.Count -eq 1 -and $checks[0].status -eq 'Passed' -and $checks[0].exitCode -eq 0 -and
            $checks[0].sourceHead -eq $head -and $checks[0].command -and $checks[0].evidence) "Missing source-bound P08 closure check: $name"
    }
    $tests = @($record.checks | Where-Object name -eq 'Tests')[0]
    Require-P08Closure ($tests.command -eq 'dotnet test backend/HawalekNow.slnx --configuration Release --no-build --no-restore' -and
        $record.tests.passed -eq 1077 -and $record.tests.unit -eq 370 -and $record.tests.architecture -eq 55 -and $record.tests.integration -eq 652 -and
        $record.tests.failed -eq 0 -and $record.tests.skipped -eq 0 -and $record.tests.fixtureFailures -eq 0) 'P08 closure requires the unfiltered full solution and unchanged layout checks.'
    Require-P08Closure ($record.audit.sourceHead -eq $head -and $record.audit.projectsAudited -eq 7 -and $record.audit.freshForcedLockedRestore -and
        $record.audit.directAndTransitive -and $record.audit.sourceAvailable -and $record.audit.sourceFailureRejected -and
        $record.audit.moderateHighCritical -eq 0 -and $record.audit.low -eq 0 -and $record.audit.sdk -eq '10.0.405' -and
        $record.audit.runtime -eq '10.0.16' -and $record.audit.aspNetRuntime -eq '10.0.16' -and -not $record.globalHostRemediated) 'Fresh seven-project patched audit required; unavailable sources cannot pass.'
    Require-P08Closure (-not $record.applicationDatabaseMigrated -and $record.protectedArtifactsUnchanged -and
        -not $record.scheduleStaged -and $record.scheduleStatus -eq '?? docs/TARGET_SCHEDULE.md') 'P08 closure must preserve protected artifacts, schedule and application database.'
}
function Successful-P08ClosureDocker($record, $head) {
    Require-P08Closure ($record.dockerBinding.workflowHead -eq $head -and $record.dockerBinding.checkoutHead -eq $record.docker.sourceHead -and
        $record.dockerBinding.treeMatch) 'Actual Docker checkout must bind to the exact workflow source tree.'
    Require-P08Closure ($record.docker.sourceHead -match '^[a-f0-9]{40}$' -and $record.docker.status -eq 'Passed' -and
        $record.docker.context -eq 'Passed' -and $record.docker.artifacts -eq 'Passed' -and $record.docker.allowedCount -eq 854 -and
        $record.docker.forbiddenCount -ge 82 -and @($record.docker.forbidden).Count -eq 0 -and @($record.docker.missing).Count -eq 0 -and
        @($record.docker.unexpected).Count -eq 0) 'P08 actual Docker context/seed/published-artifact proof required.'
    Require-P08Closure ($record.docker.runtime.status -eq 'Passed' -and
        @($record.docker.runtime.shared | Where-Object { $_ -match '^(Microsoft.NETCore.App|Microsoft.AspNetCore.App) 10\.0\.16 ' }).Count -eq 2) 'Actual patched shared runtime proof required.'
    foreach ($package in @('Microsoft.AspNetCore.Identity.EntityFrameworkCore/10.0.16','Microsoft.Bcl.Cryptography/10.0.16')) {
        Require-P08Closure ($package -in $record.docker.runtime.publishedSecurityPackages) 'Published patched security package missing.'
    }
    Require-P08Closure ($record.storage.sourceHead -eq $record.docker.sourceHead -and $record.storage.status -eq 'Passed' -and
        $record.storage.hostRestart -eq 'Passed' -and $record.storage.restart -eq 'Passed' -and $record.storage.recreate -eq 'Passed' -and
        $record.storage.volumePreserved -and $record.storage.imageProfiles.Count -eq 3 -and $record.storage.permissions -like 'Passed:*' -and
        $record.storage.initialContainerId -ne $record.storage.recreatedContainerId) 'Actual host/container restart, recreation, unrelated-user denial and volume retention proof required.'
}
$reviewed = 'efe261bbff0d063aaff51843ed19e97fe2d1ebfe'
$state = Read-P08Closure $StatePath
if ($AllowAuthorizedP09) { & (Join-Path $PSScriptRoot 'verify-p09-predecessor.ps1') -Root $Root }
$decision = [regex]::Match((Read-P08Closure 'docs/DECISIONS.md'), '(?ms)^## D034 .*?(?=^## |\z)').Value
foreach ($pair in @(@('Status','Approved'),@('ReviewedHead',$reviewed),@('AcceptanceBasis','ExplicitTechnicalEvidence'),@('PhaseUserApproval','Approved'),
    @('ClosureAuthorization','Approved'),@('MergeAuthorization','Approved'),@('MergeMethod','Squash'),@('P09Execution','NotAuthorized'),@('P09Handoff','ConditionalOnPostMergeGate'))) {
    Expect-P08Closure $decision $pair[0] $pair[1]
}
$closureText = Read-P08Closure 'planning/phase-08/CLOSURE.md'
foreach ($pair in @(@('AcceptanceDecision','D034'),@('ReviewedHead',$reviewed),@('MergeStatus','Pending'),@('PostMergeVerification','Pending'),@('P09Handoff','Draft'))) {
    Expect-P08Closure $closureText $pair[0] $pair[1]
}
foreach ($text in @($decision,$closureText)) {
    foreach ($name in @('UserScalarReview','UserPostmanReview','EducationalWalkthrough')) { Expect-P08Closure $text $name 'Deferred' }
    foreach ($pair in @(@('HumanLearningReview','Pending'),@('ProductionCertification','NotGranted'),@('AnalyticsMeasurement','ExplicitClientEventsOnly'),
        @('MailVerification','DevelopmentMailpitOnly'),@('ProductionMail','NotVerified'),@('ExternalEmailGuarantee','NotExactlyOnce'),@('ReportRetentionPolicy','SeparateDecisionPending'))) {
        Expect-P08Closure $text $pair[0] $pair[1]
    }
}
foreach ($pair in @(@('AcceptanceDecision','D034'),@('ReviewedHead',$reviewed),@('AcceptanceBasis','ExplicitTechnicalEvidence'),@('UserApproval','Approved'),
    @('ReviewStatus','Approved'),@('V4','Approved'),@('P09Status','NotStarted'),@('HumanLearningReview','Pending'))) { Expect-P08Closure $state $pair[0] $pair[1] '- ' }
foreach ($name in @('UserScalarReview','UserPostmanReview','EducationalWalkthrough')) { Expect-P08Closure $state $name 'Deferred' '- ' }
$closure = Read-P08Closure 'planning/phase-08/closure-verification.json' | ConvertFrom-Json
Require-P08Closure ($closure.phase -eq 'P08' -and $closure.acceptance -eq 'D034' -and $closure.reviewedHead -eq $reviewed -and
    $closure.acceptanceBasis -eq 'ExplicitTechnicalEvidence' -and $closure.p09Execution -eq 'NotAuthorized' -and $closure.userPersonalReview -eq 'Deferred' -and
    $closure.educationalWalkthrough -eq 'Deferred' -and $closure.humanLearningReview -eq 'Pending') 'P08 closure identity/technical acceptance/Deferred scope mismatch.'
Require-P08Closure ($closure.mergeStatus -eq 'Pending' -and $closure.postMergeVerification -eq 'Pending' -and $closure.p09Handoff -eq 'Draft') 'Pre-merge closure snapshot cannot invent a future merge, post-merge verification or Ready handoff.'
foreach ($pair in @(@('productionCertification','NotGranted'),@('analyticsMeasurement','ExplicitClientEventsOnly'),@('mailVerification','DevelopmentMailpitOnly'),
    @('productionMail','NotVerified'),@('externalEmailGuarantee','NotExactlyOnce'),@('reportRetentionPolicy','SeparateDecisionPending'))) {
    Require-P08Closure ($closure.($pair[0]) -eq $pair[1]) 'P08 closure cannot change measurement, production, mail or retention limits.'
}
if ((Field-P08Closure $state 'Status' '- ') -eq 'Done') {
    Require-P08Closure ($closure.closureStatus -eq 'Verified') 'P08 Done requires fresh verified closure.'
    Expect-P08Closure $state 'ClosureStatus' 'Verified' '- '
    Expect-P08Closure $closureText 'ClosureStatus' 'Verified'
    Successful-P08ClosureCI $closure.reviewedHeadCi $reviewed 'pull_request'
    Successful-P08ClosureCI $closure.ci $reviewed 'workflow_dispatch'
    Require-P08Closure ($closure.ci.id -ne $closure.reviewedHeadCi.id) 'Fresh closure cannot reuse the delivery run.'
    Successful-P08ClosureChecks $closure $reviewed
    Successful-P08ClosureDocker $closure $reviewed
    foreach ($path in @('planning/phase-08/PHASE_REVIEW.md','planning/phase-08/DELIVERY_REPORT.md')) {
        $text = Read-P08Closure $path
        foreach ($pair in @(@('Status','Done'),@('AcceptanceDecision','D034'),@('UserApproval','Approved'),@('ReviewStatus','Approved'),@('V4','Approved'))) { Expect-P08Closure $text $pair[0] $pair[1] }
    }
    for ($index=1; $index -le 9; $index++) { Expect-P08Closure (Read-P08Closure ('planning/phase-08/steps/S{0:d2}.md' -f $index)) 'Status' 'Done' }
}
$handoff = Read-P08Closure 'planning/phase-08/handoffs/S09-to-P09.md'
Expect-P08Closure $handoff 'P09Authorization' 'NotAuthorized'
Expect-P08Closure $state 'P09Handoff' (Field-P08Closure $handoff 'Status') '- '
$gate = Field-P08Closure $handoff 'TransitionGate'
Require-P08Closure ($gate -in @('Pending','Passed')) 'Invalid P09 transition gate.'
if ($gate -eq 'Passed') {
    foreach ($pair in @(@('Status','Done'),@('MergeStatus','Merged'),@('PostMergeVerification','Passed'),@('P09Handoff','Ready'))) { Expect-P08Closure $state $pair[0] $pair[1] '- ' }
    Expect-P08Closure $handoff 'Status' 'Ready'
    $merge = Read-P08Closure 'planning/phase-08/merge-verification.json' | ConvertFrom-Json
    Require-P08Closure ($merge.acceptance -eq 'D034' -and $merge.reviewedHead -eq $reviewed -and $merge.mergeSha -match '^[a-f0-9]{40}$' -and
        $merge.closureHead -match '^[a-f0-9]{40}$' -and $merge.mergeMethod -eq 'squash' -and $merge.postMergeVerification -eq 'Passed' -and
        $merge.p09Handoff -eq 'Ready' -and $merge.p09Status -eq 'NotStarted' -and $merge.p09Execution -eq 'NotAuthorized' -and
        $merge.userPersonalReview -eq 'Deferred' -and $merge.educationalWalkthrough -eq 'Deferred' -and $merge.humanLearningReview -eq 'Pending' -and
        $merge.featureBranchRetained -and $merge.priorBranchesRetained -and $merge.mainUpdate.fastForwardOnly -and $merge.mainUpdate.treeMatch -and
        $merge.mainUpdate.localHead -eq $merge.mergeSha -and $merge.mainUpdate.remoteHead -eq $merge.mergeSha) 'Actual retained-branch squash and ff-only matching main heads/tree required.'
    Require-P08Closure ($merge.pr.number -eq 16 -and $merge.pr.state -eq 'closed' -and $merge.pr.merged -and $merge.pr.mergeCommitSha -eq $merge.mergeSha) 'PR16 must actually be merged/closed at the recorded squash SHA.'
    Successful-P08ClosureCI $merge.closureCi $merge.closureHead 'pull_request'
    Successful-P08ClosureCI $merge.ci $merge.mergeSha 'push'
    Require-P08Closure ($merge.closureCi.id -ne $merge.ci.id) 'Post-merge verification cannot reuse the closure CI run.'
    Successful-P08ClosureChecks $merge $merge.mergeSha
    Successful-P08ClosureDocker $merge $merge.mergeSha
    $receipt = Read-P08Closure 'planning/phase-08/MERGE_RECEIPT.md'
    foreach ($pair in @(@('AcceptanceDecision','D034'),@('ReviewedHead',$reviewed),@('ClosureHead',$merge.closureHead),@('MergeSha',$merge.mergeSha),
        @('PostMergeVerification','Passed'),@('P08Status','Done'),@('P08Review','Approved'),@('P09Handoff','Ready'),@('P09Status','NotStarted'),
        @('P09Execution','NotAuthorized'),@('HumanLearningReview','Pending'),@('ProductionCertification','NotGranted'),@('AnalyticsMeasurement','ExplicitClientEventsOnly'),
        @('MailVerification','DevelopmentMailpitOnly'),@('ProductionMail','NotVerified'),@('ExternalEmailGuarantee','NotExactlyOnce'),@('ReportRetentionPolicy','SeparateDecisionPending'))) {
        Expect-P08Closure $receipt $pair[0] $pair[1]
    }
    foreach ($name in @('UserScalarReview','UserPostmanReview','EducationalWalkthrough')) { Expect-P08Closure $receipt $name 'Deferred' }
} else {
    Expect-P08Closure $handoff 'Status' 'Draft'
    Expect-P08Closure $state 'MergeStatus' 'Pending' '- '
    Expect-P08Closure $state 'PostMergeVerification' 'Pending' '- '
}
Require-P08Closure ($AllowAuthorizedP09 -or -not (Test-Path (Join-Path $Root 'planning/phase-09'))) 'P09 execution remains unauthorized.'
Write-Output "PASS: captured D034 technical acceptance and P08 closure; post-merge handoff gate=$gate; personal/teaching Deferred and human Learning Pending; separately authorized P09=$AllowAuthorizedP09."
