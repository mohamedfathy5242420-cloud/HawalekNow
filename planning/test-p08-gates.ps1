param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
$sourceState = Get-Content (Join-Path $Root 'docs/CURRENT_STATE.md') -Raw
if ($sourceState -match '(?m)^- Phase: P09\r?$') { $sourceState = Get-Content (Join-Path $Root 'docs/P08_CLOSED_STATE.md') -Raw }
$fixture = Join-Path $Root ('tmp/p08-gates-' + [guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($fixture) | Out-Null
$paths = @('docs/CURRENT_STATE.md','docs/DECISIONS.md') + @(Get-ChildItem -LiteralPath (Join-Path $Root 'planning/phase-08') -File -Recurse | ForEach-Object { [IO.Path]::GetRelativePath($Root, $_.FullName) })
foreach ($path in $paths) {
    $target = Join-Path $fixture $path
    [IO.Directory]::CreateDirectory((Split-Path $target -Parent)) | Out-Null
    [IO.File]::Copy((Join-Path $Root $path), $target)
}
[IO.File]::WriteAllText((Join-Path $fixture 'docs/CURRENT_STATE.md'), $sourceState)
# Replay every original rejection against the reviewed pre-acceptance snapshot.
# D034 acceptance and closure are tested separately; no original assertion is removed.
if ($sourceState -match '(?m)^- AcceptanceDecision: D034\r?$') {
    foreach ($pair in @(@('state','docs/CURRENT_STATE.md'),@('review','planning/phase-08/PHASE_REVIEW.md'),@('handoff','planning/phase-08/handoffs/S09-to-P09.md'))) {
        Copy-Item -LiteralPath (Join-Path $Root ('planning/phase-08/pre-acceptance/' + $pair[0] + '.txt')) -Destination (Join-Path $fixture $pair[1]) -Force
    }
    for ($index=1; $index -le 9; $index++) {
        Copy-Item -LiteralPath (Join-Path $Root ('planning/phase-08/pre-acceptance/S{0:d2}.txt' -f $index)) -Destination (Join-Path $fixture ('planning/phase-08/steps/S{0:d2}.md' -f $index)) -Force
    }
}
function Check-P08Fixture { & (Join-Path $PSScriptRoot 'verify-p08.ps1') -Root $fixture | Out-Null }
$script:rejections = 0
function Reject-P08($name, $path, [scriptblock]$mutate) {
    $target = Join-Path $fixture $path
    $original = [IO.File]::ReadAllText($target)
    try {
        $modified = & $mutate $original
        if ($modified -eq $original) { throw "P08 mutation did not apply: $name" }
        [IO.File]::WriteAllText($target, $modified)
        $rejected = $false
        try { Check-P08Fixture } catch { $rejected = $true }
        if (-not $rejected) { throw "Invalid P08 state accepted: $name" }
        $script:rejections++
    } finally { [IO.File]::WriteAllText($target, $original) }
}
Check-P08Fixture
foreach ($field in @('UserApproval','ReviewStatus','V4')) {
    $script:fieldName = $field
    Reject-P08 $field 'docs/CURRENT_STATE.md' { param($text) $text.Replace('- ' + $script:fieldName + ': Pending', '- ' + $script:fieldName + ': Approved') }
}
Reject-P08 'P08 cannot close' 'docs/CURRENT_STATE.md' { param($text) [regex]::Replace($text, '(?m)^- Status: \w+', '- Status: Done') }
Reject-P08 'P09 cannot start' 'docs/CURRENT_STATE.md' { param($text) $text.Replace('- P09Status: NotStarted','- P09Status: InProgress') }
Reject-P08 'P09 cannot be Ready' 'docs/CURRENT_STATE.md' { param($text) $text.Replace('- P09Handoff: Draft','- P09Handoff: Ready') }
Reject-P08 'authorization absent' 'docs/DECISIONS.md' { param($text) $text.Replace('## D033 ','## D099 ') }
Reject-P08 'wrong main' 'docs/CURRENT_STATE.md' { param($text) $text.Replace('- BaseMain: 3ee2bae2b692c76afd72d7f9622c6a0ec3e6ce22','- BaseMain: ' + ('a' * 40)) }
Reject-P08 'prior step unverified' 'planning/phase-08/steps/S01.md' { param($text) $text.Replace('ExecutionStatus: Verified','ExecutionStatus: Implemented') }
Reject-P08 'source attribution wrong' 'planning/phase-08/steps/S01.md' { param($text) [regex]::Replace($text, '(?m)^SourceHead: [a-f0-9]{40}', 'SourceHead: ' + ('b' * 40)) }
$predecessor = 'planning/phase-08/predecessor/P07-merge-verification.json'
Reject-P08 'P07 unmerged' $predecessor { param($text) $record=$text|ConvertFrom-Json; $record.pr.merged=$false; $record|ConvertTo-Json -Depth 40 }
Reject-P08 'P07 wrong main CI' $predecessor { param($text) $record=$text|ConvertFrom-Json; $record.ci.headSha=('a'*40); $record|ConvertTo-Json -Depth 40 }
Reject-P08 'P07 incomplete tests' $predecessor { param($text) $record=$text|ConvertFrom-Json; $record.tests.passed=1000; $record|ConvertTo-Json -Depth 40 }
Reject-P08 'P07 skipped job step' $predecessor { param($text) $record=$text|ConvertFrom-Json; $record.ci.jobs[0].steps[0].conclusion='skipped'; $record|ConvertTo-Json -Depth 40 }
Reject-P08 'P07 audit findings' $predecessor { param($text) $record=$text|ConvertFrom-Json; $record.audit.moderateHighCritical=1; $record|ConvertTo-Json -Depth 40 }
Reject-P08 'P07 audit unavailable' $predecessor { param($text) $record=$text|ConvertFrom-Json; $record.audit.sourceFailureRejected=$false; $record|ConvertTo-Json -Depth 40 }
Reject-P08 'P07 branch missing' $predecessor { param($text) $record=$text|ConvertFrom-Json; $record.featureBranchRetained=$false; $record|ConvertTo-Json -Depth 40 }
$ciPath = 'planning/phase-08/evidence/S01-ci.json'
Reject-P08 'CI wrong head' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.headSha=('a'*40); $record|ConvertTo-Json -Depth 40 }
Reject-P08 'CI failed job' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.jobs[0].conclusion='failure'; $record|ConvertTo-Json -Depth 40 }
Reject-P08 'CI no tests matched' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.testLines[0]='No test matches the given testcase filter'; $record|ConvertTo-Json -Depth 40 }
Reject-P08 'CI skipped tests' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.testLines[0]='Failed: 0, Passed: 1, Skipped: 1, Total: 2'; $record|ConvertTo-Json -Depth 40 }

