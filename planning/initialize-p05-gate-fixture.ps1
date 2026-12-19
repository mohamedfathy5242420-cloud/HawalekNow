param([Parameter(Mandatory)][string]$Root, [Parameter(Mandatory)][string]$Fixture)
$ErrorActionPreference = 'Stop'
if ((Get-Content -LiteralPath (Join-Path $Root 'docs/CURRENT_STATE.md') -Raw) -notmatch '(?m)^- Phase: P0[6789]\r?$') { return }
$resolvedRoot = [IO.Path]::GetFullPath($Root)
$resolvedFixture = (Resolve-Path -LiteralPath $Fixture).Path
$relativeFixture = [IO.Path]::GetRelativePath($resolvedRoot, $resolvedFixture).Replace('\', '/')
if ($relativeFixture -notmatch '^tmp/p05-(closure-)?gates-[0-9a-f]{32}$') { throw 'Refusing to rewrite a non-fixture directory.' }
# Replay the preserved predecessor receipt only in this owned historical fixture.
# The real P05 tree and branch remain unchanged; P06 has separate rejection tests.
foreach ($entry in @(
        @('docs/P05_CLOSED_STATE.md', 'docs/CURRENT_STATE.md'),
        @('planning/phase-06/predecessor/P05-merge-verification.json', 'planning/phase-05/merge-verification.json'),
        @('planning/phase-06/predecessor/P05-merge-receipt.md', 'planning/phase-05/MERGE_RECEIPT.md'),
        @('planning/phase-06/predecessor/P05-handoff.md', 'planning/phase-05/handoffs/S09-to-P06.md')
    )) {
    [IO.File]::Copy((Join-Path $Root $entry[0]), (Join-Path $resolvedFixture $entry[1]), $true)
}
foreach ($document in Get-ChildItem -LiteralPath $resolvedFixture -Filter '*.md' -Recurse -File) {
    $text = [IO.File]::ReadAllText($document.FullName)
    $text = [regex]::Replace($text, '\[([^\]\r\n]+)\]\([^)\r\n]*phase-0[6789][^)\r\n]*\)', '$1')
    [IO.File]::WriteAllText($document.FullName, $text, [Text.UTF8Encoding]::new($false))
}
