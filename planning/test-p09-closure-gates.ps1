param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
if ((Get-Content (Join-Path $Root 'docs/CURRENT_STATE.md') -Raw) -notmatch '(?m)^- AcceptanceDecision: D036\r?$') { return }
$fixture = Join-Path $Root ('tmp/p09-closure-gates-'+[guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($fixture) | Out-Null
$package = Get-Content (Join-Path $Root 'planning/phase-09/verification.json') -Raw | ConvertFrom-Json
$paths = @('docs/CURRENT_STATE.md','docs/DECISIONS.md','planning/phase-08/merge-verification.json') +
    @(Get-ChildItem (Join-Path $Root 'planning/phase-09') -Recurse -File | ForEach-Object { [IO.Path]::GetRelativePath($Root,$_.FullName) })
foreach ($row in $package.requirements) {
    $paths += $row.review
    if ($row.PSObject.Properties.Name -contains 'tests') { $paths += $row.tests }
}
foreach ($path in @($paths | Sort-Object -Unique)) {
    $target = Join-Path $fixture $path
    [IO.Directory]::CreateDirectory((Split-Path $target -Parent)) | Out-Null
    Copy-Item -LiteralPath (Join-Path $Root $path) -Destination $target
}
function Check-P09ClosureFixture {
    & (Join-Path $PSScriptRoot 'verify-p09.ps1') -Root $fixture | Out-Null
}
$script:p09ClosureRejected = 0
function Reject-P09Closure([string]$Name,[string]$Path,[scriptblock]$Change) {
    $target = Join-Path $fixture $Path
    $original = [IO.File]::ReadAllText($target)
    try {
        $modified = & $Change $original
        if ($modified -eq $original) { throw "P09 closure fixture mutation did not apply: $Name" }
        [IO.File]::WriteAllText($target,$modified)
        $rejected = $false
        try { Check-P09ClosureFixture } catch { $rejected = $true }
        if (-not $rejected) { throw "P09 closure accepted invalid state: $Name" }
        $script:p09ClosureRejected++
    } finally { [IO.File]::WriteAllText($target,$original) }
}
Check-P09ClosureFixture
$statePath = 'docs/CURRENT_STATE.md'
$recordPath = 'planning/phase-09/closure-verification.json'
$packagePath = 'planning/phase-09/verification.json'
Reject-P09Closure 'acceptance absent' 'docs/DECISIONS.md' { param($s) $s.Replace('## D036 ','## D099 ') }
Reject-P09Closure 'CI substituted for human acceptance' $statePath { param($s) $s.Replace('- AcceptanceBasis: ExplicitTechnicalEvidence','- AcceptanceBasis: CIOnly') }
Reject-P09Closure 'wrong accepted head' $statePath { param($s) $s.Replace('- ReviewedHead: 3bcec7a4a7f7f90836d6f369d98c2b6305491141','- ReviewedHead: '+('a'*40)) }
Reject-P09Closure 'phase approval absent' $statePath { param($s) $s.Replace('- UserApproval: Approved','- UserApproval: Pending') }
Reject-P09Closure 'V4 falsely equates personal review' $statePath { param($s) $s.Replace('- UserScalarReview: Deferred','- UserScalarReview: Passed') }
Reject-P09Closure 'teaching preclaimed' $statePath { param($s) $s.Replace('- EducationalWalkthrough: Deferred','- EducationalWalkthrough: Passed') }
Reject-P09Closure 'human learning preclaimed' $statePath { param($s) $s.Replace('- HumanLearningReview: Pending','- HumanLearningReview: Passed') }
Reject-P09Closure 'production readiness granted' $statePath { param($s) $s.Replace('- ProductionReady: NotGranted','- ProductionReady: Granted') }
Reject-P09Closure 'frontend execution granted' $statePath { param($s) $s.Replace('- FrontendExecution: NotAuthorized','- FrontendExecution: Authorized') }
Reject-P09Closure 'hosting execution granted' $statePath { param($s) $s.Replace('- HostingExecution: NotAuthorized','- HostingExecution: Authorized') }
Reject-P09Closure 'pre-merge record claims merge' $recordPath { param($s) $x=$s|ConvertFrom-Json; $x.mergeStatus='Merged'; $x|ConvertTo-Json -Depth 40 }
Reject-P09Closure 'pre-merge record claims post-check' $recordPath { param($s) $x=$s|ConvertFrom-Json; $x.postMergeVerification='Passed'; $x|ConvertTo-Json -Depth 40 }
Reject-P09Closure 'machine-wide remediation preclaimed' $recordPath { param($s) $x=$s|ConvertFrom-Json; $x.globalHostRemediated=$true; $x|ConvertTo-Json -Depth 40 }
Reject-P09Closure 'unavailable local Docker called passed' $recordPath { param($s) $x=$s|ConvertFrom-Json; $x.localDocker='Passed'; $x|ConvertTo-Json -Depth 40 }
Reject-P09Closure 'new migration allowed' $recordPath { param($s) $x=$s|ConvertFrom-Json; $x.newMigrations=1; $x|ConvertTo-Json -Depth 40 }
Reject-P09Closure 'new package allowed' $recordPath { param($s) $x=$s|ConvertFrom-Json; $x.newDotnetPackages=1; $x|ConvertTo-Json -Depth 40 }
Reject-P09Closure 'SMTP exactly once invented' $recordPath { param($s) $x=$s|ConvertFrom-Json; $x.externalEmailGuarantee='ExactlyOnce'; $x|ConvertTo-Json -Depth 40 }
Reject-P09Closure 'production mail preclaimed' $recordPath { param($s) $x=$s|ConvertFrom-Json; $x.productionMail='Verified'; $x|ConvertTo-Json -Depth 40 }
Reject-P09Closure 'retention policy invented' $recordPath { param($s) $x=$s|ConvertFrom-Json; $x.reportRetentionPolicy='Approved30Days'; $x|ConvertTo-Json -Depth 40 }
Reject-P09Closure 'GET analytics invented' $recordPath { param($s) $x=$s|ConvertFrom-Json; $x.analyticsMeasurement='AutomaticGET'; $x|ConvertTo-Json -Depth 40 }
Reject-P09Closure 'historical review state rewritten' 'planning/phase-09/reviewed/docs/CURRENT_STATE.md.txt' { param($s) $s.Replace('- UserApproval: Pending','- UserApproval: Approved') }
Reject-P09Closure 'historical full result reclassified' 'planning/phase-09/evidence/S07-ci.json' { param($s) $x=$s|ConvertFrom-Json; $x.conclusion='failure'; $x|ConvertTo-Json -Depth 80 }
Reject-P09Closure 'accepted-head delivery result from another source' 'planning/phase-09/evidence/reviewed-final-full.json' { param($s) $x=$s|ConvertFrom-Json; $x.headSha='a'*40; $x|ConvertTo-Json -Depth 80 }
Reject-P09Closure 'step approval missing' 'planning/phase-09/steps/S01.md' { param($s) $s.Replace('UserApproval: Approved','UserApproval: Pending') }
Reject-P09Closure 'package acceptance missing' $packagePath { param($s) $x=$s|ConvertFrom-Json; $x.userApproval='Pending'; $x|ConvertTo-Json -Depth 40 }
Reject-P09Closure 'package production readiness granted' $packagePath { param($s) $x=$s|ConvertFrom-Json; $x.productionReady='Granted'; $x|ConvertTo-Json -Depth 40 }
Reject-P09Closure 'frontend handoff authorizes execution' 'planning/phase-09/handoffs/S07-to-Frontend.md' { param($s) $s.Replace('ExecutionAuthorization: NotGranted','ExecutionAuthorization: Granted') }
Reject-P09Closure 'hosting handoff made Ready' 'planning/phase-09/handoffs/S07-to-Hosting.md' { param($s) $s.Replace('Status: Draft','Status: Ready') }
$state = Get-Content (Join-Path $fixture $statePath) -Raw
if ($state -match '(?m)^- Status: Done\r?$') {
    $record = Get-Content (Join-Path $fixture $recordPath) -Raw | ConvertFrom-Json
    $replayPath = $record.reviewedFreshReplay
    $replay = Get-Content (Join-Path $fixture $replayPath) -Raw | ConvertFrom-Json
    Reject-P09Closure 'closure without fresh verification' $recordPath { param($s) $x=$s|ConvertFrom-Json; $x.closureStatus='Preparing'; $x|ConvertTo-Json -Depth 40 }
    Reject-P09Closure 'fresh proof from another source' $replayPath { param($s) $x=$s|ConvertFrom-Json; $x.sourceHead='a'*40; $x|ConvertTo-Json -Depth 40 }
    Reject-P09Closure 'fresh full workflow event wrong' $replayPath { param($s) $x=$s|ConvertFrom-Json; $x.fullEvent='push'; $x|ConvertTo-Json -Depth 40 }
    Reject-P09Closure 'fresh full filtered to subset' $replay.fullProof { param($s) $x=$s|ConvertFrom-Json; ($x.testResults|Where-Object project -eq 'Integration').passed=88; $x|ConvertTo-Json -Depth 80 }
    Reject-P09Closure 'fresh full failed job' $replay.fullProof { param($s) $x=$s|ConvertFrom-Json; $x.jobs[0].conclusion='failure'; $x|ConvertTo-Json -Depth 80 }
    Reject-P09Closure 'fresh audit unavailable' $replay.fullProof { param($s) $x=$s|ConvertFrom-Json; $x.audit.sourceFailureRejected=$false; $x|ConvertTo-Json -Depth 80 }
    Reject-P09Closure 'delivery baseline reused as fresh' $replay.fullProof { param($s) $x=$s|ConvertFrom-Json; $x.id=50298760766; $x|ConvertTo-Json -Depth 80 }
    Reject-P09Closure 'runtime delivery attempt reused' $replay.runtimeProof { param($s) $x=$s|ConvertFrom-Json; $x.attempt=1; $x|ConvertTo-Json -Depth 80 }
    Reject-P09Closure 'restore drill omitted' $replay.runtimeProof { param($s) $x=$s|ConvertFrom-Json; $x.recoveryPassedCases=0; $x|ConvertTo-Json -Depth 80 }
    Reject-P09Closure 'performance failed samples' $replay.runtimeProof { param($s) $x=$s|ConvertFrom-Json; $x.performance.http[0].errors=1; $x|ConvertTo-Json -Depth 80 }
    Reject-P09Closure 'partial actual Postman run' $replay.runtimeProof { param($s) $x=$s|ConvertFrom-Json; $x.journey.postman.distinctRequests=87; $x|ConvertTo-Json -Depth 80 }
    Reject-P09Closure 'clean-room persistence omitted' $replay.runtimeProof { param($s) $x=$s|ConvertFrom-Json; $x.cleanRoom.bootstrap.persistence.apiRecreated=$false; $x|ConvertTo-Json -Depth 80 }
    Reject-P09Closure 'documentation actual checks omitted' $replay.runtimeProof { param($s) $x=$s|ConvertFrom-Json; $x.cleanRoom.bootstrap.documentation.checks=@(); $x|ConvertTo-Json -Depth 80 }
}
if ($state -match '(?m)^- Status: Done\r?$') {
    # Synthetic post-merge metadata is limited to this owned test fixture.
    # Runtime data is reused solely to exercise the consistency gate, never as
    # evidence that a synthetic SHA or merge actually executed.
    function Write-P09Synthetic($Path,$Text) {
        [IO.File]::WriteAllText((Join-Path $fixture $Path),$Text,[Text.UTF8Encoding]::new($false))
    }
    $mergePath = 'planning/phase-09/merge-verification.json'
    $receiptPath = 'planning/phase-09/MERGE_RECEIPT.md'
    $oldMerge = if (Test-Path (Join-Path $fixture $mergePath)) { [IO.File]::ReadAllText((Join-Path $fixture $mergePath)) } else { $null }
    $oldReceipt = if (Test-Path (Join-Path $fixture $receiptPath)) { [IO.File]::ReadAllText((Join-Path $fixture $receiptPath)) } else { $null }
    $accepted = '3bcec7a4a7f7f90836d6f369d98c2b6305491141'
    $closureHead = 'a' * 40
    $mainHead = 'b' * 40
    $syntheticClosureReplay = 'planning/phase-09/evidence/synthetic-closure-replay.json'
    $syntheticMainReplay = 'planning/phase-09/evidence/synthetic-main-replay.json'
    try {
        foreach ($scenario in @(@('closure',$closureHead,'push','push'),@('main',$mainHead,'push','workflow_dispatch'))) {
            $fullName = 'planning/phase-09/evidence/synthetic-'+$scenario[0]+'-full.json'
            $runtimeName = 'planning/phase-09/evidence/synthetic-'+$scenario[0]+'-runtime.json'
            $full = (Get-Content (Join-Path $fixture $replay.fullProof) -Raw).Replace($accepted,$scenario[1]) | ConvertFrom-Json
            $runtime = (Get-Content (Join-Path $fixture $replay.runtimeProof) -Raw).Replace($accepted,$scenario[1]) | ConvertFrom-Json
            $full.event = $scenario[2]
            $runtime.event = $scenario[3]
            Write-P09Synthetic $fullName ($full | ConvertTo-Json -Depth 80)
            Write-P09Synthetic $runtimeName ($runtime | ConvertTo-Json -Depth 80)
            $binding = @{kind='Synthetic fixture; not runtime evidence';sourceHead=$scenario[1];fullEvent=$scenario[2];runtimeEvent=$scenario[3];fullProof=$fullName;runtimeProof=$runtimeName;planDirectory=$replay.planDirectory}
            Write-P09Synthetic ('planning/phase-09/evidence/synthetic-'+$scenario[0]+'-replay.json') ($binding | ConvertTo-Json)
        }
        $mock = @{acceptance='D036';reviewedHead=$accepted;mergeMethod='squash';mergeSha=$mainHead;closureHead=$closureHead;postMergeVerification='Passed';
            pr=@{number=17;state='closed';merged=$true;mergeCommitSha=$mainHead};mainUpdate=@{fastForwardOnly=$true;localHead=$mainHead;remoteHead=$mainHead;treeMatch=$true};
            featureBranchRetained=$true;priorBranchesRetained=$true;existingWorktreesRetained=$true;productionReady='NotGranted';frontendExecution='NotAuthorized';hostingExecution='NotAuthorized';
            userPersonalReview='Deferred';educationalWalkthrough='Deferred';humanLearningReview='Pending';closureReplay=$syntheticClosureReplay;mainReplay=$syntheticMainReplay}
        Write-P09Synthetic $mergePath ($mock | ConvertTo-Json -Depth 12)
        Write-P09Synthetic $receiptPath "AcceptanceDecision: D036`nReviewedHead: $accepted`nClosureHead: $closureHead`nMergeSha: $mainHead`nP09Status: Done`nP09Review: Approved`nPostMergeVerification: Passed`nProductionReady: NotGranted`nFrontendExecution: NotAuthorized`nHostingExecution: NotAuthorized`nUserScalarReview: Deferred`nUserPostmanReview: Deferred`nEducationalWalkthrough: Deferred`nHumanLearningReview: Pending`n"
        $mergedState = $state.Replace('- MergeStatus: Pending','- MergeStatus: Merged').Replace('- PostMergeVerification: Pending','- PostMergeVerification: Passed')
        Write-P09Synthetic $statePath $mergedState
        Check-P09ClosureFixture
        Reject-P09Closure 'synthetic PR not merged' $mergePath { param($s) $x=$s|ConvertFrom-Json; $x.pr.merged=$false; $x|ConvertTo-Json -Depth 40 }
        Reject-P09Closure 'synthetic main mismatch' $mergePath { param($s) $x=$s|ConvertFrom-Json; $x.mainUpdate.remoteHead='c'*40; $x|ConvertTo-Json -Depth 40 }
        Reject-P09Closure 'synthetic non-ff main' $mergePath { param($s) $x=$s|ConvertFrom-Json; $x.mainUpdate.fastForwardOnly=$false; $x|ConvertTo-Json -Depth 40 }
        Reject-P09Closure 'synthetic branch removed' $mergePath { param($s) $x=$s|ConvertFrom-Json; $x.featureBranchRetained=$false; $x|ConvertTo-Json -Depth 40 }
        Reject-P09Closure 'synthetic worktree removed' $mergePath { param($s) $x=$s|ConvertFrom-Json; $x.existingWorktreesRetained=$false; $x|ConvertTo-Json -Depth 40 }
        Reject-P09Closure 'synthetic post-check not passed' $mergePath { param($s) $x=$s|ConvertFrom-Json; $x.postMergeVerification='Pending'; $x|ConvertTo-Json -Depth 40 }
        Reject-P09Closure 'synthetic main replay wrong head' $syntheticMainReplay { param($s) $x=$s|ConvertFrom-Json; $x.sourceHead='c'*40; $x|ConvertTo-Json -Depth 40 }
        Reject-P09Closure 'synthetic main runtime wrong event' $syntheticMainReplay { param($s) $x=$s|ConvertFrom-Json; $x.runtimeEvent='push'; $x|ConvertTo-Json -Depth 40 }
        Reject-P09Closure 'synthetic reviewed head reused for closure' $mergePath { param($s) $x=$s|ConvertFrom-Json; $x.closureHead=$accepted; $x|ConvertTo-Json -Depth 40 }
        Reject-P09Closure 'synthetic receipt grants production' $receiptPath { param($s) $s.Replace('ProductionReady: NotGranted','ProductionReady: Granted') }
        Reject-P09Closure 'synthetic receipt invents personal review' $receiptPath { param($s) $s.Replace('UserScalarReview: Deferred','UserScalarReview: Passed') }
    } finally {
        Write-P09Synthetic $statePath $state
        foreach ($saved in @(@($mergePath,$oldMerge),@($receiptPath,$oldReceipt))) {
            if ($null -ne $saved[1]) { Write-P09Synthetic $saved[0] $saved[1] }
            else {
                $ownedFile = [IO.Path]::GetFullPath((Join-Path $fixture $saved[0]))
                if (-not $ownedFile.StartsWith([IO.Path]::GetFullPath($fixture)+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)) { throw 'Unsafe synthetic fixture cleanup path.' }
                Remove-Item -LiteralPath $ownedFile
            }
        }
    }
}
if (Test-Path (Join-Path $fixture 'planning/phase-09/merge-verification.json')) {
    $mergePath = 'planning/phase-09/merge-verification.json'
    Reject-P09Closure 'merged PR not actually merged' $mergePath { param($s) $x=$s|ConvertFrom-Json; $x.pr.merged=$false; $x|ConvertTo-Json -Depth 60 }
    Reject-P09Closure 'wrong main remote head' $mergePath { param($s) $x=$s|ConvertFrom-Json; $x.mainUpdate.remoteHead='a'*40; $x|ConvertTo-Json -Depth 60 }
    Reject-P09Closure 'main non-ff update' $mergePath { param($s) $x=$s|ConvertFrom-Json; $x.mainUpdate.fastForwardOnly=$false; $x|ConvertTo-Json -Depth 60 }
    Reject-P09Closure 'feature branch deleted' $mergePath { param($s) $x=$s|ConvertFrom-Json; $x.featureBranchRetained=$false; $x|ConvertTo-Json -Depth 60 }
    Reject-P09Closure 'old worktree removed' $mergePath { param($s) $x=$s|ConvertFrom-Json; $x.existingWorktreesRetained=$false; $x|ConvertTo-Json -Depth 60 }
    Reject-P09Closure 'post-merge verification preclaimed' $mergePath { param($s) $x=$s|ConvertFrom-Json; $x.postMergeVerification='Pending'; $x|ConvertTo-Json -Depth 60 }
    Reject-P09Closure 'receipt grants hosting execution' 'planning/phase-09/MERGE_RECEIPT.md' { param($s) $s.Replace('HostingExecution: NotAuthorized','HostingExecution: Authorized') }
}
Check-P09ClosureFixture
Write-Output "PASS: D036 P09 closure baseline; $script:p09ClosureRejected invalid acceptance/history/fresh-CI/runtime/production/merge/main/worktree claims rejected. Historical149 review cases remain separate; fixtures stay in tmp."

if (Test-Path (Join-Path $Root '.git')) {
    $safeRoot = [IO.Path]::GetFullPath($Root).Replace('\','/')
    $historicalMerge = 'b13b62ffea2aa259d14ceda8fdf36b1d10c66e50'
    $authorizedP11 = '4db8c258e085c490339d11669f9c95fe55d9aa6f'
    $ancestor = & git -c "safe.directory=$safeRoot" -C $Root merge-base $historicalMerge HEAD
    if ($LASTEXITCODE -eq 0 -and $ancestor -eq $historicalMerge) {
        $gitFixture = Join-Path $Root ('tmp/p09-successor-gates-'+[guid]::NewGuid().ToString('N'))
        & git -c "safe.directory=$safeRoot" clone --local --shared --quiet --no-checkout -- $safeRoot $gitFixture
        if ($LASTEXITCODE -ne 0) { throw 'Could not clone the P09 successor fixture.' }
        $safeFixture = [IO.Path]::GetFullPath($gitFixture).Replace('\','/')
        & git -c "safe.directory=$safeFixture" -C $gitFixture checkout --quiet --detach $authorizedP11
        if ($LASTEXITCODE -ne 0) { throw 'Could not check out the P11 authorization baseline in the fixture.' }
        $closureVerifier = Join-Path $PSScriptRoot 'verify-p09-closure.ps1'
        & $closureVerifier -Root $gitFixture | Out-Null

        function Reject-P09SuccessorChange([string]$ExpectedMessage) {
            try { & $closureVerifier -Root $gitFixture | Out-Null }
            catch {
                if ($_.Exception.Message -eq $ExpectedMessage) { return }
                throw
            }
            throw "P09 successor gate accepted a change that must fail: $ExpectedMessage"
        }

        $backendFile = Join-Path $gitFixture 'backend/src/HawalekNow.Domain/Modules/Identity/PasswordRules.cs'
        $backendBytes = [IO.File]::ReadAllBytes($backendFile)
        try {
            [IO.File]::AppendAllText($backendFile,"`n// Unauthorized fixture edit.`n")
            Reject-P09SuccessorChange 'Current Backend changes are outside the authorized P11 snapshot.'
        } finally { [IO.File]::WriteAllBytes($backendFile,$backendBytes) }

        $manifestFile = Join-Path $gitFixture 'planning/phase-09/reviewed/manifest.json'
        $snapshotFile = Join-Path $gitFixture 'planning/phase-09/reviewed/docs/CURRENT_STATE.md.txt'
        $manifestBytes = [IO.File]::ReadAllBytes($manifestFile)
        $snapshotBytes = [IO.File]::ReadAllBytes($snapshotFile)
        try {
            $originalHash = (Get-FileHash -LiteralPath $snapshotFile -Algorithm SHA256).Hash
            [IO.File]::AppendAllText($snapshotFile,"`nUnauthorized fixture edit.`n")
            Reject-P09SuccessorChange 'Historical review snapshot changed.'

            $newHash = (Get-FileHash -LiteralPath $snapshotFile -Algorithm SHA256).Hash
            $manifestText = [IO.File]::ReadAllText($manifestFile)
            [IO.File]::WriteAllText($manifestFile,($manifestText -ireplace $originalHash,$newHash))
            Reject-P09SuccessorChange 'P09 archive differs from the recorded merge.'
        } finally {
            [IO.File]::WriteAllBytes($snapshotFile,$snapshotBytes)
            [IO.File]::WriteAllBytes($manifestFile,$manifestBytes)
        }
        & $closureVerifier -Root $gitFixture | Out-Null
        Write-Output 'PASS: P09 accepts the approved P11 backend and rejects extra backend edits, snapshot edits, and rewritten snapshot digests.'
    }
}
exit 0
