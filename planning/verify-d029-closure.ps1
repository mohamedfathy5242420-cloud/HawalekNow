param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$relative = 'docs/maintenance/dotnet10-security/'
function Read-SecurityClosure([string]$Path) { Get-Content -LiteralPath (Join-Path $Root $Path) -Raw }
function Require-SecurityClosure([bool]$Valid, [string]$Message) { if (-not $Valid) { throw $Message } }
function Field-SecurityClosure($Text, $Name, $Prefix = '') {
    $values = [regex]::Matches($Text, '(?m)^' + [regex]::Escape($Prefix + $Name) + ': ([^\r\n]+)\r?$')
    Require-SecurityClosure ($values.Count -eq 1) "Exactly one $Name required."
    $values[0].Groups[1].Value
}
function Hash-SecurityClosure($Path) {
    $text = [IO.File]::ReadAllText((Join-Path $Root $Path)).Replace("`r`n", "`n")
    [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($text))).ToLowerInvariant()
}
function CI-SecurityClosure($CI, $Head, $Event) {
    Require-SecurityClosure ($CI.headSha -eq $Head -and $CI.event -eq $Event -and $CI.status -eq 'completed' -and
        $CI.conclusion -eq 'success' -and $CI.jobs.Count -eq 3 -and
        @($CI.jobs | Where-Object { $_.status -ne 'completed' -or $_.conclusion -ne 'success' }).Count -eq 0) 'Exact-head three-job successful CI required.'
    Require-SecurityClosure ($CI.tests.passed -eq 890 -and $CI.tests.architecture -eq 55 -and $CI.tests.integration -eq 561 -and
        $CI.tests.unit -eq 274 -and $CI.tests.failed -eq 0 -and $CI.tests.skipped -eq 0) 'Full890 clean tests required; aborted/filtered counts are not proof.'
    Require-SecurityClosure ($CI.audit.projectsAudited -eq 7 -and $CI.audit.directAndTransitive -eq $true -and
        $CI.audit.moderateHighCritical -eq 0 -and $CI.audit.low -eq 0 -and $CI.audit.sourceFailureRejected -eq $true) 'Fresh complete audit required; unavailable source is not clean.'
}
$reviewed = '3ae396de74e23382b967cd3d5c6a5acdaf5cd230'
$decision = [regex]::Match((Read-SecurityClosure 'docs/DECISIONS.md'), '(?ms)^## D030 .*?(?=^## |\z)').Value
foreach ($pair in @(@('Status','Approved'),@('Scope','D029RepositoryAndTestedRuntimeImages'),@('ReviewedHead',$reviewed),@('AcceptanceBasis','ExplicitTechnicalEvidence'),@('MaintenanceUserApproval','Approved'),@('ClosureAuthorization','Approved'),@('MergeAuthorization','Approved'),@('MergeMethod','Squash'),@('MachineWideSdkRemediated','False'),@('NativeAttempt','Failed/Aborted'),@('ProductionCertification','NotGranted'),@('P07Execution','NotAuthorized'))) {
    Require-SecurityClosure ((Field-SecurityClosure $decision $pair[0]) -eq $pair[1]) ('Invalid D030 ' + $pair[0])
}
$record = Read-SecurityClosure ($relative + 'closure-verification.json') | ConvertFrom-Json
Require-SecurityClosure ($record.maintenance -eq 'D029' -and $record.acceptance -eq 'D030' -and $record.reviewedHead -eq $reviewed -and
    $record.acceptanceBasis -eq 'ExplicitTechnicalEvidence' -and $record.maintenanceApproval -eq 'Approved') 'Explicit maintenance acceptance required.'
Require-SecurityClosure ($record.closureStatus -eq 'PendingExactHeadCI' -and $record.mergeStatus -eq 'Pending' -and
    $record.postMergeVerification -eq 'Pending') 'Pre-merge snapshot cannot claim a future merge or post-merge result.'
