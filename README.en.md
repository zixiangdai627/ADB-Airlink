# AirLink ADB · Wireless ADB Assistant

[简体中文](README.md) · [繁體中文](README.zh-Hant.md) · **English** · [Français](README.fr.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Italiano](README.it.md)

Connect an Android device to your computer and work over Wi-Fi: send text into the device clipboard, view and control the screen, run shell commands, transfer files, install APKs, download and install straight from the app market, manage device files, delete junk files.

The device can be a phone, a tablet or a TV box. On the computer side you need no ADB, no SDK and no admin rights. The interface comes in 7 languages.

Version **v1.0** · Windows only · bundled adb 29.0.5 · installer 4 MB

---

## What it does

- Connect wirelessly: direct Wi-Fi, or plug in USB once to turn on wireless debugging on `5555`, then pull the cable
- Send text from the computer into the device clipboard in one click — Chinese, emoji, long text all work
- Watch the device screen live. Tap the picture = tap the device, press and drag = swipe, plus Back/Home/Menu/Volume keys
- Run device shell commands straight from the computer; the output can be copied
- Transfer files to the device and pull them back, both directions
- Install APKs; list every app on the device, with app names automatically turned into readable names (`bin.mt.plus` → MT管理器)
- App Market: one click downloads the installer from the official site, installs it to the device, opens it when done
- Select an app to clear its cache, clear its data, force stop it, or export its APK
- Device file manager: switch between internal storage and USB drive in one click; upload, download, create, rename, delete
- Scan the device for junk files, sorted by size, so you can tick what to delete
- 7 interface languages; click the title bar to switch instantly, no restart

---

## Installation

1. Download `AirLink ADB 安装程序.exe` from [Releases](../../releases)
2. Double-click it. The window shows where it installs and what it installs
3. Tick what you need:
   - **Create desktop shortcut**
   - **Create Start menu shortcut**
   - **Run immediately after installation**
4. Click "Start install", wait for the progress bar, click "Finish"

