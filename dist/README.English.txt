AirLink ADB · Wireless ADB Assistant v1.0
================================

A locally running Windows wireless ADB tool: connect an Android device, send text from your computer to the device clipboard, and get screen control, an ADB command line, file upload, APK installation, one-click download and install from the app market, device file management, and junk file cleanup.

【Install on another computer】
Option 1 (installer version, recommended): copy "AirLink ADB 安装程序.exe" to the target computer and double-click it.
1. The default install location is %LOCALAPPDATA%\Programs\AirLink ADB; click "Browse…" to choose another location (for example D:\Tools\AirLink ADB).
2. Optional: create a desktop shortcut, create a Start menu shortcut, run immediately after installation (all checked by default).
3. Click "Install"; when the progress bar finishes and "Installation complete" is shown, click "Done" to close the window.
4. The installer already bundles adb, so you do not need to install ADB, the SDK, or the .NET runtime separately (Windows 10/11 ships with .NET 4.8; Windows 7 SP1 requires .NET 4.8).
5. Installation requires no administrator rights and does not write to Program Files or system directories; if the program is running, the installer closes it first and then upgrades.
6. Uninstall: in "Settings → Apps → Installed apps", find "AirLink ADB · Wireless ADB Assistant", click Uninstall, or run "Uninstall AirLink ADB.exe" in the installation directory.
   Uninstalling deletes the program files, the desktop and Start menu shortcuts, and the uninstall information in the registry; the configuration and logs (%APPDATA%\AirLinkADB) are kept by default — only checking "Also delete settings and logs" removes them too.
Option 2 (portable version): extract "AirLink ADB 便携版.zip" to get the AirLink ADB folder, then double-click AirLink ADB.exe inside it to run directly. It writes no registry entries and creates no shortcuts, so you can carry it on a USB drive.

【Interface language / Language】
There is a language button in the top-right corner of the title bar (it shows the current language, e.g. "简体中文" or "English"); click it to choose:
  简体中文 / English / Français / Italiano / Deutsch / Español / 繁體中文
The whole interface switches immediately after you choose; no restart is needed. The choice is saved to lang= in config.ini, so the same language is used next time.
On first run the language follows the Windows system language (zh → 简体中文, zh-TW/zh-HK → 繁體中文, others → the corresponding language; unsupported system languages fall back to English).
App names (e.g. bin.mt.plus → MT管理器 / MT Manager), the installer interface, and the uninstaller interface switch as well.
If you only want to change it temporarily, without affecting the next start, change it and then change it back.
【Startup】
Double-click AirLink ADB.exe. No installation is needed; the whole folder can be copied anywhere.
adb 29.0.5 is built in; on first start it runs a separate ADB service on local port 16037, which does not interfere with other adb tools.

【First connection (USB bootstrap recommended)】
1. Phone/TV box: Settings → About → tap the build number repeatedly to enable Developer options; then turn on "USB debugging".
2. Connect the computer with a data cable, and click Allow when the device asks "Allow USB debugging?".
3. Open AirLink and click "One-click wireless over USB".
4. Once "Wireless debugging enabled" appears, unplug the data cable; the device keeps the wireless connection.
   If the IP cannot be read automatically, you can also enter the device IP manually (Settings → WLAN → current network) and port 5555, then click Connect.

【Wireless connection (5555 wireless debugging already enabled)】
On the "Connect Device" page, enter the IP and port 5555, then click "Connect".

【Send text】
1. Click "Text Transfer" on the left.
2. Paste/type the text (Chinese, emoji, and long text are supported).
3. Click "Copy to device clipboard".
   The tool opens a local copy page on the device through adb reverse and clicks "Copy to clipboard" automatically.
   If the device browser does not click automatically, tap the button on the page manually.
4. You can then long-press and paste in any input field on the device.

【Other features】
- Screen control: click "Screen control" on the "Device Info" page to open a separate window showing the device screen in real time; click the image = tap, press and drag = swipe; there are also Back/Home/Menu/Volume buttons, plus pause, save current frame, and full screen (F11 / Esc). Turn off "Control: on" for view-only mode to prevent accidental touch.
  High frame rate mode prefers the H.264 video stream (960×540, usually about 5–10 fps depending on the device and LAN) and requires ffmpeg; the program looks for ffmpeg in the same directory, on PATH, and in the ffmpeg bundled with Bilibili. When ffmpeg is not found, it falls back to screenshot mode (about 0.5–1 fps).
