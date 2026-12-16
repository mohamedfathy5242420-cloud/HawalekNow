param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
& (Join-Path $PSScriptRoot 'verify-p09-predecessor.ps1') -Root $Root
function Require-P09([bool]$condition, [string]$message) { if (-not $condition) { throw $message } }
function Field-P09([string]$text, [string]$name, [string]$prefix = '') {
    $values = [regex]::Matches($text, '(?m)^' + [regex]::Escape($prefix + $name) + ': ([^\r\n]+)\r?$')
    Require-P09 ($values.Count -eq 1) "P09 requires exactly one $name"
    $values[0].Groups[1].Value
}
$state = Get-Content (Join-Path $Root 'docs/CURRENT_STATE.md') -Raw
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
for ($index = 1; $index -le 7; $index++) {
    $path = Join-Path $Root ('planning/phase-09/steps/S{0:d2}.md' -f $index)
    if ($index -gt $number) {
        Require-P09 (-not (Test-Path $path)) 'Future P09 step started before its predecessor gate.'
        continue
    }
    $record = Get-Content $path -Raw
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
        $proof = Get-Content (Join-Path $Root ('planning/phase-09/evidence/S{0:d2}-ci.json' -f $index)) -Raw | ConvertFrom-Json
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
        if ($index -eq 1) {
            Require-P09 ($proof.audit.projectsAudited -eq 7 -and $proof.audit.freshForcedLockedRestore -and
                $proof.audit.directAndTransitive -and $proof.audit.sourceFailureRejected -and
                $proof.audit.low -eq 0 -and $proof.audit.moderateHighCritical -eq 0) 'S01 requires a fresh successful seven-project direct/transitive audit.'
            $classes = @('BrowserSecurityTests','AuthorizationTests','SessionTests','AccountSecurityTests','OtpOutboxTests','LocalFileStorageTests',
                'ProductImageStorageTests','ProductImageHttpTests','ProductAdministrationSecurityTests','ProductReportTests','PickupPointReportTests',
                'ReportReviewTests','ReportNotificationTests','AnalyticsCaptureTests','AnalyticsDeduplicationTests','MerchantAnalyticsTests',
                'AdminOperationsTests','OutboxRecoveryTests','OutboxAtomicityTests','AuditInterceptorTests','ApiErrorTests','ApiFoundationTests',
                'PipelineTests','OutboxTraceTests','OutboxLoggingTests','LoggerIsolationTests')
            Require-P09 ($proof.securityCoverage.Count -eq $classes.Count) 'S01 requires its complete security coverage manifest.'
            foreach ($class in $classes) {
                $coverage = @($proof.securityCoverage | Where-Object testClass -eq $class)
                Require-P09 ($coverage.Count -eq 1 -and $coverage[0].passedCases -gt 0) "S01 has no actual passing cases for $class"
            }
        }
        if ($index -eq 2) {
            Require-P09 ($proof.recoveryPassedCases -eq 3 -and $proof.recoveryDrillLines.Count -eq 3) 'S02 requires all three actual recovery/migration cases and their runtime summaries.'
            $migration = @($proof.recoveryDrillLines | Where-Object { $_ -match 'P09 migration drill: migrations=([1-9][0-9]*); empty -> latest -> 0 -> latest; disabled/untrusted constraints=0; full-text catalog=1' })
            $compatibility = @($proof.recoveryDrillLines | Where-Object { $_ -match 'P09 compatibility drill: P07-shaped synthetic Outbox/Audit rows and v1 ciphertext retained through P08 upgrade, rollback and reapply' })
            $restore = @($proof.recoveryDrillLines | Where-Object { $_ -match 'P09 restore drill: COPY_ONLY/CHECKSUM backup \+ VERIFYONLY \+ new independent restore \+ CHECKDB; tables=([1-9][0-9]*), rows=([1-9][0-9]*); counts unchanged; TLS session, private PNG SHA256, protected visitor receipt and encrypted SMTP delivery recovered; wrong Outbox key rejected' })
            Require-P09 ($migration.Count -eq 1 -and $compatibility.Count -eq 1 -and $restore.Count -eq 1) 'S02 cannot substitute schema inspection, mocks or an unexecuted restore for its real drills.'
        }
        if ($index -eq 3) {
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
    }
}
$active = Get-Content (Join-Path $Root ('planning/phase-09/steps/S{0:d2}.md' -f $number)) -Raw
foreach ($field in @('ExecutionStatus','VerificationStatus')) {
    Require-P09 ((Field-P09 $state $field '- ') -eq (Field-P09 $active $field)) "Active P09 $field differs from its step record."
}
Require-P09 ($status -ne 'InReview' -or $number -eq 7) 'Phase review requires S01–S07.'
Write-Output "PASS: D035 P09 $step $status; technical gates separate from UserApproval/ReviewStatus/V4 Pending. Recorded evidence only."
