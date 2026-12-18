# Builds "dist\Black Hole Sun.scr" with the C# compiler that comes with Windows.
# The first build also fetches the black hole itself, the ASTRA XI page, from its author's site.
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$dist = Join-Path $root 'dist'

$page = Join-Path $root 'page\index.html'
$source = 'https://astra-11.astra-11-worker.workers.dev/'
$tested = '57617c437ba81aba6b522b75f3f1c0f4ca68c4e9c9636046da131f0cf5f1044d' # the version of 18 December 2026
if (-not (Test-Path $page)) {
    Write-Host "Fetching the ASTRA XI page from $source"
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
    Invoke-WebRequest $source -OutFile $page -UseBasicParsing
}
if ((Get-FileHash $page -Algorithm SHA256).Hash -ne $tested) {
    Write-Warning 'The ASTRA XI page has changed since this screen saver was tested. It may still work, so try it before you install it.'
}

New-Item -ItemType Directory -Force "$dist\page" | Out-Null
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ `
    "/out:$dist\Black Hole Sun.scr" `
    /r:System.Windows.Forms.dll /r:System.Drawing.dll `
    "/r:$root\lib\Microsoft.Web.WebView2.Core.dll" "/r:$root\lib\Microsoft.Web.WebView2.WinForms.dll" `
    "$root\src\BlackHoleSun.cs"
if ($LASTEXITCODE) { throw 'The build failed.' }
Copy-Item "$root\lib\*" $dist -Force
Copy-Item "$root\page\*" "$dist\page" -Force
Write-Host "Built $dist\Black Hole Sun.scr"
