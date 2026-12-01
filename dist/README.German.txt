AirLink ADB · Drahtlos-ADB-Assistent v1.0
================================

Ein lokal laufendes Windows-Tool für drahtloses ADB: Android-Geräte verbinden, Text vom Computer in die Zwischenablage des Geräts übertragen, dazu Bildschirmsteuerung, ADB-Kommandozeile, Datei-Upload, APK-Installation, Download und Installation aus dem App-Marktplatz mit einem Klick, Geräte-Dateimanager und Bereinigung unnötiger Dateien.

【Installation auf einem anderen Computer】
Methode 1 (Installationsversion, empfohlen): „AirLink ADB 安装程序.exe" auf den Zielcomputer kopieren und per Doppelklick starten.
1. Der Installationspfad ist standardmäßig %LOCALAPPDATA%\Programs\AirLink ADB; über „Durchsuchen…" lässt er sich ändern (z. B. D:\Tools\AirLink ADB).
2. Optional: Desktop-Verknüpfung erstellen, Startmenü-Verknüpfung erstellen, nach der Installation sofort starten (alle standardmäßig aktiviert).
3. Auf „Installieren" klicken; wenn der Fortschrittsbalken durchgelaufen ist und „Installation abgeschlossen" erscheint, ist alles erledigt – mit „Fertig" das Fenster schließen.
4. Das Installationspaket enthält adb bereits; ADB, SDK oder die .NET-Runtime müssen nicht zusätzlich installiert werden (Windows 10/11 bringt .NET 4.8 mit; unter Windows 7 SP1 muss .NET 4.8 installiert werden).
5. Die Installation erfordert keine Administratorrechte und schreibt nicht in Program Files oder Systemverzeichnisse; läuft das Programm bereits, beendet das Installationsprogramm es vor dem Upgrade automatisch.
6. Deinstallation: Unter „Einstellungen → Apps → Installierte Apps" den Eintrag „AirLink ADB · Drahtlos-ADB-Assistent" suchen und auf Deinstallieren klicken, oder im Installationsverzeichnis „AirLink ADB deinstallieren.exe" ausführen.
    Die Deinstallation entfernt Programmdateien, Desktop- und Startmenü-Verknüpfungen sowie die Uninstall-Angaben in der Registry; Konfiguration und Logs (%APPDATA%\AirLinkADB) bleiben standardmäßig erhalten und werden nur bei aktiviertem „Einstellungen und Protokolle ebenfalls löschen" mit entfernt.
Methode 2 (portable Version): „AirLink ADB 便携版.zip" entpacken – das ergibt den Ordner AirLink ADB; darin AirLink ADB.exe per Doppelklick starten. Es wird nichts in die Registry geschrieben, es werden keine Verknüpfungen angelegt, und der Ordner kann auf einem USB-Stick mitgenommen werden.

【Oberflächensprache / Language】
Oben rechts in der Titelleiste befindet sich eine Sprachschaltfläche (zeigt die aktuelle Sprache, z. B. „简体中文" oder „English"); ein Klick öffnet die Auswahl:
  简体中文 / English / Français / Italiano / Deutsch / Español / 繁體中文
Nach der Auswahl schaltet die Oberfläche sofort vollständig um, ohne Neustart; die Auswahl wird in config.ini unter lang= gespeichert, und beim nächsten Start gilt weiterhin diese Sprache.
Beim ersten Start folgt die Sprache der Windows-Systemsprache (zh → 简体中文, zh-TW/zh-HK → 繁體中文, sonst → entsprechende Sprache; nicht enthaltene Systemsprachen fallen auf English zurück).
Auch App-Namen (z. B. bin.mt.plus → MT管理器 / MT Manager), die Oberfläche des Installationsprogramms und die des Deinstallationsprogramms wechseln mit.
Wenn du nur kurz umschalten willst, ohne den nächsten Start zu beeinflussen, kannst du einfach wieder zurückwechseln.
【Start】
Doppelklick auf AirLink ADB.exe. Keine Installation nötig, der gesamte Ordner kann an einen beliebigen Ort kopiert werden.
Enthalten ist adb 29.0.5; beim ersten Start läuft auf dem lokalen Rechner ein eigener ADB-Dienst auf Port 16037, der andere adb-Tools nicht stört.

