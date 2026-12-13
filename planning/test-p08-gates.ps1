param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
$fixture = Join-Path $Root ('tmp/p08-gates-' + [guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($fixture) | Out-Null
$paths = @('docs/CURRENT_STATE.md','docs/DECISIONS.md') + @(Get-ChildItem -LiteralPath (Join-Path $Root 'planning/phase-08') -File -Recurse | ForEach-Object { [IO.Path]::GetRelativePath($Root, $_.FullName) })
foreach ($path in $paths) {
    $target = Join-Path $fixture $path
    [IO.Directory]::CreateDirectory((Split-Path $target -Parent)) | Out-Null
    [IO.File]::Copy((Join-Path $Root $path), $target)
}
function Check-P08Fixture { & (Join-Path $PSScriptRoot 'verify-p08.ps1') -Root $fixture | Out-Null }
$script:rejections = 0
function Reject-P08($name, $path, [scriptblock]$mutate) {
    $target = Join-Path $fixture $path
    $original = [IO.File]::ReadAllText($target)
    try {
        $modified = & $mutate $original
        if ($modified -eq $original) { throw "P08 mutation did not apply: $name" }
        [IO.File]::WriteAllText($target, $modified)
        $rejected = $false
        try { Check-P08Fixture } catch { $rejected = $true }
        if (-not $rejected) { throw "Invalid P08 state accepted: $name" }
        $script:rejections++
    } finally { [IO.File]::WriteAllText($target, $original) }
}
Check-P08Fixture
foreach ($field in @('UserApproval','ReviewStatus','V4')) {
    $script:fieldName = $field
    Reject-P08 $field 'docs/CURRENT_STATE.md' { param($text) $text.Replace('- ' + $script:fieldName + ': Pending', '- ' + $script:fieldName + ': Approved') }
}
Reject-P08 'P08 cannot close' 'docs/CURRENT_STATE.md' { param($text) [regex]::Replace($text, '(?m)^- Status: \w+', '- Status: Done') }
Reject-P08 'P09 cannot start' 'docs/CURRENT_STATE.md' { param($text) $text.Replace('- P09Status: NotStarted','- P09Status: InProgress') }
Reject-P08 'P09 cannot be Ready' 'docs/CURRENT_STATE.md' { param($text) $text.Replace('- P09Handoff: Draft','- P09Handoff: Ready') }
Reject-P08 'authorization absent' 'docs/DECISIONS.md' { param($text) $text.Replace('## D033 ','## D099 ') }
Reject-P08 'wrong main' 'docs/CURRENT_STATE.md' { param($text) $text.Replace('- BaseMain: 3ee2bae2b692c76afd72d7f9622c6a0ec3e6ce22','- BaseMain: ' + ('a' * 40)) }
Reject-P08 'prior step unverified' 'planning/phase-08/steps/S01.md' { param($text) $text.Replace('ExecutionStatus: Verified','ExecutionStatus: Implemented') }
Reject-P08 'source attribution wrong' 'planning/phase-08/steps/S01.md' { param($text) [regex]::Replace($text, '(?m)^SourceHead: [a-f0-9]{40}', 'SourceHead: ' + ('b' * 40)) }
$predecessor = 'planning/phase-08/predecessor/P07-merge-verification.json'
Reject-P08 'P07 unmerged' $predecessor { param($text) $record=$text|ConvertFrom-Json; $record.pr.merged=$false; $record|ConvertTo-Json -Depth 40 }
Reject-P08 'P07 wrong main CI' $predecessor { param($text) $record=$text|ConvertFrom-Json; $record.ci.headSha=('a'*40); $record|ConvertTo-Json -Depth 40 }
Reject-P08 'P07 incomplete tests' $predecessor { param($text) $record=$text|ConvertFrom-Json; $record.tests.passed=1000; $record|ConvertTo-Json -Depth 40 }
Reject-P08 'P07 skipped job step' $predecessor { param($text) $record=$text|ConvertFrom-Json; $record.ci.jobs[0].steps[0].conclusion='skipped'; $record|ConvertTo-Json -Depth 40 }
Reject-P08 'P07 audit findings' $predecessor { param($text) $record=$text|ConvertFrom-Json; $record.audit.moderateHighCritical=1; $record|ConvertTo-Json -Depth 40 }
Reject-P08 'P07 audit unavailable' $predecessor { param($text) $record=$text|ConvertFrom-Json; $record.audit.sourceFailureRejected=$false; $record|ConvertTo-Json -Depth 40 }
Reject-P08 'P07 branch missing' $predecessor { param($text) $record=$text|ConvertFrom-Json; $record.featureBranchRetained=$false; $record|ConvertTo-Json -Depth 40 }
$ciPath = 'planning/phase-08/evidence/S01-ci.json'
Reject-P08 'CI wrong head' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.headSha=('a'*40); $record|ConvertTo-Json -Depth 40 }
Reject-P08 'CI failed job' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.jobs[0].conclusion='failure'; $record|ConvertTo-Json -Depth 40 }
Reject-P08 'CI no tests matched' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.testLines[0]='No test matches the given testcase filter'; $record|ConvertTo-Json -Depth 40 }
Reject-P08 'CI skipped tests' $ciPath { param($text) $record=$text|ConvertFrom-Json; $record.testLines[0]='Failed: 0, Passed: 1, Skipped: 1, Total: 2'; $record|ConvertTo-Json -Depth 40 }
$future = Join-Path $fixture 'planning/phase-09/steps/S01.md'
[IO.Directory]::CreateDirectory((Split-Path $future -Parent)) | Out-Null
[IO.File]::WriteAllText($future, '# Synthetic unauthorized P09 fixture only')
$rejected = $false
try { Check-P08Fixture } catch { $rejected = $true }
if (-not $rejected) { throw 'P09 implementation incorrectly authorized.' }
$script:rejections++
Write-Output "PASS: actual P08 baseline accepted; $script:rejections invalid predecessor/approval/audit/CI/source/no-match/P09 claims rejected. Source files and user schedule untouched."
