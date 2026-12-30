param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
function Require-P09Closure([bool]$Valid,[string]$Message) {
    if (-not $Valid) { throw $Message }
}
function Read-P09Closure([string]$Path) {
    Get-Content -LiteralPath (Join-Path $Root $Path) -Raw
}
function Field-P09Closure([string]$Text,[string]$Name,[string]$Prefix='') {
    $values = [regex]::Matches($Text,'(?m)^'+[regex]::Escape($Prefix+$Name)+': ([^\r\n]+)\r?$')
    Require-P09Closure ($values.Count -eq 1) "Exactly one P09 closure $Name required."
    $values[0].Groups[1].Value
}
function Expect-P09Closure($Text,$Name,$Value,$Prefix='') {
    Require-P09Closure ((Field-P09Closure $Text $Name $Prefix) -eq $Value) "Invalid P09 closure $Name"
}
function Check-P09ClosureReplay([string]$Path,[string]$Head,[string]$FullEvent,[string]$RuntimeEvent) {
    $replay = Read-P09Closure $Path | ConvertFrom-Json
    Require-P09Closure ($replay.sourceHead -eq $Head -and $replay.fullEvent -eq $FullEvent -and
        $replay.runtimeEvent -eq $RuntimeEvent) 'Closure replay source/event binding failed.'
    & (Join-Path $PSScriptRoot 'verify-p09-review.ps1') -Root $Root -CapturedReview -ReplayPath $Path | Out-Null
}
$reviewed = '3bcec7a4a7f7f90836d6f369d98c2b6305491141'
$decision = [regex]::Match((Read-P09Closure 'docs/DECISIONS.md'),'(?ms)^## D036 .*?(?=^## |\z)').Value
foreach ($pair in @(@('Status','Approved'),@('ReviewedHead',$reviewed),@('AcceptanceBasis','ExplicitTechnicalEvidence'),
    @('PhaseUserApproval','Approved'),@('ReviewStatus','Approved'),@('V4','Approved'),@('ClosureAuthorization','Approved'),
    @('MergeAuthorization','Approved'),@('MergeMethod','Squash'),@('ProductionReady','NotGranted'),
    @('FrontendExecution','NotAuthorized'),@('HostingExecution','NotAuthorized'),@('Deployment','NotAuthorized'))) {
    Expect-P09Closure $decision $pair[0] $pair[1]
}
$state = Read-P09Closure 'docs/CURRENT_STATE.md'
$closureText = Read-P09Closure 'planning/phase-09/CLOSURE.md'
foreach ($pair in @(@('Phase','P09'),@('Step','P09-S07'),@('ExecutionMode','Phase'),@('ExecutionAuthorization','D035'),
    @('AcceptanceDecision','D036'),@('ReviewedHead',$reviewed),@('AcceptanceBasis','ExplicitTechnicalEvidence'),
    @('UserApproval','Approved'),@('ReviewStatus','Approved'),@('V4','Approved'),@('ExecutionStatus','Verified'),
    @('VerificationStatus','Passed'),@('ProductionReady','NotGranted'),@('FrontendStatus','NotStarted'),
    @('FrontendExecution','NotAuthorized'),@('HostingStatus','NotStarted'),@('HostingExecution','NotAuthorized'))) {
    Expect-P09Closure $state $pair[0] $pair[1] '- '
}
foreach ($text in @($decision,$closureText)) {
    foreach ($pair in @(@('UserScalarReview','Deferred'),@('UserPostmanReview','Deferred'),@('EducationalWalkthrough','Deferred'),
        @('HumanLearningReview','Pending'),@('AnalyticsMeasurement','ExplicitClientEventsOnly'),@('MailVerification','DevelopmentMailpitOnly'),
        @('ProductionMail','NotVerified'),@('ExternalEmailGuarantee','NotExactlyOnce'),@('ReportRetentionPolicy','SeparateDecisionPending'))) {
        Expect-P09Closure $text $pair[0] $pair[1]
    }
}
foreach ($name in @('UserScalarReview','UserPostmanReview','EducationalWalkthrough')) {
    Expect-P09Closure $state $name 'Deferred' '- '
}
Expect-P09Closure $state 'HumanLearningReview' 'Pending' '- '
foreach ($pair in @(@('AcceptanceDecision','D036'),@('ReviewedHead',$reviewed),@('AcceptanceBasis','ExplicitTechnicalEvidence'),
    @('PhaseUserApproval','Approved'),@('V4','Approved'),@('ProductionReady','NotGranted'),@('FrontendExecution','NotAuthorized'),@('HostingExecution','NotAuthorized'))) {
    Expect-P09Closure $closureText $pair[0] $pair[1]
}
$record = Read-P09Closure 'planning/phase-09/closure-verification.json' | ConvertFrom-Json
Require-P09Closure ($record.phase -eq 'P09' -and $record.acceptance -eq 'D036' -and $record.reviewedHead -eq $reviewed -and
    $record.acceptanceBasis -eq 'ExplicitTechnicalEvidence' -and $record.phaseApproval -eq 'Approved' -and $record.V4 -eq 'Approved') 'Explicit technical acceptance is required; CI alone is not acceptance.'