Require-SecurityClosure ($record.globalHostRemediated -eq $false -and $record.productionCertification -eq $false -and
    $record.nativeAttemptStatus -eq 'Failed/Aborted' -and $record.nativeCounts.passed -eq 758 -and $record.nativeCounts.failed -eq 1 -and
    $record.nativeCounts.integrationNotRun -eq 131 -and $record.personalAndTeaching -eq 'Deferred' -and $record.humanLearning -eq 'Pending' -and
    $record.p06Status -eq 'Done/Approved' -and $record.p07Status -eq 'NotStarted' -and $record.p07Execution -eq 'NotAuthorized') 'Acceptance bounds/history/P07 changed.'
CI-SecurityClosure $record.reviewedHeadCi $reviewed 'pull_request'
Require-SecurityClosure ($record.reviewedCriticalSha256.PSObject.Properties.Name.Count -ge 20 -and
    $record.frozenEvidenceSha256.PSObject.Properties.Name.Count -eq 8) 'Reviewed-source and historical-evidence manifests cannot be omitted.'
Require-SecurityClosure ($record.localClosureAudit.status -eq 'Passed' -and $record.localClosureAudit.projects -eq 7 -and
    $record.localClosureAudit.findings -eq 0 -and $record.localClosureAudit.reportFixturesAccepted -eq 2 -and
    $record.localClosureAudit.reportFixturesRejected -eq 10) 'Closure local audit and gate fixtures required.'
foreach ($property in $record.reviewedCriticalSha256.PSObject.Properties) {
    Require-SecurityClosure ((Hash-SecurityClosure $property.Name) -eq $property.Value) ('Reviewed SDK/package/CI source changed: ' + $property.Name)
}
foreach ($property in $record.frozenEvidenceSha256.PSObject.Properties) {
    Require-SecurityClosure ((Hash-SecurityClosure ($relative + $property.Name)) -eq $property.Value) ('Historical evidence changed: ' + $property.Name)
}
$native = Read-SecurityClosure ($relative + 'native-attempt.json') | ConvertFrom-Json
Require-SecurityClosure ($native.status -eq 'Failed/Aborted' -and $native.passed -eq 758 -and $native.failed -eq 1 -and $native.integrationNotRun -eq 131) 'Failed Windows run cannot become Passed.'
$state = Read-SecurityClosure 'docs/CURRENT_STATE.md'
foreach ($pair in @(@('Status','Done'),@('ReviewStatus','Approved'),@('P07Status','NotStarted'),@('P07Handoff','Ready'))) {
    Require-SecurityClosure ((Field-SecurityClosure $state $pair[0] '- ') -eq $pair[1]) ('P06/P07 state changed: ' + $pair[0])
}
Require-SecurityClosure ((Field-SecurityClosure $state 'Maintenance') -eq 'D029' -and
    (Field-SecurityClosure $state 'MaintenanceAcceptance') -eq 'D030' -and
    (Field-SecurityClosure $state 'MaintenanceReview') -eq 'Approved') 'Current maintenance acceptance mismatch.'
