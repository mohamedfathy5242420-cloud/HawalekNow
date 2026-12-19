param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
$state = Get-Content (Join-Path $Root 'docs/CURRENT_STATE.md') -Raw
if ($state -match '(?m)^- Phase: P0[789]\r?$') { $state = Get-Content (Join-Path $Root 'docs/P06_CLOSED_STATE.md') -Raw }
if ($state -notmatch '(?m)^- AcceptanceDecision: D028\r?$') { return }
$fixture = Join-Path $Root ('tmp/p06-closure-gates-' + [guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($fixture) | Out-Null
$paths = @(& git -c "safe.directory=$([IO.Path]::GetFullPath($Root).Replace('\','/'))" -C $Root ls-files --cached --others --exclude-standard)
if ($LASTEXITCODE -ne 0) { throw 'Cannot enumerate closure fixture.' }
foreach ($path in $paths | Sort-Object -Unique) {
    if ($path.StartsWith('planning/phase-07/') -or $path.StartsWith('planning/phase-08/') -or $path.StartsWith('planning/phase-09/')) { continue }
    $source = Join-Path $Root $path
    if ($path -eq 'docs/TARGET_SCHEDULE.md' -or -not [IO.File]::Exists($source)) { continue }
    $target = Join-Path $fixture $path
    [IO.Directory]::CreateDirectory((Split-Path $target -Parent)) | Out-Null
    [IO.File]::Copy($source, $target)
}
if ((Get-Content (Join-Path $Root 'docs/CURRENT_STATE.md') -Raw) -match '(?m)^- Phase: P0[789]\r?$') {
    Copy-Item (Join-Path $Root 'docs/P06_CLOSED_STATE.md') (Join-Path $fixture 'docs/CURRENT_STATE.md') -Force
    foreach ($document in Get-ChildItem $fixture -Filter '*.md' -Recurse -File) {
        $text = [IO.File]::ReadAllText($document.FullName)
        $text = [regex]::Replace($text, '\[([^\]\r\n]+)\]\([^)\r\n]*phase-0[789][^)\r\n]*\)', '$1')
        [IO.File]::WriteAllText($document.FullName, $text, [Text.UTF8Encoding]::new($false))
    }
}
function Check-ClosureFixture { & (Join-Path $fixture 'planning/verify-roadmap.ps1') -Root $fixture | Out-Null }
$script:rejectedClosure = 0
function Reject-ClosureFixture($label, $path, [scriptblock]$mutation) {
    $target = Join-Path $fixture $path
    $original = [IO.File]::ReadAllText($target)
    try {
        $changed = & $mutation $original
        if ($changed -eq $original) { throw "No closure mutation: $label" }
        [IO.File]::WriteAllText($target, $changed)
        $rejected = $false
        try { Check-ClosureFixture } catch { $rejected = $true }
        if (-not $rejected) { throw "Invalid closure accepted: $label" }
        $script:rejectedClosure++
    } finally { [IO.File]::WriteAllText($target, $original) }
}
Check-ClosureFixture
if ((Get-Content (Join-Path $fixture 'planning/phase-06/handoffs/S10-to-P07.md') -Raw) -match '(?m)^TransitionGate: Passed\r?$') {
    # The actual post-merge baseline passed above. Replay every pre-merge
    # rejection without borrowing the real receipt. Keep invalid placeholders
    # so links from the copied documentation remain valid inside this fixture.
    $stateFile=Join-Path $fixture 'docs/CURRENT_STATE.md'
    [IO.File]::WriteAllText($stateFile,([IO.File]::ReadAllText($stateFile).Replace('- P07Handoff: Ready','- P07Handoff: Draft')))
    $handoffFile=Join-Path $fixture 'planning/phase-06/handoffs/S10-to-P07.md'
    [IO.File]::WriteAllText($handoffFile,([IO.File]::ReadAllText($handoffFile).Replace('Status: Ready','Status: Draft').Replace('TransitionGate: Passed','TransitionGate: Pending')))
    foreach ($relative in @('planning/phase-06/MERGE_RECEIPT.md','planning/phase-06/merge-verification.json')) {
        $ownedFile=[IO.Path]::GetFullPath((Join-Path $fixture $relative))
        if (-not $ownedFile.StartsWith([IO.Path]::GetFullPath($fixture)+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)) { throw 'Fixture path escaped.' }
        $placeholder=if ($relative.EndsWith('.json')) { '{}' } else { '# Fixture pre-merge receipt placeholder' }
        [IO.File]::WriteAllText($ownedFile,$placeholder)
    }
    Check-ClosureFixture
}
Reject-ClosureFixture 'acceptance missing' 'docs/DECISIONS.md' { param($t) $t.Replace('## D028 ', '## D099 ') }
Reject-ClosureFixture 'merge unauthorized' 'docs/DECISIONS.md' { param($t) [regex]::Replace($t, '(?ms)(^## D028 .*?MergeAuthorization:) Approved', '$1 NotAuthorized') }
Reject-ClosureFixture 'acceptance basis' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- AcceptanceBasis: ExplicitTechnicalEvidence', '- AcceptanceBasis: CIOnly') }
Reject-ClosureFixture 'approval pending' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- UserApproval: Approved', '- UserApproval: Pending') }
Reject-ClosureFixture 'personal trial invented' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- UserScalarReview: Deferred', '- UserScalarReview: Passed') }
Reject-ClosureFixture 'human Learning invented' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- HumanLearningReview: Pending','- HumanLearningReview: Passed') }
Reject-ClosureFixture 'checkpoint falsified' 'planning/phase-06/LEARNING_CHECKPOINT.md' { param($t) $t.Replace('HumanLearningReview: Pending','HumanLearningReview: Passed') }
Reject-ClosureFixture 'teaching invented' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- EducationalWalkthrough: Deferred', '- EducationalWalkthrough: Passed') }
Reject-ClosureFixture 'P07 started' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- P07Status: NotStarted', '- P07Status: InProgress') }
Reject-ClosureFixture 'P07 authorized' 'planning/phase-06/handoffs/S10-to-P07.md' { param($t) $t.Replace('P07Authorization: NotAuthorized', 'P07Authorization: Approved') }
Reject-ClosureFixture 'reviewed CI wrong head' 'planning/phase-06/closure-verification.json' { param($t) $e=$t|ConvertFrom-Json
     $e.reviewedHeadCi.headSha='0'*40
     $e|ConvertTo-Json -Depth 40 }
Reject-ClosureFixture 'premature merge claim' 'planning/phase-06/closure-verification.json' { param($t) $e=$t|ConvertFrom-Json
     $e.mergeStatus='Merged'
     $e|ConvertTo-Json -Depth 40 }
if ((Get-Content (Join-Path $fixture 'planning/phase-06/handoffs/S10-to-P07.md') -Raw) -match '(?m)^TransitionGate: Pending\r?$') {
    # Change both state and handoff to Ready, so rejection must reach the
    # missing/invalid post-merge gate instead of a simple handoff mismatch.
    $stateFile=Join-Path $fixture 'docs/CURRENT_STATE.md'
    $beforeReady=[IO.File]::ReadAllText($stateFile)
    try {
        [IO.File]::WriteAllText($stateFile,$beforeReady.Replace('- P07Handoff: Draft','- P07Handoff: Ready'))
        Reject-ClosureFixture 'Ready before actual post-merge receipt' 'planning/phase-06/handoffs/S10-to-P07.md' { param($t) $t.Replace('Status: Draft','Status: Ready').Replace('TransitionGate: Pending','TransitionGate: Passed') }
    } finally { [IO.File]::WriteAllText($stateFile,$beforeReady) }
}
if ($state -match '(?m)^- Status: Done\r?$') {
    Reject-ClosureFixture 'closure not verified' 'planning/phase-06/closure-verification.json' { param($t) $e=$t|ConvertFrom-Json
         $e.closureStatus='InProgress'
         $e|ConvertTo-Json -Depth 40 }
    foreach ($name in @('Tests','Docker','GitRules','RejectionGates')) {
        $script:closureMutationName=$name
        Reject-ClosureFixture "missing $name" 'planning/phase-06/closure-verification.json' { param($t) $e=$t|ConvertFrom-Json
             ($e.checks|Where-Object name -eq $script:closureMutationName).status='Pending'
             $e|ConvertTo-Json -Depth 40 }
    }
    Reject-ClosureFixture 'exit1' 'planning/phase-06/closure-verification.json' { param($t) $e=$t|ConvertFrom-Json
         ($e.checks|Where-Object name -eq 'Tests').exitCode=1
         $e|ConvertTo-Json -Depth 40 }
    Reject-ClosureFixture 'filtered suite' 'planning/phase-06/closure-verification.json' { param($t) $e=$t|ConvertFrom-Json
         ($e.checks|Where-Object name -eq 'Tests').command+=' --filter easy'
         $e|ConvertTo-Json -Depth 40 }
    Reject-ClosureFixture 'fixture failure' 'planning/phase-06/closure-verification.json' { param($t) $e=$t|ConvertFrom-Json
         $e.tests.fixtureFailures=1
         $e|ConvertTo-Json -Depth 40 }
    Reject-ClosureFixture 'skipped tests' 'planning/phase-06/closure-verification.json' { param($t) $e=$t|ConvertFrom-Json
         $e.tests.skipped=1
         $e|ConvertTo-Json -Depth 40 }
    Reject-ClosureFixture 'layout tests missing' 'planning/phase-06/closure-verification.json' { param($t) $e=$t|ConvertFrom-Json
         $e.tests.architecture=47
         $e|ConvertTo-Json -Depth 40 }
    Reject-ClosureFixture 'different Docker source' 'planning/phase-06/closure-verification.json' { param($t) $e=$t|ConvertFrom-Json
         $e.docker.sourceHead='0'*40
         $e|ConvertTo-Json -Depth 40 }
    Reject-ClosureFixture 'volume lost' 'planning/phase-06/closure-verification.json' { param($t) $e=$t|ConvertFrom-Json
         $e.storage.volumePreserved=$false
         $e|ConvertTo-Json -Depth 40 }
    # A synthetic post-merge record exists ONLY inside this owned fixture. It proves
    # Ready is accepted with matching evidence, then each missing gate is rejected.
    $closure = Get-Content (Join-Path $fixture 'planning/phase-06/closure-verification.json') -Raw | ConvertFrom-Json
    $merge = [pscustomobject]@{ acceptance='D028'
         mergeSha=('b'*40)
         closureHead=$closure.reviewedHead
         postMergeVerification='Passed'
         featureBranchRetained=$true
         protectedArtifactsUnchanged=$true
         mergeMethod='squash'
         mainUpdate=@{treeMatch=$true}
         ci=($closure.reviewedHeadCi | ConvertTo-Json -Depth 30 | ConvertFrom-Json)
         closureCi=$closure.reviewedHeadCi
         checks=$closure.checks
         tests=$closure.tests
         docker=($closure.docker | ConvertTo-Json -Depth 30 | ConvertFrom-Json)
         storage=($closure.storage | ConvertTo-Json -Depth 30 | ConvertFrom-Json) }
    $merge.ci.headSha=$merge.mergeSha
    $merge.ci.event='push'
    $merge.docker.sourceHead=$merge.mergeSha
    $merge.storage.sourceHead=$merge.mergeSha
    $merge|Add-Member pr @{number=13
        state='closed'
        merged=$true
        mergeCommitSha=$merge.mergeSha}
    $merge|ConvertTo-Json -Depth 40|Set-Content (Join-Path $fixture 'planning/phase-06/merge-verification.json')
    @('AcceptanceDecision: D028', ('ClosureHead: '+$merge.closureHead), ('MergeSha: '+$merge.mergeSha), 'PostMergeVerification: Passed','P07Handoff: Ready','UserScalarReview: Deferred','UserPostmanReview: Deferred','EducationalWalkthrough: Deferred','HumanLearningReview: Pending') -join "`n" | Set-Content (Join-Path $fixture 'planning/phase-06/MERGE_RECEIPT.md')
    $handoffPath=Join-Path $fixture 'planning/phase-06/handoffs/S10-to-P07.md'
    $handoff=[IO.File]::ReadAllText($handoffPath)
    $handoff=[regex]::Replace($handoff,'(?m)^Status: Draft\r?$','Status: Ready')
    $handoff=[regex]::Replace($handoff,'(?m)^TransitionGate: Pending\r?$','TransitionGate: Passed')
    [IO.File]::WriteAllText($handoffPath,$handoff)
    $statePath=Join-Path $fixture 'docs/CURRENT_STATE.md'
    [IO.File]::WriteAllText($statePath,([IO.File]::ReadAllText($statePath).Replace('- P07Handoff: Draft','- P07Handoff: Ready')))
    Check-ClosureFixture
    Reject-ClosureFixture 'main CI wrong SHA' 'planning/phase-06/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json
         $e.ci.headSha='0'*40
         $e|ConvertTo-Json -Depth 40 }
    Reject-ClosureFixture 'main CI wrong event' 'planning/phase-06/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json
         $e.ci.event='pull_request'
         $e|ConvertTo-Json -Depth 40 }
    Reject-ClosureFixture 'closure CI failed' 'planning/phase-06/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json
         $e.closureCi.conclusion='failure'
         $e|ConvertTo-Json -Depth 40 }
    Reject-ClosureFixture 'post merge not verified' 'planning/phase-06/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json
         $e.postMergeVerification='Pending'
         $e|ConvertTo-Json -Depth 40 }
    Reject-ClosureFixture 'branch missing' 'planning/phase-06/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json
         $e.featureBranchRetained=$false
         $e|ConvertTo-Json -Depth 40 }
    Reject-ClosureFixture 'source tree changed' 'planning/phase-06/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json
         $e.mainUpdate.treeMatch=$false
         $e|ConvertTo-Json -Depth 40 }
    Reject-ClosureFixture 'not squash' 'planning/phase-06/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json
         $e.mergeMethod='merge'
         $e|ConvertTo-Json -Depth 40 }
    Reject-ClosureFixture 'PR not merged' 'planning/phase-06/merge-verification.json' { param($t) $e=$t|ConvertFrom-Json
         $e.pr.merged=$false
         $e|ConvertTo-Json -Depth 40 }
} else {
    Reject-ClosureFixture 'premature Done' 'docs/CURRENT_STATE.md' { param($t) $t.Replace('- Status: InReview','- Status: Done') }
}
Check-ClosureFixture
Write-Output "PASS: P06 closure positive states accepted; $script:rejectedClosure invalid acceptance/closure/main-CI/P07 transitions rejected. Synthetic receipts stay inside the fixture."