【Erste Verbindung (USB-Einstieg empfohlen)】
1. Handy/TV-Box: Einstellungen → Über das Gerät → Versionsnummer mehrfach antippen, um die Entwickleroptionen freizuschalten; dann „USB-Debugging" aktivieren.
2. Gerät mit dem Datenkabel an den Computer anschließen und im Dialog „USB-Debugging zulassen?" auf Zulassen tippen.
3. AirLink öffnen und auf „Drahtlos per USB in einem Klick aktivieren" klicken.
4. Sobald „Drahtloses Debugging aktiviert" erscheint, das Datenkabel abziehen; die drahtlose Verbindung bleibt bestehen.
    Wird die IP nicht automatisch ausgelesen, kannst du die Geräte-IP (Einstellungen → WLAN → Aktuelles Netzwerk) und Port 5555 manuell eingeben und auf Verbinden klicken.

【Drahtlose Verbindung (5555-Debugging bereits aktiviert)】
Auf der Seite „Gerät verbinden" IP und Port 5555 eingeben und auf „Verbinden" klicken.

【Text senden】
1. Links auf „Textübertragung" klicken.
2. Text einfügen/eingeben (unterstützt Chinesisch, emoji und lange Texte).
3. Auf „In die Gerätezwischenablage kopieren" klicken.
    Das Tool öffnet per adb reverse eine lokale Kopierseite auf dem Gerät und tippt automatisch auf „In die Zwischenablage kopieren".
    Klickt der Browser auf dem Gerät nicht automatisch, einfach selbst auf die Schaltfläche auf der Seite tippen.
4. Danach lässt sich in jedem Eingabefeld auf dem Gerät per langem Drücken einfügen.

【Weitere Funktionen】
- Bildschirmsteuerung: Auf der Seite „Geräteinfo" auf „Bildschirmsteuerung" klicken, um ein eigenes Fenster mit der Live-Ansicht des Geräts zu öffnen; Klick auf das Bild = Tippen, Gedrückthalten und Ziehen = Wischen, zusätzlich Schaltflächen für Zurück/Home/Menü/Lautstärke, Unterstützung für Pause, aktuelles Bild speichern und Vollbild (F11 / Esc). „Steuerung: Ein" ausschalten = nur ansehen, kein versehentliches Tippen.
    Der Hochbildratenmodus nutzt bevorzugt den H.264-Videostream (960×540, meist etwa 5–10 fps, abhängig von Gerät und LAN) und benötigt ffmpeg; das Programm sucht automatisch im selben Verzeichnis, im PATH oder nach dem mitgelieferten ffmpeg von Bilibili. Wird kein ffmpeg gefunden, erfolgt automatisch ein Rückfall auf den Screenshot-Modus (etwa 0.5–1 fps).
