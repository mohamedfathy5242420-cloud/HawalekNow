param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
if ((Get-Content (Join-Path $Root 'docs/CURRENT_STATE.md') -Raw) -notmatch '(?m)^- (AcceptanceDecision: D032|Phase: P0[89])\r?$') { return }
$fixture = Join-Path $Root ('tmp/p07-closure-gates-' + [guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($fixture) | Out-Null
$paths = @('docs/CURRENT_STATE.md','docs/DECISIONS.md') + @(Get-ChildItem (Join-Path $Root 'planning/phase-07') -Recurse -File | ForEach-Object { [IO.Path]::GetRelativePath($Root,$_.FullName) })
foreach ($path in $paths) {
    $target = Join-Path $fixture $path
    [IO.Directory]::CreateDirectory((Split-Path $target -Parent)) | Out-Null
    Copy-Item -LiteralPath (Join-Path $Root $path) -Destination $target
}
if ((Get-Content (Join-Path $Root 'docs/CURRENT_STATE.md') -Raw) -match '(?m)^- Phase: P0[89]\r?$') {
    Copy-Item -LiteralPath (Join-Path $Root 'planning/phase-08/predecessor/P07-closure-state.txt') -Destination (Join-Path $fixture 'docs/CURRENT_STATE.md') -Force
}
function Check-P07Closure { & (Join-Path $PSScriptRoot 'verify-p07.ps1') -Root $fixture | Out-Null }
function Write-P07Closure($path,$value) { [IO.File]::WriteAllText((Join-Path $fixture $path),$value,[Text.UTF8Encoding]::new($false)) }
$script:closureRejections = 0
function Reject-P07Closure($name,$path,[scriptblock]$change) {
    $original = [IO.File]::ReadAllText((Join-Path $fixture $path))
    try {
        $modified = & $change $original
        if ($modified -eq $original) { throw "P07 closure mutation did not apply: $name" }
        Write-P07Closure $path $modified
        $rejected = $false
        try { Check-P07Closure } catch { $rejected = $true }
        if (-not $rejected) { throw "Invalid P07 closure accepted: $name" }
        $script:closureRejections++
    } finally { Write-P07Closure $path $original }
}
Check-P07Closure
$statePath = 'docs/CURRENT_STATE.md'
$handoffPath = 'planning/phase-07/handoffs/S06-to-P08.md'
$recordPath = 'planning/phase-07/closure-verification.json'
$actualState = [IO.File]::ReadAllText((Join-Path $fixture $statePath))
$actualHandoff = [IO.File]::ReadAllText((Join-Path $fixture $handoffPath))
# Replay pre-merge claims even when the repository has its actual merge receipt.
Write-P07Closure $statePath ($actualState.Replace('- P08Handoff: Ready','- P08Handoff: Draft').Replace('- MergeStatus: Merged','- MergeStatus: Pending').Replace('- PostMergeVerification: Passed','- PostMergeVerification: Pending'))
Write-P07Closure $handoffPath ($actualHandoff.Replace('Status: Ready','Status: Draft').Replace('TransitionGate: Passed','TransitionGate: Pending'))
Check-P07Closure
Reject-P07Closure 'D032 absent' 'docs/DECISIONS.md' { param($t) $t.Replace('## D032 ','## D099 ') }
Reject-P07Closure 'wrong reviewed head' $statePath { param($t) $t.Replace('5e3adfb3203368379a61f22e9f6c10629fddc329',('1'*40)) }
Reject-P07Closure 'CI alone is not acceptance' $statePath { param($t) $t.Replace('- AcceptanceBasis: ExplicitTechnicalEvidence','- AcceptanceBasis: CIOnly') }
foreach ($field in @('UserApproval','ReviewStatus','V4')) {
    $script:fieldName = $field
    Reject-P07Closure "$field Pending" $statePath { param($t) $t.Replace('- '+$script:fieldName+': Approved','- '+$script:fieldName+': Pending') }
}
foreach ($field in @('UserScalarReview','UserPostmanReview','EducationalWalkthrough')) {
    $script:fieldName = $field
    Reject-P07Closure "$field invented" $statePath { param($t) $t.Replace('- '+$script:fieldName+': Deferred','- '+$script:fieldName+': Passed') }
}
Reject-P07Closure 'Learning invented' $statePath { param($t) $t.Replace('- HumanLearningReview: Pending','- HumanLearningReview: Passed') }
Reject-P07Closure 'merge not authorized' 'docs/DECISIONS.md' { param($t) [regex]::Replace($t,'(?ms)(^## D032 .*?MergeAuthorization:) Approved','$1 NotAuthorized') }
Reject-P07Closure 'P08 started' $statePath { param($t) $t.Replace('- P08Status: NotStarted','- P08Status: InProgress') }
Reject-P07Closure 'P08 authorized' $handoffPath { param($t) $t.Replace('P08Authorization: NotAuthorized','P08Authorization: Approved') }
Reject-P07Closure 'production mail invented' 'planning/phase-07/CLOSURE.md' { param($t) $t.Replace('ProductionMail: NotVerified','ProductionMail: Passed') }
Reject-P07Closure 'exactly once invented' 'planning/phase-07/CLOSURE.md' { param($t) $t.Replace('ExternalEmailGuarantee: NotExactlyOnce','ExternalEmailGuarantee: ExactlyOnce') }
Reject-P07Closure 'retention decision invented' 'planning/phase-07/CLOSURE.md' { param($t) $t.Replace('ReportRetentionPolicy: SeparateDecisionPending','ReportRetentionPolicy: Approved') }
Reject-P07Closure 'production certification invented' 'planning/phase-07/CLOSURE.md' { param($t) $t.Replace('ProductionCertification: NotGranted','ProductionCertification: Granted') }
Reject-P07Closure 'premature merge record' $recordPath { param($t) $r=$t|ConvertFrom-Json;$r.mergeStatus='Merged';$r|ConvertTo-Json -Depth 40 }
Reject-P07Closure 'premature postmerge record' $recordPath { param($t) $r=$t|ConvertFrom-Json;$r.postMergeVerification='Passed';$r|ConvertTo-Json -Depth 40 }
Reject-P07Closure 'reviewed CI wrong head' $recordPath { param($t) $r=$t|ConvertFrom-Json;$r.reviewedHeadCi.headSha=('1'*40);$r|ConvertTo-Json -Depth 40 }
$beforeReady = Get-Content (Join-Path $fixture $statePath) -Raw
$mergePath = Join-Path $fixture 'planning/phase-07/merge-verification.json'
$receiptPath = Join-Path $fixture 'planning/phase-07/MERGE_RECEIPT.md'
$savedMerge = if (Test-Path $mergePath) { [IO.File]::ReadAllText($mergePath) } else { '{}' }
$savedReceipt = if (Test-Path $receiptPath) { [IO.File]::ReadAllText($receiptPath) } else { '# Fixture-only missing merge receipt' }
try {
    Write-P07Closure $statePath ($beforeReady.Replace('- P08Handoff: Draft','- P08Handoff: Ready').Replace('- MergeStatus: Pending','- MergeStatus: Merged').Replace('- PostMergeVerification: Pending','- PostMergeVerification: Passed'))
    Write-P07Closure 'planning/phase-07/merge-verification.json' '{}'
    Write-P07Closure 'planning/phase-07/MERGE_RECEIPT.md' '# Fixture-only invalid receipt'
    Reject-P07Closure 'Ready without actual postmerge proof' $handoffPath { param($t) $t.Replace('Status: Draft','Status: Ready').Replace('TransitionGate: Pending','TransitionGate: Passed') }
} finally {
    Write-P07Closure $statePath $beforeReady
    Write-P07Closure 'planning/phase-07/merge-verification.json' $savedMerge
    Write-P07Closure 'planning/phase-07/MERGE_RECEIPT.md' $savedReceipt
}
if ($actualState -match '(?m)^- Status: Done\r?$') {
    Reject-P07Closure 'fresh closure not verified' $recordPath { param($t) $r=$t|ConvertFrom-Json;$r.closureStatus='InProgress';$r|ConvertTo-Json -Depth 40 }
    foreach ($name in @('LockedRestore','Audit','AuditGateFixtures','Tests','Format','Docker','RejectionGates')) {
        $script:checkName = $name
        Reject-P07Closure "missing $name" $recordPath { param($t) $r=$t|ConvertFrom-Json;($r.checks|Where-Object name -eq $script:checkName).status='Pending';$r|ConvertTo-Json -Depth 40 }
    }
    Reject-P07Closure 'test exit1' $recordPath { param($t) $r=$t|ConvertFrom-Json;($r.checks|Where-Object name -eq 'Tests').exitCode=1;$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'filtered tests' $recordPath { param($t) $r=$t|ConvertFrom-Json;($r.checks|Where-Object name -eq 'Tests').command+=' --filter Favorite';$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'skipped tests' $recordPath { param($t) $r=$t|ConvertFrom-Json;$r.tests.skipped=1;$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'fixture failures' $recordPath { param($t) $r=$t|ConvertFrom-Json;$r.tests.fixtureFailures=1;$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'audit source unavailable' $recordPath { param($t) $r=$t|ConvertFrom-Json;$r.audit.sourceFailureRejected=$false;$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'audit findings' $recordPath { param($t) $r=$t|ConvertFrom-Json;$r.audit.moderateHighCritical=1;$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'audit incomplete' $recordPath { param($t) $r=$t|ConvertFrom-Json;$r.audit.projectsAudited=6;$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'old restore reused' $recordPath { param($t) $r=$t|ConvertFrom-Json;$r.audit.freshForcedLockedRestore=$false;$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'failed fresh CI' $recordPath { param($t) $r=$t|ConvertFrom-Json;$r.ci.conclusion='failure';$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'old delivery CI reused' $recordPath { param($t) $r=$t|ConvertFrom-Json;$r.ci.id=$r.reviewedHeadCi.id;$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'old runtime' $recordPath { param($t) $r=$t|ConvertFrom-Json;$r.docker.runtime.shared=@('Microsoft.NETCore.App 10.0.12','Microsoft.AspNetCore.App 10.0.12');$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'Docker different tree' $recordPath { param($t) $r=$t|ConvertFrom-Json;$r.dockerBinding.treeMatch=$false;$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'storage permission failure' $recordPath { param($t) $r=$t|ConvertFrom-Json;$r.storage.permissions='Failed';$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'volume not retained' $recordPath { param($t) $r=$t|ConvertFrom-Json;$r.storage.volumePreserved=$false;$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'step remains InReview' 'planning/phase-07/steps/S01.md' { param($t) $t.Replace('Status: Done','Status: InReview') }
    # Synthetic merged receipt lives only in this owned fixture. It exercises the
    # post-merge branch without publishing or borrowing future production facts.
    $closure = Get-Content (Join-Path $fixture $recordPath) -Raw | ConvertFrom-Json
    $mergeHead = 'b'*40
    $closureHead = 'c'*40
    $m = $closure | ConvertTo-Json -Depth 40 | ConvertFrom-Json
    $m | Add-Member mergeSha $mergeHead
    $m | Add-Member closureHead $closureHead
    $m | Add-Member mergeMethod 'squash'
    $m | Add-Member featureBranchRetained $true
    $m | Add-Member protectedArtifactsUnchanged $true
    $m | Add-Member mainUpdate @{treeMatch=$true}
    $m | Add-Member pr @{number=15;state='closed';merged=$true;mergeCommitSha=$mergeHead}
    $m | Add-Member closureCi ($closure.ci|ConvertTo-Json -Depth 40|ConvertFrom-Json)
    $m.closureCi.headSha=$closureHead
    $m.closureCi.event='pull_request'
    $m.ci.headSha=$mergeHead
    $m.ci.event='push'
    $m.postMergeVerification='Passed'
    $m.docker.sourceHead=$mergeHead
    $m.storage.sourceHead=$mergeHead
    $m.dockerBinding.workflowHead=$mergeHead
    $m.dockerBinding.checkoutHead=$mergeHead
    Write-P07Closure 'planning/phase-07/merge-verification.json' ($m|ConvertTo-Json -Depth 40)
    Write-P07Closure 'planning/phase-07/MERGE_RECEIPT.md' "# Synthetic fixture only`nAcceptanceDecision: D032`nClosureHead: $closureHead`nMergeSha: $mergeHead`nPostMergeVerification: Passed`nP08Handoff: Ready`nUserScalarReview: Deferred`nUserPostmanReview: Deferred`nEducationalWalkthrough: Deferred`nHumanLearningReview: Pending`nMailVerification: DevelopmentMailpitOnly`nProductionMail: NotVerified`nExternalEmailGuarantee: NotExactlyOnce`nReportRetentionPolicy: SeparateDecisionPending`nProductionCertification: NotGranted`n"
    $before = Get-Content (Join-Path $fixture $statePath) -Raw
    Write-P07Closure $statePath ($before.Replace('- P08Handoff: Draft','- P08Handoff: Ready').Replace('- MergeStatus: Pending','- MergeStatus: Merged').Replace('- PostMergeVerification: Pending','- PostMergeVerification: Passed'))
    $beforeHandoff = Get-Content (Join-Path $fixture $handoffPath) -Raw
    Write-P07Closure $handoffPath ($beforeHandoff.Replace('Status: Draft','Status: Ready').Replace('TransitionGate: Pending','TransitionGate: Passed'))
    Check-P07Closure
    foreach ($field in @('merged','mergeCommitSha')) {
        $script:prField=$field
        Reject-P07Closure "invalid merged PR $field" 'planning/phase-07/merge-verification.json' { param($t) $r=$t|ConvertFrom-Json;$r.pr.($script:prField)=if($script:prField -eq 'merged'){$false}else{'a'*40};$r|ConvertTo-Json -Depth 40 }
    }
    Reject-P07Closure 'main CI wrong SHA' 'planning/phase-07/merge-verification.json' { param($t) $r=$t|ConvertFrom-Json;$r.ci.headSha=('a'*40);$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'main CI failed' 'planning/phase-07/merge-verification.json' { param($t) $r=$t|ConvertFrom-Json;$r.ci.conclusion='failure';$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'branch deleted' 'planning/phase-07/merge-verification.json' { param($t) $r=$t|ConvertFrom-Json;$r.featureBranchRetained=$false;$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'main tree differs' 'planning/phase-07/merge-verification.json' { param($t) $r=$t|ConvertFrom-Json;$r.mainUpdate.treeMatch=$false;$r|ConvertTo-Json -Depth 40 }
    Reject-P07Closure 'postmerge storage failed' 'planning/phase-07/merge-verification.json' { param($t) $r=$t|ConvertFrom-Json;$r.storage.restart='Failed';$r|ConvertTo-Json -Depth 40 }
}
[IO.Directory]::CreateDirectory((Join-Path $fixture 'planning/phase-08')) | Out-Null
$rejected=$false
try { Check-P07Closure } catch { $rejected=$true }
if(-not $rejected){throw 'P08 execution incorrectly authorized'}
$script:closureRejections++
$scope = if ($actualState -match '(?m)^- Status: Done\r?$') { 'actual acceptance/closure and synthetic post-merge states' } else { 'actual acceptance; Done/post-merge positive states not yet exercised' }
Write-Output "PASS: D032 $scope checked; $script:closureRejections invalid approval/audit/head/runtime/storage/merge/P08 claims rejected. Original39 review cases stay separate; synthetic facts remain isolated."