Require-P09Closure ($record.mergeStatus -eq 'Pending' -and $record.postMergeVerification -eq 'Pending') 'The pre-merge closure snapshot cannot invent a merge or post-merge verification.'
Require-P09Closure ($record.userPersonalReview -eq 'Deferred' -and $record.educationalWalkthrough -eq 'Deferred' -and
    $record.humanLearningReview -eq 'Pending' -and $record.productionReady -eq 'NotGranted' -and
    $record.frontendExecution -eq 'NotAuthorized' -and $record.hostingExecution -eq 'NotAuthorized' -and
    $record.analyticsMeasurement -eq 'ExplicitClientEventsOnly' -and $record.mailVerification -eq 'DevelopmentMailpitOnly' -and
    $record.productionMail -eq 'NotVerified' -and $record.externalEmailGuarantee -eq 'NotExactlyOnce' -and
    $record.reportRetentionPolicy -eq 'SeparateDecisionPending' -and -not $record.globalHostRemediated -and
    $record.localDocker -eq 'Unavailable' -and $record.newDotnetPackages -eq 0 -and $record.newMigrations -eq 0 -and
    $record.testedExistingMigrations -eq 33) 'Closure cannot reclassify Deferred work, production, machine-wide remediation, packages or migrations.'
$manifest = Read-P09Closure 'planning/phase-09/reviewed/manifest.json' | ConvertFrom-Json
Require-P09Closure ($manifest.reviewedHead -eq $reviewed -and @($manifest.files.PSObject.Properties).Count -ge 26) 'Accepted historical snapshots are incomplete.'
foreach ($property in $manifest.files.PSObject.Properties) {
    $snapshot = Join-Path $Root ('planning/phase-09/reviewed/'+$property.Name+'.txt')
    Require-P09Closure ((Test-Path $snapshot) -and (Get-FileHash -LiteralPath $snapshot -Algorithm SHA256).Hash -eq $property.Value) 'Historical review snapshot changed.'
}
& (Join-Path $PSScriptRoot 'verify-p09-review.ps1') -Root $Root -CapturedReview | Out-Null
foreach ($path in @($record.reviewedFinalFull,$record.reviewedFinalRuntime,$record.reviewedFinalPr)) {
    $proof = Read-P09Closure $path | ConvertFrom-Json
    Require-P09Closure ($proof.headSha -eq $reviewed -and $proof.status -eq 'completed' -and $proof.conclusion -eq 'success') 'Reviewed-head delivery results must retain their actual source and outcome.'
}
$status = Field-P09Closure $state 'Status' '- '
Require-P09Closure ($status -in @('Closing','Done')) 'Unknown accepted P09 closure state.'
Expect-P09Closure $state 'P09Status' $status '- '
$package = Read-P09Closure 'planning/phase-09/verification.json' | ConvertFrom-Json
Require-P09Closure ($package.status -eq $status -and $package.userApproval -eq 'Approved' -and $package.reviewStatus -eq 'Approved' -and
    $package.V4 -eq 'Approved' -and $package.productionReady -eq 'NotGranted' -and $package.userScalarReview -eq 'Deferred' -and
    $package.userPostmanReview -eq 'Deferred' -and $package.educationalWalkthrough -eq 'Deferred' -and $package.humanLearningReview -eq 'Pending') 'Current RC package does not reflect D036 acceptance and its limits.'
