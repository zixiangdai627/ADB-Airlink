# AirLink ADB · Drahtlos-ADB-Assistent

[简体中文](README.md) · [繁體中文](README.zh-Hant.md) · [English](README.en.md) · [Français](README.fr.md) · **Deutsch** · [Español](README.es.md) · [Italiano](README.it.md)

Android-Gerät an den Rechner, arbeiten über Wi-Fi: Text in die Gerätezwischenablage schieben, Bildschirm ansehen und steuern, Shell-Befehle laufen lassen, Dateien schicken, APK installieren, direkt aus dem App-Marktplatz herunterladen und installieren, Gerätedateien verwalten, Müll löschen.

Gerät darf Handy, Tablet oder TV-Box sein. Auf dem Rechner brauchst du kein ADB, kein SDK, keine Adminrechte, Oberfläche in 7 Sprachen.

Version **v1.0** · nur Windows · adb 29.0.5 eingebaut · Setup 4 MB

---

## Was es kann

- Gerät drahtlos verbinden: direkt über Wi-Fi, oder einmal USB reinstecken — dann wird 5555 für drahtloses Debugging automatisch aufgemacht, danach Kabel ziehen
- Text vom Rechner mit einem Klick in die Gerätezwischenablage, chinesisch, emoji, lange Texte, alles geht
- Gerätebildschirm live ansehen, Klick ins Bild = Klick aufs Gerät, halten und ziehen = wischen, dazu Zurück/Home/Menü/Lautstärketasten
- Shell-Befehle fürs Gerät direkt am Rechner laufen lassen, Ausgabe lässt sich kopieren
- Dateien aufs Gerät und zurück auf den Rechner, beide Richtungen
- APK installieren; alle installierbaren Apps auf dem Gerät auflisten, App-Namen automatisch in lesbare Namen übersetzt (`bin.mt.plus` → MT管理器)
- Im App-Marktplatz ein Klick: holt das Paket von der offiziellen Seite, installiert es aufs Gerät, öffnet es danach
- App auswählen und Cache löschen, Daten löschen, Stopp erzwingen, APK exportieren
- Dateimanager fürs Gerät: Interner Speicher / USB-Stick mit einem Klick umschalten, hochladen, herunterladen, neu anlegen, umbenennen, löschen
- Müll auf dem Gerät suchen, nach Größe sortiert, du hakst an und löschst
- 7 Oberflächensprachen, in der Titelleiste ein Klick und es ist umgestellt, kein Neustart

---

## Installation

1. `AirLink ADB 安装程序.exe` von [Releases](../../releases) herunterladen
2. Doppelklick. Im Fenster siehst du, wohin installiert wird und was reinkommt
3. Nach Bedarf anhaken:
   - **Desktop-Verknüpfung erstellen**
   - **Startmenü-Verknüpfung erstellen**
   - **Nach der Installation sofort starten**
4. «Installieren» klicken, Fortschritt durchlaufen lassen, «Fertig» klicken

Standardmäßig landet es in `%LOCALAPPDATA%\Programs\AirLink ADB` (im Benutzerverzeichnis, deshalb keine Adminrechte nötig).
Anderer Ort? Auf «Durchsuchen…» klicken und einen Ordner wählen, zum Beispiel `D:\Tools\AirLink ADB`.

**Ohne Installation geht auch.** `AirLink ADB 便携版.zip` entpacken, im Ordner auf `AirLink ADB.exe` doppelklicken, läuft.
Keine Registry, keine Verknüpfungen, den ganzen Ordner auf einen USB-Stick kopieren und mitnehmen.
Die Konfiguration liegt in `%APPDATA%\AirLinkADB\config.ini`. Beim Rechnerwechsel den Ordner mitkopieren, dann sind Geräteliste und letzte IP noch da.

---

## In fünf Minuten drin