- ADB-Kommandozeile: Auf der linken Seite „Kommandozeile / Hochladen" Geräte-Shell-Befehle eingeben (z. B. `getprop ro.product.model`, `pm list packages`) und Enter drücken oder auf „Ausführen" klicken; die Ausgabe erscheint darunter und kann kopiert oder geleert werden. Das Präfix `adb shell` muss nicht eingegeben werden, das Tool entfernt es automatisch.
- Dateien hochladen: Auf derselben Seite auf „Datei auswählen" klicken, den Gerätepfad bestätigen (Standard `/sdcard/Download/AirLink/`) und auf „Auf das Gerät hochladen" klicken; beliebige Dateitypen werden unterstützt, große Dateien können einige Minuten dauern.
- App installieren: Auf der linken Seite „App installieren" öffnen, auf „APK auswählen" klicken, die `.apk`-Datei auf dem Computer auswählen und auf „Auf dem Gerät installieren" klicken. Eine Ersatzinstallation behält die App-Daten; nach erfolgreicher Installation wird die App-Liste automatisch aktualisiert.
- Geräte-App-Liste: Auf derselben Seite werden standardmäßig Apps von Drittanbietern aufgelistet; mit „System-Apps einbeziehen" erscheinen alle Apps; Filter nach App-Name oder Paketname möglich. Die Liste zeigt die Apps nach Namen und behält Paketname und Typ bei; für gängige Apps sind Namen hinterlegt, unbekannte Apps erhalten einen lesbaren Ersatznamen. Nach der Auswahl stehen „Auswahl öffnen" und bei Drittanbieter-Apps auch „Auswahl deinstallieren" zur Verfügung (mit zweiter Bestätigung, Deinstallation ist nicht umkehrbar). App-interne Daten werden nicht gelesen.
- App-Aktionen (nach Auswahl einer App verfügbar):
  „Cache leeren" löscht den externen Cache der App unter `/sdcard/Android/data/<pkg>/cache`, `files/cache` und `files/tmp` und meldet danach, wie viel Speicherplatz freigegeben wurde (der private Cache innerhalb der App erfordert root, normales ADB kann ihn nicht löschen).
  „Daten löschen" entspricht `pm clear` und setzt die App in den Zustand direkt nach der Installation zurück: Anmeldestatus, Einstellungen und Cache werden vollständig geleert, keine Wiederherstellung möglich, daher erscheint eine zweite Bestätigung; System-Apps erlauben das in der Regel nicht.
  „Stopp erzwingen" entspricht `am force-stop` und beendet den App-Prozess direkt – sinnvoll bei hängenden Apps oder vor dem Bereinigen.
  „APK exportieren" zieht das aktuell installierte Paket der App auf den Computer und speichert es als „App-Name.apk"; bei Namensgleichheit wird automatisch eine Nummer angehängt; nach erfolgreichem Export wird die Datei im Explorer angezeigt. Bei großen Paketen (mehrere hundert MB) dauert der Export etwas länger.
- App-Marktplatz: Die Seite „App-Marktplatz" enthält eine Liste gängiger Apps (VLC, Kodi, Termux, F-Droid, NewPipe, Aurora Store, LocalSend, Neo Backup, AntennaPod, Port Authority, SmartTube, Jellyfin TV, mpv-android). Eine Zeile auswählen und auf „Herunterladen und installieren" klicken; das Tool fragt dann automatisch die offizielle F-Droid-Quelle oder die GitHub-Releases des Projekts nach der neuesten Version ab, wählt das Paket passend zur Gerätearchitektur (arm64-v8a / armeabi-v7a), lädt es in ein lokales temporäres Verzeichnis und installiert es per ADB auf dem Gerät; danach wird die App automatisch zu öffnen versucht und die App-Liste aktualisiert.
  Download und Installation laufen vollständig im Hintergrund, der Status steht oben rechts auf der Karte (Download-Prozent → Installation läuft → Installiert). Installationspakete stammen ausschließlich von offiziellen F-Droid- und GitHub-Adressen, nicht von Drittanbieter-Downloadseiten; bereits geladene Pakete werden aus dem Cache wiederverwendet und nicht erneut heruntergeladen.
  Die Schaltfläche „Offizielle Website" öffnet die offizielle Seite der App im Browser; ein Doppelklick auf eine Listenzeile entspricht „Herunterladen und installieren".
