param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
$fixture = Join-Path $Root ('tmp/p06-gates-' + [guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($fixture) | Out-Null
foreach ($path in @('docs/CURRENT_STATE.md', 'docs/DECISIONS.md', 'planning/ROADMAP.md', 'planning/templates/STEP_TEMPLATE.md') + @(Get-ChildItem (Join-Path $Root 'planning/phase-06') -Recurse -File | Where-Object Extension -in '.md','.json' | ForEach-Object { [IO.Path]::GetRelativePath($Root,$_.FullName) })) {
    $target=Join-Path $fixture $path
    [IO.Directory]::CreateDirectory((Split-Path $target -Parent)) | Out-Null
    [IO.File]::Copy((Join-Path $Root $path),$target)
}
if ((Get-Content (Join-Path $Root 'docs/CURRENT_STATE.md') -Raw) -match '(?m)^- Phase: P0[789]\r?$') {
    Copy-Item (Join-Path $Root 'docs/P06_CLOSED_STATE.md') (Join-Path $fixture 'docs/CURRENT_STATE.md') -Force
}
if ((Get-Content (Join-Path $fixture 'docs/CURRENT_STATE.md') -Raw) -match '(?m)^- AcceptanceDecision: D028\r?$') {
    [IO.File]::Copy((Join-Path $Root 'docs/P06_REVIEWED_STATE.md'), (Join-Path $fixture 'docs/CURRENT_STATE.md'), $true)
    [IO.File]::Copy((Join-Path $Root 'planning/phase-06/REVIEW_BEFORE_D028.md'), (Join-Path $fixture 'planning/phase-06/PHASE_REVIEW.md'), $true)
    [IO.File]::Copy((Join-Path $Root 'planning/phase-06/HANDOFF_BEFORE_D028.md'), (Join-Path $fixture 'planning/phase-06/handoffs/S10-to-P07.md'), $true)
    foreach ($file in @(Get-ChildItem (Join-Path $fixture 'planning/phase-06/steps') -File) + @(Get-ChildItem (Join-Path $fixture 'planning/phase-06/handoffs') -File) + @(Get-Item (Join-Path $fixture 'planning/phase-06/DELIVERY_REPORT.md'))) {
        $text=[IO.File]::ReadAllText($file.FullName)
        foreach ($field in @('UserApproval','ReviewStatus','V4')) { $text=[regex]::Replace($text,'(?m)^'+$field+': Approved\r?$',$field+': Pending') }
        $text=[regex]::Replace($text,'(?m)^Status: Done\r?$','Status: InReview')
        [IO.File]::WriteAllText($file.FullName,$text)
    }
    $path=Join-Path $fixture 'planning/ROADMAP.md'
    $text=[IO.File]::ReadAllText($path)
    for ($i=1;$i -le 10;$i++) { $text=[regex]::Replace($text,('(?ms)^### P06-S{0:d2} .*?(?=^### |\z)' -f $i),{param($m) $m.Value.Replace('Status: Done؛','Status: InReview؛').Replace('UserApproval: Approved','UserApproval: Pending').Replace('V4: Approved','V4: Pending')}) }
    [IO.File]::WriteAllText($path,$text)
}
function Check-P06 { & (Join-Path $PSScriptRoot 'verify-p06.ps1') -Root $fixture | Out-Null }
$script:count=0
function Reject-P06($label,$path,[scriptblock]$mutation) {
    $target=Join-Path $fixture $path
    $original=[IO.File]::ReadAllText($target)
    try {
        $changed=& $mutation $original
        if($changed -eq $original){throw "No mutation: $label"}
        [IO.File]::WriteAllText($target,$changed)
        $rejected=$false
        try{Check-P06}catch{$rejected=$true}
        if(-not $rejected){throw "Invalid P06 evidence accepted: $label"}
        $script:count++
    }finally{[IO.File]::WriteAllText($target,$original)}
}
Check-P06
Reject-P06 'authority removed' 'docs/DECISIONS.md' {param($t) $t.Replace('## D027 ','## D099 ')}
Reject-P06 'false approval' 'docs/CURRENT_STATE.md' {param($t) $t.Replace('- UserApproval: Pending','- UserApproval: Approved')}
Reject-P06 'false V4' 'docs/CURRENT_STATE.md' {param($t) $t.Replace('- V4: Pending','- V4: Approved')}
Reject-P06 'false personal trial' 'docs/CURRENT_STATE.md' {param($t) $t.Replace('- UserPostmanReview: Deferred','- UserPostmanReview: Passed')}
Reject-P06 'false teaching' 'docs/CURRENT_STATE.md' {param($t) $t.Replace('- EducationalWalkthrough: Deferred','- EducationalWalkthrough: Passed')}
Reject-P06 'false Ready' 'docs/CURRENT_STATE.md' {param($t) $t.Replace('- P07Handoff: Draft','- P07Handoff: Ready')}
Reject-P06 'wrong base' 'docs/CURRENT_STATE.md' {param($t) $t.Replace('- BaseMain: 86fba9366d14586dac956b280168929559603d30',('- BaseMain: '+('0'*40)))}
Reject-P06 'historical failed main CI' 'planning/phase-06/predecessor/P05-merge-verification.json' {param($t) $e=$t|ConvertFrom-Json;$e.ci.conclusion='failure';$e|ConvertTo-Json -Depth 40}
Reject-P06 'historical head mismatch' 'planning/phase-06/predecessor/P05-merge-verification.json' {param($t) $e=$t|ConvertFrom-Json;$e.ci.headSha='0'*40;$e|ConvertTo-Json -Depth 40}
Reject-P06 'lost predecessor branch' 'planning/phase-06/predecessor/P05-merge-verification.json' {param($t) $e=$t|ConvertFrom-Json;$e.featureBranchRetained=$false;$e|ConvertTo-Json -Depth 40}
Reject-P06 'post merge gate missing' 'planning/phase-06/predecessor/P05-merge-verification.json' {param($t) $e=$t|ConvertFrom-Json;$e.postMergeVerification='Pending';$e|ConvertTo-Json -Depth 40}
Reject-P06 'no actual build command' 'planning/phase-06/verification.json' {param($t) $e=$t|ConvertFrom-Json;($e.checks|Where-Object name -eq S01Build).command='';$e|ConvertTo-Json -Depth 40}
Reject-P06 'failed SQL claims passed' 'planning/phase-06/verification.json' {param($t) $e=$t|ConvertFrom-Json;($e.checks|Where-Object name -eq S01Sql).exitCode=1;$e|ConvertTo-Json -Depth 40}
Reject-P06 'earlier step unverified' 'planning/phase-06/steps/S01.md' {param($t) $t.Replace('ExecutionStatus: Verified','ExecutionStatus: InProgress')}
Reject-P06 'handoff not technically ready' 'planning/phase-06/handoffs/S01-to-S02.md' {param($t) $t.Replace('Status: InternalReady','Status: Draft')}
# A complete review fixture is synthetic, even while the real delivery is still in progress.
$statePath=Join-Path $fixture 'docs/CURRENT_STATE.md'
$state=[IO.File]::ReadAllText($statePath)
if($state -notmatch '(?m)^- Step: P06-S10\r?$'){throw 'S10 must be active before exercising final delivery gates.'}
$stepPath=Join-Path $fixture 'planning/phase-06/steps/S10.md'
$step=[IO.File]::ReadAllText($stepPath).Replace('ExecutionStatus: InProgress','ExecutionStatus: Verified').Replace('Status: InProgress','Status: InReview').Replace('VerificationStatus: Pending','VerificationStatus: Passed')
[IO.File]::WriteAllText($stepPath,$step)
$mapPath=Join-Path $fixture 'planning/ROADMAP.md'
$map=[IO.File]::ReadAllText($mapPath)
$map=[regex]::Replace($map,'(?ms)^### P06-S10 .*?(?=^### |\z)',{param($m) $m.Value.Replace('ExecutionStatus: InProgress','ExecutionStatus: Verified').Replace('Status: InProgress','Status: InReview').Replace('VerificationStatus: Pending','VerificationStatus: Passed')})
[IO.File]::WriteAllText($mapPath,$map)
[IO.File]::WriteAllText($statePath,$state.Replace('- Status: InProgress','- Status: InReview'))
$ep=Join-Path $fixture 'planning/phase-06/verification.json'
$e=Get-Content $ep -Raw|ConvertFrom-Json -AsHashtable
foreach($name in @('S10Build','S10Sql')+@('LockedRestore','ReleaseBuild','Format','Tests','Roadmap','GitRules','Gates','DiffCheck','Docker','DockerRuntime','DockerStorage','Postman','CI','PR'|ForEach-Object{'Final'+$_})){
 $e.checks=@($e.checks|Where-Object name -ne $name)+@(@{name=$name;status='Passed';exitCode=0;command='SYNTHETIC FIXTURE ONLY'})
}
$test=$e.checks|Where-Object name -eq FinalTests
$test.command='dotnet test backend/HawalekNow.slnx';$test.architecture=1;$test.integration=1;$test.unit=1;$test.passed=3;$test.failed=0;$test.skipped=0;$test.fixtureFailures=0
$e.deliverySourceHead='a'*40
$e.ci=@{headSha=$e.deliverySourceHead;event='pull_request';status='completed';conclusion='success';url='https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/1';jobs=@('Documentation and Git rules','Restore, build, tests and format','API and SQL image builds')|ForEach-Object{@{name=$_;status='completed';conclusion='success'}}}
$e.pr=@{number=13;state='open';draft=$true;merged=$false;base='main';branch='codex/p06-implement-local-product-search';sourceHead=$e.deliverySourceHead}
$e.docker=@{sourceHead=$e.deliverySourceHead;status='Passed';context='Passed';artifacts='Passed'}
$e.storage=@{sourceHead=$e.deliverySourceHead;status='Passed';volumePreserved=$true}
$e.protectedArtifactsUnchanged=$true;$e.featureBranchRetained=$true
[IO.File]::WriteAllText($ep,($e|ConvertTo-Json -Depth 40))
foreach($name in @('PHASE_REVIEW.md','DELIVERY_REPORT.md')){[IO.File]::WriteAllText((Join-Path $fixture "planning/phase-06/$name"),"Status: InReview`nUserApproval: Pending`nReviewStatus: Pending`nV4: Pending`n")}
[IO.File]::WriteAllText((Join-Path $fixture 'planning/phase-06/handoffs/S10-to-P07.md'),"Status: Draft`nUserApproval: Pending`nReviewStatus: Pending`nP07Authorization: NotAuthorized`nP07Status: NotStarted`n")
Check-P06
Reject-P06 'wrong final CI head' 'planning/phase-06/verification.json' {param($t) $e=$t|ConvertFrom-Json;$e.ci.headSha='b'*40;$e|ConvertTo-Json -Depth 40}
Reject-P06 'final CI pending' 'planning/phase-06/verification.json' {param($t) $e=$t|ConvertFrom-Json;$e.ci.status='in_progress';$e|ConvertTo-Json -Depth 40}
Reject-P06 'final CI failure' 'planning/phase-06/verification.json' {param($t) $e=$t|ConvertFrom-Json;$e.ci.conclusion='failure';$e|ConvertTo-Json -Depth 40}
Reject-P06 'missing job' 'planning/phase-06/verification.json' {param($t) $e=$t|ConvertFrom-Json;$e.ci.jobs=@($e.ci.jobs[0]);$e|ConvertTo-Json -Depth 40}
Reject-P06 'failed job' 'planning/phase-06/verification.json' {param($t) $e=$t|ConvertFrom-Json;$e.ci.jobs[1].conclusion='failure';$e|ConvertTo-Json -Depth 40}
Reject-P06 'manual CI substituted' 'planning/phase-06/verification.json' {param($t) $e=$t|ConvertFrom-Json;$e.ci.event='workflow_dispatch';$e|ConvertTo-Json -Depth 40}
Reject-P06 'PR Ready' 'planning/phase-06/verification.json' {param($t) $e=$t|ConvertFrom-Json;$e.pr.draft=$false;$e|ConvertTo-Json -Depth 40}
Reject-P06 'PR merged' 'planning/phase-06/verification.json' {param($t) $e=$t|ConvertFrom-Json;$e.pr.merged=$true;$e|ConvertTo-Json -Depth 40}
Reject-P06 'Docker old head' 'planning/phase-06/verification.json' {param($t) $e=$t|ConvertFrom-Json;$e.docker.sourceHead='b'*40;$e|ConvertTo-Json -Depth 40}
Reject-P06 'volume not preserved' 'planning/phase-06/verification.json' {param($t) $e=$t|ConvertFrom-Json;$e.storage.volumePreserved=$false;$e|ConvertTo-Json -Depth 40}
Reject-P06 'full tests filtered' 'planning/phase-06/verification.json' {param($t) $e=$t|ConvertFrom-Json;($e.checks|Where-Object name -eq FinalTests).command+=' --filter Search';$e|ConvertTo-Json -Depth 40}
Reject-P06 'skipped full tests' 'planning/phase-06/verification.json' {param($t) $e=$t|ConvertFrom-Json;($e.checks|Where-Object name -eq FinalTests).skipped=1;$e|ConvertTo-Json -Depth 40}
Reject-P06 'fixture failure hidden' 'planning/phase-06/verification.json' {param($t) $e=$t|ConvertFrom-Json;($e.checks|Where-Object name -eq FinalTests).fixtureFailures=1;$e|ConvertTo-Json -Depth 40}
Reject-P06 'P07 Ready' 'planning/phase-06/handoffs/S10-to-P07.md' {param($t) $t.Replace('Status: Draft','Status: Ready')}
$future=Join-Path $fixture 'planning/phase-07/steps/S01.md'
[IO.Directory]::CreateDirectory((Split-Path $future -Parent))|Out-Null
[IO.File]::WriteAllText($future,'Unauthorized synthetic future step')
$rejected=$false
try{Check-P06}catch{$rejected=$true}
if(-not $rejected){throw 'Unauthorized P07 accepted.'}
$script:count++
Remove-Item -LiteralPath $future
Check-P06
Write-Output "PASS: P06 actual state and synthetic final review baseline; $script:count invalid authorization/evidence/delivery transitions rejected. No source files or schedule changed."