1. **Debugging am Gerät anmachen**: Einstellungen → Über das Telefon → mehrmals auf die Build-Nummer tippen, Entwickleroptionen sind frei → dann «USB-Debugging» einschalten
2. **Kabel rein**: Datenkabel an den Rechner, am Gerät kommt «USB-Debugging zulassen?», zulassen («Immer zulassen» anhaken spart Arbeit)
3. **Ein Klick**: AirLink öffnen, «USB → drahtlos in einem Klick» klicken
4. **Kabel raus**: sobald «Drahtloses Debugging aktiv» dasteht, kannst du abziehen, das Gerät bleibt drahtlos dran
5. **Text schicken**: links «Textübertragung», Text einfügen, «In die Gerätezwischenablage kopieren» klicken
6. **Einfügen**: am Gerät in ein beliebiges Eingabefeld lange drücken → Einfügen

Auf dem Gerät geht kurz eine lokale Kopierseite auf, die schreibt in die Zwischenablage und schließt sich danach selbst.
Manche TV-Boxen haben keinen Systembrowser, dann «An App teilen» oder «Als Datei speichern» nehmen.

---

## Oberfläche

![Hauptfenster](preview.png)

| Bereich | Zweck |
| --- | --- |
| Titelleiste oben | Fenster ziehen; rechts oben Sprachbutton, Minimieren, Schließen |
| Navigation links | 8 Seiten: Gerät verbinden / Textübertragung / Geräteinfo / Kommandozeile / App installieren / App-Marktplatz / Dateimanager / Unnötige Dateien bereinigen |
| Gerät verbinden | IP und Port eintragen und verbinden; USB → drahtlos in einem Klick; letztes Gerät gemerkt |
| Statusleiste unten | Aktuelles Gerät, ADB-Serverport, Verbindungsstatus |

![Geräteinfo](device_page.png)

![Registerkarten](screenview_preview.png)

---

## Gerät verbinden

| Weg | So geht's |
| --- | --- |
| **USB-Anschub (empfohlen)** | Datenkabel rein → am Gerät Debugging zulassen → «USB → drahtlos in einem Klick» → Kabel ziehen, danach läuft es drahtlos weiter |
| **IP direkt eintragen** | am Gerät Einstellungen → WLAN → aktuelles Netz, die IP in «Geräte-IP» eintragen, Port `5555`, «Verbinden» klicken |
| **Letztes Gerät** | steht beim Öffnen schon in der Liste, ein Klick verbindet neu |

Der USB-Anschub öffnet per ADB auf dem Gerät `tcpip 5555`, kein Pairing-Code nötig, auch ab Android 11 nicht.

---

## Textübertragung

Links «Textübertragung» → Text einfügen → «In die Gerätezwischenablage kopieren» klicken.

Vier Wege, den Text loszuwerden:

| Weg | Wirkung |
| --- | --- |
| **In die Gerätezwischenablage kopieren** | der Text liegt in der Gerätezwischenablage, jederzeit lange drücken und einfügen |
| **An App teilen** | öffnet das Android-Teilen-Menü, direkt an eine App schicken (bei sehr langem Text nimm das) |
| **Als Datei speichern** | landet auf dem Gerät unter `/sdcard/Download/AirLink/`, für extrem lange Texte |
| **Nur Webseite öffnen** | öffnet nur die Kopierseite, klickt nichts automatisch, für den manuellen Notfall |

---

## Bildschirmsteuerung

![Bildschirmsteuerung](screencontrol_preview.png)

Auf der Seite «Geräteinfo» auf «Bildschirmsteuerung» klicken, es geht ein eigenes Fenster auf und zeigt das Gerätebild live.

| Aktion | Wirkung |
| --- | --- |
| Ins Bild klicken | Tippen |
| Halten und ziehen | Wischen |
| Zurück / Home / Menü / Lautstärke − / Lautstärke + | die entsprechende Taste |
| Pause | friert das Bild ein, praktisch um eine Zeile Text zu lesen |
| Speichern | aktuelles Bild als PNG speichern |
| Vollbild | F11 rein, Esc raus |
| Steuerung: an / aus | aus heißt nur zugucken, kein Klick, gegen Fehlgriffe |

