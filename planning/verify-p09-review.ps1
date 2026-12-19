param([string]$Root = (Split-Path $PSScriptRoot -Parent), [switch]$CapturedReview, [string]$ReplayPath)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
& (Join-Path $PSScriptRoot 'verify-p09-predecessor.ps1') -Root $Root
function Require-P09([bool]$condition, [string]$message) { if (-not $condition) { throw $message } }
function Read-P09Review([string]$Relative) {
    $snapshot = Join-Path $Root ('planning/phase-09/reviewed/' + $Relative + '.txt')
    if ($CapturedReview -and (Test-Path $snapshot)) { return Get-Content -LiteralPath $snapshot -Raw }
    Get-Content -LiteralPath (Join-Path $Root $Relative) -Raw
}
$replay = $null
if ($ReplayPath) {
    Require-P09 ($CapturedReview -and $ReplayPath.StartsWith('planning/phase-09/evidence/')) 'Actual-source replay is limited to D036 captured-review evidence.'
    $replay = Get-Content (Join-Path $Root $ReplayPath) -Raw | ConvertFrom-Json
    Require-P09 ($replay.sourceHead -match '^[a-f0-9]{40}$' -and $replay.fullEvent -in @('push','workflow_dispatch') -and
        $replay.runtimeEvent -in @('push','workflow_dispatch')) 'Replay needs an exact source and actual workflow events.'
    foreach ($path in @($replay.fullProof,$replay.runtimeProof,$replay.planDirectory)) {
        Require-P09 ($path.StartsWith('planning/phase-09/evidence/') -and -not $path.Contains('..')) 'Unsafe replay evidence path.'
    }
}

