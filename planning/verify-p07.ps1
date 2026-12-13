param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
function Read-P07($path) { Get-Content -LiteralPath (Join-Path $Root $path) -Raw }
function Require-P07([bool]$valid, $message) { if (-not $valid) { throw $message } }
function Field-P07($text, $name, $prefix = '') {
    $values = [regex]::Matches($text, '(?m)^' + [regex]::Escape($prefix + $name) + ': ([^\r\n]+)\r?$')
    Require-P07 ($values.Count -eq 1) "P07 requires exactly one $name"
    $values[0].Groups[1].Value
}
$state = Read-P07 'docs/CURRENT_STATE.md'
$accepted = $state -match '(?m)^- AcceptanceDecision: D032\r?$'
$approval = if ($accepted) { 'Approved' } else { 'Pending' }
$handoffStatus = if ($accepted) { Field-P07 $state 'P08Handoff' '- ' } else { 'Draft' }
Require-P07 ($handoffStatus -in @('Draft','Ready')) 'Invalid P08 handoff.'
foreach ($pair in @(@('Phase','P07'),@('ExecutionAuthorization','D031'),@('ExecutionMode','Phase'),@('BaseMain','311ede1190fcb5d3517bcf98a8697f64408a928b'),@('UserApproval',$approval),@('ReviewStatus',$approval),@('V4',$approval),@('P08Status','NotStarted'),@('P08Handoff',$handoffStatus))) {
    Require-P07 ((Field-P07 $state $pair[0] '- ') -eq $pair[1]) ('Invalid P07 state: ' + $pair[0])
}
$decision = [regex]::Match((Read-P07 'docs/DECISIONS.md'), '(?ms)^## D031 .*?(?=^## |\z)').Value
foreach ($field in @('Status: Approved','AuthorizedPhase: P07','MergeAuthorization: NotAuthorized','P08Execution: NotAuthorized')) { Require-P07 ($decision.Contains($field)) ('Missing D031: '+$field) }
$step = Field-P07 $state 'Step' '- '
Require-P07 ($step -match '^P07-S0[1-6]$') 'Unauthorized P07 step.'
$status = Field-P07 $state 'Status' '- '
Require-P07 ($status -in @('InProgress','InReview') -or ($accepted -and $status -eq 'Done')) 'P07 cannot close without human acceptance.'
$number = [int]$step.Substring(5)
Require-P07 ((Field-P07 $state 'ActiveStepFile' '- ') -eq ('planning/phase-07/steps/S{0:d2}.md' -f $number)) 'P07 active file mismatch.'
$record = Read-P07 'planning/phase-07/verification.json' | ConvertFrom-Json
Require-P07 ($record.phase -eq 'P07' -and $record.authorization -eq 'D031' -and $record.baseMain -eq '311ede1190fcb5d3517bcf98a8697f64408a928b' -and $record.userApproval -eq 'Pending' -and $record.v4 -eq 'Pending' -and $record.p08Handoff -eq 'Draft') 'P07 evidence identity/approval mismatch.'
$seen = @{}
foreach ($check in $record.checks) {
    Require-P07 (-not $seen.ContainsKey($check.name)) 'Duplicate P07 check.'
    $seen[$check.name] = $true
    Require-P07 ($check.status -in @('Pending','Passed','Failed','Unavailable')) 'Invalid P07 check status.'
    if ($check.status -eq 'Passed') { Require-P07 ($check.exitCode -eq 0 -and -not [string]::IsNullOrWhiteSpace($check.command)) 'P07 Passed requires exit0 and actual command.' }
    if ($check.status -eq 'Failed') { Require-P07 ($check.exitCode -ne 0) 'P07 Failed requires nonzero exit.' }
}
$predecessor = Read-P07 'planning/phase-07/predecessor-recheck.json' | ConvertFrom-Json
Require-P07 ($predecessor.main -eq $record.baseMain -and $predecessor.pr.number -eq 14 -and $predecessor.pr.merged -and $predecessor.pr.state -eq 'closed' -and $predecessor.pr.mergeSha -eq $record.baseMain) 'P07 requires actual merged PR14 and verified main.'
Require-P07 (@($predecessor.runs | Where-Object { $_.head_sha -eq $record.baseMain -and $_.status -eq 'completed' -and $_.conclusion -eq 'success' }).Count -gt 0) 'P07 predecessor requires exact-main successful CI.'
for ($i=1; $i -le 6; $i++) {
    $path = 'planning/phase-07/steps/S{0:d2}.md' -f $i
    if ($i -gt $number) { Require-P07 (-not (Test-Path (Join-Path $Root $path))) 'Future P07 step started early.'; continue }
    $text = Read-P07 $path
    foreach ($field in @('Phase: P07','Authorization: D031',('UserApproval: '+$approval),('ReviewStatus: '+$approval),('V4: '+$approval))) { Require-P07 ($text.Contains($field)) ('Invalid step: '+$field) }
    if ($i -lt $number -or $status -eq 'InReview' -or $accepted) {
        Require-P07 ((Field-P07 $text 'ExecutionStatus') -eq 'Verified' -and (Field-P07 $text 'VerificationStatus') -eq 'Passed') 'P07 predecessor must be technically verified.'
        $id = 'S{0:d2}' -f $i
        $entries = @($record.steps | Where-Object id -eq $id)
        Require-P07 ($entries.Count -eq 1) 'A verified P07 step requires one evidence record.'
        $entry = $entries[0]
        Require-P07 ($entry.status -eq 'Verified' -and $entry.sourceHead -match '^[0-9a-f]{40}$' -and $entry.failed -eq 0 -and $entry.skipped -eq 0 -and $entry.architecture -ge 55 -and $entry.unit -gt 0 -and $entry.integration -gt 0) 'P07 step needs complete affected tests without failures or skips.'
        $ci = Read-P07 ("planning/phase-07/evidence/$id-ci.json") | ConvertFrom-Json
        Require-P07 ($ci.headSha -eq $entry.sourceHead -and $ci.status -eq 'completed' -and $ci.conclusion -eq 'success' -and $ci.url -eq $entry.ci -and $ci.jobs.Count -gt 0 -and @($ci.jobs | Where-Object { $_.status -ne 'completed' -or $_.conclusion -ne 'success' }).Count -eq 0) 'P07 exact-step CI evidence mismatch.'
        foreach ($kind in @('Architecture','Unit','Integration')) {
            $lines = @($ci.testLines | Where-Object { $_ -match ('HawalekNow\.' + $kind + 'Tests\.dll') })
            Require-P07 ($lines.Count -eq 1) 'P07 actual test log summary required.'
            $match = [regex]::Match($lines[0], 'Failed:\s*(\d+), Passed:\s*(\d+), Skipped:\s*(\d+), Total:\s*(\d+)')
            Require-P07 ($match.Success -and [int]$match.Groups[1].Value -eq 0 -and [int]$match.Groups[3].Value -eq 0 -and [int]$match.Groups[2].Value -eq $entry.($kind.ToLowerInvariant()) -and [int]$match.Groups[4].Value -eq $entry.($kind.ToLowerInvariant())) 'P07 counts must match actual CI summaries.'
        }
    }
}
if ($status -eq 'InReview' -or $accepted) {
    Require-P07 ($number -eq 6 -and $record.phaseStatus -eq 'InReview' -and $record.steps.Count -eq 6) 'P07 review requires all six steps.'
    Require-P07 ($record.personalReview -eq 'Deferred' -and $record.teaching -eq 'Deferred' -and $record.humanLearning -eq 'Pending') 'Human reviews cannot be invented.'
    Require-P07 ($record.pr.state -eq 'open' -and $record.pr.draft -and -not $record.pr.merged -and $record.pr.base -eq 'main' -and $record.pr.number -gt 0 -and $record.pr.url -match '^https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/\d+$') 'P07 delivery requires an actual open Draft PR.'
    $head = $record.deliverySourceHead
    Require-P07 ($head -match '^[0-9a-f]{40}$' -and $record.pr.sourceHead -eq $head -and $record.steps[5].sourceHead -eq $head) 'P07 delivery source must match S06 and the PR snapshot.'
    $full = Read-P07 'planning/phase-07/evidence/code-full-ci.json' | ConvertFrom-Json
    Require-P07 (($record.fullCi | ConvertTo-Json -Depth 20 -Compress) -eq ($full | ConvertTo-Json -Depth 20 -Compress)) 'P07 full CI snapshots differ.'
    Require-P07 ($full.headSha -eq $head -and $full.status -eq 'completed' -and $full.conclusion -eq 'success' -and $full.jobs.Count -eq 3) 'P07 full CI must succeed on the exact delivery source.'
    foreach ($name in @('Restore, build, tests and format','Documentation and Git rules','API and SQL image builds')) {
        $jobs = @($full.jobs | Where-Object name -eq $name)
        Require-P07 ($jobs.Count -eq 1 -and $jobs[0].status -eq 'completed' -and $jobs[0].conclusion -eq 'success') 'P07 full workflow job missing or unsuccessful.'
        Require-P07 (@($jobs[0].steps | Where-Object { $_.status -ne 'completed' -or $_.conclusion -ne 'success' }).Count -eq 0) 'P07 full workflow contains an unverified step.'
    }
    $expected = @{Architecture=55;Unit=343;Integration=603}
    foreach ($kind in $expected.Keys) {
        $lines = @($full.testLines | Where-Object { $_ -match ('HawalekNow\.' + $kind + 'Tests\.dll') })
        Require-P07 ($lines.Count -eq 1) 'P07 full suite summary missing.'
        $match = [regex]::Match($lines[0], 'Failed:\s*(\d+), Passed:\s*(\d+), Skipped:\s*(\d+), Total:\s*(\d+)')
        Require-P07 ($match.Success -and [int]$match.Groups[1].Value -eq 0 -and [int]$match.Groups[3].Value -eq 0 -and [int]$match.Groups[2].Value -eq $expected[$kind] -and [int]$match.Groups[4].Value -eq $expected[$kind] -and $record.tests.($kind.ToLowerInvariant()) -eq $expected[$kind]) 'P07 full counts cannot be replaced with filtered or skipped tests.'
    }
    Require-P07 ($record.tests.passed -eq 1001 -and $record.tests.failed -eq 0 -and $record.tests.skipped -eq 0) 'P07 full totals differ.'
    foreach ($name in @('ForcedLockedRestoreAudit','ReleaseBuild','Format','FullSolutionTests','Architecture','Documentation','GitRules','PhaseGates','AuditGateFixtures','Postman','DockerSmokeContracts','DockerRuntimeStorage','Whitespace')) {
        $checks = @($record.checks | Where-Object name -eq $name)
        Require-P07 ($checks.Count -eq 1 -and $checks[0].status -eq 'Passed' -and $checks[0].sourceHead -eq $head -and $checks[0].evidence -match '^https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/\d+$') 'P07 required source check lacks actual evidence.'
    }
    Require-P07 ($record.finalHeadVerification.status -eq 'RequiredAfterDocumentationCommit' -and $record.finalHeadVerification.evidence -eq ($record.pr.url + '/checks')) 'P07 must distinguish the source snapshot from final-head verification.'
    $handoff = Read-P07 'planning/phase-07/handoffs/S06-to-P08.md'
    $transition = if ($accepted -and $handoffStatus -eq 'Ready') { 'Passed' } else { 'Pending' }
    foreach ($pair in @(@('Status',$handoffStatus),@('P08Status','NotStarted'),@('P08Authorization','NotAuthorized'),@('TransitionGate',$transition),@('UserApproval',$approval),@('V4',$approval),@('EducationalWalkthrough','Deferred'),@('HumanLearningReview','Pending'))) {
        Require-P07 ((Field-P07 $handoff $pair[0]) -eq $pair[1]) 'P07-to-P08 handoff cannot claim unauthorized progress.'
    }
}
if ($accepted) { & (Join-Path $PSScriptRoot 'verify-p07-closure.ps1') -Root $Root }
Require-P07 (-not (Test-Path (Join-Path $Root 'planning/phase-08'))) 'P08 execution remains unauthorized.'
Write-Output "PASS: D031 P07 $step $status; prior steps verified; user approval/V4 $approval; P08 $handoffStatus/NotStarted. Recorded evidence only."