Der hohe Bildratenmodus läuft über einen H.264-Videostream (960×540, meist 5–10 Bilder/s, je nach Gerät und Router) und braucht **ffmpeg**.
Das Programm sucht es automatisch im selben Verzeichnis, im PATH und im ffmpeg, das B站 mitbringt; findet es nichts, fällt es auf den Screenshot-Modus zurück (etwa 0,5–1 Bild/s), langsam, aber es geht immer.

---

## Kommandozeile / Hochladen

Links die Seite «Kommandozeile / Hochladen»:

- Shell-Befehl fürs Gerät eingeben, Enter oder «Ausführen». Das Präfix `adb shell` brauchst du nicht, wird sowieso entfernt
- Häufig: `getprop ro.product.model`, `pm list packages`, `dumpsys battery`, `wm size`
- Die Ausgabe steht unten, lässt sich kopieren und leeren
- Auf derselben Seite «Datei wählen» → Gerätepfad bestätigen (Standard `/sdcard/Download/AirLink/`) → «Aufs Gerät hochladen»

![Kommandozeile](tools_preview.png)

---

## App installieren

![App installieren](apps_page_preview.png)

**Eine APK installieren**: «APK auswählen» klicken, `.apk` vom Rechner nehmen, dann «Auf dem Gerät installieren».
Drüberinstallieren behält die App-Daten; nach dem Installieren wird die App-Liste automatisch neu geladen.

**Was ist auf dem Gerät**: dieselbe Seite listet standardmäßig Drittanbieter-Apps, mit «System-Apps einbeziehen» kommt alles.
Filter nach App-Name oder Paketname. Die Liste zeigt den übersetzten App-Namen, Paketname und Typ (Drittanbieter / System) bleiben daneben stehen.

Ist eine App ausgewählt, geht das hier:

| Aktion | Was passiert | Rückgängig? |
| --- | --- | --- |
| **Auswahl öffnen** | öffnet die App auf dem Gerät | — |
| **Cache löschen** | löscht `/sdcard/Android/data/<Paketname>/cache`, `files/cache`, `files/tmp`, meldet danach, wie viel frei wurde | baut sich selbst neu auf |
| **Daten löschen** | entspricht `pm clear`, zurück auf frisch installiert, alle Logins weg | **nein** |
| **Stopp erzwingen** | entspricht `am force-stop`, Prozess ist sofort tot | neu starten reicht |
| **APK exportieren** | zieht das Paket auf den Rechner, speichert als «App-Name.apk», bei Namensgleichheit automatisch mit Nummer, danach im Explorer markiert | — |
| **Auswahl deinstallieren** | nur für Drittanbieter-Apps, mit zweiter Bestätigung | **nein** |

Cache und Daten löschen haben beide eine zweite Bestätigung. Bei System-Apps ist Daten löschen meist nicht erlaubt.
App-interne Daten werden nicht gelesen; der private Cache in der App braucht root, mit normalem ADB kommst du da nicht ran.

![App-Aktionen](device_actions.png)

---

## App-Marktplatz

Links «App-Marktplatz», 13 gängige Apps sind eingebaut: VLC, Kodi, Termux, F-Droid, NewPipe, Aurora Store, LocalSend, Neo Backup, AntennaPod, Port Authority, SmartTube, Jellyfin TV, mpv-android.

Zeile auswählen und «Herunterladen und installieren» klicken, dann:

1. holt die neueste Version von der offiziellen F-Droid-Quelle oder den GitHub Releases des Projekts
2. wählt das Paket nach Gerätearchitektur (`arm64-v8a` zuerst, dann `armeabi-v7a`)
3. lädt es ins temporäre Verzeichnis auf dem Rechner
4. installiert es per ADB aufs Gerät
5. versucht es danach zu öffnen und lädt die App-Liste neu

