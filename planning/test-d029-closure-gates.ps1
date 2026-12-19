param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
$relative = 'docs/maintenance/dotnet10-security/'
$fixture = Join-Path $Root ('tmp/d029-closure-fixture-' + [guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($fixture) | Out-Null
$record = Get-Content (Join-Path $Root ($relative + 'closure-verification.json')) -Raw | ConvertFrom-Json
$files = @('docs/DECISIONS.md','docs/CURRENT_STATE.md',($relative + 'closure-verification.json'),($relative + 'docker-ci-verification.json'))
$files += @($record.reviewedCriticalSha256.PSObject.Properties.Name)
$files += @($record.frozenEvidenceSha256.PSObject.Properties.Name | ForEach-Object { $relative + $_ })
foreach ($file in @($files | Sort-Object -Unique)) {
    $target = Join-Path $fixture $file
    [IO.Directory]::CreateDirectory((Split-Path $target -Parent)) | Out-Null
    Copy-Item -LiteralPath (Join-Path $Root $file) -Destination $target
}
foreach ($file in @('merge-verification.json','MERGE_RECEIPT.md')) {
    if (Test-Path (Join-Path $Root ($relative + $file))) { Copy-Item (Join-Path $Root ($relative + $file)) (Join-Path $fixture ($relative + $file)) }
}
if ((Get-Content (Join-Path $Root 'docs/CURRENT_STATE.md') -Raw) -match '(?m)^- Phase: P0[789]\r?$') {
    Copy-Item (Join-Path $Root 'planning/phase-07/predecessor/base-state.txt') (Join-Path $fixture 'docs/CURRENT_STATE.md') -Force
}
if ((Get-Content (Join-Path $Root 'docs/CURRENT_STATE.md') -Raw) -match '(?m)^- Phase: P09\r?$') {
    # These are historical D029 inputs, not the current P09 packaging/workflow.
    # The unchanged closure verifier checks them against D030's SHA256 manifest.
    foreach ($pair in @(@('Dockerfile.txt','backend/Dockerfile'),@('p01-baseline.yml.txt','.github/workflows/p01-baseline.yml'))) {
        Copy-Item (Join-Path $Root ('planning/phase-09/predecessor/d029-reviewed/' + $pair[0])) (Join-Path $fixture $pair[1]) -Force
    }
}
function Check-D029 { & (Join-Path $PSScriptRoot 'verify-d029-closure.ps1') -Root $fixture | Out-Null }
function Write-D029($Path, $Text) { [IO.File]::WriteAllText((Join-Path $fixture $Path), $Text, [Text.UTF8Encoding]::new($false)) }
$rejected = 0
function Reject-D029($Name, $Path, [scriptblock]$Change) {
    $original = [IO.File]::ReadAllText((Join-Path $fixture $Path))
    $changed = & $Change $original
    if ($changed -eq $original) { throw "Fixture mutation did not apply: $Name" }
    Write-D029 $Path $changed
    $failed = $false
    try { Check-D029 } catch { $failed = $true }
    Write-D029 $Path $original
    if (-not $failed) { throw "D029 gate accepted invalid case: $Name" }
    $script:rejected++
}
Check-D029
Reject-D029 'approval absent' 'docs/DECISIONS.md' { param($s) $s -replace '(?m)^MaintenanceUserApproval: Approved\r?$','MaintenanceUserApproval: Pending' }
Reject-D029 'global host falsely fixed' ($relative+'closure-verification.json') { param($s) $x=$s|ConvertFrom-Json;$x.globalHostRemediated=$true;$x|ConvertTo-Json -Depth 30 }
Reject-D029 'production certification' ($relative+'closure-verification.json') { param($s) $x=$s|ConvertFrom-Json;$x.productionCertification=$true;$x|ConvertTo-Json -Depth 30 }
Reject-D029 'wrong reviewed head' ($relative+'closure-verification.json') { param($s) $s.Replace('3ae396de74e23382b967cd3d5c6a5acdaf5cd230',('1'*40)) }
Reject-D029 'future merge preclaimed' ($relative+'closure-verification.json') { param($s) $x=$s|ConvertFrom-Json;$x.mergeStatus='Merged';$x|ConvertTo-Json -Depth 30 }
Reject-D029 'future post-check preclaimed' ($relative+'closure-verification.json') { param($s) $x=$s|ConvertFrom-Json;$x.postMergeVerification='Passed';$x|ConvertTo-Json -Depth 30 }
Reject-D029 'native falsely passed' ($relative+'native-attempt.json') { param($s) $s.Replace('Failed/Aborted','Passed') }
Reject-D029 'native count changed' ($relative+'native-attempt.json') { param($s) $x=$s|ConvertFrom-Json;$x.passed=890;$x|ConvertTo-Json -Depth 30 }
Reject-D029 'SDK/package source changed' 'global.json' { param($s) $s.Replace('10.0.405','10.0.401') }
Reject-D029 'historical Docker packaging changed' 'backend/Dockerfile' { param($s) $s + "`n# changed historical packaging`n" }
Reject-D029 'historical CI workflow changed' '.github/workflows/p01-baseline.yml' { param($s) $s + "`n# changed historical workflow`n" }
Reject-D029 'reviewed CI skipped' ($relative+'closure-verification.json') { param($s) $x=$s|ConvertFrom-Json;$x.reviewedHeadCi.tests.skipped=1;$x|ConvertTo-Json -Depth 30 }
Reject-D029 'reviewed CI failed' ($relative+'closure-verification.json') { param($s) $x=$s|ConvertFrom-Json;$x.reviewedHeadCi.jobs[0].conclusion='failure';$x|ConvertTo-Json -Depth 30 }
Reject-D029 'audit finding' ($relative+'closure-verification.json') { param($s) $x=$s|ConvertFrom-Json;$x.reviewedHeadCi.audit.moderateHighCritical=1;$x|ConvertTo-Json -Depth 30 }
Reject-D029 'audit source unavailable' ($relative+'closure-verification.json') { param($s) $x=$s|ConvertFrom-Json;$x.reviewedHeadCi.audit.sourceFailureRejected=$false;$x|ConvertTo-Json -Depth 30 }
Reject-D029 'incomplete project audit' ($relative+'closure-verification.json') { param($s) $x=$s|ConvertFrom-Json;$x.localClosureAudit.projects=6;$x|ConvertTo-Json -Depth 30 }
Reject-D029 'P06 reopened' 'docs/CURRENT_STATE.md' { param($s) $s -replace '(?m)^- Status: Done\r?$','- Status: InReview' }
Reject-D029 'P07 started' 'docs/CURRENT_STATE.md' { param($s) $s.Replace('- P07Status: NotStarted','- P07Status: InProgress') }
$state = [IO.File]::ReadAllText((Join-Path $fixture 'docs/CURRENT_STATE.md'))
$closing = $state.Replace('MaintenanceStatus: Done','MaintenanceStatus: Closing').Replace('MaintenanceMerge: Merged','MaintenanceMerge: ConditionalOnClosureGates')
Write-D029 'docs/CURRENT_STATE.md' $closing
Check-D029
Reject-D029 'done without valid receipt' 'docs/CURRENT_STATE.md' { param($s) $s.Replace('MaintenanceStatus: Closing','MaintenanceStatus: Done') }
$closureHead = 'b' * 40
$mergeHead = 'a' * 40
$closureCI = $record.reviewedHeadCi | ConvertTo-Json -Depth 30 | ConvertFrom-Json
$closureCI.headSha = $closureHead
$mainCI = $record.reviewedHeadCi | ConvertTo-Json -Depth 30 | ConvertFrom-Json
$mainCI.headSha = $mergeHead
$mainCI.event = 'push'
$docker = Get-Content (Join-Path $fixture ($relative+'docker-ci-verification.json')) -Raw | ConvertFrom-Json
$docker.workflowHead = $mergeHead
$docker.event = 'push'
$docker.binding.workflowHead = $mergeHead
$docker.binding.checkoutHead = $mergeHead
$docker.api.sourceHead = $mergeHead
$docker.storage.sourceHead = $mergeHead
$mock = [ordered]@{maintenance='D029';acceptance='D030';mergeMethod='squash';mergeSha=$mergeHead;closureHead=$closureHead;postMergeVerification='Passed';branchRetained=$true;globalHostRemediated=$false;nativeAttemptStatus='Failed/Aborted';p07Status='NotStarted';pr=@{number=14;state='closed';merged=$true;mergeCommitSha=$mergeHead};mainUpdate=@{localMain=$mergeHead;remoteMain=$mergeHead;treeMatch=$true};closureCi=$closureCI;mainCi=$mainCI;docker=$docker}
Write-D029 ($relative+'merge-verification.json') ($mock|ConvertTo-Json -Depth 40)
Write-D029 ($relative+'MERGE_RECEIPT.md') "AcceptanceDecision: D030`nMergeSha: $mergeHead`nClosureHead: $closureHead`nPostMergeVerification: Passed`nGlobalHostRemediated: False`nNativeAttempt: Failed/Aborted`nP07Status: NotStarted`n"
Write-D029 'docs/CURRENT_STATE.md' ($closing.Replace('MaintenanceStatus: Closing','MaintenanceStatus: Done').Replace('MaintenanceMerge: ConditionalOnClosureGates','MaintenanceMerge: Merged'))
Check-D029
$mergePath = $relative+'merge-verification.json'
Reject-D029 'wrong closure CI head' $mergePath {param($s) $x=$s|ConvertFrom-Json;$x.closureCi.headSha='c'*40;$x|ConvertTo-Json -Depth 40}
Reject-D029 'wrong main CI head' $mergePath {param($s) $x=$s|ConvertFrom-Json;$x.mainCi.headSha='c'*40;$x|ConvertTo-Json -Depth 40}
Reject-D029 'wrong main CI event' $mergePath {param($s) $x=$s|ConvertFrom-Json;$x.mainCi.event='pull_request';$x|ConvertTo-Json -Depth 40}
Reject-D029 'failed main job' $mergePath {param($s) $x=$s|ConvertFrom-Json;$x.mainCi.jobs[0].conclusion='failure';$x|ConvertTo-Json -Depth 40}
Reject-D029 'post-merge audit finding' $mergePath {param($s) $x=$s|ConvertFrom-Json;$x.mainCi.audit.moderateHighCritical=1;$x|ConvertTo-Json -Depth 40}
Reject-D029 'unverified main tree' $mergePath {param($s) $x=$s|ConvertFrom-Json;$x.mainUpdate.treeMatch=$false;$x|ConvertTo-Json -Depth 40}
Reject-D029 'PR not merged' $mergePath {param($s) $x=$s|ConvertFrom-Json;$x.pr.merged=$false;$x|ConvertTo-Json -Depth 40}
Reject-D029 'uncorrected runtime' $mergePath {param($s) $x=$s|ConvertFrom-Json;$x.docker.api.runtime.shared=@('Microsoft.NETCore.App 10.0.12 [/old]','Microsoft.AspNetCore.App 10.0.12 [/old]');$x|ConvertTo-Json -Depth 40}
Reject-D029 'uncorrected published package' $mergePath {param($s) $x=$s|ConvertFrom-Json;$x.docker.api.runtime.publishedSecurityPackages=@('Microsoft.Bcl.Cryptography/10.0.2');$x|ConvertTo-Json -Depth 40}
Reject-D029 'storage volume missing' $mergePath {param($s) $x=$s|ConvertFrom-Json;$x.docker.storage.volumePreserved=$false;$x|ConvertTo-Json -Depth 40}
Reject-D029 'global host mislabelled fixed' $mergePath {param($s) $x=$s|ConvertFrom-Json;$x.globalHostRemediated=$true;$x|ConvertTo-Json -Depth 40}
Reject-D029 'post-merge P07 started' $mergePath {param($s) $x=$s|ConvertFrom-Json;$x.p07Status='InProgress';$x|ConvertTo-Json -Depth 40}
Write-Output "PASS: actual D029 state plus closing and synthetic merged baselines accepted; $script:rejected invalid acceptance/history/audit/head/runtime/storage/merge/P07 claims rejected. Fixtures remain isolated in tmp."