- ADB command line: on the "Command Line / Upload" page on the left, enter a device shell command (e.g. `getprop ro.product.model`, `pm list packages`) and press Enter or click "Run"; the output appears below and can be copied or cleared. No `adb shell` prefix is needed — the tool strips it automatically.
- Upload files: on the same page, click "Select file", confirm the device path (default `/sdcard/Download/AirLink/`), and click "Upload to device"; any file type is supported, and large files may take a few minutes.
- Install app: on the "Install App" page on the left, click "Select APK", choose the `.apk` file on your computer, then click "Install to device". Replacing an installation keeps app data; the app list refreshes automatically after a successful install.
- Device app list: the same page lists third-party apps by default; turn on "Include system apps" to list all apps; you can filter by app name or package name. The list is displayed by app name and keeps the package name and type; common app names are mapped internally, and unknown apps get a readable fallback name. Once selected you can "Open selected", and third-party apps can also be "Uninstall selected" (a second confirmation is required; uninstalling cannot be undone). In-app data is not read.
- App actions (available after selecting an app):
  "Clear cache" deletes the app's external cache under `/sdcard/Android/data/<pkg>/cache`, `files/cache`, and `files/tmp`, then reports how much space was freed (the app's internal private cache requires root; plain ADB cannot delete it).
  "Clear data" equals `pm clear`: it resets the app to a freshly installed state, wiping sign-in state, settings, and cache irreversibly, so a second confirmation dialog appears; system apps are usually not allowed.
  "Force stop" equals `am force-stop`: it ends the app process directly, which suits stuck apps or stopping an app before cleanup.
  "Export APK" pulls the app's current installation package back to the computer and saves it as "app name.apk"; duplicate names get a number appended automatically. After a successful export, the file is located in Explorer automatically. Apps with large packages (hundreds of MB) export more slowly.
- App market: the "App Market" page on the left has a built-in list of common apps (VLC, Kodi, Termux, F-Droid, NewPipe, Aurora Store, LocalSend, Neo Backup, AntennaPod, Port Authority, SmartTube, Jellyfin TV, mpv-android). Select a row and click "Download and install"; the tool queries the official F-Droid repository or the project's GitHub Releases for the latest version, picks the package for the device architecture (arm64-v8a / armeabi-v7a), downloads it to a local temporary directory, and installs it on the device over ADB, then tries to open it automatically and refreshes the app list.
  Downloading and installing run in the background the whole time; the status is shown in the top-right corner of the card (download percentage → Installing → Installed). Packages come only from official F-Droid and GitHub addresses, never from third-party download sites; previously downloaded packages are reused from cache and not downloaded again.
  The "Official site" button opens the app's official page in the browser; double-clicking a list row is the same as "Download and install".
- File manager: the "File Manager" page on the left lets you browse the device file system directly, opening `/sdcard` (Internal storage) by default.
  The "Internal storage / USB drive" toggle in the top-left switches between the two storages: click "Internal storage" to return to `/sdcard`, click "USB drive" to enter external storage attached to the device (USB drive or SD card; common mount points such as `/storage/XXXX-XXXX`, `/mnt/media_rw/…`, `/mnt/usbhost*`, `/mnt/udisk*` are detected automatically).
  With no USB drive attached this option is greyed out, and clicking it shows "No USB drive detected"; after plugging in a drive, click "Refresh" once to rescan and it is recognized; the text next to the toggle shows the free space and total capacity of the current partition.
  The toggle only follows the first external storage found; if several USB drives are attached at once, enter the full path in the path box above (e.g. `/storage/1A2B-3C4D`) to reach the others.
  The path box above accepts any device path (e.g. `/sdcard/Download`, `/storage/emulated/0/DCIM`) followed by Enter; there are also "Up one level" and "Refresh" buttons, plus "Download / Root directory / App data" shortcuts.
  The list shows name, size, modification time, and permissions, with folders first; double-click a folder to enter it, double-click a file to download it to the computer (or use "Open selected").
  "Download to computer" asks for a save location and then pulls the selected items (multiple selection allowed; folders are downloaded recursively in full) to the local machine, opening the containing folder automatically when done.
  "Upload here" sends computer files to the current directory, with multiple selection supported; files with the same name are overwritten.
  "New folder", "Rename", and "Delete" all execute on the device (Delete requires a second confirmation and cannot be undone); "Copy path" copies the full device path to the computer clipboard.
  Shortcuts: Enter open · Backspace up one level · F5 refresh · Del delete.
  System directories (such as `/data`) usually lack permission, so "Permission denied" is shown directly; transferring large files over Wi-Fi may take a few minutes, and the interface does not freeze during the operation.