- Dateimanager: Die Seite „Dateimanager" durchsucht direkt das Dateisystem des Geräts, standardmäßig geöffnet unter `/sdcard` (interner Speicher).
  Die Umschaltfläche „Interner Speicher / USB-Stick" oben links wechselt zwischen beiden Speichern: „Interner Speicher" führt zurück zu `/sdcard`, „USB-Stick" öffnet den am Gerät angeschlossenen externen Speicher (USB-Stick oder SD-Karte; gängige Einhängepunkte wie `/storage/XXXX-XXXX`, `/mnt/media_rw/…`, `/mnt/usbhost*`, `/mnt/udisk*` werden automatisch erkannt).
  Ohne USB-Stick ist diese Option ausgegraut und meldet beim Anklicken „Kein USB-Stick erkannt"; nach dem Anschließen genügt ein Klick auf „Aktualisieren", um neu zu scannen – der Text neben der Umschaltfläche zeigt freien Speicher und Gesamtkapazität der aktuellen Partition.
  Die Umschaltfläche folgt nur dem ersten gefundenen externen Speicher; sind mehrere USB-Sticks angeschlossen, lassen sich weitere über das Pfadfeld oben mit vollständigem Pfad (z. B. `/storage/1A2B-3C4D`) aufrufen.
  Im Pfadfeld oben kann ein beliebiger Gerätepfad eingegeben werden (z. B. `/sdcard/Download`, `/storage/emulated/0/DCIM`), Enter bestätigt; dazu die Schaltflächen „Eine Ebene höher" und „Aktualisieren" sowie die Schnellzugriffe „Downloads / Stammverzeichnis / App-Daten".
  Die Liste zeigt Name, Größe, Änderungszeit und Berechtigungen, Ordner stehen oben; Doppelklick auf einen Ordner öffnet ihn, Doppelklick auf eine Datei lädt sie auf den Computer (alternativ „Auswahl öffnen").
  „Auf den Computer herunterladen" fragt nach dem Speicherort und holt die ausgewählten Einträge (Mehrfachauswahl möglich, Ordner werden komplett rekursiv geladen) auf den lokalen Rechner; danach wird der Zielordner automatisch geöffnet.
  „Hierher hochladen" überträgt Computerdateien in das aktuelle Verzeichnis, Mehrfachauswahl ist möglich; gleichnamige Dateien werden überschrieben.
  „Neuer Ordner", „Umbenennen" und „Löschen" werden auf dem Gerät ausgeführt (Löschen mit zweiter Bestätigung, nicht umkehrbar); „Pfad kopieren" kopiert den vollständigen Gerätepfad in die Zwischenablage des Computers.
  Tastenkürzel: Enter öffnen · Backspace eine Ebene höher · F5 aktualisieren · Del löschen.
  Systemverzeichnisse (z. B. `/data`) sind meist ohne Berechtigung und melden direkt „Permission denied"; die Übertragung großer Dateien per Wi-Fi kann einige Minuten dauern, die Oberfläche bleibt währenddessen bedienbar.
- Unnötige Dateien bereinigen: Die Seite „Unnötige Dateien bereinigen" scannt nach dem Öffnen automatisch unnötige Dateien auf dem Gerät und listet sie nach Größe absteigend auf; auswählen und auf „Auswahl bereinigen" klicken löscht sie gesammelt, danach wird automatisch erneut gescannt.
  Scanumfang: App-Caches (`/sdcard/Android/data/*/cache`, `*/files/cache`), Vorschaubilder (`.thumbnails`), temporäre Dateien (`*.tmp` `*.temp` `*.log` `*.bak`, `.part`-Reste im Download-Verzeichnis), Papierkorb (`.trash` `recyclebin` usw.), zurückgebliebene Installationspakete (`.apk` im Stamm- und Download-Verzeichnis), temporäres ADB-Verzeichnis (`/data/local/tmp`).
  Caches, Vorschaubilder, temporäre Dateien und Papierkorb sind standardmäßig angehakt (sie werden nach dem Löschen automatisch neu angelegt); „Installationspakete" ist standardmäßig nicht angehakt – erst nach eigener Prüfung aktivieren, damit keine noch benötigten Installationsdateien gelöscht werden.
  „Alle auswählen / Keine auswählen / Nur sichere Einträge" passt die Auswahl mit einem Klick an; in der Liste schaltet das Kästchen ganz links einen einzelnen Eintrag um, bei ausgewählter Zeile funktioniert auch die Leertaste.
  „Verzeichnis öffnen" springt zur Seite Dateimanager und zeigt das Verzeichnis des Eintrags, damit du vor dem Löschen einen Blick darauf werfen kannst.
  Die Bereinigung führt direkt `rm -rf` aus, landet nicht im Papierkorb und ist nicht umkehrbar; „Auswahl bereinigen" verlangt eine zweite Bestätigung (mit Liste der zu löschenden Pfade und der Gesamtgröße).
  Hinweis: Ohne root lassen sich nur der externe Speicher (`/sdcard`) und `/data/local/tmp` bereinigen; private App-Caches (`/data/data/...`) benötigen root und liegen außerhalb des Scanumfangs.
- In App teilen: öffnet das Systemfreigabemenü von Android (bei sehr langem Text bitte Zwischenablage oder „Als Datei speichern" verwenden).
- Als Datei speichern: speichert nach `/sdcard/Download/AirLink/` auf dem Gerät.
- Nur Webseite öffnen: öffnet nur die Kopierseite, ohne automatisch zu klicken.
- Geräteinfo: Modell, Android-Version, Auflösung, Akkustand, Speicher und IP anzeigen.
- Screenshot auf den Desktop: speichert im Desktop-Ordner „AirLink-Screenshot".
- Geräteinfo kopieren: kopiert die Daten in die Zwischenablage des Computers.

【Häufige Fragen】
- Gerät nicht autorisiert: Auf den Bildschirm des Geräts schauen, „Zulassen" antippen und „Immer zulassen" aktivieren.
- Verbindung fehlgeschlagen: Prüfen, ob Computer und Gerät im selben Wi-Fi sind; ist am Router die AP-Isolation aktiv, können sich die Geräte nicht gegenseitig erreichen.
- Kopierseite öffnet nicht: Prüfen, ob das Gerät entsperrt ist und einen Systembrowser hat (manche TV-Boxen haben keinen Browser – dann Teilen oder Als Datei speichern nutzen).
- Port belegt/Reset nötig: AirLink schließen und erneut öffnen; der ADB-Dienstport ist fest auf 16037.
- „Drahtloses Debugging mit Kopplungscode" unter Android 11+: Dieses Tool aktiviert 5555-Debugging über den USB-Einstieg, ein Kopplungscode ist nicht nötig.

【Daten und Datenschutz】
Alle Texte werden ausschließlich über den ADB-Rückkanal zwischen lokalem Rechner und Gerät übertragen und nicht in die Cloud hochgeladen.
Der App-Marktplatz lädt Installationspakete nur von offiziellen F-Droid- und GitHub-Adressen; die geladenen APK liegen im Ordner AirLinkApps im temporären Systemverzeichnis und können nach der Installation manuell gelöscht werden.
Konfigurationsdatei: %APPDATA%\AirLinkADB\config.ini
Laufzeitprotokoll: %APPDATA%\AirLinkADB\airlink.log

【Dateistruktur】
AirLink ADB.exe   Hauptprogramm (unterstützt 7 Oberflächensprachen)
AirLink ADB 安装程序.exe  Installationspaket (enthält alle Dateien, auf anderen Computern installierbar)
AirLink ADB 便携版.zip    Portables Paket (nach dem Entpacken sofort nutzbar, schreibt nichts in die Registry)
adb\              Integrierte ADB-Tools
ffmpeg.exe        Optional: im Programmverzeichnis ablegen, um die Bildschirmsteuerung mit hoher Bildrate zu aktivieren
预览.png           Oberflächenvorschau
屏幕控制预览.png    Vorschau der Bildschirmsteuerung
安装应用预览.png    Vorschau von App installieren
应用市场预览.png    Vorschau des App-Marktplatzes
文件管理预览.png    Vorschau des Dateimanagers
清理无用文件预览.png Vorschau von Unnötige Dateien bereinigen
命令行上传预览.png  Vorschau von Kommandozeile und Hochladen
README.English.txt / README.French.txt / README.Italian.txt / README.German.txt / README.Spanish.txt / README.TraditionalChinese.txt   Handbücher in anderen Sprachen
使用说明.txt       Diese Datei
