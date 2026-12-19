param([string]$Root = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
$state = Get-Content (Join-Path $Root 'docs/CURRENT_STATE.md') -Raw
if ($state -match '(?m)^- AcceptanceDecision: D036\r?$') {
    & (Join-Path $PSScriptRoot 'verify-p09-closure.ps1') -Root $Root
} else {
    & (Join-Path $PSScriptRoot 'verify-p09-review.ps1') -Root $Root
}
