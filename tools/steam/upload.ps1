<#
  Brings the app with all 30 days to Steam (app 3029100, depot 3029101).

    powershell -ExecutionPolicy Bypass -File tools\steam\upload.ps1
        checks the export only. No login, nothing leaves this computer.
    powershell -ExecutionPolicy Bypass -File tools\steam\upload.ps1 -Account NAME
        test run with Steam: logs in, compares the files, uploads nothing.
    powershell -ExecutionPolicy Bypass -File tools\steam\upload.ps1 -Account NAME -Upload
        uploads the build. Players do not get it until you set it live in Steamworks.

  -Branch   = with -Upload: sets the build live on this beta branch (it must exist in Steamworks)
  -Desc     = note for the list of builds in Steamworks
  -SteamCmd = the path of steamcmd.exe, default export\_steamcmd\steamcmd.exe

  steamcmd asks for the password and Steam Guard itself. Never write them into a file.
  The export for the Steam Deck is used for Windows and SteamOS:
    powershell -ExecutionPolicy Bypass -File tools\export.ps1 All -SteamOS
#>
param([string]$Account, [switch]$Upload, [string]$Branch, [string]$Desc, [string]$SteamCmd)
$ErrorActionPreference = 'Stop'
$root = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$app = Join-Path $root 'export\SteamDeck\NODEVVVVEMBER26'
$out = Join-Path $root 'export\_steampipe'
if (-not $SteamCmd) { $SteamCmd = Join-Path $root 'export\_steamcmd\steamcmd.exe' }
if ($Upload -and -not $Account) { throw '-Upload needs -Account.' }
if ($Branch -and -not $Upload) { throw '-Branch needs -Upload.' }
if ($Branch -eq 'default') { throw 'Steam does not allow this for "default". Set the build live in Steamworks.' }
if ("$Account$Branch$Desc" -match '["\\{}\r\n]') { throw 'Quotes, backslashes and braces are not allowed.' }

# 1. Is the export complete and clean?
if (-not (Test-Path "$app\NODEVVVVEMBER26.exe")) { throw 'No export found. Run: tools\export.ps1 All -SteamOS' }
foreach ($f in 'coreclr.dll', 'data\vl_packages.json', 'data\db\bundles', 'rive') {
  if (-not (Test-Path "$app\$f")) { throw "The export is not complete, missing: $f" }
}
$stub = Get-Item "$app\microsoft.management.infrastructure.dll"
if ($stub.Length -gt 50KB) { throw 'This export is not prepared for SteamOS. Export again with -SteamOS.' }
# A started program leaves shader files and logs in its folder. They do not belong on Steam.
$used = 'log', 'instance-0000' | Where-Object { Test-Path "$app\$_" }
if ($used) { throw "This export was already started (found: $($used -join ', ')). Export again before the upload." }
$sum = Get-ChildItem $app -Recurse -File | Where-Object Extension -ne '.pdb' | Measure-Object Length -Sum
Write-Host ("export:  {0} files, {1:N0} MB, from {2:yyyy-MM-dd HH:mm}" -f $sum.Count, ($sum.Sum / 1MB), (Get-Item "$app\NODEVVVVEMBER26.exe").LastWriteTime)

# 2. Write the build script with absolute paths.
New-Item -ItemType Directory -Force $out | Out-Null
if (-not $Desc) { $Desc = 'NODEVVVVEMBER26 ' + (Get-Date -Format 'yyyy-MM-dd HH:mm') }
$vdf = Get-Content "$PSScriptRoot\app_build_3029100.vdf" -Raw
$preview = if ($Upload) { '0' } else { '1' }
$vdf = $vdf.Replace('"Desc" "NODEVVVVEMBER26"', "`"Desc`" `"$Desc`"")
$vdf = $vdf.Replace('"Preview" "1"', "`"Preview`" `"$preview`"" + $(if ($Branch) { "`r`n`t`"SetLive`" `"$Branch`"" }))
$vdf = $vdf.Replace('..\..\export\SteamDeck\NODEVVVVEMBER26\', "$app\").Replace('..\..\export\_steampipe\', "$out\")
$file = Join-Path $out 'app_build_3029100.vdf'
[IO.File]::WriteAllText($file, $vdf, (New-Object Text.UTF8Encoding $false))
Write-Host "script:  $file"
if (-not $Account) { Write-Host 'Check passed. Nothing was sent to Steam.'; return }

# 3. Hand over to Steam.
if (-not (Test-Path $SteamCmd)) { throw "steamcmd.exe not found: $SteamCmd. It is in the Steamworks SDK: tools\ContentBuilder\builder" }
Write-Host $(if ($Upload) { 'UPLOAD to Steam' } else { 'test run, no upload' })
& $SteamCmd +login $Account +run_app_build $file +quit
if ($LASTEXITCODE -ne 0) { throw "steamcmd stopped with code $LASTEXITCODE, see $out" }
