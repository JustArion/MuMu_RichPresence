Below is a summary of what the application does in a categorized way.
A simpler non-technical explanation of what our program does can be found [here](summary.md)
 
> [!NOTE]
> `???` represents an unknown / variable folder or path<br/>
> `~` represents the application's directory "MuMu_RichPresence Standalone.exe"<br/>
> `*` represents a wildcard for a file / folder name<br/>
> `\\.\pipe\` represents a named pipe

### Files / Pipes / Registry

| Path                                                                        | Reason                                                                                         |
|-----------------------------------------------------------------------------|------------------------------------------------------------------------------------------------|
| `\\.\pipe\discord-ipc-*`                                                    | Sending the Rich Presence to your Discord                                                      |
| `~\MuMu RichPresence.log`                                                   | Log file                                                                                       |
| `~\..\MuMu RichPresence.log`                                                | Setup version log file                                                                         |
| `~\cache\detectable.json`                                                   | Cache of all Official Discord Rich Presences                                                   |
| `~\cache\detectable.temp.json`                                              | Temporary file of the above. Used to reduce the chances of file corruption                     |
| `~\cache\AndroidManifest.xml`                                               | Used to help `resources.arsc`                                                                  |
| `~\cache\resources.arsc`                                                    | Used to determine the current app's display name when using `--experimental`|
| `\HKCU\Software\Microsoft\Windows\CurrentVersion\Run\MuMu RichPresence`     | Run on Startup                                                                                 |
| `%APPDATA%\Microsoft\Windows\Start Menu\Programs\MuMuPlayer\MuMuPlayer.lnk` | Shortcut to help in finding where MuMu Emulator is installed                                   |
| `???\..\vms\???\logs\shell.log`                                             | (From the shortcut) Reads and parses some of the log file to know what app is being ran if any. Updates `LastAccessTime` on the file |
| `???\..\vms\MuMuPlayerGlobal-*\configs\vm_config.json`                      | (From the shortcut) Used to find the IP and Port for ADB to connect to the MuMu Emulator       |
| `???\adb.exe`                                                               | (From the shortcut) Used to query running apps and activity info from MuMu Emulator            |

### Network

> [!NOTE]
> `{EXAMPLE}` represents a variable name that will be substituted in called "EXAMPLE"

| URL                                                                                                      | Reason                                                              | Type   |
|----------------------------------------------------------------------------------------------------------|---------------------------------------------------------------------|--------|
| `https://github.com/JustArion/MuMu_RichPresence`                                                         | Optional Auto-Update check                                          | Update |
| `https://discord.com/api/v9/games/detectable`                                                            | Used to get the application ids of registered games on Discord      | JSON   |
| `https://play.google.com/store/apps/details?id={PackageName}`                                            | Used to get the icon for the game you're currently playing  on MuMu | HTML   |
| `https://article.biliimg.com/bfs/game/{IconURL}`                                                         | This is a CDN for the BiliGame store page                           | Image  |
| `https://line3-h5-mobile-api.biligame.com/game/center/h5/search/game_name?keyword={GameName}&sdk_type=2` | Used to search for an associated app for the display name           | JSON   |
| `{Arguments.CustomSeqUrl}` or `http://localhost:9999`| Application Telemetry (Does not leave your device unless you change it via [Custom Launch Args](readme.md#custom-launch-args))                       | JSON|
| `{LocalIP}:{LocalPort}`| [ADB](https://developer.android.com/tools/adb) connects to the MuMu Emulator and can execute [these](../src/MuMu_RichPresence/MuMu/Interop/IMuMuInterop.cs) commands, IP & Port are read from MuMu's `vm_config.json`  | ADB|



---
# Old Permissions (No longer updated)

- `IO`
    - Connects to named pipe (`discord-ipc-{0}`)
        - Handled by Nuget package [DiscordRichPresence](https://www.nuget.org/packages/DiscordRichPresence)
    - `Write Access`
        - Writes a single Log File to the `MuMu RichPresence.exe` directory
            - `MuMu RichPresence.log`
        - Creates a `cache` directory in the `MuMu RichPresence.exe` directory
        - Writes two JSON Files to the `cache` directory
            - `detectable.json`
            - `detectable.temp.json`
              - A temp file that will be moved to be `detectable.json`
            - This is a reduced cached collection of `https://discord.com/api/v9/games/detectable`
        - _Can_ create a single registry key (`\HKCU\Software\Microsoft\Windows\CurrentVersion\Run\MuMu RichPresence`)
            - For running on startup
            - Default is off, configurable by the user
        - _Can_ write a single XML File to the `cache` directory
          - `AndroidManifest.xml`
          - This is normally followed with `resources.arsc`
          - Are temp files extracted from within MuMu Emulator about an APK file (A Game)
      - _Can_ write a single ARSC File to the `cache` directory
          - `resources.arsc`
          - This is normally followed with `AndroidManifest.xml`
          - Are temp files extracted from within MuMu Emulator about an APK file (A Game)
    - `Read Access`
        - Reads Start Menu shortcuts for `MuMu Player*` / `MuMuPlayer*`
        - Walks the directory of the file found previously (`MuMu Player*` / `MuMuPlayer*`)
            - `../vms/???/logs/shell.log`
        - Reads the file (`logs/shell.log`) if it exists
            - See [Technical-Document](technical-1.md)
        - Reads directory changes for a single directory (`Logs/`)
            - The "File System Watcher" watches for changes on `shell.log` only
        - Reads a single registry key (`\HKCU\Software\Microsoft\Windows\CurrentVersion\Run\MuMu RichPresence`)
            - Run on Startup
        - Reads the first `.env` file it finds in either the current `.exe` directory or in its parent's (recursively)
        - Walks to the root directory from `MuMuNxDevice.exe` (MuMuPlayerGlobal-12.0)
          - Searches for any files in the root directory and subdirectories for `adb.exe` 
          - Searches for the `vms` directory in the root directory, then searches in subdirectories for `vm_config.json`
        - Reads the previously created JSON File from the `cache` directory
          - `detectable.json`
        - Reads the previously created XML File from the `cache` directory
          - `AndroidManifest.xml`
          - Only reads the application label resource index
        - Reads the previously created ARSC File from the `cache` directory
          - `resources.arsc`
          - Only reads the application label
    - `Delete Access`      
      - Moves a single JSON File from the `cache` directory
        - `detectable.temp.json` -> `detectable.json`
      - Deletes a single XML File from the `cache` directory
        - `AndroidManifest.xml`
      - Deletes a single ARSC File from the `cache` directory
        - `resources.arsc`
- `Network`
    - `Download Access`
        - _Can_ download updates from `https://github.com/JustArion/MuMu_RichPresence`
            - Handled by Nuget package [Velopack](https://www.nuget.org/packages/Velopack)
        - Downloads info from `https://discord.com/api/v9/games/detectable`
            - This is used to get the application ids of registered games on Discord
            - JSON data
        - Accesses the site `https://play.google.com/store/apps/details?id=`
            - The id would be the package name of the app used
            - This is used to get the icon for the game you're currently playing  on MuMu
            - HTML data
        - Accesses the site `https://article.biliimg.com/bfs/game/`
          - Rich Presence icon url after `/game/`
          - This is a CDN for the BiliGame store page
          - Image data
        - Accesses the site `https://line3-h5-mobile-api.biligame.com/game/center/h5/search/game_name?keyword={gameName}&sdk_type=2`
          - This is used to get the ID for the BiliGame store page
          - This is used to get the link for the Rich Presence icon
          - JSON data
    - `Upload Access`
        - Sends telemetry (`http://localhost:9999`)
            - Configurable by the user / command line, Handled by Nuget package [Serilog.Sinks.Seq](https://www.nuget.org/packages/Serilog.Sinks.Seq) & external application ([Seq](https://datalust.co/seq))
- `Process`
    - `Read Access`
        - Looks for the file path of processes [`MuMuPlayer.exe`, `MuMuNxMain.exe`]
        - Checks how many processes of [`MuMuPlayer.exe`, `MuMuNxMain.exe`] are running
            - Clears Rich Presence when process ends
    - `Inter-Process Communication`
      - _Can_ connect to Android Debug Bridge (`adb.exe`)
        - Used to query running apps and activity info from MuMu Emulator
        - The Local IP is found in `../MuMuPlayerGlobal-12.0/configs/vm_config.json`