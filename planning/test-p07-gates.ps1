param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
$fixture = Join-Path $Root ('tmp/p07-gates-' + [guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($fixture) | Out-Null
$paths = @('docs/CURRENT_STATE.md','docs/DECISIONS.md') + @(Get-ChildItem (Join-Path $Root 'planning/phase-07') -Recurse -File | ForEach-Object { [IO.Path]::GetRelativePath($Root,$_.FullName) })
foreach ($path in $paths) {
    $target = Join-Path $fixture $path
    [IO.Directory]::CreateDirectory((Split-Path $target -Parent)) | Out-Null
    Copy-Item -LiteralPath (Join-Path $Root $path) -Destination $target
}
# Preserve all 39 original rejection cases against the actual pre-acceptance
# snapshot. D032 is exercised separately by the closure fixture suite.
if ((Get-Content (Join-Path $Root 'docs/CURRENT_STATE.md') -Raw) -match '(?m)^- (AcceptanceDecision: D032|Phase: P08)\r?$') {
    foreach ($pair in @(@('state','docs/CURRENT_STATE.md'),@('handoff','planning/phase-07/handoffs/S06-to-P08.md'))) {
        $snapshot = Join-Path $Root ('planning/phase-07/pre-acceptance/' + $pair[0] + '.txt')
        Copy-Item -LiteralPath $snapshot -Destination (Join-Path $fixture $pair[1])
    }
    for ($i=1; $i -le 6; $i++) {
        Copy-Item -LiteralPath (Join-Path $Root ('planning/phase-07/pre-acceptance/S{0:d2}.txt' -f $i)) -Destination (Join-Path $fixture ('planning/phase-07/steps/S{0:d2}.md' -f $i))
    }
}
function Check-P07Fixture { & (Join-Path $PSScriptRoot 'verify-p07.ps1') -Root $fixture | Out-Null }
$script:rejections = 0
function Reject-P07($name, $path, [scriptblock]$change) {
    $target = Join-Path $fixture $path
    $original = [IO.File]::ReadAllText($target)
    $modified = & $change $original
    if ($modified -eq $original) { throw "P07 mutation did not apply: $name" }
    [IO.File]::WriteAllText($target,$modified,[Text.UTF8Encoding]::new($false))
    $rejected = $false
    try { Check-P07Fixture } catch { $rejected = $true }
    [IO.File]::WriteAllText($target,$original,[Text.UTF8Encoding]::new($false))
    if (-not $rejected) { throw "P07 invalid claim accepted: $name" }
    $script:rejections++
}
Check-P07Fixture
foreach ($pair in @(@('UserApproval: Pending','UserApproval: Approved'),@('ReviewStatus: Pending','ReviewStatus: Approved'),@('V4: Pending','V4: Approved'),@('P08Status: NotStarted','P08Status: InProgress'),@('P08Handoff: Draft','P08Handoff: Ready'),@('ExecutionAuthorization: D031','ExecutionAuthorization: D030'),@('Phase: P0[78]','Phase: P08'))) {
    $before=$pair[0];$after=$pair[1]
    Reject-P07 $before 'docs/CURRENT_STATE.md' { param($text) $text.Replace('- '+$before,'- '+$after) }
}
Reject-P07 'closed without human approval' 'docs/CURRENT_STATE.md' { param($text) [regex]::Replace($text,'(?m)^- Status: (InProgress|InReview)\r?$','- Status: Done') }
Reject-P07 'unapproved authorization' 'docs/DECISIONS.md' { param($text) [regex]::Replace($text,'(?ms)(^## D031 .*?Status:) Approved','$1 Pending') }
Reject-P07 'merge authority invented' 'docs/DECISIONS.md' { param($text) [regex]::Replace($text,'(?ms)(^## D031 .*?MergeAuthorization:) NotAuthorized','$1 Approved') }
Reject-P07 'P08 authority invented' 'docs/DECISIONS.md' { param($text) [regex]::Replace($text,'(?ms)(^## D031 .*?P08Execution:) NotAuthorized','$1 Authorized') }
Reject-P07 'wrong base main' 'planning/phase-07/verification.json' { param($text) $record=$text|ConvertFrom-Json;$record.baseMain=('1'*40);$record|ConvertTo-Json -Depth 20 }
Reject-P07 'PR14 not merged' 'planning/phase-07/predecessor-recheck.json' { param($text) $record=$text|ConvertFrom-Json;$record.pr.merged=$false;$record|ConvertTo-Json -Depth 20 }
Reject-P07 'predecessor CI failed' 'planning/phase-07/predecessor-recheck.json' { param($text) $record=$text|ConvertFrom-Json;$record.runs[0].conclusion='failure';$record|ConvertTo-Json -Depth 20 }
Reject-P07 'unrun Passed check' 'planning/phase-07/verification.json' { param($text) $record=$text|ConvertFrom-Json;$record.checks+=@{name='UnrunFixture';status='Passed';exitCode=1;command='fixture'};$record|ConvertTo-Json -Depth 20 }
Reject-P07 'Passed without command' 'planning/phase-07/verification.json' { param($text) $record=$text|ConvertFrom-Json;$record.checks+=@{name='UnrunFixture';status='Passed';exitCode=0;command=''};$record|ConvertTo-Json -Depth 20 }
if ((Get-Content (Join-Path $Root 'docs/CURRENT_STATE.md') -Raw) -notmatch '- Step: P07-S01') {
    Reject-P07 'prior step unverified' 'planning/phase-07/steps/S01.md' { param($text) $text.Replace('ExecutionStatus: Verified','ExecutionStatus: InProgress') }
    Reject-P07 'missing prior evidence' 'planning/phase-07/verification.json' { param($text) $record=$text|ConvertFrom-Json;$record.steps=@();$record|ConvertTo-Json -Depth 20 }
    Reject-P07 'skipped tests' 'planning/phase-07/verification.json' { param($text) $record=$text|ConvertFrom-Json;$record.steps[0].skipped=1;$record|ConvertTo-Json -Depth 20 }
    Reject-P07 'wrong CI head' 'planning/phase-07/evidence/S01-ci.json' { param($text) $record=$text|ConvertFrom-Json;$record.headSha=('1'*40);$record|ConvertTo-Json -Depth 20 }
    Reject-P07 'failed CI' 'planning/phase-07/evidence/S01-ci.json' { param($text) $record=$text|ConvertFrom-Json;$record.conclusion='failure';$record|ConvertTo-Json -Depth 20 }
    Reject-P07 'invented counts' 'planning/phase-07/verification.json' { param($text) $record=$text|ConvertFrom-Json;$record.steps[0].integration+=1;$record|ConvertTo-Json -Depth 20 }
}
if ((Get-Content (Join-Path $fixture 'docs/CURRENT_STATE.md') -Raw) -match '- Status: InReview') {
    Reject-P07 'PR no longer Draft' 'planning/phase-07/verification.json' { param($text) $record=$text|ConvertFrom-Json;$record.pr.draft=$false;$record|ConvertTo-Json -Depth 20 }
    Reject-P07 'PR closed' 'planning/phase-07/verification.json' { param($text) $record=$text|ConvertFrom-Json;$record.pr.state='closed';$record|ConvertTo-Json -Depth 20 }
    Reject-P07 'PR merged' 'planning/phase-07/verification.json' { param($text) $record=$text|ConvertFrom-Json;$record.pr.merged=$true;$record|ConvertTo-Json -Depth 20 }
    Reject-P07 'personal review invented' 'planning/phase-07/verification.json' { param($text) $record=$text|ConvertFrom-Json;$record.personalReview='Passed';$record|ConvertTo-Json -Depth 20 }
    Reject-P07 'teaching invented' 'planning/phase-07/verification.json' { param($text) $record=$text|ConvertFrom-Json;$record.teaching='Passed';$record|ConvertTo-Json -Depth 20 }
    Reject-P07 'human learning invented' 'planning/phase-07/verification.json' { param($text) $record=$text|ConvertFrom-Json;$record.humanLearning='Passed';$record|ConvertTo-Json -Depth 20 }
    Reject-P07 'missing full check' 'planning/phase-07/verification.json' { param($text) $record=$text|ConvertFrom-Json;$record.checks=@($record.checks|Where-Object name -ne 'FullSolutionTests');$record|ConvertTo-Json -Depth 20 }
    Reject-P07 'future final head claimed Passed' 'planning/phase-07/verification.json' { param($text) $record=$text|ConvertFrom-Json;$record.finalHeadVerification.status='Passed';$record|ConvertTo-Json -Depth 20 }
    Reject-P07 'P08 handoff Ready' 'planning/phase-07/handoffs/S06-to-P08.md' { param($text) $text.Replace('Status: Draft','Status: Ready') }
    Reject-P07 'P08 handoff starts successor' 'planning/phase-07/handoffs/S06-to-P08.md' { param($text) $text.Replace('P08Status: NotStarted','P08Status: InProgress') }
    function Reject-P07Full($name, [scriptblock]$change) {
        $ciPath = Join-Path $fixture 'planning/phase-07/evidence/code-full-ci.json'
        $recordPath = Join-Path $fixture 'planning/phase-07/verification.json'
        $ciOriginal = [IO.File]::ReadAllText($ciPath)
        $recordOriginal = [IO.File]::ReadAllText($recordPath)
        $ci = $ciOriginal | ConvertFrom-Json
        & $change $ci
        $modified = $ci | ConvertTo-Json -Depth 20
        if ($modified -eq ($ciOriginal | ConvertFrom-Json | ConvertTo-Json -Depth 20)) { throw "Full CI mutation did not apply: $name" }
        $record = $recordOriginal | ConvertFrom-Json
        $record.fullCi = $ci
        [IO.File]::WriteAllText($ciPath,$modified,[Text.UTF8Encoding]::new($false))
        [IO.File]::WriteAllText($recordPath,($record | ConvertTo-Json -Depth 20),[Text.UTF8Encoding]::new($false))
        $rejected = $false
        try { Check-P07Fixture } catch { $rejected = $true }
        [IO.File]::WriteAllText($ciPath,$ciOriginal,[Text.UTF8Encoding]::new($false))
        [IO.File]::WriteAllText($recordPath,$recordOriginal,[Text.UTF8Encoding]::new($false))
        if (-not $rejected) { throw "Invalid full CI claim accepted: $name" }
        $script:rejections++
    }
    Reject-P07Full 'full CI wrong head' { param($ci) $ci.headSha=('1'*40) }
    Reject-P07Full 'full CI failed' { param($ci) $ci.conclusion='failure' }
    Reject-P07Full 'missing Docker job' { param($ci) $ci.jobs=@($ci.jobs|Where-Object name -ne 'API and SQL image builds') }
    Reject-P07Full 'skipped full workflow step' { param($ci) $ci.jobs[0].steps[0].conclusion='skipped' }
    Reject-P07Full 'filtered Integration replaces full suite' { param($ci) $ci.testLines=@($ci.testLines|ForEach-Object { if($_ -match 'HawalekNow.IntegrationTests.dll'){$_ -replace 'Passed:\s*603','Passed: 116' -replace 'Total:\s*603','Total: 116'}else{$_} }) }
    Reject-P07Full 'full suite skipped tests' { param($ci) $ci.testLines=@($ci.testLines|ForEach-Object { if($_ -match 'HawalekNow.IntegrationTests.dll'){$_ -replace 'Skipped:\s*0','Skipped: 1'}else{$_} }) }
}
[IO.Directory]::CreateDirectory((Join-Path $fixture 'planning/phase-08')) | Out-Null
$rejected=$false
try { Check-P07Fixture } catch { $rejected=$true }
if (-not $rejected) { throw 'P08 execution accepted.' }
$script:rejections++
Write-Output "PASS: P07 actual baseline accepted; $script:rejections unauthorized approval/phase/CI/evidence claims rejected. Isolated fixtures retained."
