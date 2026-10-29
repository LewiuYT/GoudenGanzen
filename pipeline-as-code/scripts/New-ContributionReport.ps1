param(
    [string]$OutputDirectory = './contribution-report',
    [string]$InputLog,
    [string]$InputFileList,
    [string]$InputMetadata,
    [ValidateSet('all','last7days','last30days','custom')][string]$Period = 'all',
    [string]$FromDate,
    [string]$ToDate,
    [string]$Revision = 'HEAD',
    [string[]]$ExcludedCommits = @(
        '203b95e38d02f834b8d4e5d8a3d5ed15cb60b007',
        '6b9e6219c112fec70d3c59c9171fc93e042d51ea'
    )
)
$ErrorActionPreference = 'Stop'
if ($InputLog) {
    $lines = Get-Content -LiteralPath $InputLog -Encoding UTF8
    $scope = 'Aangeleverde export (alle daarin opgenomen branches)'
    if ($InputMetadata) {
        $metadata = Get-Content -LiteralPath $InputMetadata -Raw -Encoding UTF8 | ConvertFrom-Json
        $scope = "Export van $($metadata.scope); broncommit $($metadata.sourceCommit); export-run $($metadata.buildId)"
    }
} else {
    # Full history is required; a shallow clone would give incomplete totals.
    $shallow = git rev-parse --is-shallow-repository
    if ($LASTEXITCODE -ne 0) { throw 'Geen Git-repository gevonden.' }
    if ($shallow -eq 'true') { throw 'Onvolledige geschiedenis: gebruik fetchDepth: 0.' }
    $lines = git -c core.quotePath=false log $Revision --no-merges --numstat --find-renames --encoding=UTF-8 '--format=COMMIT|%H|%aN|%aE|%aI|%cI|%s'
    if ($LASTEXITCODE -ne 0) { throw 'Git-geschiedenis lezen mislukt.' }
    $scope = "Geschiedenis bereikbaar vanaf $Revision (geen mergecommits)"
}
$commits = @(); $rows = @(); $current = $null
foreach ($line in $lines) {
    if ($line.StartsWith('COMMIT|')) {
        $p = $line -split '\|',7
        if ($p.Count -ne 7) { throw 'Onverwacht commitformaat.' }
        $current = [pscustomobject]@{Hash=$p[1];Author=$p[2];Email=$p[3].ToLowerInvariant();Date=$p[4].Substring(0,10);Timestamp=$p[4];Message=$p[6]}
        $commits += $current
    } elseif ($line -match '^(\d+|-)\t(\d+|-)\t(.+)$') {
        if ($null -eq $current) { throw 'Bestandswijziging zonder commit.' }
        $path=$Matches[3]; $added=0L; $deleted=0L; $binary=$Matches[1] -eq '-'
        if (!$binary) { $added=[long]$Matches[1]; $deleted=[long]$Matches[2] }
        # Normalize Git's compact rename notation to the destination path.
        $destination = [regex]::Replace($path,'\{[^{}]* => ([^{}]*)\}','$1')
        if ($destination -match '^.+ => (.+)$') { $destination=$Matches[1] }
        $category='Applicatie'
        if ($current.Hash -in $ExcludedCommits) { $category='Startimport' }
        elseif ($destination -match '/Migrations/|/wwwroot/lib/|/obj/|/bin/') { $category='Gegenereerd/extern' }
        elseif ($destination -notmatch '\.(cs|razor|css|js)$') { $category='Configuratie/overig' }
        $rows += [pscustomobject]@{Author=$current.Author;Email=$current.Email;Date=$current.Date;Hash=$current.Hash;Message=$current.Message;Path=$path;Destination=$destination;Category=$category;Binary=$binary;Added=$added;Deleted=$deleted}
    }
}
if ($commits.Count -eq 0) { throw 'Geen commits gevonden.' }
try { $zone=[TimeZoneInfo]::FindSystemTimeZoneById('Europe/Brussels') }
catch { $zone=[TimeZoneInfo]::FindSystemTimeZoneById('Romance Standard Time') }
$reference=[DateTimeOffset]::UtcNow
if ($InputMetadata -and $metadata.exportedAtUtc) { $reference=[DateTimeOffset]$metadata.exportedAtUtc }
$anchor=[TimeZoneInfo]::ConvertTime($reference,$zone).Date
function Read-Date([string]$text) {
    $parsed=[datetime]::MinValue
    if (![datetime]::TryParseExact($text.Trim(),[string[]]@('yyyy-MM-dd','dd/MM/yyyy'),[Globalization.CultureInfo]::InvariantCulture,[Globalization.DateTimeStyles]::None,[ref]$parsed)) {
        throw "Ongeldige datum '$text'. Gebruik dd/MM/yyyy of yyyy-MM-dd."
    }
    return $parsed.Date
}
$periodLabel='Volledige beschikbare periode'
if ($Period -ne 'all') {
    switch ($Period) {
        'last7days' { $start=$anchor.AddDays(-6); $end=$anchor }
        'last30days' { $start=$anchor.AddDays(-29); $end=$anchor }
        'custom' {
            if ([string]::IsNullOrWhiteSpace($FromDate) -or [string]::IsNullOrWhiteSpace($ToDate)) { throw 'Geef voor een eigen periode zowel een begin- als einddatum op.' }
            $start=Read-Date $FromDate; $end=Read-Date $ToDate
        }
    }
    if ($start -gt $end) { throw 'Begindatum moet voor of op de einddatum liggen.' }
    $commits=@($commits | Where-Object {
        $localDate=[TimeZoneInfo]::ConvertTime([DateTimeOffset]::Parse($_.Timestamp),$zone).Date
        $localDate -ge $start -and $localDate -le $end
    })
    $included=@{}
    foreach ($commit in $commits) { $included[$commit.Hash]=$true }
    $rows=@($rows | Where-Object { $included.ContainsKey($_.Hash) })
    $periodLabel="$($start.ToString('dd/MM/yyyy')) t/m $($end.ToString('dd/MM/yyyy')) (einddatum inbegrepen; Europe/Brussels)"
}
function Total($items, $field) { $value=($items | Measure-Object -Property $field -Sum).Sum; if ($null -eq $value) { return 0 }; return [long]$value }
function Cell([string]$value) { return $value.Replace('|','\|').Replace('<','&lt;').Replace('>','&gt;') }
New-Item -ItemType Directory -Force -Path $OutputDirectory | Out-Null
$summary=@(); $layers=@()
$projectRoots=@()
if ($InputFileList) {
    $projectRoots=@(Get-Content -LiteralPath $InputFileList -Encoding UTF8 | Where-Object { $_ -match '\.(csproj|fsproj|vbproj)$' } | ForEach-Object {
        if ($_.Contains('/')) { $_.Substring(0,$_.LastIndexOf('/')) } else { '' }
    } | Sort-Object -Unique | Sort-Object Length -Descending)
}
function Project-For([string]$path) {
    foreach ($root in $projectRoots) { if (!$root) { return '(project in hoofdmap)' }; if ($path.StartsWith($root+'/')) { return $root } }
    if ($path.Contains('/')) { return ($path -split '/')[0] }
    return '(repositorybestanden)'
}
foreach ($group in $commits | Group-Object Email | Sort-Object Name) {
    $name=($group.Group | Select-Object -First 1).Author
    $person=@($rows | Where-Object Email -eq $group.Name)
    $app=@($person | Where-Object Category -eq 'Applicatie')
    $summary += [pscustomobject]@{Author=$name;Commits=$group.Count;Days=@($group.Group.Date | Sort-Object -Unique).Count;Added=(Total $app Added);Deleted=(Total $app Deleted);RawAdded=(Total $person Added);RawDeleted=(Total $person Deleted)}
    foreach ($project in $person | Group-Object { Project-For $_.Destination }) {
        $projectApp=@($project.Group | Where-Object Category -eq 'Applicatie')
        $layers += [pscustomobject]@{Author=$name;Project=$project.Name;Added=(Total $projectApp Added);Deleted=(Total $projectApp Deleted);RawAdded=(Total $project.Group Added);RawDeleted=(Total $project.Group Deleted)}
    }
}
$summary=@($summary | Sort-Object Added -Descending)
$dates=@($commits.Date | Sort-Object)
$md=@(
    '# ContributionReport',
    '',
    "Gekozen periode: $periodLabel. $($commits.Count) commits. $scope.",
    '',
    '## Bijdragen per persoon',
    '',
    '| Auteur | Commits | Dagen met commits | Applicatie + | Applicatie - | Ruw + | Ruw - |',
    '|---|---:|---:|---:|---:|---:|---:|'
)
foreach ($s in $summary) { $md += "| $(Cell $s.Author) | $($s.Commits) | $($s.Days) | $($s.Added) | $($s.Deleted) | $($s.RawAdded) | $($s.RawDeleted) |" }
if ($commits.Count -eq 0) { $md += @('', 'Geen commits in de gekozen periode. Dit is geen fout en betekent niet automatisch dat er niet gewerkt is.') }
$md += @('', '## Bijdragen per project', '', '| Auteur | Project | Applicatie + | Applicatie - | Ruw + | Ruw - |', '|---|---|---:|---:|---:|---:|')
foreach ($l in $layers | Sort-Object Author,Project) {
    $md += "| $(Cell $l.Author) | $(Cell $l.Project) | $($l.Added) | $($l.Deleted) | $($l.RawAdded) | $($l.RawDeleted) |"
}
$md += @('', 'lagen.csv bevat de projecttotalen. detail.csv bevat alle bestandwijzigingen per commit. Projecten worden herkend aan projectbestanden in de huidige bestandenlijst; anders wordt de eerste map gebruikt.', '', 'Applicatieregels: .cs, .razor, .css en .js; zonder de geconfigureerde startcommits, Migrations, wwwroot/lib, obj en bin. Configuratie telt alleen mee in de ruwe totalen. Binaire bestanden hebben geen regeltelling.', '', 'Dit meet geregistreerde wijzigingen, geen kwaliteit, gewerkte uren of bewezen auteurschap. Sjablonen, commentaar en herschreven regels kunnen meetellen. Verschillende e-mailadressen blijven afzonderlijke identiteiten; gebruik een Git .mailmap om accounts te koppelen.')
if ($InputFileList) {
    $trackedFiles=@(Get-Content -LiteralPath $InputFileList -Encoding UTF8 | Where-Object { $_.Trim() })
    $md += @('', "De meegeleverde bestandenlijst bevat $($trackedFiles.Count) gevolgde bestanden op het exportmoment. De regeltellingen komen uit bijdragen.txt; bestanden.txt geeft de actuele structuur weer.")
    Copy-Item -LiteralPath $InputFileList -Destination (Join-Path $OutputDirectory 'bestanden.txt')
}
$md | Set-Content -LiteralPath (Join-Path $OutputDirectory 'rapport.md') -Encoding UTF8
$summary | Export-Csv (Join-Path $OutputDirectory 'overzicht.csv') -NoTypeInformation -Encoding UTF8
$layers | Export-Csv (Join-Path $OutputDirectory 'lagen.csv') -NoTypeInformation -Encoding UTF8
$rows | Export-Csv (Join-Path $OutputDirectory 'detail.csv') -NoTypeInformation -Encoding UTF8
Write-Host "Rapport gemaakt: $(Join-Path $OutputDirectory 'rapport.md')"
