param([string]$Root = (Split-Path $PSScriptRoot -Parent), [string]$StatePath = 'docs/CURRENT_STATE.md', [switch]$AllowAuthorizedP09)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
function Read-P08($path) { Get-Content -LiteralPath (Join-Path $Root $path) -Raw }
function Require-P08([bool]$condition, $message) { if (-not $condition) { throw $message } }
function Field-P08($text, $name, $prefix = '') {
    $matches = [regex]::Matches($text, '(?m)^' + [regex]::Escape($prefix + $name) + ': ([^\r\n]+)\r?$')
    Require-P08 ($matches.Count -eq 1) "P08 requires exactly one $name"
    $matches[0].Groups[1].Value
}
$state = Read-P08 $StatePath
if ($AllowAuthorizedP09) { & (Join-Path $PSScriptRoot 'verify-p09-predecessor.ps1') -Root $Root }
$accepted = $state -match '(?m)^- AcceptanceDecision: D034\r?$'
$approval = if ($accepted) { 'Approved' } else { 'Pending' }
$handoffStatus = if ($accepted) { Field-P08 $state 'P09Handoff' '- ' } else { 'Draft' }
Require-P08 ($handoffStatus -in @('Draft','Ready')) 'Invalid P09 handoff.'
$decision = [regex]::Match((Read-P08 'docs/DECISIONS.md'), '(?ms)^## D033 .*?(?=^## |\z)').Value
foreach ($field in @('Status: Approved','AuthorizedPhase: P08','ExecutionMode: Phase','PhaseUserApproval: Pending','MergeAuthorization: NotAuthorized','P09Execution: NotAuthorized','BaseMain: 3ee2bae2b692c76afd72d7f9622c6a0ec3e6ce22')) {
    Require-P08 ($decision -match ('(?m)^' + [regex]::Escape($field) + '\r?$')) "Missing D033 permission: $field"
}
$predecessor = Read-P08 'planning/phase-08/predecessor/P07-merge-verification.json' | ConvertFrom-Json
$main = '3ee2bae2b692c76afd72d7f9622c6a0ec3e6ce22'
Require-P08 ($predecessor.acceptance -eq 'D032' -and $predecessor.mergeSha -eq $main -and $predecessor.postMergeVerification -eq 'Passed' -and $predecessor.p08Handoff -eq 'Ready') 'P08 requires the actual accepted P07 merge gate.'
Require-P08 ($predecessor.pr.number -eq 15 -and $predecessor.pr.state -eq 'closed' -and $predecessor.pr.merged -and $predecessor.pr.mergeCommitSha -eq $main -and $predecessor.featureBranchRetained -and $predecessor.mainUpdate.treeMatch -and $predecessor.protectedArtifactsUnchanged) 'P07 squash/main/retained-branch receipt mismatch.'
foreach ($entry in @(@{ CI=$predecessor.closureCi; Head=$predecessor.closureHead; Event='pull_request' }, @{ CI=$predecessor.ci; Head=$main; Event='push' })) {
    $ci = $entry.CI
    Require-P08 ($ci.headSha -eq $entry.Head -and $ci.event -eq $entry.Event -and $ci.status -eq 'completed' -and $ci.conclusion -eq 'success' -and $ci.jobs.Count -eq 3) 'P07 requires exact-head successful closure and main CI.'
    foreach ($job in $ci.jobs) {
        Require-P08 ($job.status -eq 'completed' -and $job.conclusion -eq 'success' -and @($job.steps | Where-Object { $_.status -ne 'completed' -or $_.conclusion -ne 'success' }).Count -eq 0) 'P07 receipt contains an incomplete or skipped job.'
    }
}
Require-P08 ($predecessor.tests.passed -eq 1001 -and $predecessor.tests.architecture -eq 55 -and $predecessor.tests.unit -eq 343 -and $predecessor.tests.integration -eq 603 -and $predecessor.tests.failed -eq 0 -and $predecessor.tests.skipped -eq 0 -and $predecessor.tests.fixtureFailures -eq 0) 'P07 full 1001-test evidence is required.'
Require-P08 ($predecessor.audit.projectsAudited -eq 7 -and $predecessor.audit.directAndTransitive -and $predecessor.audit.freshForcedLockedRestore -and $predecessor.audit.sourceFailureRejected -and $predecessor.audit.moderateHighCritical -eq 0 -and $predecessor.audit.low -eq 0) 'P07 patched baseline audit is incomplete.'
foreach ($name in @('LockedRestore','Audit','AuditGateFixtures','ReleaseBuild','Tests','Format','Roadmap','GitRules','DiffCheck','Docker','DockerRuntime','DockerStorage')) {
    $checks = @($predecessor.checks | Where-Object name -eq $name)
    Require-P08 ($checks.Count -eq 1 -and $checks[0].status -eq 'Passed' -and $checks[0].exitCode -eq 0 -and $checks[0].command) "Missing actual P07 check: $name"
}
foreach ($pair in @(@('Phase','P08'),@('ExecutionMode','Phase'),@('ExecutionAuthorization','D033'),@('BaseMain',$main),@('UserApproval',$approval),@('ReviewStatus',$approval),@('V4',$approval),@('P09Status','NotStarted'),@('P09Handoff',$handoffStatus))) {
    Require-P08 ((Field-P08 $state $pair[0] '- ') -eq $pair[1]) ('Invalid P08 state: ' + $pair[0])
}
$step = Field-P08 $state 'Step' '- '
$status = Field-P08 $state 'Status' '- '
Require-P08 ($step -match '^P08-S0[1-9]$' -and ($status -in @('InProgress','InReview') -or ($accepted -and $status -eq 'Done'))) 'P08 cannot close or start an unauthorized step.'
$number = [int]$step.Substring(5)
Require-P08 ((Field-P08 $state 'ActiveStepFile' '- ') -eq ('planning/phase-08/steps/S{0:d2}.md' -f $number)) 'P08 active file mismatch.'
for ($index=1; $index -le 9; $index++) {
    $path = 'planning/phase-08/steps/S{0:d2}.md' -f $index
    if ($index -gt $number) { Require-P08 (-not (Test-Path (Join-Path $Root $path))) 'Future P08 step started before its predecessor gate.'; continue }
    $record = Read-P08 $path
    foreach ($pair in @(@('Phase','P08'),@('Authorization','D033'),@('ExecutionMode','Phase'),@('UserApproval',$approval),@('ReviewStatus',$approval),@('V4',$approval))) {
        Require-P08 ((Field-P08 $record $pair[0]) -eq $pair[1]) "P08 step $index review/authorization mismatch."
    }
    if ($index -lt $number -or (Field-P08 $record 'ExecutionStatus') -eq 'Verified') {
        Require-P08 ((Field-P08 $record 'ExecutionStatus') -eq 'Verified' -and (Field-P08 $record 'VerificationStatus') -eq 'Passed') 'Prior P08 step must be technically verified.'
        $ci = Read-P08 ('planning/phase-08/evidence/S{0:d2}-ci.json' -f $index) | ConvertFrom-Json
        Require-P08 ($ci.headSha -match '^[a-f0-9]{40}$' -and $ci.headSha -eq (Field-P08 $record 'SourceHead') -and $ci.status -eq 'completed' -and $ci.conclusion -eq 'success' -and $ci.jobs.Count -gt 0 -and $ci.testLines.Count -eq 3) 'P08 step requires actual-head CI and all three test summaries.'
        foreach ($job in $ci.jobs) {
            Require-P08 ($job.status -eq 'completed' -and $job.conclusion -eq 'success' -and @($job.steps | Where-Object { $_.status -ne 'completed' -or $_.conclusion -ne 'success' }).Count -eq 0) 'P08 step CI contains an incomplete or skipped job.'
        }
        foreach ($line in $ci.testLines) {
            $summary = [regex]::Match($line, 'Failed:\s*(\d+), Passed:\s*(\d+), Skipped:\s*(\d+), Total:\s*(\d+)')
            Require-P08 ($summary.Success -and [int]$summary.Groups[1].Value -eq 0 -and [int]$summary.Groups[2].Value -gt 0 -and [int]$summary.Groups[3].Value -eq 0 -and $summary.Groups[2].Value -eq $summary.Groups[4].Value) 'No-match, failed, or skipped tests cannot prove a P08 step.'
        }
    }
}
if ($status -eq 'InReview' -or $accepted) {
    Require-P08 ($number -eq 9 -and (Field-P08 (Read-P08 'planning/phase-08/steps/S09.md') 'ExecutionStatus') -eq 'Verified') 'P08 review requires all nine verified steps.'
    $delivery = Read-P08 'planning/phase-08/verification.json' | ConvertFrom-Json
    Require-P08 ($delivery.phase -eq 'P08' -and $delivery.authorization -eq 'D033' -and $delivery.baseMain -eq $main -and
        $delivery.userApproval -eq 'Pending' -and $delivery.reviewStatus -eq 'Pending' -and $delivery.v4 -eq 'Pending' -and
        $delivery.p09Status -eq 'NotStarted' -and $delivery.p09Handoff -eq 'Draft' -and
        $delivery.personalTrial -eq 'Deferred' -and $delivery.educationalWalkthrough -eq 'Deferred' -and $delivery.humanLearningReview -eq 'Pending') 'P08 delivery identity/approval mismatch.'
    foreach ($pair in @(@('ExecutionStatus','Verified'),@('VerificationStatus','Passed'),@('P08Status',$status))) {
        Require-P08 ((Field-P08 $state $pair[0] '- ') -eq $pair[1]) 'P08 review requires verified current state.'
    }
    Require-P08 ($delivery.deliverySourceHead -match '^[a-f0-9]{40}$' -and $delivery.fullCi.headSha -eq $delivery.deliverySourceHead -and
        $delivery.fullCi.event -eq 'pull_request' -and $delivery.fullCi.status -eq 'completed' -and $delivery.fullCi.conclusion -eq 'success' -and
        $delivery.fullCi.jobs.Count -eq 3 -and $delivery.fullCi.testLines.Count -eq 3) 'P08 requires complete exact-source PR CI and full test summaries.'
    foreach ($job in $delivery.fullCi.jobs) {
        Require-P08 ($job.status -eq 'completed' -and $job.conclusion -eq 'success' -and @($job.steps | Where-Object { $_.status -ne 'completed' -or $_.conclusion -ne 'success' }).Count -eq 0) 'P08 full CI contains failed, incomplete or skipped work.'
    }
    $counts = @{}
    foreach ($line in $delivery.fullCi.testLines) {
        $summary = [regex]::Match($line, 'Failed:\s*(\d+), Passed:\s*(\d+), Skipped:\s*(\d+), Total:\s*(\d+)')
        Require-P08 ($summary.Success -and [int]$summary.Groups[1].Value -eq 0 -and [int]$summary.Groups[2].Value -gt 0 -and [int]$summary.Groups[3].Value -eq 0 -and $summary.Groups[2].Value -eq $summary.Groups[4].Value) 'P08 full solution has failures/skips/no matching tests.'
        foreach ($kind in @('Architecture','Unit','Integration')) {
            if ($line -match ('HawalekNow\.' + $kind + 'Tests\.dll')) {
                Require-P08 (-not $counts.ContainsKey($kind)) 'Duplicate full solution project summary.'
                $counts[$kind] = [int]$summary.Groups[2].Value
            }
        }
    }
    Require-P08 ($counts.Count -eq 3 -and $counts.Architecture -ge 55 -and $counts.Unit -ge 343 -and $counts.Integration -ge 603 -and
        $delivery.tests.architecture -eq $counts.Architecture -and $delivery.tests.unit -eq $counts.Unit -and $delivery.tests.integration -eq $counts.Integration -and
        $delivery.tests.passed -eq ($counts.Architecture + $counts.Unit + $counts.Integration) -and $delivery.tests.failed -eq 0 -and $delivery.tests.skipped -eq 0 -and
        $delivery.tests.fixtureFailures -eq 0 -and $delivery.tests.command -eq 'dotnet test backend/HawalekNow.slnx --configuration Release --no-build --no-restore') 'P08 requires unfiltered full-solution counts bound to the actual summaries.'
    Require-P08 ($delivery.audit.sourceHead -eq $delivery.deliverySourceHead -and $delivery.audit.projectsAudited -eq 7 -and
        $delivery.audit.freshForcedLockedRestore -and $delivery.audit.directAndTransitive -and $delivery.audit.sourceAvailable -and $delivery.audit.sourceFailureRejected -and
        $delivery.audit.moderateHighCritical -eq 0 -and $delivery.audit.low -eq 0 -and $delivery.audit.sdk -eq '10.0.405' -and $delivery.audit.runtime -eq '10.0.16' -and
        $delivery.audit.aspNetRuntime -eq '10.0.16' -and -not $delivery.globalHostRemediated) 'P08 patched isolated audit evidence is incomplete.'
    Require-P08 ($delivery.docker.sourceHead -eq $delivery.deliverySourceHead -and $delivery.docker.images -eq 'Passed' -and
        $delivery.docker.runtime -eq 'Passed' -and $delivery.docker.storage -eq 'Passed' -and $delivery.docker.nonRoot -and $delivery.docker.restartPersistence -and
        $delivery.docker.unrelatedUserDenied -and -not $delivery.applicationDatabaseMigrated) 'P08 Docker/runtime/storage evidence or database isolation is incomplete.'
    Require-P08 ($delivery.preservation.sourceHead -eq $delivery.deliverySourceHead -and $delivery.preservation.criticalSourceUnchanged -and
        $delivery.preservation.wordSeedLicenseFilesUnchanged -and -not $delivery.preservation.scheduleStaged -and $delivery.preservation.scheduleStatus -eq '?? docs/TARGET_SCHEDULE.md') 'P08 protected artifacts/schedule preservation evidence is incomplete.'
    foreach ($name in @('LockedRestore','Audit','AuditGateFixtures','ReleaseBuild','FullSolutionTests','Architecture','Format','Roadmap','GitRules','PhaseGateFixtures','PostmanP08','DiffCheck','Docker','DockerRuntime','DockerStorage')) {
        $checks = @($delivery.checks | Where-Object name -eq $name)
        Require-P08 ($checks.Count -eq 1 -and $checks[0].status -eq 'Passed' -and $checks[0].exitCode -eq 0 -and $checks[0].command -and
            $checks[0].sourceHead -eq $delivery.deliverySourceHead -and $checks[0].evidence) "Missing source-bound P08 check: $name"
    }
    Require-P08 ($delivery.pr.count -eq 1 -and $delivery.pr.number -gt 0 -and $delivery.pr.head -eq $delivery.deliverySourceHead -and $delivery.pr.state -eq 'open' -and
        $delivery.pr.draft -and -not $delivery.pr.merged -and $delivery.pr.base -eq 'main') 'P08 delivery requires one actual open Draft PR snapshot.'
    foreach ($path in @('planning/phase-08/PHASE_REVIEW.md','planning/phase-08/DELIVERY_REPORT.md','planning/phase-08/FILES.md')) {
        Require-P08 (Test-Path (Join-Path $Root $path)) "Missing P08 delivery document: $path"
    }
    $review = Read-P08 'planning/phase-08/PHASE_REVIEW.md'
    foreach ($pair in @(@('Status',$status),@('ExecutionStatus','Verified'),@('VerificationStatus','Passed'),@('Authorization','D033'),@('UserApproval',$approval),@('ReviewStatus',$approval),@('V4',$approval),@('P09Handoff',$handoffStatus),@('P09Status','NotStarted'))) {
        Require-P08 ((Field-P08 $review $pair[0]) -eq $pair[1]) 'P08 review document cannot approve, close or start P09.'
    }
    $handoff = Read-P08 'planning/phase-08/handoffs/S09-to-P09.md'
    foreach ($pair in @(@('Status',$handoffStatus),@('P09Status','NotStarted'),@('P09Authorization','NotAuthorized'),@('UserApproval',$approval),@('ReviewStatus',$approval),@('V4',$approval))) {
        Require-P08 ((Field-P08 $handoff $pair[0]) -eq $pair[1]) 'P08 cannot authorize or approve its P09 handoff.'
    }
}
if ($accepted) { & (Join-Path $PSScriptRoot 'verify-p08-closure.ps1') -Root $Root -StatePath $StatePath -AllowAuthorizedP09:$AllowAuthorizedP09 }
Require-P08 ($AllowAuthorizedP09 -or -not (Test-Path (Join-Path $Root 'planning/phase-09'))) 'P09 implementation remains unauthorized.'
Write-Output "PASS: captured D033 P08 $step $status; P07 captured actual merge/main CI/1001-test/audit gate; prior steps verified; UserApproval/ReviewStatus/V4 $approval; historical P09 $handoffStatus/NotStarted. Recorded evidence only."