Herunterladen und Installieren laufen komplett im Hintergrund, der Fortschritt steht oben rechts auf der Karte: Prozent → wird installiert → installiert.
Pakete kommen nur von F-Droid und den offiziellen GitHub-Adressen, über keinen Drittanbieter-Download; schon geladene Pakete werden aus dem Cache genommen, nichts doppelt.
Doppelklick auf eine Zeile = «Herunterladen und installieren». Der Button «Offizielle Website» öffnet die offizielle Seite der App im Browser.

---

## Dateimanager

Links «Dateimanager», öffnet standardmäßig `/sdcard` (Interner Speicher).

**Interner Speicher / USB-Stick umschalten**: Button oben links, «Interner Speicher» bringt dich zurück nach `/sdcard`, «USB-Stick» in den externen Speicher am Gerät
(erkennt automatisch `/storage/XXXX-XXXX`, `/mnt/media_rw/…`, `/mnt/usbhost*`, `/mnt/udisk*`).
Ohne USB-Stick ist der Button grau; nach dem Anstecken einmal «Aktualisieren» und er wird erkannt. Der Text neben dem Button zeigt frei / gesamt der aktuellen Partition.
Bei mehreren USB-Sticks einfach oben im Pfadfeld den vollen Pfad eintippen, um an die anderen zu kommen.

| Aktion | Erklärung |
| --- | --- |
| Pfadfeld | beliebigen Gerätepfad eingeben und Enter, z. B. `/sdcard/Download`, `/storage/emulated/0/DCIM` |
| Eine Ebene höher / Aktualisieren | normale Navigation |
| Herunterladen / Wurzelverzeichnis / App-Daten | Schnellzugriff |
| Doppelklick auf Ordner | rein |
| Doppelklick auf Datei | auf den Rechner herunterladen |
| Auf den Rechner herunterladen | Mehrfachauswahl, Ordner kommen komplett rekursiv runter, danach geht der Zielordner automatisch auf |
| Hierher hochladen | Dateien vom Rechner ins aktuelle Verzeichnis, Mehrfachauswahl, gleicher Name wird überschrieben |
| Neuer Ordner / Umbenennen / Löschen | läuft alles auf dem Gerät, Löschen mit zweiter Bestätigung |
| Pfad kopieren | vollständiger Gerätepfad in die Rechner-Zwischenablage |

Tastenkürzel: Enter öffnen · Backspace eine Ebene höher · F5 aktualisieren · Del löschen.

Systemverzeichnisse (etwa `/data`) haben meist keine Rechte, da kommt direkt `Permission denied`.
Große Dateien über Wi-Fi können ein paar Minuten dauern, die Oberfläche hängt dabei nicht.

---

## Unnötige Dateien bereinigen

Links «Unnötige Dateien bereinigen», scannt beim Öffnen von selbst, listet von groß nach klein, anhaken und «Auswahl bereinigen» klicken, danach wird neu gescannt.

| Kategorie | Was gescannt wird | Standardmäßig angehakt |
| --- | --- | --- |
| App-Cache | `/sdcard/Android/data/*/cache`, `*/files/cache` | ja |
| Vorschaubilder | `.thumbnails` | ja |
| Temporäre Dateien | `*.tmp` `*.temp` `*.log` `*.bak`, `.part`-Reste von Abbrüchen im Download-Verzeichnis | ja |
| Papierkorb | `.trash`, `recyclebin` und so weiter | ja |
| Übrig gebliebene Pakete | `.apk` im Wurzel- und im Download-Verzeichnis | **nein** |
| ADB-Temporärverzeichnis | `/data/local/tmp` | ja |

Cache, Vorschaubilder, temporäre Dateien und Papierkorb bauen sich nach dem Löschen selbst neu auf, deshalb standardmäßig angehakt; **Pakete sind standardmäßig nicht angehakt**, damit dir kein Installer verloren geht, den du noch behalten willst.