function Field-P09([string]$text, [string]$name, [string]$prefix = '') {
    $values = [regex]::Matches($text, '(?m)^' + [regex]::Escape($prefix + $name) + ': ([^\r\n]+)\r?$')
    Require-P09 ($values.Count -eq 1) "P09 requires exactly one $name"
    $values[0].Groups[1].Value
}
$state = Read-P09Review 'docs/CURRENT_STATE.md'
foreach ($pair in @(@('Phase','P09'),@('ExecutionMode','Phase'),@('ExecutionAuthorization','D035'),
    @('BaseMain','24de586ecc1ac51d88a0c33a640546e672235d16'),@('UserApproval','Pending'),@('ReviewStatus','Pending'),@('V4','Pending'),
    @('UserScalarReview','Deferred'),@('UserPostmanReview','Deferred'),@('EducationalWalkthrough','Deferred'),
    @('HumanLearningReview','Pending'),@('ProductionReady','NotGranted'),@('P08Status','Done'))) {
    Require-P09 ((Field-P09 $state $pair[0] '- ') -eq $pair[1]) "Invalid P09 state field: $($pair[0])"
}
$status = Field-P09 $state 'Status' '- '
Require-P09 ($status -in @('InProgress','InReview')) 'P09 cannot close or approve itself.'
Require-P09 ((Field-P09 $state 'P09Status' '- ') -eq $status) 'P09 phase status differs.'
$step = Field-P09 $state 'Step' '- '
Require-P09 ($step -match '^P09-S0[1-7]$') 'Unknown P09 step.'
$number = [int]$step.Substring(5)
Require-P09 ((Field-P09 $state 'ActiveStepFile' '- ') -eq ('planning/phase-09/steps/S{0:d2}.md' -f $number)) 'P09 active step file mismatch.'
if ($number -eq 7) {
    $packageRoot = 'planning/phase-09/'
    $package = Read-P09Review ($packageRoot + 'verification.json') | ConvertFrom-Json
    if ($replay) { $package.packageSourceHead = $replay.sourceHead }
    Require-P09 ($package.phase -eq 'P09' -and $package.authorization -eq 'D035' -and $package.status -eq $status -and
        $package.userApproval -eq 'Pending' -and $package.reviewStatus -eq 'Pending' -and $package.V4 -eq 'Pending' -and
        $package.productionReady -eq 'NotGranted' -and $package.userScalarReview -eq 'Deferred' -and
        $package.userPostmanReview -eq 'Deferred' -and $package.educationalWalkthrough -eq 'Deferred' -and
        $package.humanLearningReview -eq 'Pending' -and $package.pr.number -eq 17 -and $package.pr.draft -and
        $package.pr.state -eq 'open' -and $package.pr.base -eq 'main') 'S07 package cannot invent acceptance, personal review, production readiness or a different PR.'
    foreach ($path in @('DELIVERY_REPORT.md','RC_REVIEW.md','REQUIREMENTS_TRACEABILITY.md','KNOWN_ISSUES.md',
        'handoffs/S07-to-Frontend.md','handoffs/S07-to-Hosting.md')) {
        Require-P09 ((Test-Path (Join-Path $Root ($packageRoot + $path))) -and $path -in $package.packageFiles) "S07 package is incomplete: $path"
    }
    $required = @('P09-S01','P09-S02','P09-S03','P09-S04','P09-S05','P09-S06','P09-S07','REQ-Identity',
        'REQ-Merchant','REQ-Products','REQ-Search','REQ-Reports','REQ-Analytics','REQ-Reference','REQ-Architecture','REQ-Frontend','REQ-Hosting')
    Require-P09 ($package.requirements.Count -eq $required.Count -and
        ((@($package.requirements.id | Sort-Object -Unique) -join '|') -eq (@($required | Sort-Object) -join '|'))) 'S07 must map every P09 step and the approved Backend capabilities and deferred plans.'
    foreach ($requirement in $package.requirements) {
        Require-P09 (Test-Path (Join-Path $Root $requirement.review)) "Missing requirement review: $($requirement.id)"
        if ($requirement.PSObject.Properties.Name -contains 'tests') {
            Require-P09 (Test-Path (Join-Path $Root $requirement.tests)) "Missing requirement test source: $($requirement.id)"
        }
    }
    foreach ($id in @('REQ-Frontend','REQ-Hosting')) {
        Require-P09 ((@($package.requirements | Where-Object id -eq $id)[0]).status -eq 'Deferred') 'S07 cannot start or complete the deferred frontend/hosting scope.'
    }
    Require-P09 ($package.knownIssues.Count -eq 10 -and
        ((@($package.knownIssues | Sort-Object -Unique) -join '|') -eq ((@(1..10 | ForEach-Object {'KI{0:d2}' -f $_})) -join '|')) -and
        $package.dotnetPackageChanges -eq 0 -and $package.newMigrations -eq 0 -and
        $package.testedExistingMigrations -eq 33 -and $package.limits.mailpitDevelopmentOnly -and
        $package.limits.externalMailDuplicationPossible -and -not $package.limits.securityCertification -and
        -not $package.limits.productionSla -and $package.limits.finalReportRetention -eq 'Independent decision Pending') 'S07 must preserve package/migration facts and unresolved mail/retention/security/performance bounds.'
    foreach ($path in @('handoffs/S07-to-Frontend.md','handoffs/S07-to-Hosting.md')) {
        $handoff = Read-P09Review ($packageRoot + $path)
        Require-P09 ((Field-P09 $handoff 'Status') -eq 'Draft' -and (Field-P09 $handoff 'TargetStatus') -eq 'NotStarted' -and
            (Field-P09 $handoff 'ExecutionAuthorization') -eq 'NotGranted') 'S07 handoffs are planning drafts, not execution authorization.'
    }
}
for ($index = 1; $index -le 7; $index++) {
    $path = Join-Path $Root ('planning/phase-09/steps/S{0:d2}.md' -f $index)
    if ($index -gt $number) {
        Require-P09 (-not (Test-Path $path)) 'Future P09 step started before its predecessor gate.'
        continue
    }
    $record = Read-P09Review ('planning/phase-09/steps/S{0:d2}.md' -f $index)
    foreach ($pair in @(@('Phase','P09'),@('Authorization','D035'),@('ExecutionMode','Phase'),@('UserApproval','Pending'),@('ReviewStatus','Pending'),@('V4','Pending'))) {
        Require-P09 ((Field-P09 $record $pair[0]) -eq $pair[1]) "Invalid step $index field: $($pair[0])"
    }
    $execution = Field-P09 $record 'ExecutionStatus'
    $verification = Field-P09 $record 'VerificationStatus'
    Require-P09 ($execution -in @('InProgress','Verified') -and $verification -in @('Pending','Passed','Failed','Unavailable')) 'Invalid technical verification state.'
    Require-P09 (($execution -eq 'Verified') -eq ($verification -eq 'Passed')) 'Verified requires Passed and vice versa.'
    if ($index -lt $number -or $execution -eq 'Verified') {
        Require-P09 ($execution -eq 'Verified') 'Prior P09 step must be technically verified.'
        $head = Field-P09 $record 'SourceHead'
        if ($index -eq 7 -and $replay) { $head = $replay.sourceHead }
        $proofPath = if ($index -eq 7 -and $replay) { $replay.fullProof } else { 'planning/phase-09/evidence/S{0:d2}-ci.json' -f $index }
        $proof = Get-Content (Join-Path $Root $proofPath) -Raw | ConvertFrom-Json
        if ($index -eq 7) {
            $fullProof = $proof
            Require-P09 ($fullProof.headSha -eq $head -and $fullProof.event -eq $(if ($replay) { $replay.fullEvent } else { 'push' }) -and $fullProof.status -eq 'completed' -and
                $fullProof.conclusion -eq 'success' -and $fullProof.jobs.Count -eq 3 -and $fullProof.testLines.Count -eq 3 -and
                $fullProof.testResults.Count -eq 3) 'S07 requires the full three-job baseline on the exact pushed branch revision.'
            foreach ($job in $fullProof.jobs) {
                Require-P09 ($job.status -eq 'completed' -and $job.conclusion -eq 'success' -and
                    @($job.steps | Where-Object { $_.status -ne 'completed' -or $_.conclusion -ne 'success' }).Count -eq 0) 'S07 full baseline cannot fail, skip or omit a job/step.'
            }
            foreach ($pair in @(@('Unit',370),@('Architecture',55),@('Integration',661))) {
                $result = @($fullProof.testResults | Where-Object project -eq $pair[0])
                Require-P09 ($result.Count -eq 1 -and $result[0].passed -eq $pair[1] -and $result[0].total -eq $pair[1] -and
                    $result[0].failed -eq 0 -and $result[0].skipped -eq 0 -and $result[0].rawSummary -in $fullProof.testLines) 'S07 must run the entire 1086-case solution, not a filtered or no-match selection.'
                $native = [regex]::Match($result[0].rawSummary, '(?m)Test Run Successful\.\r?\n.*Total tests:\s*(\d+)\r?\n.*Passed:\s*(\d+)\r?\n.*Total time:')
                Require-P09 ($native.Success -and [int]$native.Groups[1].Value -eq $pair[1] -and [int]$native.Groups[2].Value -eq $pair[1]) 'S07 full-suite counts must agree with native summaries and passed-case evidence.'
            }
            Require-P09 ($package.packageSourceHead -eq $head -and $package.rcRecommendation -eq 'ReadyForTechnicalReview' -and
                $package.steps.Count -eq 7 -and @($package.steps | Where-Object status -ne 'Verified').Count -eq 0) 'S07 requires a bounded review-ready package linked to its actually verified source.'
            Require-P09 ($fullProof.recoveryPassedCases -eq 3 -and $fullProof.recoveryDrillLines.Count -eq 3 -and
                $fullProof.performancePassedCases -eq 1 -and $fullProof.performance.sourceHead -eq $head -and
                $fullProof.performance.status -eq 'Passed' -and $fullProof.performancePlans.Count -gt 0) 'S07 full-suite output must include its actual recovery and performance cases, not just a total count.'
            foreach ($plan in $fullProof.performancePlans) {
                Require-P09 ($plan.queryHash -match '^0x[a-fA-F0-9]{16}$' -and $plan.xmlSha256 -match '^[a-fA-F0-9]{64}$') 'S07 archived SQL plan needs a bounded name and checksum.'
                $planDirectory = if ($replay) { $replay.planDirectory } else { 'planning/phase-09/evidence/rc-performance' }
                $planPath = Join-Path $Root ($planDirectory + '/' + $plan.queryHash + '.sqlplan')
                Require-P09 ((Test-Path $planPath) -and (Get-FileHash -LiteralPath $planPath -Algorithm SHA256).Hash -eq $plan.xmlSha256) 'S07 must retain the checksum-verified sanitized plans from its full-suite source.'
            }
            $runtimePath = if ($replay) { $replay.runtimeProof } else { 'planning/phase-09/evidence/S07-runtime-ci.json' }
            $proof = Get-Content (Join-Path $Root $runtimePath) -Raw | ConvertFrom-Json
            Require-P09 ($proof.headSha -eq $head -and $proof.event -eq $(if ($replay) { $replay.runtimeEvent } else { 'push' }) -and $proof.jobs.Count -eq 2) 'S07 runtime and full-solution proofs must execute the same exact pushed revision.'
        }
        Require-P09 ($head -match '^[a-f0-9]{40}$' -and $proof.headSha -eq $head -and $proof.status -eq 'completed' -and
            $proof.conclusion -eq 'success' -and $proof.jobs.Count -gt 0 -and $proof.testLines.Count -eq 3) 'Step requires actual-head CI and all three nonempty test summaries.'
        foreach ($job in $proof.jobs) {
            Require-P09 ($job.status -eq 'completed' -and $job.conclusion -eq 'success' -and
                @($job.steps | Where-Object { $_.status -ne 'completed' -or $_.conclusion -ne 'success' }).Count -eq 0) 'Step CI cannot omit, fail or skip a step.'
        }
        foreach ($line in $proof.testLines) {
            $summary = [regex]::Match($line, 'Failed:\s*(\d+), Passed:\s*(\d+), Skipped:\s*(\d+), Total:\s*(\d+)')
            if ($summary.Success) {
                Require-P09 ([int]$summary.Groups[1].Value -eq 0 -and [int]$summary.Groups[2].Value -gt 0 -and
                    [int]$summary.Groups[3].Value -eq 0 -and $summary.Groups[2].Value -eq $summary.Groups[4].Value) 'Missing matching tests, failed tests or skipped tests cannot verify a step.'
            } else {
                $native = [regex]::Match($line, '(?m)Test Run Successful\.\r?\n.*Total tests:\s*(\d+)\r?\n.*Passed:\s*(\d+)\r?\n.*Total time:')
                Require-P09 ($native.Success -and [int]$native.Groups[1].Value -gt 0 -and $native.Groups[1].Value -eq $native.Groups[2].Value) 'Native VSTest summary must prove every nonzero test passed.'
                $results = @($proof.testResults | Where-Object rawSummary -eq $line)
                Require-P09 ($results.Count -eq 1 -and $results[0].passed -eq [int]$native.Groups[1].Value -and
                    $results[0].total -eq $results[0].passed -and $results[0].failed -eq 0 -and $results[0].skipped -eq 0) 'Native summary must match its actual passed-case evidence.'
            }
        }
        if ($proof.PSObject.Properties.Name -contains 'testResults') {
            Require-P09 ($proof.testResults.Count -eq 3 -and ((@($proof.testResults.project | Sort-Object) -join ',') -eq 'Architecture,Integration,Unit')) 'All three test projects need independent summaries.'
        }
        if ($index -in @(1,7)) {
            $securityProof = if ($index -eq 7) { $fullProof } else { $proof }
            Require-P09 ($securityProof.audit.projectsAudited -eq 7 -and $securityProof.audit.freshForcedLockedRestore -and
                $securityProof.audit.directAndTransitive -and $securityProof.audit.sourceFailureRejected -and
                $securityProof.audit.low -eq 0 -and $securityProof.audit.moderateHighCritical -eq 0) 'S01/S07 require a fresh successful seven-project direct/transitive audit.'
            $classes = @('BrowserSecurityTests','AuthorizationTests','SessionTests','AccountSecurityTests','OtpOutboxTests','LocalFileStorageTests',
                'ProductImageStorageTests','ProductImageHttpTests','ProductAdministrationSecurityTests','ProductReportTests','PickupPointReportTests',
                'ReportReviewTests','ReportNotificationTests','AnalyticsCaptureTests','AnalyticsDeduplicationTests','MerchantAnalyticsTests',
                'AdminOperationsTests','OutboxRecoveryTests','OutboxAtomicityTests','AuditInterceptorTests','ApiErrorTests','ApiFoundationTests',
                'PipelineTests','OutboxTraceTests','OutboxLoggingTests','LoggerIsolationTests')
            Require-P09 ($securityProof.securityCoverage.Count -eq $classes.Count) 'S01/S07 require the complete security coverage manifest.'
            foreach ($class in $classes) {
                $coverage = @($securityProof.securityCoverage | Where-Object testClass -eq $class)
                Require-P09 ($coverage.Count -eq 1 -and $coverage[0].passedCases -gt 0) "S01 has no actual passing cases for $class"
            }
        }
        if ($index -in @(2,7)) {
            Require-P09 ($proof.recoveryPassedCases -eq 3 -and $proof.recoveryDrillLines.Count -eq 3) 'S02 requires all three actual recovery/migration cases and their runtime summaries.'
            $migration = @($proof.recoveryDrillLines | Where-Object { $_ -match 'P09 migration drill: migrations=([1-9][0-9]*); empty -> latest -> 0 -> latest; disabled/untrusted constraints=0; full-text catalog=1' })
            $compatibility = @($proof.recoveryDrillLines | Where-Object { $_ -match 'P09 compatibility drill: P07-shaped synthetic Outbox/Audit rows and v1 ciphertext retained through P08 upgrade, rollback and reapply' })
            $restore = @($proof.recoveryDrillLines | Where-Object { $_ -match 'P09 restore drill: COPY_ONLY/CHECKSUM backup \+ VERIFYONLY \+ new independent restore \+ CHECKDB; tables=([1-9][0-9]*), rows=([1-9][0-9]*); counts unchanged; TLS session, private PNG SHA256, protected visitor receipt and encrypted SMTP delivery recovered; wrong Outbox key rejected' })
            Require-P09 ($migration.Count -eq 1 -and $compatibility.Count -eq 1 -and $restore.Count -eq 1) 'S02 cannot substitute schema inspection, mocks or an unexecuted restore for its real drills.'
        }
        if ($index -in @(3,7)) {
            $journey = $proof.journey
            $postman = $journey.postman
            Require-P09 ($journey.sourceHead -eq $head -and $journey.status -eq 'Passed' -and
                $journey.kind -eq 'Actual Postman v2.1 run' -and $journey.runtime -eq '10.0.16' -and
                $journey.migrationCount -eq 33 -and $journey.tlsCertificateValidation -and
                $journey.ownedContainersRemoved -and $journey.personalTrial -eq 'Deferred' -and
                $journey.teaching -eq 'Deferred') 'S03 needs actual same-head HTTPS/SQL/Mailpit execution and owned cleanup, separate from human review.'
            Require-P09 ($postman.status -eq 'Passed' -and $postman.runner -eq 'Postman CLI 1.99.0' -and
                $postman.cliExitCode -eq 0 -and $postman.allRequestsExecuted -and
                $postman.expectedRequests -eq 88 -and $postman.distinctRequests -eq 88 -and
                $postman.requests.executed -ge 88 -and $postman.requests.errors -eq 0 -and
                $postman.assertions.executed -gt 150 -and $postman.assertions.failed -eq 0 -and
                $postman.assertions.skipped -eq 0 -and $postman.assertions.passed -eq $postman.assertions.executed -and
                $postman.prerequestScripts.errors -eq 0 -and $postman.testScripts.errors -eq 0 -and
                $postman.failures.Count -eq 0) 'S03 cannot substitute collection shape, mock execution, skipped requests or partial assertions for the complete real journey.'
            $names = @($postman.samples.name | Sort-Object -Unique)
            Require-P09 ($names.Count -eq 88) 'S03 must execute all distinct collection requests, not just repeated polls.'
            foreach ($sample in $postman.samples) {
                Require-P09 ($sample.status -gt 0 -and $sample.executionErrors -eq 0 -and
                    $sample.assertions.Count -gt 0 -and
                    @($sample.assertions | Where-Object { -not $_.passed -or $_.skipped }).Count -eq 0) 'S03 request evidence contains a transport/script/assertion failure or skip.'
            }
            foreach ($name in @('Confirm customer email','Confirm merchant email','Unconfirmed merchant setup denied',
                'Create Pending store privately','Create Pending branch 2','Upload product image','Approve prepared merchant',
                'Publish eligible product','Search by area after real worker projection','Precise location search distances',
                'Other merchant cannot read product','Missing CSRF logout denied','Stale product write conflicts',
                'Visitor product view','Same event identifier after login has separate history',
                'Repeat product favorite is idempotent','Repeated report creates an independent receipt',
                'Create product report with private attachment','Admin downloads private PNG',
                'Resolve reviewed report and enqueue merchant notice','Read private-safe report notification',
                'Merchant aggregate counts prove history separation and favorite idempotency','Merchant private report denied')) {
                Require-P09 ($name -in $names) "S03 is missing its actual request: $name"
            }
            Require-P09 ($proof.timeBoundaryCoverage.Count -eq 4) 'S03 requires its separate SQL/TimeProvider boundary groups.'
            foreach ($class in @('AnalyticsDeduplicationTests','AccountLifecycleTests','ProductTrashPersistenceTests','OtpOutboxTests')) {
                $cases = @($proof.timeBoundaryCoverage | Where-Object testClass -eq $class)
                Require-P09 ($cases.Count -eq 1 -and $cases[0].passedCases -gt 0) "S03 has no actual SQL/time-boundary cases for $class"
            }
        }
        if ($index -in @(4,7)) {
            $performance = $proof.performance
            Require-P09 ($proof.performancePassedCases -eq 1 -and $performance.sourceHead -eq $head -and
                $performance.status -eq 'Passed' -and $performance.kind -eq 'Real HTTPS SQL FTS and Hangfire performance baseline') 'S04 requires its actual same-head performance case, not a planned dataset or collection timing.'
            Require-P09 ($performance.environment.runtime -match '10\.0\.16' -and $performance.environment.processors -gt 0 -and
                $performance.environment.availableMemoryBytes -gt 0 -and $performance.sqlVersion -match '^17\.' -and
                $performance.thresholds.declaredBeforeMeasurement -and $performance.thresholds.planSha256 -match '^[A-Fa-f0-9]{64}$') 'S04 needs recorded runtime/hardware/SQL and its predeclared plan fingerprint.'
            foreach ($pair in @(@('stores',12),@('branches',36),@('products',300),@('publishedProducts',300),@('listings',900),
                @('activities',3),@('categories',6),@('synonymGroups',3),@('areas',2),@('analyticsRows',12000))) {
                Require-P09 ($performance.dataset.($pair[0]) -eq $pair[1]) "S04 dataset does not match its declared size: $($pair[0])"
            }
            Require-P09 ($performance.http.Count -eq 10) 'S04 must cover all five HTTP workloads at concurrency1 and4.'
            foreach ($name in @('Search','AdminStores','MerchantProducts','StoreAnalytics','ProductAnalytics')) {
                foreach ($concurrency in @(1,4)) {
                    $measurement = @($performance.http | Where-Object { $_.name -eq $name -and $_.concurrency -eq $concurrency })
                    Require-P09 ($measurement.Count -eq 1) "Missing S04 workload/concurrency: $name/$concurrency"
                    $measurement = $measurement[0]
                    $expectedSamples = if ($name -eq 'Search') {20} else {40}
                    $expectedWarmup = if ($name -eq 'Search') {4} else {5}
                    Require-P09 ($measurement.passed -and $measurement.samples -eq $expectedSamples -and
                        $measurement.warmup -eq $expectedWarmup -and $measurement.latenciesMs.Count -eq $expectedSamples -and
                        @($measurement.latenciesMs | Where-Object {$_ -le 0}).Count -eq 0 -and $measurement.errors -eq 0 -and
                        $measurement.p95LimitMs -eq 2000 -and $measurement.maximumLimitMs -eq 5000 -and $measurement.minimumThroughput -eq 2 -and
                        $measurement.p95Ms -gt 0 -and $measurement.p95Ms -le 2000 -and $measurement.maximumMs -le 5000 -and
                        $measurement.throughput -ge 2 -and $measurement.elapsedMs -gt 0) 'S04 HTTP samples/errors/thresholds cannot be omitted, skipped or moved to hide failure.'
                    Require-P09 ([Math]::Abs($measurement.throughput - ($expectedSamples*1000/$measurement.elapsedMs)) -lt 0.001) 'S04 throughput must agree with the actual group elapsed time.'
                }
            }
            $outbox = $performance.jobs.outbox
            Require-P09 ($outbox.passed -and $outbox.warmup -eq 1 -and $outbox.messages -eq 25 -and
                $outbox.smtpAccepted -eq 25 -and $outbox.sent -eq 25 -and $outbox.errors -eq 0 -and
                $outbox.maximumMs -eq 25000 -and $outbox.minimumThroughput -eq 1 -and $outbox.includesWorkerStartupAndQueue -and
                $outbox.elapsedMs -gt 0 -and $outbox.elapsedMs -le 25000 -and $outbox.throughput -ge 1) 'S04 needs the real encrypted SMTP/SQL batch within the original job limits.'
            $search = $performance.jobs.search
            Require-P09 ($search.passed -and $search.samples -eq 5 -and $search.warmup -eq 1 -and
                $search.latenciesMs.Count -eq 5 -and $search.errors -eq 0 -and $search.concurrency -eq 1 -and
                $search.p95LimitMs -eq 5000 -and $search.maximumLimitMs -eq 10000 -and $search.minimumThroughput -eq 0.2 -and
                $search.p95Ms -le 5000 -and $search.maximumMs -le 10000 -and $search.throughput -ge 0.2) 'S04 needs the real completed Search reconciliation jobs, not enqueue-only timing.'
            Require-P09 ($performance.plans.Count -gt 0 -and $proof.performancePlans.Count -eq $performance.plans.Count) 'S04 must retain the measured queries and verified sanitized SQL plans.'
            foreach ($plan in $proof.performancePlans) {
                $manifest = @($performance.plans | Where-Object queryHash -eq $plan.queryHash)
                Require-P09 ($manifest.Count -eq 1 -and $manifest[0].xmlSha256 -eq $plan.xmlSha256 -and
                    $plan.xmlSha256 -match '^[A-Fa-f0-9]{64}$' -and $plan.sql.Length -gt 0 -and $plan.executions -gt 0 -and
                    $plan.kind -in @('LastKnownActual','CachedEstimatedOrSimplified')) 'S04 SQL plan manifest must match its real decoded evidence and explicit plan kind.'
            }
            $sql = @($proof.performancePlans.sql) -join "`n"
            Require-P09 ($sql -match 'CONTAINSTABLE' -and $sql.Contains('[analytics].[Events]') -and
                $sql.Contains('[catalog].[Products]') -and $sql.Contains('[merchants].[Stores]')) 'S04 cannot replace measured query plans with a schema/index inventory.'
        }
        if ($index -in @(5,6,7)) {
            $clean = $proof.cleanRoom
            Require-P09 ($clean.kind -eq 'Actual fresh-clone Docker clean-room' -and $clean.status -eq 'Passed' -and
                $clean.sourceHead -eq $head -and $clean.clone.headSha -eq $head -and $clean.clone.independentGitObjects -and
                $clean.clone.localInputsBeforeBootstrap -eq 0 -and $clean.ownedCloneRemoved -and $clean.ownedImagesRemoved -and
                $clean.personalTrial -eq 'Deferred' -and $clean.teaching -eq 'Deferred') 'S05 requires a real independent same-head clone with no copied outputs and exact owned cleanup.'
            $fresh = $clean.freshBootstrap
            Require-P09 ($fresh.sdk -eq '10.0.405' -and $fresh.runtime -eq '10.0.16' -and $fresh.forcedLockedRestore -and
                $fresh.auditedProjects -eq 7 -and $fresh.directAndTransitiveFindings -eq 0 -and $fresh.releaseBuild -and
                -not $fresh.npmInstallHooks -and -not $fresh.copiedBinObjOrNodeModules) 'S05 cannot substitute a workspace build, stale audit or installation hooks for documented clean bootstrap.'
            Require-P09 ($clean.images.Count -eq 2) 'S05 needs fresh API and SQL/FTS image builds.'
            $packaging = $clean.packagingRegression
            Require-P09 ($clean.ownedPermissionProbesRemoved -and
                $clean.clone.restrictivePublicConfigInputModes.'appsettings.json' -eq '0o600' -and
                $clean.clone.restrictivePublicConfigInputModes.'appsettings.Development.json' -eq '0o600' -and
                $packaging.kind -eq 'Actual non-root restrictive-mode comparison' -and
                $packaging.priorPackagingSource -eq 'a5b7aa478a611c6c27194be56ec5813e3591e2ca' -and
                $packaging.priorDockerfileSha256 -match '^[a-f0-9]{64}$' -and $packaging.priorImageId -match '^sha256:[a-f0-9]{64}$' -and
                $packaging.sameFreshApplicationSource -eq $head -and $packaging.before.uid -eq 1654 -and $packaging.after.uid -eq 1654 -and
                $packaging.before.readExitCode -eq 1 -and $packaging.after.readExitCode -eq 0 -and
                $packaging.before.publicConfigModes.Count -eq 2 -and $packaging.after.publicConfigModes.Count -eq 2 -and
                @($packaging.before.publicConfigModes | Where-Object {$_ -notmatch ':0:600$'}).Count -eq 0 -and
                @($packaging.after.publicConfigModes | Where-Object {$_ -notmatch ':0:644$'}).Count -eq 0) 'S05 must reproduce restrictive-mode packaging failure and prove corrected non-root public configuration reads without relaxing private storage permissions.'
            foreach ($role in @('API','SQL/FTS')) {
                $image = @($clean.images | Where-Object role -eq $role)
                Require-P09 ($image.Count -eq 1 -and $image[0].id -match '^sha256:[a-f0-9]{64}$' -and
                    $image[0].sourceHead -eq $head -and $image[0].noCache) "S05 lacks its fresh source-labelled image: $role"
            }
            $bootstrap = $clean.bootstrap
            Require-P09 ($bootstrap.kind -eq 'Actual Docker HTTPS journey and persistence' -and $bootstrap.status -eq 'Passed' -and
                $bootstrap.sourceHead -eq $head -and $bootstrap.migrationCount -eq 33 -and $bootstrap.tlsCertificateValidation -and
                $bootstrap.ownedResourcesRemoved -and $bootstrap.ownedRelaysStopped -and $bootstrap.dockerVersion.Length -gt 0 -and
                $bootstrap.personalTrial -eq 'Deferred' -and $bootstrap.teaching -eq 'Deferred') 'S05 needs actual cloned Docker HTTPS/migrations/runtime evidence and owned cleanup.'
            $resources = $bootstrap.resources
            Require-P09 ($resources.newOwnedNetwork -and $resources.internalNetwork -and $resources.newOwnedVolumes -eq 2 -and
                -not $resources.existingApplicationResourcesUsed -and $resources.generatedTestSecrets -and
                $resources.hostAccessLoopbackOnly -and $resources.dockerPublishedHostPorts -eq 0 -and $resources.ownedTcpRelays -eq 3 -and
                $bootstrap.developmentSmtp.loopbackHost -eq '127.0.0.1' -and
                $bootstrap.developmentSmtp.sharedOwnedMailpitNetworkNamespace) 'S05 must use only new isolated owned resources while preserving Development SMTP loopback.'
            $postman = $bootstrap.postman
            Require-P09 ($postman.status -eq 'Passed' -and $postman.runner -eq 'Postman CLI 1.99.0' -and $postman.cliExitCode -eq 0 -and
                $postman.allRequestsExecuted -and $postman.distinctRequests -eq 88 -and $postman.expectedRequests -eq 88 -and
                $postman.requests.executed -ge 88 -and $postman.requests.errors -eq 0 -and
                $postman.assertions.executed -gt 150 -and $postman.assertions.passed -eq $postman.assertions.executed -and
                $postman.assertions.failed -eq 0 -and $postman.assertions.skipped -eq 0 -and
                $postman.prerequestScripts.errors -eq 0 -and $postman.testScripts.errors -eq 0 -and $postman.failures.Count -eq 0 -and
                @($postman.samples.name | Sort-Object -Unique).Count -eq 88) 'S05 must rerun every actual journey on the fresh Docker API, with no failures or skips.'
            foreach ($sample in $postman.samples) {
                Require-P09 ($sample.status -gt 0 -and $sample.executionErrors -eq 0 -and $sample.assertions.Count -gt 0 -and
                    @($sample.assertions | Where-Object { -not $_.passed -or $_.skipped }).Count -eq 0) 'S05 Docker journey sample failed or skipped.'
            }
            $runtime = $bootstrap.runtime
            Require-P09 ($runtime.uid -eq 1654 -and $runtime.nonRoot -and $runtime.readOnlyRootfs -and $runtime.rootWriteRejected -and
                $runtime.netCore -eq '10.0.16' -and $runtime.aspNetCore -eq '10.0.16' -and $runtime.privateDirectories700 -and
                $runtime.privateFiles600 -and $runtime.dataFileCount -gt 1) 'S05 must inspect actual patched runtimes, non-root/read-only and private storage permissions.'
            $persistence = $bootstrap.persistence
            Require-P09 ($persistence.sqlRestarted -and $persistence.apiRecreated -and $persistence.sameOwnedVolumes -and
                -not $persistence.reseeded -and -not $persistence.reloggedIn -and $persistence.merchantSessionStatus -eq 200 -and
                $persistence.adminPrivatePngStatus -eq 200 -and $persistence.attachmentSha256Unchanged -and
                $persistence.oldProtectedCsrfReachedBusinessConflict) 'S05 must prove persisted SQL, old sessions, private files and protected CSRF after actual recreation.'
            $configuration = $bootstrap.productionConfigurationProbe
            Require-P09 ($bootstrap.developmentDocs.scalar -eq 200 -and $bootstrap.developmentDocs.openapi -eq 200 -and
                $configuration.health -eq 200 -and $configuration.session -eq 200 -and $configuration.scalar -eq 404 -and
                $configuration.openapi -eq 404 -and -not $configuration.deployment -and -not $configuration.productionMailTested) 'S05 documentation configuration probes must be actual and cannot imply a production deployment or production email verification.'
        }
        if ($index -in @(6,7)) {
            $static = $proof.documentationStatic
            Require-P09 ($static.kind -eq 'Static documentation source/link/config consistency' -and $static.status -eq 'Passed' -and
                $static.sourceHead -eq $head -and -not $static.sourceHasUncommittedChanges -and $static.markdownFiles -gt 0 -and
                $static.localLinksChecked -gt 0 -and $static.documentedConfigurationKeys.Count -ge 15 -and $static.lockedProjects -eq 7 -and
                $static.sdk -eq '10.0.405' -and $static.runtime -eq '10.0.16' -and $static.postmanCli -eq '1.99.0' -and
                $static.collectionItems -eq 88 -and $static.trackedEnvironmentValuesBlank -and -not $static.runtimeExecutionClaimed) 'S06 needs real same-head clean-source link/config/template checks; static checks cannot claim runtime execution.'
            foreach ($walkthrough in @($proof.journey.documentation, $proof.cleanRoom.bootstrap.documentation)) {
                Require-P09 ($walkthrough.kind -eq 'Actual HTTPS API documentation walkthrough' -and $walkthrough.sourceHead -eq $head -and
                    $walkthrough.status -eq 'Passed' -and $walkthrough.tlsCertificateValidation -and $walkthrough.networkRequests -eq 5 -and
                    $walkthrough.paths -gt 0 -and $walkthrough.operations -gt 0 -and $walkthrough.mutations -gt 0 -and
                    $walkthrough.problemResponses -gt 0 -and $walkthrough.documentSha256 -match '^[a-f0-9]{64}$' -and
                    $walkthrough.personalTrial -eq 'Deferred' -and $walkthrough.teaching -eq 'Deferred') 'S06 needs both actual standalone and Docker documentation walkthroughs, separate from personal review.'
                $expected = @('Actual liveness contract','Actual OpenAPI over validated HTTPS','OpenAPI v3.1 fixed v1 document',
                    'Cookie-only session security scheme','Real nonempty route inventory','Correlation input on every operation',
                    'Correlation output on every response','CSRF on every mutation','All problem schemas match the closed runtime contract',
                    'Actual authorization policy metadata','Public and AllowAnonymous operations remain public','Login JSON request and 204 contract',
                    'Report multipart input contract','Private PNG response contract','Explicit analytics event contract','Actual Scalar HTML',
                    'Actual safe 404 contract','Actual safe 405 contract and Allow')
                Require-P09 ($walkthrough.checks.Count -eq $expected.Count -and @($walkthrough.checks | Where-Object { -not $_.passed }).Count -eq 0 -and
                    ((@($walkthrough.checks.name | Sort-Object -Unique) -join '|') -eq (@($expected | Sort-Object) -join '|'))) 'S06 cannot omit or skip contract, policy, CSRF, error or media walkthrough checks.'
            }
            foreach ($class in @('ApiFoundationTests','OpenApiSecurityTests','OpenApiProblemTests')) {
                $coverage = @($proof.documentationTestCoverage | Where-Object testClass -eq $class)
                Require-P09 ($coverage.Count -eq 1 -and $coverage[0].passedCases -gt 0) "S06 has no actual regression/foundation cases for $class"
            }
        }
    }
}
$active = Read-P09Review ('planning/phase-09/steps/S{0:d2}.md' -f $number)
foreach ($field in @('ExecutionStatus','VerificationStatus')) {
    Require-P09 ((Field-P09 $state $field '- ') -eq (Field-P09 $active $field)) "Active P09 $field differs from its step record."
}
Require-P09 ($status -ne 'InReview' -or $number -eq 7) 'Phase review requires S01–S07.'
Write-Output "PASS: D035 P09 $step $status; technical gates separate from UserApproval/ReviewStatus/V4 Pending. Recorded evidence only."
