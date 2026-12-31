<#
  Exports one day, several days or the whole app as a Windows program.

    powershell -ExecutionPolicy Bypass -File tools\export.ps1 01
    powershell -ExecutionPolicy Bypass -File tools\export.ps1 01,07,12
    powershell -ExecutionPolicy Bypass -File tools\export.ps1 All
    powershell -ExecutionPolicy Bypass -File tools\export.ps1 01 -SteamOS
    powershell -ExecutionPolicy Bypass -File tools\export.ps1 All -SteamClient

  All      = the app with all 30 days (All_in_One)
  -SteamOS = for the Steam Deck: also swaps one Windows-only DLL, so that the program can start
             under Proton. Goes to export\SteamDeck
  -SteamClient = for Steam on Windows: the plain Windows program. Goes to export\SteamClientWindows
  -Vvvv    = the folder of a vvvv, if the script does not find the right one

  Result: export\Play01\Play01.exe. The program needs its whole folder.
#>
param(
  [Parameter(Mandatory = $true, Position = 0)][string[]]$Day,
  [switch]$SteamOS,
  [switch]$SteamClient,
  [string]$Vvvv
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$export = Join-Path $root 'export'
if ($SteamOS -and $SteamClient) { throw 'Choose one: -SteamOS or -SteamClient.' }
$out = if ($SteamOS) { Join-Path $export 'SteamDeck' } elseif ($SteamClient) { Join-Path $export 'SteamClientWindows' } else { $export }
# Build helpers must not stay alive after the export: they would keep this script waiting for minutes.
$env:MSBUILDDISABLENODEREUSE = '1'
$env:UseSharedCompilation = 'false'

# 1. Find vvvvc.exe, the exporter. It is part of every vvvv gamma. Releases come before previews, new before old.
if ($Vvvv) { $exe = Join-Path $Vvvv 'vvvvc.exe' }
else {
  $exe = Get-ChildItem "$env:ProgramFiles\vvvv\*\vvvvc.exe", "$env:LOCALAPPDATA\vvvv\installs\*\vvvvc.exe" -ErrorAction SilentlyContinue |
    ForEach-Object {
      if ($_.Directory.Name -match '^vvvv_gamma_(\d+\.\d+)(.*)-win-x64$') {
        [pscustomobject]@{ Path = $_.FullName; Version = [version]$Matches[1]; Release = ($Matches[2] -notmatch '-') }
      }
    } | Where-Object { $_.Version -ge [version]'8.1' } |
    Sort-Object Release, Version -Descending | Select-Object -First 1 -ExpandProperty Path
}
if (-not $exe -or -not (Test-Path $exe)) { throw 'No vvvv gamma 8.1 or newer found. Install it from https://visualprogramming.net or use -Vvvv <folder>.' }
Write-Host "vvvv: $exe"

$failed = @()
foreach ($d in ($Day -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ })) {
  if ($d -eq 'All') { $folder = Join-Path $root 'All_in_One'; $name = 'NODEVVVVEMBER26' }
  else {
    $nn = '{0:00}' -f [int]$d
    $folder = (Get-ChildItem $root -Directory -Filter "${nn}_*" | Where-Object { $_.Name -ne '00_Common' } | Select-Object -First 1).FullName
    if (-not $folder) { throw "There is no day $nn." }
    $name = "Play$nn"
  }
  $app = Join-Path $out $name
  $log = Join-Path $out "$name.log"
  New-Item -ItemType Directory -Force $out | Out-Null
  if (Test-Path $app) { Remove-Item $app -Recurse -Force }   # vvvvc does not remove old files

  # 2. Export. RelativeToOutput: the program looks for its data files next to the .exe.
  Write-Host "== $name (takes about a minute)"
  $a = "`"$folder\$name.vl`" --output-directory `"$out`" --rid win-x64 --platform x64 --output-type WinExe --asset-behavior RelativeToOutput"
  $p = Start-Process $exe -ArgumentList $a -RedirectStandardOutput $log -RedirectStandardError "$log.err" -WindowStyle Hidden -PassThru
  $null = $p.Handle      # without this, ExitCode stays empty
  $p.WaitForExit()       # -Wait would also wait for every helper process
  if ($p.ExitCode -ne 0 -or -not (Test-Path "$app\$name.exe")) {
    Write-Warning "$name failed, see $log"; $failed += $name; continue
  }

  # 3. vvvvc exports the code only. Put the data files next to the .exe.
  $sources = if ($d -eq 'All') { Get-ChildItem $root -Directory -Filter '??_*' | ForEach-Object FullName } else { $folder }
  foreach ($s in $sources) {
    if (Test-Path "$s\data") { New-Item -ItemType Directory -Force "$app\data" | Out-Null; Copy-Item "$s\data\*" "$app\data" -Recurse -Force }
  }
  if (Test-Path "$folder\rive") { New-Item -ItemType Directory -Force "$app\rive" | Out-Null; Copy-Item "$folder\rive\*.riv" "$app\rive" -Force }

  # 4. Proton has no WMI. Without this replacement the program stops at the start.
  if ($SteamOS) {
    $stub = Join-Path $export '_mmi_stub\Microsoft.Management.Infrastructure.dll'
    if (-not (Test-Path $stub)) {
      & dotnet build "$PSScriptRoot\steamos\mmi_stub\MmiStub.csproj" -c Release -o "$export\_mmi_stub" -v q -nologo | Out-Host
      if ($LASTEXITCODE -ne 0) { throw 'The replacement DLL could not be built. Is a .NET SDK installed?' }
    }
    $dll = Join-Path $app 'microsoft.management.infrastructure.dll'
    if (Test-Path $dll) { Copy-Item $stub $dll -Force; Write-Host '   prepared for SteamOS' }
  }
  Write-Host "   done: $app\$name.exe"
}
if ($failed) { throw "Failed: $($failed -join ', ')" }