# A deliberately synthetic final-review fixture tests the delivery gate before or after real delivery.
# These invented claims stay under tmp and are never evidence of a runtime check or PR.
$syntheticHead = 'c' * 40
$statePath = Join-Path $fixture 'docs/CURRENT_STATE.md'
$state = Get-Content $statePath -Raw
foreach ($pair in @(@('Step','P08-S09'),@('Status','InReview'),@('ExecutionStatus','Verified'),@('VerificationStatus','Passed'),@('P08Status','InReview'),@('ActiveStepFile','planning/phase-08/steps/S09.md'))) {
    $state = [regex]::Replace($state, '(?m)^- ' + $pair[0] + ': [^\r\n]+', '- ' + $pair[0] + ': ' + $pair[1])
}
[IO.File]::WriteAllText($statePath, $state)
$sample = Get-Content (Join-Path $fixture 'planning/phase-08/evidence/S01-ci.json') -Raw | ConvertFrom-Json
$sample.headSha = $syntheticHead
for ($index = 1; $index -le 9; $index++) {
    $stepPath = Join-Path $fixture ('planning/phase-08/steps/S{0:d2}.md' -f $index)
    $record = "Phase: P08`nAuthorization: D033`nExecutionMode: Phase`nExecutionStatus: Verified`nVerificationStatus: Passed`nUserApproval: Pending`nReviewStatus: Pending`nV4: Pending`nSourceHead: $syntheticHead`n"
    [IO.File]::WriteAllText($stepPath, $record)
    $sample | ConvertTo-Json -Depth 30 | Set-Content (Join-Path $fixture ('planning/phase-08/evidence/S{0:d2}-ci.json' -f $index))
}
$jobs = @(1..3 | ForEach-Object { @{status='completed';conclusion='success';steps=@(@{status='completed';conclusion='success'})} })
$checkNames = @('LockedRestore','Audit','AuditGateFixtures','ReleaseBuild','FullSolutionTests','Architecture','Format','Roadmap','GitRules','PhaseGateFixtures','PostmanP08','DiffCheck','Docker','DockerRuntime','DockerStorage')
$delivery = @{
    phase='P08';authorization='D033';baseMain='3ee2bae2b692c76afd72d7f9622c6a0ec3e6ce22';userApproval='Pending';reviewStatus='Pending';v4='Pending'
    p09Status='NotStarted';p09Handoff='Draft';personalTrial='Deferred';educationalWalkthrough='Deferred';humanLearningReview='Pending';deliverySourceHead=$syntheticHead
    fullCi=@{headSha=$syntheticHead;event='pull_request';status='completed';conclusion='success';jobs=$jobs;testLines=@(
        'Failed: 0, Passed: 55, Skipped: 0, Total: 55 - HawalekNow.ArchitectureTests.dll',
        'Failed: 0, Passed: 343, Skipped: 0, Total: 343 - HawalekNow.UnitTests.dll',
        'Failed: 0, Passed: 603, Skipped: 0, Total: 603 - HawalekNow.IntegrationTests.dll')}
    tests=@{architecture=55;unit=343;integration=603;passed=1001;failed=0;skipped=0;fixtureFailures=0;command='dotnet test backend/HawalekNow.slnx --configuration Release --no-build --no-restore'}
    audit=@{sourceHead=$syntheticHead;projectsAudited=7;freshForcedLockedRestore=$true;directAndTransitive=$true;sourceAvailable=$true;sourceFailureRejected=$true;moderateHighCritical=0;low=0;sdk='10.0.405';runtime='10.0.16';aspNetRuntime='10.0.16'}
    docker=@{sourceHead=$syntheticHead;images='Passed';runtime='Passed';storage='Passed';nonRoot=$true;restartPersistence=$true;unrelatedUserDenied=$true}
    preservation=@{sourceHead=$syntheticHead;criticalSourceUnchanged=$true;wordSeedLicenseFilesUnchanged=$true;scheduleStaged=$false;scheduleStatus='?? docs/TARGET_SCHEDULE.md'}
    globalHostRemediated=$false;applicationDatabaseMigrated=$false
    checks=@($checkNames|ForEach-Object {@{name=$_;status='Passed';exitCode=0;command='synthetic fixture only';sourceHead=$syntheticHead;evidence='synthetic fixture only'}})
    pr=@{count=1;number=16;head=$syntheticHead;state='open';draft=$true;merged=$false;base='main'}
}
$deliveryPath = 'planning/phase-08/verification.json'
$delivery | ConvertTo-Json -Depth 40 | Set-Content (Join-Path $fixture $deliveryPath)
foreach ($name in @('PHASE_REVIEW','DELIVERY_REPORT','FILES')) {
    [IO.File]::WriteAllText((Join-Path $fixture ('planning/phase-08/' + $name + '.md')), '# Synthetic fixture only')
}
[IO.File]::WriteAllText((Join-Path $fixture 'planning/phase-08/PHASE_REVIEW.md'), "Status: InReview`nExecutionStatus: Verified`nVerificationStatus: Passed`nAuthorization: D033`nUserApproval: Pending`nReviewStatus: Pending`nV4: Pending`nP09Handoff: Draft`nP09Status: NotStarted`n")
$handoffPath = Join-Path $fixture 'planning/phase-08/handoffs/S09-to-P09.md'
[IO.Directory]::CreateDirectory((Split-Path $handoffPath -Parent)) | Out-Null
[IO.File]::WriteAllText($handoffPath, "Status: Draft`nP09Status: NotStarted`nP09Authorization: NotAuthorized`nUserApproval: Pending`nReviewStatus: Pending`nV4: Pending`n")
Check-P08Fixture
Reject-P08 'full CI wrong source' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.fullCi.headSha=('d'*40); $r|ConvertTo-Json -Depth 40}
Reject-P08 'full CI missing job' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.fullCi.jobs=@($r.fullCi.jobs|Select-Object -First 2); $r|ConvertTo-Json -Depth 40}
Reject-P08 'full CI failed step' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.fullCi.jobs[0].steps[0].conclusion='failure'; $r|ConvertTo-Json -Depth 40}
Reject-P08 'full CI skipped step' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.fullCi.jobs[0].steps[0].conclusion='skipped'; $r|ConvertTo-Json -Depth 40}
Reject-P08 'full CI no matches' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.fullCi.testLines[0]='No test matches'; $r|ConvertTo-Json -Depth 40}
Reject-P08 'full solution filtered' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.tests.command+=' --filter narrow'; $r|ConvertTo-Json -Depth 40}
Reject-P08 'full counts invented' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.tests.passed=1002; $r|ConvertTo-Json -Depth 40}
Reject-P08 'full tests skipped' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.tests.skipped=1; $r|ConvertTo-Json -Depth 40}
Reject-P08 'audit old source' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.audit.sourceHead=('d'*40); $r|ConvertTo-Json -Depth 40}
Reject-P08 'audit not fresh' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.audit.freshForcedLockedRestore=$false; $r|ConvertTo-Json -Depth 40}
Reject-P08 'audit incomplete graph' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.audit.directAndTransitive=$false; $r|ConvertTo-Json -Depth 40}
Reject-P08 'audit source failure' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.audit.sourceAvailable=$false; $r|ConvertTo-Json -Depth 40}
Reject-P08 'audit findings' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.audit.moderateHighCritical=1; $r|ConvertTo-Json -Depth 40}
Reject-P08 'runtime old' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.audit.runtime='10.0.0'; $r|ConvertTo-Json -Depth 40}
Reject-P08 'global host falsely patched' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.globalHostRemediated=$true; $r|ConvertTo-Json -Depth 40}
Reject-P08 'docker old source' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.docker.sourceHead=('d'*40); $r|ConvertTo-Json -Depth 40}
Reject-P08 'storage restart missing' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.docker.restartPersistence=$false; $r|ConvertTo-Json -Depth 40}
Reject-P08 'storage unrelated user allowed' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.docker.unrelatedUserDenied=$false; $r|ConvertTo-Json -Depth 40}
Reject-P08 'application DB migrated' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.applicationDatabaseMigrated=$true; $r|ConvertTo-Json -Depth 40}
Reject-P08 'schedule staged' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.preservation.scheduleStaged=$true; $r|ConvertTo-Json -Depth 40}
Reject-P08 'missing check' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.checks=@($r.checks|Where-Object name -ne 'DockerStorage'); $r|ConvertTo-Json -Depth 40}
Reject-P08 'check old source' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.checks[0].sourceHead=('d'*40); $r|ConvertTo-Json -Depth 40}
Reject-P08 'multiple PRs' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.pr.count=2; $r|ConvertTo-Json -Depth 40}
Reject-P08 'ready PR' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.pr.draft=$false; $r|ConvertTo-Json -Depth 40}
Reject-P08 'merged PR' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.pr.merged=$true; $r|ConvertTo-Json -Depth 40}
Reject-P08 'personal trial falsely passed' $deliveryPath {param($text) $r=$text|ConvertFrom-Json; $r.personalTrial='Passed'; $r|ConvertTo-Json -Depth 40}
Reject-P08 'P09 handoff ready' 'planning/phase-08/handoffs/S09-to-P09.md' {param($text) $text.Replace('Status: Draft','Status: Ready')}
$future = Join-Path $fixture 'planning/phase-09/steps/S01.md'
[IO.Directory]::CreateDirectory((Split-Path $future -Parent)) | Out-Null
[IO.File]::WriteAllText($future, '# Synthetic unauthorized P09 fixture only')
$rejected = $false
try { Check-P08Fixture } catch { $rejected = $true }
if (-not $rejected) { throw 'P09 implementation incorrectly authorized.' }
$script:rejections++
Write-Output "PASS: actual P08 state and synthetic final-review fixture accepted; $script:rejections invalid predecessor/approval/audit/CI/source/no-match/P09 claims rejected. Synthetic facts stay in tmp; source files and user schedule untouched."
