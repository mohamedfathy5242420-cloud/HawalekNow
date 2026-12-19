param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
$fixture = Join-Path $Root ('tmp/p04-gates-' + [guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($fixture) | Out-Null
$paths = @(& git -c "safe.directory=$([IO.Path]::GetFullPath($Root).Replace('\','/'))" -C $Root ls-files --cached --others --exclude-standard)
if ($LASTEXITCODE -ne 0) { throw 'Cannot enumerate P04 fixture.' }
foreach ($path in $paths | Sort-Object -Unique) {
    # A rename may leave a deleted cached path alongside its new untracked file.
    # Copy the actual worktree; required documentation is still checked below.
    if (-not [IO.File]::Exists((Join-Path $Root $path))) { continue }
    if ($path -eq 'docs/TARGET_SCHEDULE.md') { continue }
    if ($path.StartsWith('planning/phase-06/') -or $path.StartsWith('planning/phase-07/') -or $path.StartsWith('planning/phase-08/') -or $path.StartsWith('planning/phase-09/')) { continue }
    if ($path.StartsWith('planning/phase-05/')) { continue }
    $destination = Join-Path $fixture $path
    [IO.Directory]::CreateDirectory((Split-Path $destination -Parent)) | Out-Null
    [IO.File]::Copy((Join-Path $Root $path), $destination)
}
if ((Get-Content (Join-Path $fixture 'docs/CURRENT_STATE.md') -Raw) -match '(?m)^- Phase: P0[56789]\r?$') {
    [IO.File]::Copy((Join-Path $fixture 'docs/P04_CLOSED_STATE.md'), (Join-Path $fixture 'docs/CURRENT_STATE.md'), $true)
    $mapPath = Join-Path $fixture 'planning/ROADMAP.md'
    $legacyMap = [regex]::Replace([IO.File]::ReadAllText($mapPath), '(?ms)^### P0[56789]-S(0[1-9]|10) .*?(?=^### |\z)', { param($m) [regex]::Replace($m.Value, '(?m)^- Status: [^\r\n]+\r?\n', '') })
    [IO.File]::WriteAllText($mapPath, $legacyMap)
    foreach ($doc in (Get-ChildItem -LiteralPath $fixture -Filter '*.md' -Recurse -File)) {
        $text = [regex]::Replace([IO.File]::ReadAllText($doc.FullName), '\[([^\]\r\n]+)\]\([^)\r\n]*phase-0[56789][^)\r\n]*\)', '$1')
        [IO.File]::WriteAllText($doc.FullName, $text)
    }
}
function Check-P04 { & (Join-Path $fixture 'planning/verify-roadmap.ps1') -Root $fixture | Out-Null }
$script:p04Rejections = 0
function Reject-P04($label, $path, [scriptblock]$mutation) {
    $destination = Join-Path $fixture $path
    $original = [IO.File]::ReadAllText($destination)
    try {
        $changed = & $mutation $original
        if ($changed -eq $original) { throw "No mutation for $label" }
        [IO.File]::WriteAllText($destination, $changed)
        $rejected = $false
        try { Check-P04 } catch { $rejected = $true }
        if (-not $rejected) { throw "Invalid P04 state accepted: $label" }
        $script:p04Rejections++
    } finally { [IO.File]::WriteAllText($destination, $original) }
}
Check-P04
Reject-P04 'authorization missing' 'docs/DECISIONS.md' { param($t) $t.Replace('## D021 ', '## D099 ') }
Reject-P04 'P04 merge falsely authorized' 'docs/DECISIONS.md' { param($t) $t.Replace('MergeAuthorization: NotAuthorized', 'MergeAuthorization: Approved') }
Reject-P04 'P03 acceptance missing' 'docs/DECISIONS.md' { param($t) $t.Replace('## D020 ', '## D099 ') }
Reject-P04 'P03 approval missing' 'docs/P03_CLOSED_STATE.md' { param($t) $t.Replace('- UserApproval: Approved', '- UserApproval: Pending') }
Reject-P04 'P03 merge verification missing' 'planning/phase-03/MERGE_RECEIPT.md' { param($t) $t.Replace('PostMergeVerification: Passed', 'PostMergeVerification: Pending') }
Reject-P04 'P03 handoff not Ready' 'planning/phase-03/handoffs/S07-to-P04.md' { param($t) $t.Replace('Status: Ready', 'Status: Draft') }
Reject-P04 'P03 main CI wrong event' 'planning/phase-03/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.ci.event='pull_request'; $e|ConvertTo-Json -Depth 35 }
Reject-P04 'P03 main CI failed' 'planning/phase-03/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.ci.conclusion='failure'; $e|ConvertTo-Json -Depth 35 }
Reject-P04 'P04 different base' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- BaseMain: 63b189618a9c856151920da7669a4e2c9af86461', '- BaseMain: 0000000000000000000000000000000000000000') }
$closed = (Get-Content (Join-Path $fixture 'docs/CURRENT_STATE.md') -Raw) -match '(?m)^- Status: Done\r?$'
if ($closed) {
    Reject-P04 'closed P04 acceptance missing' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- AcceptanceDecision: D022', '- AcceptanceDecision: D099') }
    Reject-P04 'closed P04 incomplete closure evidence' 'planning/phase-04/closure-verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.closureStatus='InProgress'; $e|ConvertTo-Json -Depth 35 }
    Reject-P04 'closed P04 skipped tests' 'planning/phase-04/closure-verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.tests.skipped=1; $e|ConvertTo-Json -Depth 35 }
    Reject-P04 'closed P04 Docker wrong head' 'planning/phase-04/closure-verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.docker.sourceHead=('0'*40); $e|ConvertTo-Json -Depth 35 }
    Reject-P04 'closed P04 failed storage' 'planning/phase-04/closure-verification.json' { param($t) $e=$t|ConvertFrom-Json; $c=$e.checks|Where-Object name -eq 'DockerStorage'; $c.status='Failed'; $c.exitCode=1; $e|ConvertTo-Json -Depth 35 }
    Reject-P04 'closed P04 wrong CI head' 'planning/phase-04/closure-verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.reviewedHeadCi.headSha=('0'*40); $e|ConvertTo-Json -Depth 35 }
} else {
    Reject-P04 'P04 falsely Done' 'docs/CURRENT_STATE.md' { param($t) $t -replace '(?m)^- Status: [^\r\n]+', '- Status: Done' }
}
$accepted = (Get-Content (Join-Path $fixture 'docs/CURRENT_STATE.md') -Raw) -match '(?m)^- AcceptanceDecision: D022\r?$'
if ($accepted) {
    Reject-P04 'D022 acceptance missing' 'docs/DECISIONS.md' { param($t) $t.Replace('## D022 ', '## D099 ') }
    Reject-P04 'D022 closure authorization missing' 'docs/DECISIONS.md' { param($t) $t.Replace('ClosureAuthorization: Approved', 'ClosureAuthorization: Pending') }
    Reject-P04 'accepted P04 approval lost' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- UserApproval: Approved', '- UserApproval: Pending') }
    Reject-P04 'accepted P04 manual trial fabricated' 'planning/phase-04/steps/S01.md' { param($t) $t.Replace('UserPostmanReview: Deferred', 'UserPostmanReview: Passed') }
    Reject-P04 'accepted P04 teaching fabricated' 'planning/phase-04/PHASE_REVIEW.md' { param($t) $t.Replace('EducationalWalkthrough: Deferred', 'EducationalWalkthrough: Passed') }
    Reject-P04 'accepted P04 wrong head' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- ReviewedHead: 989ab77a4e6464eebef350e014fd460fb15c1508', '- ReviewedHead: 0000000000000000000000000000000000000000') }
    $passedGate = (Get-Content (Join-Path $fixture 'planning/phase-04/handoffs/S07-to-P05.md') -Raw).Contains('TransitionGate: Passed')
    if ($passedGate) {
        Reject-P04 'Ready without passed gate' 'planning/phase-04/handoffs/S07-to-P05.md' { param($t) $t.Replace('TransitionGate: Passed', 'TransitionGate: Pending') }
        Reject-P04 'Ready before post-merge completion' 'planning/phase-04/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.postMergeVerification='Pending'; $e|ConvertTo-Json -Depth 35 }
        Reject-P04 'Ready with wrong main CI head' 'planning/phase-04/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.ci.headSha=('0'*40); $e|ConvertTo-Json -Depth 35 }
        Reject-P04 'Ready with PR event instead of main push' 'planning/phase-04/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.ci.event='pull_request'; $e|ConvertTo-Json -Depth 35 }
        Reject-P04 'Ready with failed post-merge tests' 'planning/phase-04/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json; $c=$e.checks|Where-Object name -eq 'Tests'; $c.status='Failed'; $c.exitCode=1; $e|ConvertTo-Json -Depth 35 }
        Reject-P04 'Ready with unrelated storage head' 'planning/phase-04/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.storage.sourceHead=('0'*40); $e|ConvertTo-Json -Depth 35 }
        Reject-P04 'Ready without retained P04 branch' 'planning/phase-04/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.featureBranchRetained=$false; $e|ConvertTo-Json -Depth 35 }
        Reject-P04 'Ready with falsified personal trial' 'planning/phase-04/MERGE_RECEIPT.md' { param($t) $t.Replace('UserPostmanReview: Deferred', 'UserPostmanReview: Passed') }
    } else {
        Reject-P04 'P05 gate prematurely passed' 'planning/phase-04/handoffs/S07-to-P05.md' { param($t) $t.Replace('TransitionGate: Pending', 'TransitionGate: Passed') }
    }
} else {
    Reject-P04 'P04 approval fabricated' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- UserApproval: Pending', '- UserApproval: Approved') }
}
Reject-P04 'P04 manual V4 fabricated' 'planning/phase-04/steps/S01.md' { param($t) $t -replace '(?m)^V4: (Pending|Approved)\r?$', 'V4: Passed' }
Reject-P04 'duplicate step field' 'planning/phase-04/steps/S01.md' { param($t) $t+"`nStatus: InReview`n" }
Reject-P04 'wrong active step' 'docs/CURRENT_STATE.md' { param($t) $t -replace '(?m)^- ActiveStepFile: [^\r\n]+', '- ActiveStepFile: planning/phase-04/steps/S00.md' }
Reject-P04 'P05 started' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- P05Status: NotStarted', '- P05Status: InProgress') }
Reject-P04 'predecessor unmerged' 'planning/phase-04/verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.predecessor.merged=$false; $e|ConvertTo-Json -Depth 35 }
Reject-P04 'evidence approval fabricated' 'planning/phase-04/verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.userApproval='Approved'; $e|ConvertTo-Json -Depth 35 }
$state = Get-Content (Join-Path $fixture 'docs/CURRENT_STATE.md') -Raw
$current = [int][regex]::Match($state, '(?m)^- Step: P04-S0([1-7])').Groups[1].Value
if ((Get-Content (Join-Path $fixture 'planning/phase-04/steps/S01.md') -Raw).Contains('ExecutionStatus: Verified')) {
    Reject-P04 'verified S01 without tests' 'planning/phase-04/verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.checks=@($e.checks|Where-Object name -ne 'S01Tests'); $e|ConvertTo-Json -Depth 35 }
    Reject-P04 'verified S01 without SQL' 'planning/phase-04/verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.checks=@($e.checks|Where-Object name -ne 'S01Sql'); $e|ConvertTo-Json -Depth 35 }
}
if ($current -lt 7) {
    $futurePath = Join-Path $fixture ('planning/phase-04/steps/S{0:d2}.md' -f ($current + 1))
    try {
        [IO.File]::WriteAllText($futurePath, '# Unauthorized next step')
        $rejected = $false
        try { Check-P04 } catch { $rejected = $true }
        if (-not $rejected) { throw 'A future step was accepted before its predecessor.' }
        $script:p04Rejections++
    } finally { Remove-Item -LiteralPath $futurePath }
}
Check-P04
Write-Output "PASS: actual P04 state accepted; $script:p04Rejections unauthorized predecessor/phase/approval/evidence states rejected."