- Clean junk files: the "Clean Junk Files" page on the left scans the device for junk files automatically when opened, lists them from largest to smallest, and deletes the checked ones in bulk when you click "Clean selected"; a new scan starts automatically after cleaning.
  Scan scope: app caches (`/sdcard/Android/data/*/cache`, `*/files/cache`), thumbnails (`.thumbnails`), temporary files (`*.tmp` `*.temp` `*.log` `*.bak`, `.part` download remnants in the download directory), recycle bins (`.trash`, `recyclebin`, etc.), leftover installation packages (`.apk` files in the root and download directories), and the ADB temporary directory (`/data/local/tmp`).
  Caches, thumbnails, temporary files, and recycle bins are checked by default (they are recreated automatically when deleted); "Installation packages" is unchecked by default — check it yourself after confirming, so you do not delete installation files you still need.
  "Select all / Select none / Safe items only" adjust the selection in one click; click the checkbox on the far left of a row to toggle that item, or press the space bar on a selected row.
  "Open containing directory" jumps to the file manager page and locates the item's directory, so you can look before deciding whether to delete.
  Cleaning runs `rm -rf` directly: nothing goes to the recycle bin and it cannot be undone; clicking "Clean selected" requires a second confirmation (listing the paths to be deleted and the total size).
  Note: without root you can only clean external storage (`/sdcard`) and `/data/local/tmp`; the app's internal private cache (`/data/data/...`) requires root and is outside the scan scope.
- Share to app: opens the Android system share sheet (for very long text, use the clipboard or save as a file).
- Save as file: saves to the device at /sdcard/Download/AirLink/.
- Open page only: opens the copy page without clicking automatically.
- Device Info: view model, Android version, resolution, battery, storage, and IP.
- Screenshot to desktop: saves to the "AirLink screenshot" folder on the desktop.
- Copy device info: copies it to the computer clipboard.

【FAQ】
- Device unauthorized: look at the device screen, tap "Allow", and check "Always allow".
- Connection fails: make sure the computer and the device are on the same Wi-Fi; if the router has AP isolation enabled, devices cannot reach each other.
- The copy page does not open: make sure the device is unlocked and has a system browser (some TV boxes have no browser; use Share to app or Save as file instead).
- Port in use / reset needed: close AirLink and open it again; the ADB service port is fixed at 16037.
- Android 11+ "wireless debugging pairing code": this tool uses the USB bootstrap method to enable 5555 wireless debugging, so no pairing code is needed.

【Data and privacy】
All text travels only between your computer and the device over the ADB reverse channel; nothing is uploaded to the cloud.
The app market downloads packages only from official F-Droid and GitHub addresses; downloaded APKs are stored in the AirLinkApps folder in the system temporary directory and can be deleted manually after installation.
Configuration file: %APPDATA%\AirLinkADB\config.ini
Run log: %APPDATA%\AirLinkADB\airlink.log

【File structure】
AirLink ADB.exe   main program (supports 7 interface languages)
AirLink ADB 安装程序.exe  installer package (contains all files; can be installed on another computer)
AirLink ADB 便携版.zip    portable package (extract and run; writes no registry entries)
adb\              built-in ADB tools
ffmpeg.exe        optional: place it in the program directory to enable high frame rate screen control
预览.png           interface preview
屏幕控制预览.png    screen control feature preview
安装应用预览.png    install app feature preview
应用市场预览.png    app market feature preview
文件管理预览.png    file manager feature preview
清理无用文件预览.png clean junk files feature preview
命令行上传预览.png  command line and upload feature preview
README.English.txt / README.French.txt / README.Italian.txt / README.German.txt / README.Spanish.txt / README.TraditionalChinese.txt   manuals in other languages
使用说明.txt       this file
