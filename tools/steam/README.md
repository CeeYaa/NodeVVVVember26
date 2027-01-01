# Upload to Steam

App 3029100, depot 3029101. One build for Windows and SteamOS: Steam starts the Windows program on the Steam Deck with Proton.

1. Export: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 All -SteamOS`
2. Do **not** start the exported program. It would write shader files and logs into its folder.
3. Check: `powershell -ExecutionPolicy Bypass -File tools\steam\upload.ps1`
4. Test run with Steam, no upload: add `-Account NAME`
5. Upload: add `-Account NAME -Upload`, for a beta branch also `-Branch test`
6. In Steamworks, *SteamPipe → Builds*: set the build live, then *Publish*.

Launch option in Steamworks: `NODEVVVVEMBER26.exe`, Windows, 64-bit.

`steamcmd.exe` belongs in `export\_steamcmd\` (from the Steamworks SDK, `tools\ContentBuilder\builder`). It keeps the login there, so do not move this folder to OneDrive or into the repository.
