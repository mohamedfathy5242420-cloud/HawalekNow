param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
$sourceState = Get-Content (Join-Path $Root 'docs/CURRENT_STATE.md') -Raw
if ($sourceState -match '(?m)^- Phase: P09\r?$') { $sourceState = Get-Content (Join-Path $Root 'docs/P08_CLOSED_STATE.md') -Raw }
if ($sourceState -notmatch '(?m)^- AcceptanceDecision: D034\r?$') { return }
$fixture = Join-Path $Root ('tmp/p08-closure-gates-' + [guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($fixture) | Out-Null
$paths = @('docs/CURRENT_STATE.md','docs/DECISIONS.md') + @(Get-ChildItem (Join-Path $Root 'planning/phase-08') -Recurse -File | ForEach-Object { [IO.Path]::GetRelativePath($Root,$_.FullName) })
foreach ($path in $paths) {
    $target = Join-Path $fixture $path
    [IO.Directory]::CreateDirectory((Split-Path $target -Parent)) | Out-Null
    Copy-Item -LiteralPath (Join-Path $Root $path) -Destination $target
}
[IO.File]::WriteAllText((Join-Path $fixture 'docs/CURRENT_STATE.md'), $sourceState)
function Check-P08ClosureFixture { & (Join-Path $PSScriptRoot 'verify-p08.ps1') -Root $fixture | Out-Null }
function Write-P08ClosureFixture($path,$text) { [IO.File]::WriteAllText((Join-Path $fixture $path),$text,[Text.UTF8Encoding]::new($false)) }
function Set-P08ClosureFixtureField($text,$name,$value,$prefix='') { [regex]::Replace($text,'(?m)^'+[regex]::Escape($prefix+$name)+': [^\r\n]+',$prefix+$name+': '+$value) }
$script:p08ClosureRejections = 0
function Reject-P08Closure($name,$path,[scriptblock]$change) {
    $original = [IO.File]::ReadAllText((Join-Path $fixture $path))
    try {
        $modified = & $change $original
        if ($modified -eq $original) { throw "P08 closure mutation did not apply: $name" }
        Write-P08ClosureFixture $path $modified
        $rejected = $false
        try { Check-P08ClosureFixture } catch { $rejected = $true }
        if (-not $rejected) { throw "Invalid P08 closure accepted: $name" }
        $script:p08ClosureRejections++
    } finally { Write-P08ClosureFixture $path $original }
}
$statePath = 'docs/CURRENT_STATE.md'
$handoffPath = 'planning/phase-08/handoffs/S09-to-P09.md'
$recordPath = 'planning/phase-08/closure-verification.json'
Check-P08ClosureFixture
# Always exercise pre-merge claims independently of any actual later receipt.
$state = Get-Content (Join-Path $fixture $statePath) -Raw
foreach ($pair in @(@('P09Handoff','Draft'),@('MergeStatus','Pending'),@('PostMergeVerification','Pending'))) { $state = Set-P08ClosureFixtureField $state $pair[0] $pair[1] '- ' }
Write-P08ClosureFixture $statePath $state
$handoff = Get-Content (Join-Path $fixture $handoffPath) -Raw
$handoff = Set-P08ClosureFixtureField $handoff 'Status' 'Draft'
Write-P08ClosureFixture $handoffPath (Set-P08ClosureFixtureField $handoff 'TransitionGate' 'Pending')
$reviewPath = 'planning/phase-08/PHASE_REVIEW.md'
Write-P08ClosureFixture $reviewPath (Set-P08ClosureFixtureField (Get-Content (Join-Path $fixture $reviewPath) -Raw) 'P09Handoff' 'Draft')
Check-P08ClosureFixture
Reject-P08Closure 'D034 absent' 'docs/DECISIONS.md' { param($t)
    $t.Replace('## D034 ','## D099 ') }
Reject-P08Closure 'wrong reviewed head' $statePath { param($t)
    $t.Replace('efe261bbff0d063aaff51843ed19e97fe2d1ebfe',('1'*40)) }
Reject-P08Closure 'CI is not human acceptance' $statePath { param($t)
    $t.Replace('- AcceptanceBasis: ExplicitTechnicalEvidence','- AcceptanceBasis: CIOnly') }
foreach ($name in @('UserApproval','ReviewStatus','V4')) {
    $script:p08Field = $name
    Reject-P08Closure "$name pending" $statePath { param($t)
        $t.Replace('- '+$script:p08Field+': Approved','- '+$script:p08Field+': Pending') }
}
foreach ($name in @('UserScalarReview','UserPostmanReview','EducationalWalkthrough')) {
    $script:p08Field = $name
    Reject-P08Closure "$name invented" $statePath { param($t)
        $t.Replace('- '+$script:p08Field+': Deferred','- '+$script:p08Field+': Passed') }
}
Reject-P08Closure 'Learning invented' $statePath { param($t)
    $t.Replace('- HumanLearningReview: Pending','- HumanLearningReview: Passed') }
Reject-P08Closure 'merge not authorized' 'docs/DECISIONS.md' { param($t) [regex]::Replace($t,'(?ms)(^## D034 .*?MergeAuthorization:) Approved','$1 NotAuthorized') }
Reject-P08Closure 'P09 started' $statePath { param($t)
    $t.Replace('- P09Status: NotStarted','- P09Status: InProgress') }
Reject-P08Closure 'P09 authorized' $handoffPath { param($t)
    $t.Replace('P09Authorization: NotAuthorized','P09Authorization: Approved') }
foreach ($pair in @(@('ProductionCertification: NotGranted','ProductionCertification: Granted'),@('AnalyticsMeasurement: ExplicitClientEventsOnly','AnalyticsMeasurement: AutomaticGet'),
    @('MailVerification: DevelopmentMailpitOnly','MailVerification: Production'),@('ProductionMail: NotVerified','ProductionMail: Passed'),
    @('ExternalEmailGuarantee: NotExactlyOnce','ExternalEmailGuarantee: ExactlyOnce'),@('ReportRetentionPolicy: SeparateDecisionPending','ReportRetentionPolicy: Approved'))) {
    $script:p08From=$pair[0]
    $script:p08To=$pair[1]
    Reject-P08Closure $pair[0] 'planning/phase-08/CLOSURE.md' { param($t)
        $t.Replace($script:p08From,$script:p08To) }
}
Reject-P08Closure 'premature merge snapshot' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.mergeStatus='Merged'
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'premature post-merge snapshot' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.postMergeVerification='Passed'
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'premature Ready snapshot' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.p09Handoff='Ready'
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'premature merge document' 'planning/phase-08/CLOSURE.md' { param($t)
    $t.Replace('MergeStatus: Pending','MergeStatus: Merged') }
Reject-P08Closure 'closure unverified' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.closureStatus='InProgress'
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'wrong fresh CI head' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.ci.headSha=('1'*40)
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'delivery CI reused' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.ci.id=$r.reviewedHeadCi.id
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'wrong fresh CI event' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.ci.event='pull_request'
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'failed CI' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.ci.conclusion='failure'
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'missing CI job' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.ci.jobs=@($r.ci.jobs|Select-Object -First 2)
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'skipped CI step' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.ci.jobs[0].steps[0].conclusion='skipped'
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'no tests matched' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.ci.testLines[0]='No test matches the given testcase filter'
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'skipped actual tests' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.ci.testLines[0]=$r.ci.testLines[0]-replace 'Skipped:\s*0','Skipped: 1'
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'invented totals' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.tests.passed=1078
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'filtered suite' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    ($r.checks|Where-Object name -eq 'Tests').command+=' --filter Fake'
    $r|ConvertTo-Json -Depth 40 }
foreach ($name in @('freshForcedLockedRestore','directAndTransitive','sourceAvailable','sourceFailureRejected')) {
    $script:p08Field=$name
    Reject-P08Closure "audit $name absent" $recordPath { param($t)
        $r=$t|ConvertFrom-Json
        $r.audit.($script:p08Field)=$false
        $r|ConvertTo-Json -Depth 40 }
}
Reject-P08Closure 'vulnerability finding' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.audit.moderateHighCritical=1
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'incomplete project audit' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.audit.projectsAudited=6
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'old runtime' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.audit.runtime='10.0.5'
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'global host remediation invented' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.globalHostRemediated=$true
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'Docker source binding wrong' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.dockerBinding.workflowHead=('1'*40)
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'Docker tree mismatch' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.dockerBinding.treeMatch=$false
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'restart missing' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.storage.restart='Pending'
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'UID denial missing' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.storage.permissions='Unavailable'
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'owned volume lost' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.storage.volumePreserved=$false
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'application DB migrated' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.applicationDatabaseMigrated=$true
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'protected artifacts changed' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.protectedArtifactsUnchanged=$false
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'schedule staged' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.scheduleStaged=$true
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'missing required check' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.checks=@($r.checks|Where-Object name -ne 'Format')
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'check from old head' $recordPath { param($t)
    $r=$t|ConvertFrom-Json
    $r.checks[0].sourceHead=('1'*40)
    $r|ConvertTo-Json -Depth 40 }

# A deliberately synthetic post-merge fixture proves the Ready gate without
# recording a future event in source. These values remain only under tmp.
$mergeHead='e'*40
$closureHead='d'*40
$merge=Get-Content (Join-Path $fixture $recordPath) -Raw|ConvertFrom-Json
$closureCi=$merge.ci|ConvertTo-Json -Depth 40|ConvertFrom-Json
$closureCi.headSha=$closureHead
$closureCi.event='pull_request'
$closureCi.id+=100
$closureCi.url='https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/'+$closureCi.id
$merge.ci.headSha=$mergeHead
$merge.ci.event='push'
$merge.audit.sourceHead=$mergeHead
foreach ($check in $merge.checks) { $check.sourceHead=$mergeHead }
$merge.docker.sourceHead=$mergeHead
$merge.storage.sourceHead=$mergeHead
$merge.dockerBinding.workflowHead=$mergeHead
$merge.dockerBinding.checkoutHead=$mergeHead
$extra=@{mergeSha=$mergeHead
    closureHead=$closureHead
    mergeMethod='squash'
    featureBranchRetained=$true
    priorBranchesRetained=$true
    closureCi=$closureCi

    mainUpdate=@{localHead=$mergeHead
        remoteHead=$mergeHead
        fastForwardOnly=$true
        treeMatch=$true}
        pr=@{number=16
        state='closed'
        merged=$true
        mergeCommitSha=$mergeHead}}
foreach ($key in $extra.Keys) { $merge|Add-Member -NotePropertyName $key -NotePropertyValue $extra[$key] -Force }
$merge.postMergeVerification='Passed'
$merge.p09Handoff='Ready'
$merge|Add-Member -NotePropertyName p09Status -NotePropertyValue 'NotStarted' -Force
$mergePath='planning/phase-08/merge-verification.json'
Write-P08ClosureFixture $mergePath ($merge|ConvertTo-Json -Depth 40)
$receipt="AcceptanceDecision: D034`nReviewedHead: efe261bbff0d063aaff51843ed19e97fe2d1ebfe`nClosureHead: $closureHead`nMergeSha: $mergeHead`nPostMergeVerification: Passed`nP08Status: Done`nP08Review: Approved`nP09Handoff: Ready`nP09Status: NotStarted`nP09Execution: NotAuthorized`nUserScalarReview: Deferred`nUserPostmanReview: Deferred`nEducationalWalkthrough: Deferred`nHumanLearningReview: Pending`nProductionCertification: NotGranted`nAnalyticsMeasurement: ExplicitClientEventsOnly`nMailVerification: DevelopmentMailpitOnly`nProductionMail: NotVerified`nExternalEmailGuarantee: NotExactlyOnce`nReportRetentionPolicy: SeparateDecisionPending`n"
Write-P08ClosureFixture 'planning/phase-08/MERGE_RECEIPT.md' $receipt
foreach ($pair in @(@('P09Handoff','Ready'),@('MergeStatus','Merged'),@('PostMergeVerification','Passed'))) { $state=Set-P08ClosureFixtureField $state $pair[0] $pair[1] '- ' }
Write-P08ClosureFixture $statePath $state
$handoff=Set-P08ClosureFixtureField $handoff 'Status' 'Ready'
Write-P08ClosureFixture $handoffPath (Set-P08ClosureFixtureField $handoff 'TransitionGate' 'Passed')
Write-P08ClosureFixture $reviewPath (Set-P08ClosureFixtureField (Get-Content (Join-Path $fixture $reviewPath) -Raw) 'P09Handoff' 'Ready')
Check-P08ClosureFixture
Reject-P08Closure 'PR not merged' $mergePath { param($t)
    $r=$t|ConvertFrom-Json
    $r.pr.merged=$false
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'wrong main CI SHA' $mergePath { param($t)
    $r=$t|ConvertFrom-Json
    $r.ci.headSha=('1'*40)
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'main CI not push' $mergePath { param($t)
    $r=$t|ConvertFrom-Json
    $r.ci.event='workflow_dispatch'
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'closure CI reused after merge' $mergePath { param($t)
    $r=$t|ConvertFrom-Json
    $r.ci.id=$r.closureCi.id
    $r.ci.url=$r.closureCi.url
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'wrong closure CI SHA' $mergePath { param($t)
    $r=$t|ConvertFrom-Json
    $r.closureCi.headSha=('1'*40)
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'local main diverged' $mergePath { param($t)
    $r=$t|ConvertFrom-Json
    $r.mainUpdate.localHead=('1'*40)
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'not ff-only' $mergePath { param($t)
    $r=$t|ConvertFrom-Json
    $r.mainUpdate.fastForwardOnly=$false
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'feature branch deleted' $mergePath { param($t)
    $r=$t|ConvertFrom-Json
    $r.featureBranchRetained=$false
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'prior branch deleted' $mergePath { param($t)
    $r=$t|ConvertFrom-Json
    $r.priorBranchesRetained=$false
    $r|ConvertTo-Json -Depth 40 }
Reject-P08Closure 'receipt missing actual head' 'planning/phase-08/MERGE_RECEIPT.md' { param($t)
    $t.Replace('MergeSha: '+('e'*40),'MergeSha: '+('1'*40)) }
Reject-P08Closure 'premature Ready with no proof' $mergePath { param($t) '{}' }
Check-P08ClosureFixture
Write-Output "PASS: D034 actual acceptance/closure and synthetic post-merge baselines; $script:p08ClosureRejections invalid acceptance/source/audit/runtime/storage/merge/P09 claims rejected. Original 49 review cases remain separate; synthetic facts stay in tmp."