$status = Field-SecurityClosure $state 'MaintenanceStatus'
Require-SecurityClosure ($status -in @('Closing','Done')) 'Invalid maintenance closure state.'
if ($status -eq 'Closing') {
    Require-SecurityClosure ((Field-SecurityClosure $state 'MaintenanceMerge') -eq 'ConditionalOnClosureGates') 'Merge must stay conditional before its receipt.'
} else {
    Require-SecurityClosure ((Field-SecurityClosure $state 'MaintenanceMerge') -eq 'Merged') 'Done requires an actual merge receipt.'
    $merge = Read-SecurityClosure ($relative + 'merge-verification.json') | ConvertFrom-Json
    $receipt = Read-SecurityClosure ($relative + 'MERGE_RECEIPT.md')
    Require-SecurityClosure ($merge.acceptance -eq 'D030' -and $merge.maintenance -eq 'D029' -and $merge.mergeMethod -eq 'squash' -and
        $merge.mergeSha -match '^[a-f0-9]{40}$' -and $merge.closureHead -match '^[a-f0-9]{40}$' -and
        $merge.postMergeVerification -eq 'Passed' -and $merge.pr.number -eq 14 -and $merge.pr.state -eq 'closed' -and $merge.pr.merged -eq $true -and
        $merge.pr.mergeCommitSha -eq $merge.mergeSha -and $merge.branchRetained -eq $true -and
        $merge.mainUpdate.localMain -eq $merge.mergeSha -and $merge.mainUpdate.remoteMain -eq $merge.mergeSha -and $merge.mainUpdate.treeMatch -eq $true -and
        $merge.globalHostRemediated -eq $false -and $merge.nativeAttemptStatus -eq 'Failed/Aborted' -and $merge.p07Status -eq 'NotStarted') 'Actual retained-branch squash, matching main and bounded receipt required.'
    CI-SecurityClosure $merge.closureCi $merge.closureHead 'pull_request'
    CI-SecurityClosure $merge.mainCi $merge.mergeSha 'push'
    $docker = $merge.docker
    Require-SecurityClosure ($docker.workflowHead -eq $merge.mergeSha -and $docker.binding.treeMatch -eq $true -and
        $docker.api.sourceHead -eq $merge.mergeSha -and $docker.storage.sourceHead -eq $merge.mergeSha -and
        $docker.api.status -eq 'Passed' -and $docker.api.artifacts -eq 'Passed' -and $docker.api.allowedCount -eq 671 -and $docker.api.forbiddenCount -ge 82 -and
        @($docker.api.forbidden).Count -eq 0 -and @($docker.api.missing).Count -eq 0 -and @($docker.api.unexpected).Count -eq 0 -and
        $docker.api.runtime.status -eq 'Passed' -and $docker.storage.status -eq 'Passed' -and $docker.storage.hostRestart -eq 'Passed' -and
        $docker.storage.restart -eq 'Passed' -and $docker.storage.recreate -eq 'Passed' -and $docker.storage.volumePreserved -eq $true -and
        $docker.storage.permissions -like 'Passed:*' -and $docker.storage.imageProfiles.Count -eq 3 -and
        $docker.storage.initialContainerId -ne $docker.storage.recreatedContainerId -and $docker.smoke -like 'Passed:*') 'Actual exact-merge image/runtime/storage proof required.'
    foreach ($package in @('Microsoft.AspNetCore.Identity.EntityFrameworkCore/10.0.16','Microsoft.Bcl.Cryptography/10.0.16')) {
        Require-SecurityClosure ($package -in $docker.api.runtime.publishedSecurityPackages) 'Published corrected package missing.'
    }
    Require-SecurityClosure (@($docker.api.runtime.shared | Where-Object { $_ -match '^(Microsoft.NETCore.App|Microsoft.AspNetCore.App) 10\.0\.16 ' }).Count -eq 2) 'Actual corrected shared runtimes required.'
    foreach ($pair in @(@('AcceptanceDecision','D030'),@('MergeSha',$merge.mergeSha),@('ClosureHead',$merge.closureHead),@('PostMergeVerification','Passed'),@('GlobalHostRemediated','False'),@('NativeAttempt','Failed/Aborted'),@('P07Status','NotStarted'))) {
        Require-SecurityClosure ((Field-SecurityClosure $receipt $pair[0]) -eq $pair[1]) ('Invalid actual receipt ' + $pair[0])
    }
}
$future = Join-Path $Root 'planning/phase-07'
Require-SecurityClosure (-not (Test-Path $future) -or @(Get-ChildItem $future -Recurse -File).Count -eq 0) 'P07 implementation unauthorized.'
Write-Output "PASS: D030 explicit bounded D029 approval; maintenance=$status; frozen Windows/host/P06 history, exact-head audit/CI receipt rules and P07 boundary. Recorded consistency only; runtime/GitHub are verified separately."
