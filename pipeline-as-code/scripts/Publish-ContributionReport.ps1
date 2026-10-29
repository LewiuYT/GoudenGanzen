param([Parameter(Mandatory)][string]$ReportDirectory, [string]$Branch='contribution-reports')
$ErrorActionPreference='Stop'
if (!$env:SYSTEM_ACCESSTOKEN) { throw 'System.AccessToken ontbreekt.' }
$source=(Resolve-Path $ReportDirectory).Path
$remote=git remote get-url origin
if ($LASTEXITCODE -ne 0) { throw 'Repositoryadres ontbreekt.' }
$temp=Join-Path ([IO.Path]::GetTempPath()) ('contribution-publish-'+[guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $temp | Out-Null
function GitChecked([string[]]$Arguments) {
    & git @Arguments
    if ($LASTEXITCODE -ne 0) { throw "Git-bewerking mislukt: $($Arguments[0])" }
}
Push-Location $temp
try {
    # The OAuth token is passed via environment configuration, not committed or logged.
    $env:GIT_CONFIG_COUNT='1'
    $env:GIT_CONFIG_KEY_0='http.extraheader'
    $env:GIT_CONFIG_VALUE_0="AUTHORIZATION: bearer $env:SYSTEM_ACCESSTOKEN"
    GitChecked @('init','--quiet')
    GitChecked @('remote','add','origin',$remote)
    $existing=& git ls-remote --heads origin "refs/heads/$Branch"
    if ($LASTEXITCODE -ne 0) { throw 'Rapportbranch opzoeken mislukt.' }
    if ($existing) {
        GitChecked @('fetch','--quiet','origin',"refs/heads/$Branch")
        GitChecked @('checkout','--quiet','-b',$Branch,'FETCH_HEAD')
    } else { GitChecked @('checkout','--quiet','--orphan',$Branch) }
    GitChecked @('config','user.name','Bijdragenrapport pipeline')
    GitChecked @('config','user.email','contribution-report@example.invalid')
    foreach ($file in @('rapport.md','overzicht.csv','lagen.csv','detail.csv')) {
        Copy-Item -LiteralPath (Join-Path $source $file) -Destination (Join-Path $temp $file)
    }
    GitChecked @('add','--','rapport.md','overzicht.csv','lagen.csv','detail.csv')
    & git diff --cached --quiet
    $difference=$LASTEXITCODE
    if ($difference -eq 0) { Write-Host 'Rapport ongewijzigd.' }
    elseif ($difference -eq 1) {
        GitChecked @('commit','--quiet','-m','Werk bijdragenrapport bij [skip ci]')
        GitChecked @('push','origin',"HEAD:refs/heads/$Branch")
    } else { throw 'Verschillen controleren mislukt.' }
} finally {
    Pop-Location
    Remove-Item Env:GIT_CONFIG_COUNT,Env:GIT_CONFIG_KEY_0,Env:GIT_CONFIG_VALUE_0 -ErrorAction SilentlyContinue
}