«Alle auswählen / Nichts auswählen / Nur sichere Elemente» stellt alles mit einem Klick um; in der Liste schaltet das Kästchen ganz links ein einzelnes Element, mit der Leertaste auf der markierten Zeile geht es auch.
«Enthaltenden Ordner öffnen» springt in den Dateimanager und markiert die Stelle dort, einmal hingucken, dann entscheiden.

Bereinigen heißt direkt `rm -rf`, kein Papierkorb, keine Wiederherstellung. «Auswahl bereinigen» hat eine zweite Bestätigung und listet die Pfade samt Gesamtgröße auf, die wegfallen.

> Ohne root geht nur der externe Speicher (`/sdcard`) und `/data/local/tmp`.
> Der private Cache in der App (`/data/data/...`) braucht root und wird nicht gescannt.

---

## Sprache

Der Button oben rechts in der Titelleiste, aufklappen und wählen: 简体中文 / English / Français / Italiano / Deutsch / Español / 繁體中文.
Nach der Wahl stellt sich die Oberfläche sofort komplett um, kein Neustart, Verbindungsstatus und eingetragene Sachen bleiben.

Ohne Wahl wird nach Systemsprache gematcht: `zh` → 简体中文, `zh-TW` / `zh-HK` → 繁體中文, andere Systeme die passende Sprache, kein Treffer heißt Englisch.
Die Wahl wird gemerkt und steht als `lang=` in `config.ini`, auch ein Sprachwechsel im System holt sie nicht zurück.

App-Namen, Installer-Oberfläche, Deinstaller-Oberfläche und der Anleitungslink im Startmenü schalten mit um.

---

## Konfigurationsdatei

`%APPDATA%\AirLinkADB\config.ini`, wird beim Beenden automatisch geschrieben, du kannst sie auch direkt im Editor ändern.

```ini
lastIp=192.168.1.89            # IP des zuletzt verbundenen Geräts
lastPort=5555                  # zuletzt benutzter Port
autoTap=1                      # 1 = Kopierseite klickt automatisch «In die Zwischenablage kopieren»
lastSerial=192.168.1.89:5555   # Seriennummer des letzten Geräts, fürs automatische Wiederverbinden
lang=zh                        # zh / en / fr / it / de / es / zh-tw
```

Das Log liegt als `airlink.log` im selben Verzeichnis, bei Problemen ist das der schnellste Weg: einfach mitschicken.

---

## Häufige Fragen

**Keine Verbindung**
Erst prüfen, ob Rechner und Gerät im selben Wi-Fi sind. Bei **AP-Isolation** oder Gästenetz am Router kommen sich Geräte nicht gegenseitig ran, dann die Isolation im Router abschalten.
Dann gucken, ob am Gerät «USB-Debugging zulassen» überhaupt geklickt wurde.

**Gerät zeigt «nicht autorisiert»**
Auf den Gerätebildschirm schauen, «Zulassen» klicken, «Immer zulassen» anhaken.

**Kopierseite geht nicht auf**
Das Gerät muss entsperrt sein und einen Systembrowser haben. Viele TV-Boxen haben keinen, dann «An App teilen» oder «Als Datei speichern» nehmen.

**Port belegt / verbindet, tut aber nichts**
Programm schließen und neu starten. Der ADB-Dienst nutzt fest Port `16037` und streitet sich nicht mit anderen adb-Tools; wenn ein anderes Tool 5037 belegt, ist das egal.

**«Pairing-Code für drahtloses Debugging» ab Android 11**
Brauchst du nicht. Das Tool öffnet über den USB-Anschub `tcpip 5555`, kein Pairing-Code nötig.

**Bildschirmsteuerung nur 1 Bild/s**
ffmpeg nicht gefunden. Eins installieren, ins Programmverzeichnis oder in den PATH legen, neu starten, dann läuft der hohe Bildratenmodus.