The default location is `%LOCALAPPDATA%\Programs\AirLink ADB` (the current user's folder, so no admin rights needed).
To install somewhere else, click "Browse" and pick a folder, for example `D:\Tools\AirLink ADB`.

**Installing is optional.** Unzip `AirLink ADB 便携版.zip` and double-click `AirLink ADB.exe` inside.
It writes no registry keys and creates no shortcuts. Copy the whole folder to a USB stick and take it with you.
Config lives in `%APPDATA%\AirLinkADB\config.ini`. Copy that folder along when you change computers and the device list and last IP are still there.

---

## Five-minute setup

1. **Turn on debugging on the device**: Settings → About → tap the build number repeatedly to unlock Developer options → then turn on "USB debugging"
2. **Plug in**: connect the data cable to the computer. When the device asks "Allow USB debugging?", tap Allow (tick "Always allow" to skip this next time)
3. **Click once**: open AirLink, click "One-click wireless over USB"
4. **Unplug**: once you see "Wireless debugging is on", unplug. The device stays connected over Wi-Fi
5. **Send text**: on the left click "Text Transfer", paste the text, click "Copy to device clipboard"
6. **Paste**: long-press any input field on the device → Paste

The device briefly opens a local copy page to write the clipboard, then closes it by itself.
Some TV boxes have no system browser. In that case use "Share to app" or "Save as file".

---

## Interface

![Main window](preview.png)

| Area | What it does |
| --- | --- |
| Top title bar | Drag the window; language button, minimize and close at the top right |
| Left navigation | 8 pages: Connect Device / Text Transfer / Device Info / Command Line / Install App / App Market / File Manager / Clean Junk Files |
| Connect Device | Enter IP and port to connect; one-click wireless over USB; remembers the last device |
| Bottom status bar | Current device, ADB server port, connection state |

![Device Info](device_page.png)

![Tabs](screenview_preview.png)

---

## Connect Device

| Method | How |
| --- | --- |
| **USB bootstrap (recommended)** | Plug in the cable → allow debugging on the device → click "One-click wireless over USB" → unplug. Wireless from then on |
| **Enter IP directly** | On the device check the IP under Settings → WLAN → current network. Enter it in "Device IP", port `5555`, click "Connect" |
| **Last device** | Already in the list when you open the app; click it to reconnect |

USB bootstrap works by having ADB turn on `tcpip 5555` on the device. No pairing code needed, Android 11 included.

---

## Text Transfer

On the left click "Text Transfer" → paste the text → click "Copy to device clipboard".

Four ways to send it:

| Method | Effect |
| --- | --- |
| **Copy to device clipboard** | The text sits in the device clipboard; long-press to paste whenever |
| **Share to app** | Opens the Android share sheet and sends it straight to an app (use this for very long text) |
| **Save as file** | Saves to `/sdcard/Download/AirLink/` on the device; good for very long text |
| **Open page only** | Only opens the copy page, no automatic tap. A manual fallback |

---

## Screen control

![Screen control](screencontrol_preview.png)

On the Device Info page click "Screen control". A separate window shows the device screen live.

| Action | Effect |
| --- | --- |
| Tap the picture | Touch |
| Press and drag | Swipe |
| Back / Home / Menu / Volume − / Volume + | The matching key |
| Pause | Freezes the picture so you can read a line |
| Save | Saves the current frame as PNG |
| Fullscreen | F11 to enter, Esc to exit |
| Control: on / off | Turn it off to watch without tapping — no mis-taps |

High frame rate mode uses an H.264 stream (960×540, usually 5–10 fps, depends on the device and the router) and needs **ffmpeg**.
The program looks in the same folder, on PATH, and in the ffmpeg bundled with Bilibili. If it finds none it falls back to screenshot mode (about 0.5–1 fps) — slow, but it always works.

---

## Command Line / Upload

On the left, the "Command Line / Upload" page:

- Type a device shell command, press Enter or click "Run". No `adb shell` prefix needed; if you write one it gets stripped
- Common ones: `getprop ro.product.model`, `pm list packages`, `dumpsys battery`, `wm size`
- Output shows below and can be copied or cleared
- On the same page click "Select file" → confirm the device path (default `/sdcard/Download/AirLink/`) → click "Upload to device"

![Command line](tools_preview.png)

---

## Install App

![Install App](apps_page_preview.png)

**Install one APK**: click "Select APK", pick an `.apk` on the computer, then click "Install to device".
Overwriting keeps app data; the app list refreshes when the install finishes.

**See what is on the device**: the same page lists third-party apps by default; turn on "Include system apps" to list everything.
Filter by app name or package name. The list shows translated app names and keeps the package name and type (third-party / system).

After selecting an app you can do this:

| Action | What it does | Undoable |
| --- | --- | --- |
| **Open selected** | Opens the app on the device | — |
| **Clear cache** | Deletes `/sdcard/Android/data/<包名>/cache`, `files/cache`, `files/tmp`, then reports how much was freed | It rebuilds itself |
| **Clear data** | Same as `pm clear`. Resets the app to a fresh install, all logins gone | **No** |
| **Force stop** | Same as `am force-stop`. Ends the process | Just reopen it |
| **Export APK** | Pulls the installer back to the computer as "app name.apk". Duplicate names get a number suffix. Opens Explorer at the file when done | — |
| **Uninstall selected** | Third-party apps only, asks again before it does it | **No** |

Clear cache and clear data both ask for confirmation. System apps generally do not allow clearing data.
The app does not read app-internal data; private caches inside apps need root, plain ADB cannot delete them.

![App actions](device_actions.png)

---

## App Market

On the left, "App Market" — 13 common apps built in: VLC, Kodi, Termux, F-Droid, NewPipe, Aurora Store, LocalSend, Neo Backup, AntennaPod, Port Authority, SmartTube, Jellyfin TV, mpv-android.

Select a row and click "Download and install". The program will:

1. Check the official F-Droid repo or the project's GitHub Releases for the latest version
2. Pick the package for the device architecture (`arm64-v8a` first, then `armeabi-v7a`)
3. Download it to a temporary directory on this machine
4. Install it on the device over ADB
5. Try to open it after install, and refresh the app list

Downloads and installs run in the background the whole time. Progress shows in the top right of the card: download percentage → installing → installed.
Packages come only from F-Droid and GitHub official addresses, never a third-party download site. Downloaded packages are cached and not fetched twice.
Double-click a list row = "Download and install". The "Official site" button opens the app's official page in the browser.

---

## File Manager

On the left, "File Manager" — opens `/sdcard` (Internal storage) by default.

**Internal storage / USB drive switch**: the top-left button. Click "Internal storage" to go back to `/sdcard`; click "USB drive" to enter external storage plugged into the device
(auto-detects `/storage/XXXX-XXXX`, `/mnt/media_rw/…`, `/mnt/usbhost*`, `/mnt/udisk*`).
The button is grey when no USB drive is plugged in; plug it in and click "Refresh" once to pick it up. The text next to the button shows the current partition's free / total space.
With several USB drives plugged in at once, type the full path in the Path box at the top to reach the others.

| Action | Description |
| --- | --- |
| Path box | Type any device path and press Enter, e.g. `/sdcard/Download`, `/storage/emulated/0/DCIM` |
| Up one level / Refresh | Normal navigation |
| Download / Root / App data | Shortcuts |
| Double-click a folder | Enter it |
| Double-click a file | Download to computer |
| Download to computer | Multi-select allowed; a folder is pulled down recursively in full, and the containing directory opens when it finishes |
| Upload here | Copy computer files into the current directory, multi-select allowed, same name overwrites |
| New folder / Rename / Delete | All run on the device; delete asks for confirmation |
| Copy path | Copies the full device path to the computer clipboard |

Shortcuts: Enter open · Backspace up one level · F5 refresh · Del delete.

System directories (like `/data`) usually lack permission and return `Permission denied` directly.
Sending large files over Wi-Fi can take a few minutes; the UI does not freeze while it runs.

---

## Clean Junk Files

On the left, "Clean Junk Files" — it scans by itself when opened, lists by size largest first, and after you tick items and click "Clean selected" it rescans when done.

| Category | What it scans | Checked by default |
| --- | --- | --- |
| App cache | `/sdcard/Android/data/*/cache`, `*/files/cache` | Yes |
| Thumbnails | `.thumbnails` | Yes |
| Temp files | `*.tmp` `*.temp` `*.log` `*.bak`, and `.part` leftovers from interrupted downloads in the download directory | Yes |
| Recycle bin | `.trash`, `recyclebin`, etc. | Yes |
| Leftover installers | `.apk` in the root and download directories | **No** |
| ADB temp directory | `/data/local/tmp` | Yes |

Cache, thumbnails, temp files and recycle bin entries rebuild themselves, so they are ticked by default; **installers are not ticked by default**, so you don't delete a package you still want.

"Select all / Select none / Safe items only" adjust everything in one click; click the box on the far left of a row to toggle one item, or select a row and press Space.
"Open containing directory" jumps to the File Manager page and locates the file — take a look before you decide to delete.

Cleaning runs `rm -rf` directly: no recycle bin, no recovery. Clicking "Clean selected" gives one confirmation, listing the paths to be deleted and the total size.

> Without root you can only clean external storage (`/sdcard`) and `/data/local/tmp`.
> App-private caches (`/data/data/...`) need root and are out of scan scope.

---

## Language

The button in the top right of the title bar. Click it and choose: 简体中文 / English / Français / Italiano / Deutsch / Español / 繁體中文.
The whole UI switches at once, no restart, and connection state and filled-in content are kept.

If you never picked one, it matches the system language: `zh` → 简体中文, `zh-TW` / `zh-HK` → 繁體中文, other systems use their own language, and anything unmatched falls back to English.
A choice is remembered and written to `config.ini` as `lang=`, and changing the system language won't switch it back.

App names, the installer UI, the uninstaller UI and the manual link in the Start menu follow it too.

---

## Configuration File

`%APPDATA%\AirLinkADB\config.ini`, written automatically when the program exits; you can also edit it in Notepad.

```ini
lastIp=192.168.1.89            # device IP from the last connection
lastPort=5555                  # port used last time
autoTap=1                      # 1 = auto-click "Copy to clipboard" on the copy page
lastSerial=192.168.1.89:5555   # last device serial, used for auto-reconnect
lang=zh                        # zh / en / fr / it / de / es / zh-tw
```

The log is `airlink.log` in the same directory. Sending it is the fastest way to get a problem fixed.

---

## FAQ

**Can't connect**
First confirm the computer and the device are on the same Wi-Fi. If the router has **AP isolation** or a guest network on, devices can't reach each other — turn isolation off in the router.
Then check whether "Allow USB debugging" was never accepted on the device.

**Device shows "unauthorized"**
Look at the device screen, tap "Allow", tick "Always allow".

**The copy page won't open**
The device must be unlocked and have a system browser. Many TV boxes have no browser — use "Share to app" or "Save as file" instead.

**Port in use / connected but no response**
Close the program and reopen it. The ADB service always uses port `16037` and doesn't fight other adb tools; it doesn't matter if another tool holds 5037.

**The "wireless debugging pairing code" on Android 11 and up**
Not needed. This tool bootstraps over USB to turn on `tcpip 5555`; no pairing code required.

**Screen control runs at 1 frame per second**
ffmpeg wasn't found. Install one into the program directory or PATH, reopen, and the high frame rate mode works.

**Antivirus flags it**
Most likely a false positive. This is an exe compiled on the spot with the system compiler; it spawns child processes to call adb and talks to the LAN, and those traits together get it flagged.
Whitelisting is the least hassle; if you don't trust it, build one from the source below and compare hashes.

---

## Uninstall

Two ways, same result:

- In Windows "Settings → Apps → Installed apps", find `AirLink ADB` and click uninstall
- Or run the uninstaller in the install directory (on a Chinese system `卸载 AirLink ADB.exe`, on an English one `Uninstall AirLink ADB.exe`)

It deletes the program files, the desktop and Start menu shortcuts, and the uninstall entry in the registry.
The config and logs in `%APPDATA%\AirLinkADB` are **kept** by default; tick "also delete config and logs" to remove them too.

---

## Privacy

- Text goes only between your computer and the device over the ADB reverse channel, **never to the cloud**
- The App Market only contacts F-Droid and GitHub official addresses; downloaded APKs are stored in the `AirLinkApps` folder in the system temp directory and can be deleted by hand after install
- No analytics, no accounts, no telemetry
- Config and logs stay local in `%APPDATA%\AirLinkADB` and can be deleted at any time
- No reading of app-private data; nothing on the device is collected

---

## Building from Source

Needs Windows 7 SP1 or later + .NET Framework 4.8 (bundled with Windows 10/11). Only `csc.exe` is used — no MSBuild, no NuGet dependencies.

```powershell
# build the main program → dist\AirLink ADB.exe
powershell -ExecutionPolicy Bypass -File .\build.ps1 -OutDir .\dist

# build the installer → dist\AirLink ADB 安装程序.exe
powershell -ExecutionPolicy Bypass -File .\installer\build-setup.ps1 -Output "AirLink ADB 安装程序.exe" -OutDir .\dist
```

Four traps when changing the code:

- `Strings.g.cs` and `AppNames.g.cs` must be saved as **UTF-8 with BOM**, or the compiler reads the Chinese as garbage; every other source file has no BOM
- UI strings work as "the Chinese original is the key": `L.T("中文")`, and the translation table looks up by Chinese. Adding one string = edit the Chinese + add 6 translations; steps in [i18n/README.md](i18n/README.md)
- Don't put `L.T(...)` into `const`, regexes, `==` / `IndexOf` comparisons, `case` labels, or verbatim strings
- The source is C# 5 syntax; don't use `?.`, `$""`, tuples or other newer constructs

---

## Version and Verification

Current version **v1.0**. You can check the hash of a downloaded file:

```powershell
Get-FileHash "AirLink ADB 安装程序.exe" -Algorithm SHA256
```

**Disclaimer**: everything goes through public ADB interfaces; a vendor changing the system or a major Android update may affect individual features, in which case a new version will follow.
This project is for personal use only. Follow the terms that apply in your region and to your device vendor.
