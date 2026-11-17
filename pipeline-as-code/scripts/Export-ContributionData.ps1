param([Parameter(Mandatory)][string]$OutputDirectory)
$ErrorActionPreference='Stop'
$shallow=git rev-parse --is-shallow-repository
if ($LASTEXITCODE -ne 0) { throw 'Geen Git-repository gevonden.' }
if ($shallow -eq 'true') { throw 'Onvolledige geschiedenis: gebruik fetchDepth: 0.' }
New-Item -ItemType Directory -Force -Path $OutputDirectory | Out-Null
$logPath=Join-Path (Resolve-Path $OutputDirectory).Path 'bijdragen.txt'
git -c core.quotePath=false log HEAD --no-merges --numstat --find-renames --encoding=UTF-8 '--format=COMMIT|%H|%aN|%aE|%aI|%cI|%s' "--output=$logPath"
if ($LASTEXITCODE -ne 0) { throw 'bijdragen.txt exporteren mislukt.' }
$files=git -c core.quotePath=false ls-files
if ($LASTEXITCODE -ne 0) { throw 'bestanden.txt exporteren mislukt.' }
$files | Set-Content -LiteralPath (Join-Path $OutputDirectory 'bestanden.txt') -Encoding UTF8
$commit=git rev-parse HEAD
if ($LASTEXITCODE -ne 0) { throw 'Broncommit opzoeken mislukt.' }
[ordered]@{
    schemaVersion=1
    scope='HEAD (bereikbare geschiedenis, zonder mergecommits)'
    sourceCommit=$commit
    sourceBranch=$env:BUILD_SOURCEBRANCH
    buildId=$env:BUILD_BUILDID
    repository=$env:BUILD_REPOSITORY_NAME
    exportedAtUtc=[DateTime]::UtcNow.ToString('o')
} | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $OutputDirectory 'metadata.json') -Encoding UTF8
Write-Host 'bijdragen.txt, bestanden.txt en metadata.json zijn aangemaakt.'