**Antivirus schlägt an**
Höchstwahrscheinlich Fehlalarm. Das ist eine exe, die gerade eben mit dem Systemcompiler gebaut wurde, sie startet Unterprozesse für adb und redet im LAN, ein paar Merkmale zusammen und es wird markiert.
Auf die Whitelist damit ist am einfachsten; wem das nicht reicht, baut sich den Quellcode unten selbst und vergleicht die Hashes.

---

## Deinstallieren

Zwei Wege, gleiche Wirkung:

- Windows «Einstellungen → Apps → Installierte Apps», dort «AirLink ADB · Drahtlos-ADB-Assistent» suchen, deinstallieren klicken
- oder direkt das Deinstallationsprogramm im Installationsverzeichnis starten (auf chinesischen Systemen `卸载 AirLink ADB.exe`, auf englischen `Uninstall AirLink ADB.exe`)

Gelöscht werden Programmdateien, Desktop- und Startmenü-Verknüpfungen, der Deinstallations-Eintrag in der Registry.
Konfiguration und Log in `%APPDATA%\AirLinkADB` bleiben standardmäßig **erhalten**; wer sie mit weg haben will, hakt «Konfiguration und Log mit löschen» an.

---

## Privatsphäre

- Text läuft nur zwischen deinem Rechner und dem Gerät über den ADB-Rückkanal, **geht nicht in die Cloud**
- Der App-Marktplatz verbindet nur zu F-Droid und den offiziellen GitHub-Adressen, geladene APKs liegen im Ordner `AirLinkApps` im temporären Systemverzeichnis und lassen sich danach von Hand löschen
- Keine Statistik, kein Konto, keine Telemetrie
- Konfiguration und Log liegen lokal in `%APPDATA%\AirLinkADB`, jederzeit löschbar
- App-interne Daten werden nicht gelesen, nichts vom Gerät wird gesammelt

---

## Aus dem Quellcode bauen

Braucht Windows 7 SP1 oder neuer + .NET Framework 4.8 (bei Windows 10/11 dabei), nur `csc.exe`, kein MSBuild, keine NuGet-Abhängigkeiten.

```powershell
# Hauptprogramm kompilieren → dist\AirLink ADB.exe
powershell -ExecutionPolicy Bypass -File .\build.ps1 -OutDir .\dist

# Setup kompilieren → dist\AirLink ADB 安装程序.exe
powershell -ExecutionPolicy Bypass -File .\installer\build-setup.ps1 -Output "AirLink ADB 安装程序.exe" -OutDir .\dist
```

Vier Fallen, in die man beim Codeändern tritt:

- `Strings.g.cs` und `AppNames.g.cs` müssen als **UTF-8 mit BOM** gespeichert werden, sonst liest der Compiler Chinesisch als Zeichensalat; die übrigen Quelldateien ohne BOM
- Oberflächentexte laufen als «der chinesische Originaltext ist der Key»: `L.T("中文")`, die Übersetzungstabelle sucht über das Chinesische. Ein Text mehr = Chinesisch ändern + 6 Übersetzungen nachziehen, Schritte in [i18n/README.md](i18n/README.md)
- Pack `L.T(...)` nicht in `const`, Regex, `==` / `IndexOf`-Vergleiche, `case`-Labels oder Verbatim-Strings
- Der Quellcode ist C# 5, kein `?.`, kein `$""`, keine Tupel und so neues Zeug

---

## Version und Prüfsumme

Aktuelle Version **v1.0**. Die heruntergeladenen Dateien kannst du per Hash prüfen:

```powershell
Get-FileHash "AirLink ADB 安装程序.exe" -Algorithm SHA256
```

**Haftung**: alles läuft über die öffentlichen ADB-Schnittstellen, ändert ein Hersteller das System oder kommt ein großes Android-Update, kann die eine oder andere Funktion hinken, dann kommt eine neue Version.
Das Projekt ist für den privaten Gebrauch, halte dich an die Bedingungen deiner Region und des Geräteherstellers.
