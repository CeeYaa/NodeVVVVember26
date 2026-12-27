@echo off
rem Starts a patch in vvvv gamma. Called by PlayNN.bat and NODEVVVVEMBER26.bat.
rem Usage: start.bat "path\to\patch.vl"
rem
rem vvvv is searched in its standard folder C:\Program Files\vvvv, in this order:
rem   8.2 stable, 8.2 preview, 8.1 stable, 8.3 to 8.5
rem Another place? Set VVVV_EXE to the full path of your vvvv.exe.
rem
rem The packages in 00_Common\vl-libs are handed over as a NuGet package folder.
setlocal
set "DOC=%~f1"
for %%I in ("%~dp0..") do set "ROOT=%%~fI"
set "LIBS=%ROOT%\00_Common\vl-libs"
set "HOME_VVVV=%ProgramFiles%\vvvv"

if not exist "%DOC%" (
    echo Patch not found: "%DOC%"
    goto fail
)
if not exist "%LIBS%\VL.IO.GamePad" (
    echo Packages not found: "%LIBS%"
    echo Please download the whole repository, not a single folder.
    goto fail
)

if defined VVVV_EXE goto check
call :find "8.2.?-win-x64"
call :find "8.2-win-x64"
call :find "8.2-0*-win-x64"
call :find "8.1.?-win-x64"
call :find "8.1-win-x64"
call :find "8.3*-win-x64"
call :find "8.4*-win-x64"
call :find "8.5*-win-x64"
:check
if not defined VVVV_EXE goto missing
if not exist "%VVVV_EXE%" goto missing

rem Is another version of vvvv open? Then start this one next to it.
set "MORE="
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -Command "if (Get-Process vvvv -ErrorAction Ignore | Where-Object Path -ne $env:VVVV_EXE) { exit 10 }"
if errorlevel 10 set "MORE=--allowmultiple"

echo vvvv:     "%VVVV_EXE%"
echo packages: "%LIBS%"
echo patch:    "%DOC%"
start "" "%VVVV_EXE%" %MORE% --package-repositories "%LIBS%" -o "%DOC%"
exit /b 0

:find
if defined VVVV_EXE exit /b
if exist "%HOME_VVVV%\vvvv_gamma_%~1\vvvv.exe" set "VVVV_EXE=%HOME_VVVV%\vvvv_gamma_%~1\vvvv.exe" & exit /b
for /f "delims=" %%D in ('dir /b /ad /o-n "%HOME_VVVV%\vvvv_gamma_%~1" 2^>nul') do if not defined VVVV_EXE if exist "%HOME_VVVV%\%%D\vvvv.exe" set "VVVV_EXE=%HOME_VVVV%\%%D\vvvv.exe"
exit /b

:missing
echo vvvv gamma 8.1 or newer was not found in "%HOME_VVVV%".
echo Get it from https://visualprogramming.net
echo Installed somewhere else? Set VVVV_EXE to the full path of your vvvv.exe.
:fail
pause
exit /b 1
