param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
$fixture = Join-Path $Root ('tmp/p09-gates-' + [guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($fixture) | Out-Null
$paths = @('docs/CURRENT_STATE.md','docs/DECISIONS.md','planning/phase-08/merge-verification.json') +
    @(Get-ChildItem (Join-Path $Root 'planning/phase-09') -Recurse -File | ForEach-Object { [IO.Path]::GetRelativePath($Root, $_.FullName) })
if (Test-Path (Join-Path $Root 'planning/phase-09/verification.json')) {
    $package = Get-Content (Join-Path $Root 'planning/phase-09/verification.json') -Raw | ConvertFrom-Json
    foreach ($requirement in $package.requirements) {
        $paths += $requirement.review
        if ($requirement.PSObject.Properties.Name -contains 'tests') { $paths += $requirement.tests }
    }
}
foreach ($path in @($paths | Sort-Object -Unique)) {
    $target = Join-Path $fixture $path
    [IO.Directory]::CreateDirectory((Split-Path $target -Parent)) | Out-Null
    Copy-Item -LiteralPath (Join-Path $Root $path) -Destination $target
}
# D035 review rejection cases retain their original Pending state after D036.
if ((Get-Content (Join-Path $Root 'docs/CURRENT_STATE.md') -Raw) -match '(?m)^- AcceptanceDecision: D036\r?$') {
    $snapshots = Get-Content (Join-Path $Root 'planning/phase-09/reviewed/manifest.json') -Raw | ConvertFrom-Json
    foreach ($property in $snapshots.files.PSObject.Properties) {
        $target = Join-Path $fixture $property.Name
        [IO.Directory]::CreateDirectory((Split-Path $target -Parent)) | Out-Null
        Copy-Item (Join-Path $Root ('planning/phase-09/reviewed/' + $property.Name + '.txt')) $target -Force
    }
}
function Check-P09Fixture { & (Join-Path $PSScriptRoot 'verify-p09.ps1') -Root $fixture | Out-Null }
$script:p09Rejections = 0
function Reject-P09([string]$name, [string]$path, [scriptblock]$mutate) {
    $target = Join-Path $fixture $path
    $original = [IO.File]::ReadAllText($target)
    try {
        $modified = & $mutate $original
        if ($modified -eq $original) { throw "P09 mutation did not apply: $name" }
        [IO.File]::WriteAllText($target, $modified)
        $rejected = $false
        try { Check-P09Fixture } catch { $rejected = $true }
        if (-not $rejected) { throw "Invalid P09 state accepted: $name" }
        $script:p09Rejections++
    } finally { [IO.File]::WriteAllText($target, $original) }
}
Check-P09Fixture
foreach ($field in @('UserApproval','ReviewStatus','V4')) {
    $script:p09Field = $field
    Reject-P09 "invented $field" 'docs/CURRENT_STATE.md' { param($text) $text.Replace('- ' + $script:p09Field + ': Pending', '- ' + $script:p09Field + ': Approved') }
}
foreach ($field in @('UserScalarReview','UserPostmanReview','EducationalWalkthrough')) {
    $script:p09Field = $field
    Reject-P09 "invented $field" 'docs/CURRENT_STATE.md' { param($text) $text.Replace('- ' + $script:p09Field + ': Deferred', '- ' + $script:p09Field + ': Passed') }
}
Reject-P09 'production certification' 'docs/CURRENT_STATE.md' { param($text) $text.Replace('- ProductionReady: NotGranted','- ProductionReady: Granted') }
Reject-P09 'self closure' 'docs/CURRENT_STATE.md' { param($text) [regex]::Replace($text, '(?m)^- Status: \w+', '- Status: Done') }
Reject-P09 'wrong baseline' 'docs/CURRENT_STATE.md' { param($text) $text.Replace('- BaseMain: 24de586ecc1ac51d88a0c33a640546e672235d16','- BaseMain: ' + ('a' * 40)) }
Reject-P09 'authorization absent' 'docs/DECISIONS.md' { param($text) $text.Replace('## D035 ', '## D099 ') }
Reject-P09 'invented merge permission' 'docs/DECISIONS.md' { param($text) [regex]::Replace($text, '(?ms)(^## D035 .*?MergeAuthorization:) NotAuthorized', '$1 Approved') }
$receipt = 'planning/phase-09/predecessor/P08-merge-verification.json'
Reject-P09 'unmerged predecessor' $receipt { param($text) $record = $text | ConvertFrom-Json; $record.pr.merged = $false; $record | ConvertTo-Json -Depth 50 }
Reject-P09 'wrong predecessor CI head' $receipt { param($text) $record = $text | ConvertFrom-Json; $record.ci.headSha = ('a' * 40); $record | ConvertTo-Json -Depth 50 }
Reject-P09 'predecessor CI failure' $receipt { param($text) $record = $text | ConvertFrom-Json; $record.ci.conclusion = 'failure'; $record | ConvertTo-Json -Depth 50 }
Reject-P09 'skipped predecessor step' $receipt { param($text) $record = $text | ConvertFrom-Json; $record.ci.jobs[0].steps[0].conclusion = 'skipped'; $record | ConvertTo-Json -Depth 50 }
Reject-P09 'incomplete predecessor tests' $receipt { param($text) $record = $text | ConvertFrom-Json; $record.tests.passed = 1076; $record | ConvertTo-Json -Depth 50 }
Reject-P09 'audit source unavailable' $receipt { param($text) $record = $text | ConvertFrom-Json; $record.audit.sourceFailureRejected = $false; $record | ConvertTo-Json -Depth 50 }
Reject-P09 'audit vulnerability' $receipt { param($text) $record = $text | ConvertFrom-Json; $record.audit.moderateHighCritical = 1; $record | ConvertTo-Json -Depth 50 }
Reject-P09 'branch removed' $receipt { param($text) $record = $text | ConvertFrom-Json; $record.featureBranchRetained = $false; $record | ConvertTo-Json -Depth 50 }
Reject-P09 'schedule staged' $receipt { param($text) $record = $text | ConvertFrom-Json; $record.scheduleStaged = $true; $record | ConvertTo-Json -Depth 50 }
Reject-P09 'inconsistent canonical receipt' 'planning/phase-08/merge-verification.json' { param($text) $text.Replace('49566625164','49566625165') }
Reject-P09 'inconsistent verification' 'planning/phase-09/steps/S01.md' { param($text)
    if ($text.Contains('ExecutionStatus: Verified')) { $text.Replace('VerificationStatus: Passed','VerificationStatus: Pending') }
    else { $text.Replace('VerificationStatus: Pending','VerificationStatus: Passed') }
}
Check-P09Fixture
if (Test-Path (Join-Path $fixture 'planning/phase-09/evidence/S01-ci.json')) {
    $ciPath = 'planning/phase-09/evidence/S01-ci.json'
    Reject-P09 'wrong source head' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.headSha=('a'*40); $record|ConvertTo-Json -Depth 50 }
    Reject-P09 'failed CI' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.conclusion='failure'; $record|ConvertTo-Json -Depth 50 }
    Reject-P09 'skipped CI step' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.jobs[0].steps[0].conclusion='skipped'; $record|ConvertTo-Json -Depth 50 }
    Reject-P09 'no matching tests' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.testLines[0]='No test matches the given filter'; $record|ConvertTo-Json -Depth 50 }
    Reject-P09 'missing assembly' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.testLines=@($record.testLines|Select-Object -First 2); $record|ConvertTo-Json -Depth 50 }
    Reject-P09 'unavailable fresh audit' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.audit.freshForcedLockedRestore=$false; $record|ConvertTo-Json -Depth 50 }
    Reject-P09 'uncovered abuse class' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.securityCoverage[0].passedCases=0; $record|ConvertTo-Json -Depth 50 }
    Reject-P09 'duplicate class coverage' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.securityCoverage[0].testClass=$record.securityCoverage[1].testClass; $record|ConvertTo-Json -Depth 50 }
    Reject-P09 'native summary does not match actual cases' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.testResults[0].passed=0; $record|ConvertTo-Json -Depth 50 }
    Reject-P09 'skipped native tests' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.testResults[0].skipped=1; $record|ConvertTo-Json -Depth 50 }
}
Check-P09Fixture
if (Test-Path (Join-Path $fixture 'planning/phase-09/evidence/S02-ci.json')) {
    $restorePath = 'planning/phase-09/evidence/S02-ci.json'
    Reject-P09 'restore case not executed' $restorePath { param($text) $record=$text|ConvertFrom-Json; $record.recoveryPassedCases=2; $record|ConvertTo-Json -Depth 50 }
    Reject-P09 'missing real restore summary' $restorePath { param($text) $record=$text|ConvertFrom-Json; $record.recoveryDrillLines=@($record.recoveryDrillLines|Where-Object {$_ -notmatch 'P09 restore drill:'}); $record|ConvertTo-Json -Depth 50 }
    Reject-P09 'schema inspection substituted for restore' $restorePath { param($text) $record=$text|ConvertFrom-Json; $record.recoveryDrillLines=@($record.recoveryDrillLines|ForEach-Object {$_.Replace('new independent restore','schema inspection only')}); $record|ConvertTo-Json -Depth 50 }
    Reject-P09 'empty restored data' $restorePath { param($text) $record=$text|ConvertFrom-Json; $record.recoveryDrillLines=@($record.recoveryDrillLines|ForEach-Object {[regex]::Replace($_,'tables=\d+, rows=\d+','tables=0, rows=0')}); $record|ConvertTo-Json -Depth 50 }
    Reject-P09 'wrong recovery source' $restorePath { param($text) $record=$text|ConvertFrom-Json; $record.headSha=('a'*40); $record|ConvertTo-Json -Depth 50 }
    Reject-P09 'failed recovery CI' $restorePath { param($text) $record=$text|ConvertFrom-Json; $record.conclusion='failure'; $record|ConvertTo-Json -Depth 50 }
    Reject-P09 'recovery tests skipped' $restorePath { param($text) $record=$text|ConvertFrom-Json; $record.testResults[1].skipped=1; $record|ConvertTo-Json -Depth 50 }
    Reject-P09 'no matching recovery tests' $restorePath { param($text) $record=$text|ConvertFrom-Json; $record.testLines[1]='No test matches'; $record|ConvertTo-Json -Depth 50 }
}
Check-P09Fixture
if (Test-Path (Join-Path $fixture 'planning/phase-09/evidence/S03-ci.json')) {
    $journeyPath = 'planning/phase-09/evidence/S03-ci.json'
    Reject-P09 'mock substituted for actual Postman' $journeyPath { param($text) $record=$text|ConvertFrom-Json; $record.journey.kind='Mock collection shape'; $record|ConvertTo-Json -Depth 60 }
    Reject-P09 'journey from another source' $journeyPath { param($text) $record=$text|ConvertFrom-Json; $record.journey.sourceHead=('a'*40); $record|ConvertTo-Json -Depth 60 }
    Reject-P09 'failed journey' $journeyPath { param($text) $record=$text|ConvertFrom-Json; $record.journey.status='Failed'; $record|ConvertTo-Json -Depth 60 }
    Reject-P09 'unvalidated HTTPS journey' $journeyPath { param($text) $record=$text|ConvertFrom-Json; $record.journey.tlsCertificateValidation=$false; $record|ConvertTo-Json -Depth 60 }
    Reject-P09 'missing real migrations' $journeyPath { param($text) $record=$text|ConvertFrom-Json; $record.journey.migrationCount=0; $record|ConvertTo-Json -Depth 60 }
    Reject-P09 'unowned journey cleanup' $journeyPath { param($text) $record=$text|ConvertFrom-Json; $record.journey.ownedContainersRemoved=$false; $record|ConvertTo-Json -Depth 60 }
    Reject-P09 'partial collection' $journeyPath { param($text) $record=$text|ConvertFrom-Json; $record.journey.postman.allRequestsExecuted=$false; $record|ConvertTo-Json -Depth 60 }
    Reject-P09 'polls counted as distinct requests' $journeyPath { param($text) $record=$text|ConvertFrom-Json; $record.journey.postman.distinctRequests=87; $record|ConvertTo-Json -Depth 60 }
    Reject-P09 'failed Postman assertion' $journeyPath { param($text) $record=$text|ConvertFrom-Json; $record.journey.postman.assertions.failed=1; $record|ConvertTo-Json -Depth 60 }
    Reject-P09 'skipped Postman assertion' $journeyPath { param($text) $record=$text|ConvertFrom-Json; $record.journey.postman.assertions.skipped=1; $record|ConvertTo-Json -Depth 60 }
    Reject-P09 'zero matching requests' $journeyPath { param($text) $record=$text|ConvertFrom-Json; $record.journey.postman.requests.executed=0; $record|ConvertTo-Json -Depth 60 }
    Reject-P09 'missing private merchant boundary' $journeyPath { param($text) $record=$text|ConvertFrom-Json; foreach($sample in $record.journey.postman.samples){if($sample.name -eq 'Merchant private report denied'){$sample.name='Unrelated request'}}; $record|ConvertTo-Json -Depth 60 }
    Reject-P09 'individual skipped assertion hidden by total' $journeyPath { param($text) $record=$text|ConvertFrom-Json; $record.journey.postman.samples[0].assertions[0].skipped=$true; $record|ConvertTo-Json -Depth 60 }
    Reject-P09 'individual script error hidden by total' $journeyPath { param($text) $record=$text|ConvertFrom-Json; $record.journey.postman.samples[0].executionErrors=1; $record|ConvertTo-Json -Depth 60 }
    Reject-P09 'time boundaries not executed' $journeyPath { param($text) $record=$text|ConvertFrom-Json; $record.timeBoundaryCoverage[0].passedCases=0; $record|ConvertTo-Json -Depth 60 }
}
Check-P09Fixture
if (Test-Path (Join-Path $fixture 'planning/phase-09/evidence/S04-ci.json')) {
    $performancePath = 'planning/phase-09/evidence/S04-ci.json'
    Reject-P09 'performance case not executed' $performancePath { param($text) $record=$text|ConvertFrom-Json; $record.performancePassedCases=0; $record|ConvertTo-Json -Depth 70 }
    Reject-P09 'performance from another source' $performancePath { param($text) $record=$text|ConvertFrom-Json; $record.performance.sourceHead=('a'*40); $record|ConvertTo-Json -Depth 70 }
    Reject-P09 'failed measurement called passed' $performancePath { param($text) $record=$text|ConvertFrom-Json; $record.performance.status='Failed'; $record|ConvertTo-Json -Depth 70 }
    Reject-P09 'missing diverse data' $performancePath { param($text) $record=$text|ConvertFrom-Json; $record.performance.dataset.analyticsRows=0; $record|ConvertTo-Json -Depth 70 }
    Reject-P09 'missing workload' $performancePath { param($text) $record=$text|ConvertFrom-Json; $record.performance.http=@($record.performance.http|Where-Object name -ne 'Search'); $record|ConvertTo-Json -Depth 70 }
    Reject-P09 'zero performance samples' $performancePath { param($text) $record=$text|ConvertFrom-Json; $record.performance.http[0].samples=0; $record|ConvertTo-Json -Depth 70 }
    Reject-P09 'moved performance limit' $performancePath { param($text) $record=$text|ConvertFrom-Json; $record.performance.http[0].p95LimitMs=20000; $record|ConvertTo-Json -Depth 70 }
    Reject-P09 'failed HTTP performance hidden' $performancePath { param($text) $record=$text|ConvertFrom-Json; $record.performance.http[0].errors=1; $record|ConvertTo-Json -Depth 70 }
    Reject-P09 'fabricated throughput' $performancePath { param($text) $record=$text|ConvertFrom-Json; $record.performance.http[0].throughput=999999; $record|ConvertTo-Json -Depth 70 }
    Reject-P09 'SMTP batch not delivered' $performancePath { param($text) $record=$text|ConvertFrom-Json; $record.performance.jobs.outbox.smtpAccepted=24; $record|ConvertTo-Json -Depth 70 }
    Reject-P09 'Outbox only enqueued' $performancePath { param($text) $record=$text|ConvertFrom-Json; $record.performance.jobs.outbox.sent=0; $record|ConvertTo-Json -Depth 70 }
    Reject-P09 'search jobs not measured' $performancePath { param($text) $record=$text|ConvertFrom-Json; $record.performance.jobs.search.samples=0; $record|ConvertTo-Json -Depth 70 }
    Reject-P09 'missing actual SQL plans' $performancePath { param($text) $record=$text|ConvertFrom-Json; $record.performancePlans=@(); $record|ConvertTo-Json -Depth 70 }
    Reject-P09 'SQL plan checksum mismatch' $performancePath { param($text) $record=$text|ConvertFrom-Json; $record.performancePlans[0].xmlSha256=('a'*64); $record|ConvertTo-Json -Depth 70 }
    Reject-P09 'schema inventory replaced measured queries' $performancePath { param($text) $record=$text|ConvertFrom-Json; foreach($plan in $record.performancePlans){$plan.sql='SELECT name FROM sys.indexes'}; $record|ConvertTo-Json -Depth 70 }
}
Check-P09Fixture
if (Test-Path (Join-Path $fixture 'planning/phase-09/evidence/S05-ci.json')) {
    $cleanPath = 'planning/phase-09/evidence/S05-ci.json'
    Reject-P09 'packaging regression not executed' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.packagingRegression.kind='Source text only'; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'old packaging failure not reproduced' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.packagingRegression.before.readExitCode=0; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'current public configuration unreadable' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.packagingRegression.after.readExitCode=1; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'permission probes left running' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.ownedPermissionProbesRemoved=$false; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'workspace substituted for clean clone' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.kind='Workspace image smoke'; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'different clone revision' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.clone.headSha=('a'*40); $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'shared git object store' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.clone.independentGitObjects=$false; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'local inputs in clean clone' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.clone.localInputsBeforeBootstrap=1; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'copied bin or obj' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.freshBootstrap.copiedBinObjOrNodeModules=$true; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'stale clean-room restore' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.freshBootstrap.forcedLockedRestore=$false; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'clean-room audit finding' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.freshBootstrap.directAndTransitiveFindings=1; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'npm installation hooks enabled' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.freshBootstrap.npmInstallHooks=$true; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'reused application image' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.images[0].noCache=$false; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'image from different source' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.images[0].sourceHead=('a'*40); $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'missing fresh image' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.images=@($record.cleanRoom.images|Select-Object -First 1); $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'failed Docker clean bootstrap' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.status='Failed'; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'original application resources reused' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.resources.existingApplicationResourcesUsed=$true; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'non-loopback SMTP weakening' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.developmentSmtp.loopbackHost='mail'; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'partial Docker journey' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.postman.allRequestsExecuted=$false; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'Docker journey assertion skipped' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.postman.assertions.skipped=1; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'root Docker runtime' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.runtime.uid=0; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'writable application root' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.runtime.readOnlyRootfs=$false; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'old actual Docker runtime' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.runtime.aspNetCore='10.0.8'; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'private files permission drift' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.runtime.privateFiles600=$false; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'persistence recreated by reseeding' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.persistence.reseeded=$true; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'persistence recreated by fresh login' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.persistence.reloggedIn=$true; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'protected CSRF state lost' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.persistence.oldProtectedCsrfReachedBusinessConflict=$false; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'private attachment changed after recreation' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.persistence.attachmentSha256Unchanged=$false; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'unverified owned resource cleanup' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.ownedResourcesRemoved=$false; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'host relay exposed beyond loopback' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.resources.hostAccessLoopbackOnly=$false; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'owned relays left running' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.ownedRelaysStopped=$false; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'production email falsely certified' $cleanPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.productionConfigurationProbe.productionMailTested=$true; $record|ConvertTo-Json -Depth 80 }
}
Check-P09Fixture
if (Test-Path (Join-Path $fixture 'planning/phase-09/evidence/S06-ci.json')) {
    $docsPath = 'planning/phase-09/evidence/S06-ci.json'
    Reject-P09 'documentation from different source' $docsPath { param($text) $record=$text|ConvertFrom-Json; $record.documentationStatic.sourceHead=('a'*40); $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'uncommitted documentation source' $docsPath { param($text) $record=$text|ConvertFrom-Json; $record.documentationStatic.sourceHasUncommittedChanges=$true; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'documentation links not checked' $docsPath { param($text) $record=$text|ConvertFrom-Json; $record.documentationStatic.localLinksChecked=0; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'configuration inventory omitted' $docsPath { param($text) $record=$text|ConvertFrom-Json; $record.documentationStatic.documentedConfigurationKeys=@(); $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'static check substituted for runtime' $docsPath { param($text) $record=$text|ConvertFrom-Json; $record.documentationStatic.runtimeExecutionClaimed=$true; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'mock substituted for HTTPS documentation' $docsPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.documentation.kind='Mock document'; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'walkthrough from different source' $docsPath { param($text) $record=$text|ConvertFrom-Json; $record.journey.documentation.sourceHead=('a'*40); $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'walkthrough requests not executed' $docsPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.documentation.networkRequests=0; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'walkthrough check omitted' $docsPath { param($text) $record=$text|ConvertFrom-Json; $record.cleanRoom.bootstrap.documentation.checks=@($record.cleanRoom.bootstrap.documentation.checks|Select-Object -Skip 1); $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'walkthrough failed check hidden' $docsPath { param($text) $record=$text|ConvertFrom-Json; $record.journey.documentation.checks[0].passed=$false; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'walkthrough certificate validation disabled' $docsPath { param($text) $record=$text|ConvertFrom-Json; $record.journey.documentation.tlsCertificateValidation=$false; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'OpenAPI regression not executed' $docsPath { param($text) $record=$text|ConvertFrom-Json; $record.documentationTestCoverage[1].passedCases=0; $record|ConvertTo-Json -Depth 80 }
    Reject-P09 'technical walkthrough recast as personal trial' $docsPath { param($text) $record=$text|ConvertFrom-Json; $record.journey.documentation.personalTrial='Passed'; $record|ConvertTo-Json -Depth 80 }
}
if (Test-Path (Join-Path $fixture 'planning/phase-09/steps/S07.md')) {
    $packagePath = 'planning/phase-09/verification.json'
    Reject-P09 'RC grants user approval' $packagePath {param($text) $x=$text|ConvertFrom-Json; $x.userApproval='Approved'; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC grants production readiness' $packagePath {param($text) $x=$text|ConvertFrom-Json; $x.productionReady='Granted'; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC claims personal trial' $packagePath {param($text) $x=$text|ConvertFrom-Json; $x.userScalarReview='Passed'; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC is no longer draft' $packagePath {param($text) $x=$text|ConvertFrom-Json; $x.pr.draft=$false; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC omits requirement' $packagePath {param($text) $x=$text|ConvertFrom-Json; $x.requirements=@($x.requirements|Select-Object -Skip 1); $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC links absent review' $packagePath {param($text) $x=$text|ConvertFrom-Json; $x.requirements[0].review='absent-review.md'; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC links absent test' $packagePath {param($text) $x=$text|ConvertFrom-Json; ($x.requirements|Where-Object id -eq 'REQ-Identity').tests='absent-test.cs'; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC claims frontend implemented' $packagePath {param($text) $x=$text|ConvertFrom-Json; ($x.requirements|Where-Object id -eq 'REQ-Frontend').status='Done'; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC omits known issues' $packagePath {param($text) $x=$text|ConvertFrom-Json; $x.knownIssues=@(); $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC hides mail duplication' $packagePath {param($text) $x=$text|ConvertFrom-Json; $x.limits.externalMailDuplicationPossible=$false; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC invents retention decision' $packagePath {param($text) $x=$text|ConvertFrom-Json; $x.limits.finalReportRetention='Approved'; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC claims production SLA' $packagePath {param($text) $x=$text|ConvertFrom-Json; $x.limits.productionSla=$true; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC claims new migrations' $packagePath {param($text) $x=$text|ConvertFrom-Json; $x.newMigrations=1; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'frontend handoff grants execution' 'planning/phase-09/handoffs/S07-to-Frontend.md' {param($text) $text.Replace('ExecutionAuthorization: NotGranted','ExecutionAuthorization: Granted')}
    Reject-P09 'hosting handoff ready' 'planning/phase-09/handoffs/S07-to-Hosting.md' {param($text) $text.Replace('Status: Draft','Status: Ready')}
}
if (Test-Path (Join-Path $fixture 'planning/phase-09/evidence/S07-ci.json')) {
    $fullPath = 'planning/phase-09/evidence/S07-ci.json'
    $runtimePath = 'planning/phase-09/evidence/S07-runtime-ci.json'
    Reject-P09 'RC full proof from PR instead of exact push' $fullPath {param($text) $x=$text|ConvertFrom-Json; $x.event='pull_request'; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC full suite filtered' $fullPath {param($text) $x=$text|ConvertFrom-Json; ($x.testResults|Where-Object project -eq 'Integration').passed=50; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC full suite skipped case' $fullPath {param($text) $x=$text|ConvertFrom-Json; $x.testResults[0].skipped=1; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC native summary missing' $fullPath {param($text) $x=$text|ConvertFrom-Json; $x.testResults[0].rawSummary=''; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC failed full job hidden' $fullPath {param($text) $x=$text|ConvertFrom-Json; $x.jobs[0].conclusion='failure'; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC full audit unavailable' $fullPath {param($text) $x=$text|ConvertFrom-Json; $x.audit.sourceFailureRejected=$false; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC security group not executed' $fullPath {param($text) $x=$text|ConvertFrom-Json; $x.securityCoverage[0].passedCases=0; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC full recovery not executed' $fullPath {param($text) $x=$text|ConvertFrom-Json; $x.recoveryPassedCases=0; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC full performance not executed' $fullPath {param($text) $x=$text|ConvertFrom-Json; $x.performancePassedCases=0; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC archived plan checksum differs' $fullPath {param($text) $x=$text|ConvertFrom-Json; $x.performancePlans[0].xmlSha256='a'*64; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC package source differs' 'planning/phase-09/verification.json' {param($text) $x=$text|ConvertFrom-Json; $x.packageSourceHead='a'*40; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC runtime source differs' $runtimePath {param($text) $x=$text|ConvertFrom-Json; $x.headSha='a'*40; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC runtime from PR' $runtimePath {param($text) $x=$text|ConvertFrom-Json; $x.event='pull_request'; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC recovery not executed' $runtimePath {param($text) $x=$text|ConvertFrom-Json; $x.recoveryPassedCases=0; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC performance from another source' $runtimePath {param($text) $x=$text|ConvertFrom-Json; $x.performance.sourceHead='a'*40; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC performance failed samples' $runtimePath {param($text) $x=$text|ConvertFrom-Json; $x.performance.http[0].errors=1; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC partial Postman journey' $runtimePath {param($text) $x=$text|ConvertFrom-Json; $x.journey.postman.distinctRequests=87; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC cleanroom persistence omitted' $runtimePath {param($text) $x=$text|ConvertFrom-Json; $x.cleanRoom.bootstrap.persistence.apiRecreated=$false; $x|ConvertTo-Json -Depth 80}
    Reject-P09 'RC documentation walkthrough omitted' $runtimePath {param($text) $x=$text|ConvertFrom-Json; $x.cleanRoom.bootstrap.documentation.checks=@(); $x|ConvertTo-Json -Depth 80}
}
Check-P09Fixture
Write-Output "PASS: P09 execution baseline; $script:p09Rejections invalid authorization/approval/production/predecessor/audit/preservation/evidence claims rejected. No runtime or user approval inferred."
exit 0