for ($index=1; $index -le 7; $index++) {
    $step = Read-P09Closure ('planning/phase-09/steps/S{0:d2}.md' -f $index)
    foreach ($name in @('UserApproval','ReviewStatus','V4')) { Expect-P09Closure $step $name 'Approved' }
    Expect-P09Closure $step 'AcceptanceDecision' 'D036'
    Expect-P09Closure $step 'ExecutionStatus' 'Verified'
    Expect-P09Closure $step 'VerificationStatus' 'Passed'
    Expect-P09Closure $step 'Status' $(if ($status -eq 'Closing' -and $index -eq 7) {'Closing'} else {'Done'})
}
foreach ($path in @('planning/phase-09/handoffs/S07-to-Frontend.md','planning/phase-09/handoffs/S07-to-Hosting.md')) {
    $handoff = Read-P09Closure $path
    Expect-P09Closure $handoff 'Status' 'Draft'
    Expect-P09Closure $handoff 'TargetStatus' 'NotStarted'
    Expect-P09Closure $handoff 'ExecutionAuthorization' 'NotGranted'
}
if (Test-Path (Join-Path $Root '.git')) {
    $safeRoot = [IO.Path]::GetFullPath($Root).Replace('\','/')
    $paths = @('backend/src','backend/tests','backend/p09','backend/Dockerfile','backend/HawalekNow.slnx',
        'global.json','Directory.Build.props','NuGet.Config','.config/dotnet-tools.json','backend/Directory.Solution.targets','docker')
    # PR 17's squash on main keeps the pre-merge status fields. The actual merge and closure
    # commits are fixed in the historical P09 receipt kept on its preserved branch.
    $historicalMerge = 'b13b62ffea2aa259d14ceda8fdf36b1d10c66e50'
    $historicalClosure = 'c93cfb505e08c3020e3fd0073cc5d4b4912266cb'
    $ancestor = & {
        $PSNativeCommandUseErrorActionPreference = $false
        & git -c "safe.directory=$safeRoot" -C $Root merge-base $historicalMerge HEAD 2>$null
    }
    if ($status -eq 'Done' -and $ancestor -eq $historicalMerge) {
        $closureChanges = @(& git -c "safe.directory=$safeRoot" -C $Root diff --name-only $reviewed $historicalMerge -- @paths)
        Require-P09Closure ($LASTEXITCODE -eq 0 -and $closureChanges.Count -eq 0) 'D036 closure changed reviewed Backend code or runtime files.'
        $mergeChanges = @(& git -c "safe.directory=$safeRoot" -C $Root diff --name-only $historicalClosure $historicalMerge --)
        Require-P09Closure ($LASTEXITCODE -eq 0 -and $mergeChanges.Count -eq 0) 'P09 squash differs from its closure tree.'

        $archive = @('planning/phase-09')
        $diffModes = @(@{Arguments=@('--name-only')},@{Arguments=@('--cached','--name-only')})
        foreach ($mode in $diffModes) {
            $diffArguments = $mode.Arguments
            $archiveChanges = @(& git -c "safe.directory=$safeRoot" -C $Root diff @diffArguments $historicalMerge -- @archive)
            Require-P09Closure ($LASTEXITCODE -eq 0 -and $archiveChanges.Count -eq 0) 'P09 archive differs from the recorded merge.'
        }
        $archiveNew = @(& git -c "safe.directory=$safeRoot" -C $Root ls-files --others --exclude-standard -- @archive)
        Require-P09Closure ($LASTEXITCODE -eq 0 -and $archiveNew.Count -eq 0) 'P09 archive contains unrecorded files.'

        # P11 updates ActiveCustomer (profile, favorites, reports, analytics), the shared password policy and the Analytics test setup.
        # P12 adds the public discovery reads that the owner approved: result images, store products and site map lists.
        # Compare the protected contents with that exact snapshot. An edited file list cannot
        # authorize broader changes, and later commits can still add Frontend changes and evidence.
        $authorizedP12 = 'f802b451ee4900b5cec4ca5a5ed6b4158a64fe23'
        $currentPaths = @('backend') + @($paths | Where-Object { $_ -notlike 'backend/*' })
        $allowed = $false
        foreach ($baseline in @($historicalMerge,$authorizedP12)) {
            $comparison = & {
                $PSNativeCommandUseErrorActionPreference = $false
                foreach ($mode in $diffModes) {
                    $diffArguments = $mode.Arguments
                    $changes = @(& git -c "safe.directory=$safeRoot" -C $Root diff @diffArguments $baseline -- @currentPaths 2>$null)
                    if ($LASTEXITCODE -ne 0 -or $changes.Count) { return $false }
                }
                return $true
            }
            if ($comparison) {
                $allowed = $true
                break
            }
        }
        $newPaths = @(& git -c "safe.directory=$safeRoot" -C $Root ls-files --others --exclude-standard -- @currentPaths)
        Require-P09Closure ($LASTEXITCODE -eq 0 -and $allowed -and $newPaths.Count -eq 0) 'Current Backend changes are outside the authorized P12 snapshot.'
    } else {
        $changed = @(& git -c "safe.directory=$safeRoot" -C $Root diff --name-only $reviewed -- @paths)
        Require-P09Closure ($LASTEXITCODE -eq 0 -and $changed.Count -eq 0) 'D036 closure cannot change Business/code/tests/packages/SDK/migrations/HTTP or Docker runtime behavior.'
    }
}
if ($status -eq 'Closing') {
    Require-P09Closure ($record.closureStatus -eq 'Preparing') 'Preparing closure cannot claim verified final checks.'
    Expect-P09Closure $state 'ClosureStatus' 'Preparing' '- '
    Expect-P09Closure $closureText 'ClosureStatus' 'Preparing'
    Expect-P09Closure $state 'MergeStatus' 'Pending' '- '
    Expect-P09Closure $state 'PostMergeVerification' 'Pending' '- '
} else {
    Require-P09Closure ($record.closureStatus -eq 'Verified' -and $record.reviewedFreshReplay) 'P09 Done requires new closure verification, not reused delivery CI.'
    Expect-P09Closure $state 'ClosureStatus' 'Verified' '- '
    Expect-P09Closure $closureText 'ClosureStatus' 'Verified'
    Check-P09ClosureReplay $record.reviewedFreshReplay $reviewed 'workflow_dispatch' 'push'
    $fresh = Read-P09Closure $record.reviewedFreshReplay | ConvertFrom-Json
    $full = Read-P09Closure $fresh.fullProof | ConvertFrom-Json
    $runtime = Read-P09Closure $fresh.runtimeProof | ConvertFrom-Json
    Require-P09Closure ($full.id -ne 50298760766 -and $runtime.id -eq 50298760663 -and $runtime.attempt -gt 1) 'Fresh closure checks cannot reuse delivery runs/attempts.'
    foreach ($path in @('planning/phase-09/RC_REVIEW.md','planning/phase-09/DELIVERY_REPORT.md')) {
        $text = Read-P09Closure $path
        foreach ($pair in @(@('Status','Done'),@('AcceptanceDecision','D036'),@('UserApproval','Approved'),@('ReviewStatus','Approved'),@('V4','Approved'))) { Expect-P09Closure $text $pair[0] $pair[1] }
    }
    $mergeStatus = Field-P09Closure $state 'MergeStatus' '- '
    if ($mergeStatus -eq 'Merged') {
        Expect-P09Closure $state 'PostMergeVerification' 'Passed' '- '
        $merge = Read-P09Closure 'planning/phase-09/merge-verification.json' | ConvertFrom-Json
        Require-P09Closure ($merge.acceptance -eq 'D036' -and $merge.reviewedHead -eq $reviewed -and $merge.mergeMethod -eq 'squash' -and
            $merge.mergeSha -match '^[a-f0-9]{40}$' -and $merge.closureHead -match '^[a-f0-9]{40}$' -and $merge.postMergeVerification -eq 'Passed' -and
            $merge.closureHead -ne $reviewed -and $merge.mergeSha -ne $merge.closureHead -and $merge.mergeSha -ne $reviewed -and
            $merge.pr.number -eq 17 -and $merge.pr.state -eq 'closed' -and $merge.pr.merged -and $merge.pr.mergeCommitSha -eq $merge.mergeSha -and
            $merge.mainUpdate.fastForwardOnly -and $merge.mainUpdate.localHead -eq $merge.mergeSha -and $merge.mainUpdate.remoteHead -eq $merge.mergeSha -and
            $merge.mainUpdate.treeMatch -and $merge.featureBranchRetained -and $merge.priorBranchesRetained -and $merge.existingWorktreesRetained -and
            $merge.productionReady -eq 'NotGranted' -and $merge.frontendExecution -eq 'NotAuthorized' -and $merge.hostingExecution -eq 'NotAuthorized' -and
            $merge.userPersonalReview -eq 'Deferred' -and $merge.educationalWalkthrough -eq 'Deferred' -and $merge.humanLearningReview -eq 'Pending') 'Actual squash/main/branch/worktree/limit proof is required after merge.'
        Check-P09ClosureReplay $merge.closureReplay $merge.closureHead 'push' 'push'
        Check-P09ClosureReplay $merge.mainReplay $merge.mergeSha 'push' 'workflow_dispatch'
        $receipt = Read-P09Closure 'planning/phase-09/MERGE_RECEIPT.md'
        foreach ($pair in @(@('AcceptanceDecision','D036'),@('ReviewedHead',$reviewed),@('ClosureHead',$merge.closureHead),@('MergeSha',$merge.mergeSha),
            @('P09Status','Done'),@('P09Review','Approved'),@('PostMergeVerification','Passed'),@('ProductionReady','NotGranted'),
            @('FrontendExecution','NotAuthorized'),@('HostingExecution','NotAuthorized'),@('UserScalarReview','Deferred'),@('UserPostmanReview','Deferred'),
            @('EducationalWalkthrough','Deferred'),@('HumanLearningReview','Pending'))) { Expect-P09Closure $receipt $pair[0] $pair[1] }
    } else {
        Require-P09Closure ($mergeStatus -eq 'Pending') 'Unknown P09 merge state.'
        Expect-P09Closure $state 'PostMergeVerification' 'Pending' '- '
    }
}
Write-Output "PASS: D036 explicit technical P09 acceptance; state=$status; historical review/fresh closure/exact-head replay and merge receipt gates; production/Frontend/Hosting not authorized, personal/teaching Deferred."
