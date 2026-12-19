param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
$fixture = Join-Path $Root ('tmp/p05-gates-' + [guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($fixture) | Out-Null
$paths = @(& git -c "safe.directory=$([IO.Path]::GetFullPath($Root).Replace('\','/'))" -C $Root ls-files --cached --others --exclude-standard)
if ($LASTEXITCODE -ne 0) { throw 'Cannot enumerate P05 fixture.' }
foreach ($path in $paths | Sort-Object -Unique) {
    # A rename may leave a deleted cached path alongside its new untracked file.
    # Copy the actual worktree; required documentation is still checked below.
    if (-not [IO.File]::Exists((Join-Path $Root $path))) { continue }
    if ($path -eq 'docs/TARGET_SCHEDULE.md') { continue }
    if ($path.StartsWith('planning/phase-06/') -or $path.StartsWith('planning/phase-07/') -or $path.StartsWith('planning/phase-08/') -or $path.StartsWith('planning/phase-09/')) { continue }
    $destination = Join-Path $fixture $path
    [IO.Directory]::CreateDirectory((Split-Path $destination -Parent)) | Out-Null
    [IO.File]::Copy((Join-Path $Root $path), $destination)
}
& (Join-Path $PSScriptRoot 'initialize-p05-gate-fixture.ps1') -Root $Root -Fixture $fixture
if ((Get-Content (Join-Path $fixture 'docs/CURRENT_STATE.md') -Raw) -match '(?m)^- AcceptanceDecision: D026\r?$') {
    [IO.File]::Copy((Join-Path $fixture 'docs/P05_REVIEWED_STATE.md'), (Join-Path $fixture 'docs/CURRENT_STATE.md'), $true)
    [IO.File]::Copy((Join-Path $fixture 'planning/phase-05/REVIEW_BEFORE_D026.md'), (Join-Path $fixture 'planning/phase-05/PHASE_REVIEW.md'), $true)
    foreach ($file in @('planning/phase-05/DELIVERY_REPORT.md') + @(1..9 | ForEach-Object { 'planning/phase-05/steps/S{0:d2}.md' -f $_ }) + @(Get-ChildItem (Join-Path $fixture 'planning/phase-05/handoffs') -Filter *.md | ForEach-Object { [IO.Path]::GetRelativePath($fixture, $_.FullName) })) {
        $target = Join-Path $fixture $file
        $content = [IO.File]::ReadAllText($target)
        foreach ($field in @('UserApproval','ReviewStatus','V4')) { $content = [regex]::Replace($content, '(?m)^' + $field + ': Approved\r?$', $field + ': Pending') }
        $content = [regex]::Replace($content, '(?m)^Status: Done\r?$', 'Status: InReview')
        if ($file.EndsWith('S09-to-P06.md')) { $content = [regex]::Replace($content, '(?m)^Status: Ready\r?$', 'Status: Draft'); $content = [regex]::Replace($content, '(?m)^TransitionGate: Passed\r?$', 'TransitionGate: Pending') }
        [IO.File]::WriteAllText($target, $content)
    }
    $target = Join-Path $fixture 'planning/ROADMAP.md'
    $content = [IO.File]::ReadAllText($target)
    for ($index=1; $index -le 9; $index++) { $content = [regex]::Replace($content, ('(?ms)^### P05-S{0:d2} .*?(?=^### |\z)' -f $index), {param($match) $match.Value.Replace('Status: Done؛','Status: InReview؛')}) }
    [IO.File]::WriteAllText($target, $content)
}
function Check-P05 { & (Join-Path $fixture 'planning/verify-roadmap.ps1') -Root $fixture | Out-Null }
$script:p05Rejections = 0
function Reject-P05($label, $path, [scriptblock]$mutation) {
    $destination = Join-Path $fixture $path; $original = [IO.File]::ReadAllText($destination)
    try {
        $changed = & $mutation $original
        if ($changed -eq $original) { throw "No mutation for $label" }
        [IO.File]::WriteAllText($destination, $changed)
        $rejected = $false; try { Check-P05 } catch { $rejected = $true }
        if (-not $rejected) { throw "Invalid P05 state accepted: $label" }
        $script:p05Rejections++
    } finally { [IO.File]::WriteAllText($destination, $original) }
}
Check-P05
Reject-P05 'authorization missing' 'docs/DECISIONS.md' { param($t) $t.Replace('## D023 ', '## D099 ') }
Reject-P05 'P05 merge falsely authorized' 'docs/DECISIONS.md' { param($t) $t.Replace('MergeAuthorization: NotAuthorized', 'MergeAuthorization: Approved') }
Reject-P05 'P04 gate not passed' 'planning/phase-04/handoffs/S07-to-P05.md' { param($t) $t.Replace('TransitionGate: Passed','TransitionGate: Pending') }
Reject-P05 'P04 main CI failed' 'planning/phase-04/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.ci.conclusion='failure'; $e|ConvertTo-Json -Depth 35 }
Reject-P05 'P04 branch lost' 'planning/phase-04/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.featureBranchRetained=$false; $e|ConvertTo-Json -Depth 35 }
Reject-P05 'P05 different base' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- BaseMain: 01dc8f631add967852cc134cb0113967845a75e3','- BaseMain: 0000000000000000000000000000000000000000') }
Reject-P05 'fake human approval' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- UserApproval: Pending','- UserApproval: Approved') }
Reject-P05 'fake V4' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- V4: Pending','- V4: Approved') }
Reject-P05 'fake personal trial' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- UserPostmanReview: Deferred','- UserPostmanReview: Passed') }
Reject-P05 'fake educational review' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- EducationalWalkthrough: Deferred','- EducationalWalkthrough: Passed') }
Reject-P05 'P06 started' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- P06Status: NotStarted','- P06Status: InProgress') }
Reject-P05 'P05 falsely closed' 'docs/CURRENT_STATE.md' { param($t) $t -replace '(?m)^- Status: [^\r\n]+','- Status: Done' }
Reject-P05 'evidence wrong base' 'planning/phase-05/verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.baseMain='0'*40; $e|ConvertTo-Json -Depth 35 }
Reject-P05 'P06 Ready' 'planning/phase-05/verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.p06Handoff='Ready'; $e|ConvertTo-Json -Depth 35 }
Reject-P05 'Passed with exit1' 'planning/phase-05/verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.checks=@($e.checks)+@([pscustomobject]@{name='FalseCheck';status='Passed';exitCode=1;command='false'}); $e|ConvertTo-Json -Depth 35 }
Reject-P05 'Passed without command' 'planning/phase-05/verification.json' { param($t) $e=$t|ConvertFrom-Json; $e.checks=@($e.checks)+@([pscustomobject]@{name='FalseCheck';status='Passed';exitCode=0;command=''}); $e|ConvertTo-Json -Depth 35 }
if ((Get-Content (Join-Path $fixture 'docs/CURRENT_STATE.md') -Raw) -match '(?m)^- Step: P05-S09\r?$') {
    foreach ($pair in @(@('Status: Draft','Status: Ready'), @('UserApproval: Pending','UserApproval: Approved'), @('ReviewStatus: Pending','ReviewStatus: Approved'), @('V4: Pending','V4: Approved'), @('P06Authorization: NotAuthorized','P06Authorization: Approved'), @('TransitionGate: Pending','TransitionGate: Passed'))) {
        $old = $pair[0]; $new = $pair[1]
        Reject-P05 "P06 handoff $old" 'planning/phase-05/handoffs/S09-to-P06.md' { param($t) $t.Replace($old,$new) }
    }
    Reject-P05 'S09 full format missing' 'planning/phase-05/verification.json' { param($t) $e=$t|ConvertFrom-Json; ($e.checks | Where-Object name -eq 'S09FormatVerification').status='Pending'; $e|ConvertTo-Json -Depth 40 }
    $currentState = Get-Content (Join-Path $fixture 'docs/CURRENT_STATE.md') -Raw
    if ($currentState -match '(?m)^- Status: InProgress\r?$') {
        Reject-P05 'review before final full-phase evidence' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- Status: InProgress','- Status: InReview') }
    } else {
        Reject-P05 'final tests not passed' 'planning/phase-05/verification.json' { param($t) $e=$t|ConvertFrom-Json; ($e.checks|Where-Object name -eq 'FinalTests').status='Pending'; $e|ConvertTo-Json -Depth 40 }
        Reject-P05 'filtered final suite' 'planning/phase-05/verification.json' { param($t) $e=$t|ConvertFrom-Json; ($e.checks|Where-Object name -eq 'FinalTests').command+=' --filter easy'; $e|ConvertTo-Json -Depth 40 }
        Reject-P05 'final CI different source head' 'planning/phase-05/verification.json' { param($t) $e=$t|ConvertFrom-Json; ($e.checks|Where-Object name -eq 'FinalCI').sourceHead='0'*40; $e|ConvertTo-Json -Depth 40 }
        Reject-P05 'PR falsely Ready' 'planning/phase-05/verification.json' { param($t) $e=$t|ConvertFrom-Json; ($e.checks|Where-Object name -eq 'FinalPR').draft=$false; $e|ConvertTo-Json -Depth 40 }
    }
}
Write-Output "PASS: actual P05 state accepted; $script:p05Rejections unauthorized approval/predecessor/evidence states rejected."

& (Join-Path $PSScriptRoot 'test-p05-closure-gates.ps1') -Root $Root
