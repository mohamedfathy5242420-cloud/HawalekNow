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
foreach ($pair in @(@('Phase','P07'),@('ExecutionAuthorization','D031'),@('ExecutionMode','Phase'),@('BaseMain','311ede1190fcb5d3517bcf98a8697f64408a928b'),@('UserApproval','Pending'),@('ReviewStatus','Pending'),@('V4','Pending'),@('P08Status','NotStarted'),@('P08Handoff','Draft'))) {
    Require-P07 ((Field-P07 $state $pair[0] '- ') -eq $pair[1]) ('Invalid P07 state: ' + $pair[0])
}
$decision = [regex]::Match((Read-P07 'docs/DECISIONS.md'), '(?ms)^## D031 .*?(?=^## |\z)').Value
foreach ($field in @('Status: Approved','AuthorizedPhase: P07','MergeAuthorization: NotAuthorized','P08Execution: NotAuthorized')) { Require-P07 ($decision.Contains($field)) ('Missing D031: '+$field) }
$step = Field-P07 $state 'Step' '- '
Require-P07 ($step -match '^P07-S0[1-6]$') 'Unauthorized P07 step.'
$status = Field-P07 $state 'Status' '- '
Require-P07 ($status -in @('InProgress','InReview')) 'P07 cannot close without human acceptance.'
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
}
for ($i=1; $i -le 6; $i++) {
    $path = 'planning/phase-07/steps/S{0:d2}.md' -f $i
    if ($i -gt $number) { Require-P07 (-not (Test-Path (Join-Path $Root $path))) 'Future P07 step started early.'; continue }
    $text = Read-P07 $path
    foreach ($field in @('Phase: P07','Authorization: D031','UserApproval: Pending','ReviewStatus: Pending','V4: Pending')) { Require-P07 ($text.Contains($field)) ('Invalid step: '+$field) }
    if ($i -lt $number) { Require-P07 ((Field-P07 $text 'ExecutionStatus') -eq 'Verified' -and (Field-P07 $text 'VerificationStatus') -eq 'Passed') 'P07 predecessor must be technically verified.' }
}
Require-P07 (-not (Test-Path (Join-Path $Root 'planning/phase-08'))) 'P08 execution remains unauthorized.'
Write-Output "PASS: D031 P07 $step $status; prior steps verified; user approval/V4 Pending; P08 Draft/NotStarted. Recorded evidence only."
