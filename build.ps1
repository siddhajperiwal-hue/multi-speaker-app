$ErrorActionPreference = 'Stop'
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
Push-Location $PSScriptRoot
try {
    New-Item -ItemType Directory -Force dist | Out-Null
    & $csc -nologo -optimize -target:winexe -platform:x64 -win32icon:app.ico -main:Entry -out:dist\SpeakerPair.exe SpeakerPair.cs
    if ($LASTEXITCODE) { throw 'Building the app failed.' }
    & $csc -nologo -optimize -target:winexe -platform:x64 -win32icon:app.ico '-resource:dist\SpeakerPair.exe,app' -out:dist\SpeakerPairSetup.exe Setup.cs
    if ($LASTEXITCODE) { throw 'Building the setup failed.' }
    Get-ChildItem dist | Select-Object Name, Length
} finally { Pop-Location }
