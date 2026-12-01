# AirLink ADB · Assistente ADB wireless

[简体中文](README.md) · [繁體中文](README.zh-Hant.md) · [English](README.en.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Español](README.es.md) · **Italiano**

Collega il dispositivo Android al computer e lavora via Wi-Fi: mandi testo nella clipboard del dispositivo, vedi e controlli lo schermo, esegui comandi Shell, trasferisci file, installi APK, scarichi e installi direttamente dallo store delle app, gestisci i file del dispositivo, cancelli i file inutili.

Va bene qualsiasi dispositivo: telefono, tablet o TV box. Sul PC non devi installare ADB né l'SDK, non servono permessi di amministratore, e l'interfaccia è in 7 lingue.

Versione **v1.0** · solo Windows · adb 29.0.5 incluso · installer da 4 MB

---

## Cosa sa fare

- Collegamento wireless: Wi-Fi diretto, oppure attacchi l'USB una volta e attiva da solo il debug wireless su 5555, poi stacchi il cavo
- Il testo dal PC finisce nella clipboard del dispositivo con un clic: cinese, emoji, testi lunghi, tutto ok
- Vedi lo schermo del dispositivo in tempo reale: tocchi l'immagine = tocchi il dispositivo, tieni premuto e trascini = scorri, ci sono anche indietro/home/menu/tasti volume
- Esegui i comandi Shell del dispositivo direttamente dal PC, l'output si può copiare
- File verso il dispositivo e dal dispositivo al PC, in tutte e due le direzioni
- Installi APK; elenca tutte le app installabili sul dispositivo e il nome viene tradotto in qualcosa di leggibile (`bin.mt.plus` → MT管理器)
- Nello store delle app un clic: scarica il pacchetto dal sito ufficiale, lo installa sul dispositivo, a fine installazione lo apre
- Selezioni un'app e puoi pulire la cache, cancellare i dati, forzare l'arresto, esportare l'APK
- Gestione file del dispositivo, passi da memoria interna a chiavetta USB con un clic, carichi, scarichi, crei, rinomini, cancelli
- Scansiona i file inutili sul dispositivo, li ordina per dimensione e li spunti per cancellarli
- 7 lingue per l'interfaccia, cambi dalla barra del titolo e si applica subito, senza riavviare

---

## Installazione

1. Scarica `AirLink ADB 安装程序.exe` da [Releases](../../releases)
2. Doppio clic per avviarlo. Nella finestra vedi dove installa e cosa installa
3. Spunta quello che ti serve:
   - **Crea collegamento sul desktop**
   - **Crea collegamento nel menu Start**
   - **Avvia subito dopo l'installazione**
4. Clicca «Installa», quando la barra arriva in fondo clicca «Fatto»

Di default installa in `%LOCALAPPDATA%\Programs\AirLink ADB` (cartella dell'utente corrente, quindi niente amministratore).
Se vuoi un'altra posizione clicca «Sfoglia…» e scegli una cartella, per esempio `D:\Tools\AirLink ADB`.

**Puoi anche non installarlo.** Scompatta `AirLink ADB 便携版.zip` e fai doppio clic su `AirLink ADB.exe` dentro: funziona.
Non scrive nel registro, non crea collegamenti: copi la cartella intera su una chiavetta USB e te la porti dietro.
La configurazione sta in `%APPDATA%\AirLinkADB\config.ini`: quando cambi computer copi anche quella cartella e ti ritrovi la lista dei dispositivi e l'ultimo IP collegato.

---

## Primi passi in cinque minuti

1. **Attiva il debug sul dispositivo**: Impostazioni → Info telefono → tocca il numero di build più volte per attivare le opzioni sviluppatore → poi accendi «Debug USB»
2. **Attacca il cavo**: cavo dati al PC, quando sul dispositivo esce «Consentire il debug USB?» dì sì (spunta «Consenti sempre» e stai tranquillo)
3. **Un clic**: apri AirLink e clicca «Wireless con USB in un clic»
4. **Stacca il cavo**: quando leggi «Debug wireless attivo» puoi staccare, il dispositivo resta collegato in wireless
5. **Manda testo**: a sinistra clicca «Trasferimento testo», incolla il testo, clicca «Copia nella clipboard del dispositivo»
6. **Incolla**: sul dispositivo tieni premuto su un campo di testo qualsiasi → Incolla

Sul dispositivo si apre per un attimo una pagina locale di copia che scrive nella clipboard, e si chiude da sola appena ha finito.
Alcuni TV box non hanno un browser di sistema: in quel caso usa «Condividi con app» o «Salva come file».

---

## Interfaccia

![Finestra principale](preview.png)

| Zona | A cosa serve |
| --- | --- |
| Barra del titolo in alto | Trascini la finestra; in alto a destra il pulsante lingue, minimizza, chiudi |
| Navigazione a sinistra | 8 pagine: Connetti dispositivo / Trasferimento testo / Info dispositivo / Riga di comando / Installa app / Store delle app / Gestione file / Pulisci file inutili |
| Connetti dispositivo | Metti IP e porta e ti colleghi; wireless in un clic via USB; ricorda l'ultimo dispositivo |
| Barra di stato in basso | Dispositivo attuale, porta del servizio ADB, stato della connessione |

![Info dispositivo](device_page.png)

![Schede](screenview_preview.png)

---

## Connetti dispositivo

| Modo | Come si fa |
| --- | --- |
| **Guida via USB (consigliata)** | Attacchi il cavo → sul dispositivo consenti il debug → clicca «Wireless con USB in un clic» → stacchi il cavo, da lì in poi è sempre wireless |
| **IP a mano** | Sul dispositivo guarda l'IP in Impostazioni → WLAN → rete attuale, mettilo in «IP dispositivo», porta `5555`, clicca «Connetti» |
| **Ultimo dispositivo** | È già in lista appena apri, un clic e ti ricolleghi |

La guida via USB apre `tcpip 5555` sul dispositivo tramite ADB, non serve codice di accoppiamento, e vale anche da Android 11 in poi.

---

## Trasferimento testo

A sinistra clicca «Trasferimento testo» → incolla il testo → clicca «Copia nella clipboard del dispositivo».

Quattro modi per mandarlo:

| Modo | Effetto |
| --- | --- |
| **Copia nella clipboard del dispositivo** | Il testo è nella clipboard del dispositivo, tieni premuto e incolli quando vuoi |
| **Condividi con app** | Apre il pannello di condivisione di Android e lo mandi direttamente a un'app (usa questo se il testo è lungo) |
| **Salva come file** | Lo salva in `/sdcard/Download/AirLink/` sul dispositivo, va bene per testi lunghissimi |
| **Apri solo la pagina** | Apre solo la pagina di copia senza cliccare niente, come ripiego manuale |

---

## Controllo schermo

![Controllo schermo](screencontrol_preview.png)

Nella pagina «Info dispositivo» clicca «Controllo schermo»: si apre una finestra separata che mostra lo schermo del dispositivo in tempo reale.

| Azione | Effetto |
| --- | --- |
| Tocchi l'immagine | Un tocco |
| Tieni premuto e trascini | Scorrimento |
| Indietro / Home / Menu / Volume − / Volume + | Il tasto corrispondente |
| Pausa | Blocca l'immagine, comodo per leggere una riga di testo |
| Salva | Salva il frame attuale come PNG |
| Schermo intero | F11 per entrare, Esc per uscire |
| Controllo: on / off | Se lo spegni guardi e basta, niente tocchi per sbaglio |

La modalità ad alto frame rate usa un flusso video H.264 (960×540, di solito 5–10 fps, dipende dal dispositivo e dal router) e richiede **ffmpeg**.
Il programma lo cerca da solo nella stessa cartella, nel PATH e nell'ffmpeg incluso in Bilibili; se non lo trova torna alla modalità screenshot (circa 0,5–1 fps), lenta ma funziona sempre.

---

## Riga di comando / Caricamento

Pagina «Riga di comando / Caricamento» a sinistra:

- Scrivi un comando Shell del dispositivo, Invio o clicca «Esegui». Non serve il prefisso `adb shell`, e se lo scrivi viene tolto
- Quelli che usi di più: `getprop ro.product.model`, `pm list packages`, `dumpsys battery`, `wm size`
- L'output compare sotto, puoi copiarlo o svuotarlo
- Nella stessa pagina clicca «Scegli file» → controlla il percorso sul dispositivo (default `/sdcard/Download/AirLink/`) → clicca «Carica sul dispositivo»

![Riga di comando](tools_preview.png)

---

## Installa app

![Installa app](apps_page_preview.png)

**Installare un APK**: clicca «Scegli APK», prendi il `.apk` dal PC, poi clicca «Installa sul dispositivo».
Installare sopra la versione precedente tiene i dati dell'app; a fine installazione la lista delle app si aggiorna da sola.

**Vedere cosa c'è sul dispositivo**: la stessa pagina elenca di default le app di terze parti, con «Includi app di sistema» le vedi tutte.
Puoi filtrare per nome o per package. La lista mostra il nome tradotto e tiene anche il package e il tipo (terze parti / sistema).

Con un'app selezionata puoi fare questo:

| Azione | Cosa fa | Si può annullare |
| --- | --- | --- |
| **Apri selezione** | Apre l'app sul dispositivo | — |
| **Pulisci cache** | Cancella `/sdcard/Android/data/<package>/cache`, `files/cache`, `files/tmp`, e alla fine dice quanto hai liberato | Si ricrea da sola |
| **Cancella dati** | Equivale a `pm clear`, riporta l'app a come era appena installata, perdi tutti gli accessi | **No** |
| **Arresto forzato** | Equivale a `am force-stop`, chiude il processo e basta | Basta riaprirla |
| **Esporta APK** | Riporta il pacchetto sul PC come «nome app.apk», se il nome esiste già aggiunge un numero, e alla fine ti apre la cartella in Esplora file | — |
| **Disinstalla selezione** | Solo per le app di terze parti, con una seconda conferma | **No** |

Pulisci cache e Cancella dati chiedono entrambi una seconda conferma. Sulle app di sistema di solito cancellare i dati non è permesso.
Non legge i dati interni delle app; la cache privata dentro le app richiede root, con ADB normale non la cancelli.

![Azioni sulle app](device_actions.png)

---

## Store delle app

A sinistra «Store delle app», con 13 app pronte: VLC, Kodi, Termux, F-Droid, NewPipe, Aurora Store, LocalSend, Neo Backup, AntennaPod, Port Authority, SmartTube, Jellyfin TV, mpv-android.

Selezioni una riga e clicchi «Scarica e installa», e il programma:

1. Cerca l'ultima versione sul repo ufficiale F-Droid o nelle GitHub Releases del progetto
2. Sceglie il pacchetto in base all'architettura del dispositivo (`arm64-v8a` per prima, poi `armeabi-v7a`)
3. Lo scarica nella cartella temporanea del PC
4. Lo installa sul dispositivo via ADB
5. A fine installazione prova ad aprirlo e aggiorna la lista delle app

Download e installazione girano in background: il progresso sta in alto a destra sulla scheda: percentuale di download → installazione in corso → installata.
I pacchetti arrivano solo da F-Droid e dagli indirizzi ufficiali GitHub, mai da siti di download di terze parti; quelli già scaricati usano la cache e non si riscaricano.
Doppio clic su una riga = «Scarica e installa». Il pulsante «Sito ufficiale» apre nel browser la pagina ufficiale dell'app.

---

## Gestione file

A sinistra «Gestione file», apre `/sdcard` (memoria interna) di default.

**Passare da memoria interna a chiavetta USB**: pulsante in alto a sinistra, «Memoria interna» ti riporta a `/sdcard`, «Chiavetta USB» entra nella memoria esterna collegata al dispositivo
(riconosce da solo `/storage/XXXX-XXXX`, `/mnt/media_rw/…`, `/mnt/usbhost*`, `/mnt/udisk*`).
Senza chiavetta USB il pulsante è grigio; quando la inserisci ti basta un «Aggiorna» e la vede. Il testo accanto al pulsante mostra lo spazio libero / totale della partizione attuale.
Se hai più chiavette collegate insieme, scrivi il percorso completo nella casella in alto e accedi alle altre.

| Azione | Descrizione |
| --- | --- |
| Casella percorso | Scrivi un percorso qualsiasi del dispositivo e premi Invio, es. `/sdcard/Download`, `/storage/emulated/0/DCIM` |
| Cartella superiore / Aggiorna | Navigazione normale |
| Download / Radice / Dati app | Scorciatoie |
| Doppio clic su una cartella | Entri |
| Doppio clic su un file | Lo scarichi sul PC |
| Scarica sul PC | Selezione multipla, le cartelle le tira giù intere in modo ricorsivo, a fine lavoro apre la cartella di destinazione |
| Carica qui | Manda file dal PC nella cartella attuale, selezione multipla, stesso nome = sovrascrive |
| Nuova cartella / Rinomina / Elimina | Girano tutti sul dispositivo, l'eliminazione chiede una seconda conferma |
| Copia percorso | Copia il percorso completo del dispositivo nella clipboard del PC |

Scorciatoie: Invio apre · Backspace cartella superiore · F5 aggiorna · Del elimina.

Le cartelle di sistema (tipo `/data`) di solito non hanno i permessi e ti dicono `Permission denied`.
Con il Wi-Fi un file grande può metterci qualche minuto, e mentre lo fa l'interfaccia non si blocca.

---

## Pulisci file inutili

A sinistra «Pulisci file inutili»: appena apri fa la scansione da solo, elenca dal più grande al più piccolo, spunti quello che vuoi e clicchi «Pulisci selezione», a fine pulizia riscansiona.

| Categoria | Cosa scansiona | Spuntato di default |
| --- | --- | --- |
| Cache delle app | `/sdcard/Android/data/*/cache`, `*/files/cache` | Sì |
| Miniature | `.thumbnails` | Sì |
| File temporanei | `*.tmp` `*.temp` `*.log` `*.bak`, e i `.part` rimasti da download interrotti nella cartella Download | Sì |
| Cestino | `.trash`, `recyclebin` e simili | Sì |
| Pacchetti rimasti | I `.apk` nella radice e nella cartella Download | **No** |
| Cartella temporanea ADB | `/data/local/tmp` | Sì |

Cache, miniature, file temporanei e cestino si ricreano da soli, per questo sono spuntati di default; **i pacchetti no**, così non cancelli un APK che volevi tenere.

«Seleziona tutto / Deseleziona tutto / Solo elementi sicuri» te la cavi con un clic; nella lista clicchi la casella più a sinistra per cambiare un singolo elemento, e sulla riga selezionata funziona anche la barra spaziatrice.
«Apri cartella contenitore» salta alla pagina Gestione file e ti porta lì: dai un'occhiata prima di decidere se cancellare.

La pulizia fa `rm -rf` diretto: niente cestino, niente recupero. Quando clicchi «Pulisci selezione» arriva una seconda conferma che elenca i percorsi da cancellare e lo spazio totale.

> Senza root puoi pulire solo la memoria esterna (`/sdcard`) e `/data/local/tmp`.
> La cache privata dentro le app (`/data/data/...`) richiede root e non viene scansionata.

---

## Lingua

Il pulsante in alto a destra nella barra del titolo: lo apri e scegli: 简体中文 / English / Français / Italiano / Deutsch / Español / 繁體中文.
Appena scegli l'interfaccia cambia tutta all'istante, senza riavviare, e la connessione e quello che avevi già scritto restano.

Se non hai mai scelto va dietro alla lingua di sistema: `zh` → 简体中文, `zh-TW` / `zh-HK` → 繁體中文, per le altre lingue usa quella corrispondente, e se non la trova usa l'inglese.
La scelta viene ricordata in `lang=` dentro `config.ini`, e cambiare la lingua di sistema non te la riporta indietro.

Si adeguano anche i nomi delle app, l'interfaccia dell'installer, quella del disinstallatore e il link al manuale nel menu Start.

---

## File di configurazione

`%APPDATA%\AirLinkADB\config.ini`, lo scrive da solo quando il programma esce, e puoi anche modificarlo con il Blocco note.

```ini
lastIp=192.168.1.89            # IP dell'ultimo dispositivo collegato
lastPort=5555                  # porta usata l'ultima volta
autoTap=1                      # 1 = la pagina di copia clicca da sola «Copia negli appunti»
lastSerial=192.168.1.89:5555   # seriale dell'ultimo dispositivo, serve per la riconnessione automatica
lang=zh                        # zh / en / fr / it / de / es / zh-tw
```

Il log sta nella stessa cartella, in `airlink.log`: se qualcosa non va, mandarlo è la via più rapida.

---

## Domande frequenti

**Non si collega**
Prima controlla che PC e dispositivo siano sulla stessa Wi-Fi. Se nel router è attivo l'**isolamento AP** o c'è una rete ospiti, i dispositivi non si vedono tra loro: in quel caso l'isolamento va spento nel router.
Poi guarda se sul dispositivo non hai dato l'ok a «Consenti debug USB».

**Il dispositivo dice «Non autorizzato»**
Guarda lo schermo del dispositivo, tocca «Consenti» e spunta «Consenti sempre».

**La pagina di copia non si apre**
Il dispositivo deve essere sbloccato e avere un browser di sistema. Molti TV box non ce l'hanno: usa «Condividi con app» o «Salva come file».

**Porta occupata / collegato ma non risponde**
Chiudi il programma e riaprilo. Il servizio ADB usa sempre la porta `16037` e non litiga con gli altri tool adb; se un altro tool tiene occupata la 5037 non è un problema.

**Il «codice di accoppiamento del debug wireless» da Android 11 in poi**
Non serve. Questo tool passa dalla guida USB e attiva `tcpip 5555`, senza codici di accoppiamento.

**Il controllo schermo fa solo 1 fps**
Non ha trovato ffmpeg. Installane uno nella cartella del programma o nel PATH, riapri e parte la modalità ad alto frame rate.

**L'antivirus lo segnala**
Quasi certamente un falso positivo. È un exe compilato al volo con il compilatore di sistema, avvia processi figli per chiamare adb e si collega alla rete locale: messe insieme, queste cose fanno scattare l'allarme.
Metterlo in whitelist è la via più semplice; se non ti fidi, compilalo tu dai sorgenti qui sotto e confronta l'hash.

---

## Disinstallazione

Due modi, stesso risultato:

- In Windows vai in «Impostazioni → App → App installate», cerca «AirLink ADB · Assistente ADB wireless» e clicca Disinstalla
- Oppure lancia il disinstallatore nella cartella di installazione (su sistema cinese `卸载 AirLink ADB.exe`, su sistema inglese `Uninstall AirLink ADB.exe`)

Cancella i file del programma, i collegamenti sul desktop e nel menu Start, e la voce di disinstallazione nel registro.
Configurazione e log in `%APPDATA%\AirLinkADB` vengono **conservati** di default; se vuoi toglierli anche quelli spunta «Elimina anche configurazione e log».

---

## Privacy

- Il testo passa solo tra il tuo PC e il dispositivo sul canale inverso di ADB, **non va nel cloud**
- Lo store delle app si collega solo a F-Droid e agli indirizzi ufficiali GitHub, gli APK scaricati finiscono nella cartella `AirLinkApps` dentro la cartella temporanea di sistema e dopo l'installazione puoi cancellarli a mano
- Nessuna statistica, nessun account, nessuna telemetria
- Configurazione e log stanno in locale in `%APPDATA%\AirLinkADB`, li cancelli quando vuoi
- Non legge i dati interni delle app e non raccoglie niente dal dispositivo

---

## Compilare dai sorgenti

Serve Windows 7 SP1 o superiore + .NET Framework 4.8 (già dentro Windows 10/11), e solo `csc.exe`: niente MSBuild, nessuna dipendenza NuGet.

```powershell
# compila il programma principale → dist\AirLink ADB.exe
powershell -ExecutionPolicy Bypass -File .\build.ps1 -OutDir .\dist

# compila l'installer → dist\AirLink ADB 安装程序.exe
powershell -ExecutionPolicy Bypass -File .\installer\build-setup.ps1 -Output "AirLink ADB 安装程序.exe" -OutDir .\dist
```

Quattro trappole in cui si finisce facilmente quando tocchi il codice:

- `Strings.g.cs` e `AppNames.g.cs` vanno salvati in **UTF-8 con BOM**, altrimenti il compilatore legge il cinese come caratteri a caso; tutti gli altri sorgenti senza BOM
- I testi dell'interfaccia funzionano a «la stringa cinese è la key»: `L.T("中文")`, la tabella delle traduzioni la cerchi per il cinese. Aggiungere un testo = cambi il cinese + aggiungi 6 traduzioni, i passaggi sono in [i18n/README.md](i18n/README.md)
- Non infilare `L.T(...)` dentro `const`, regex, confronti `==` / `IndexOf`, etichette `case` o stringhe verbatim
- Il codice è in sintassi C# 5, niente `?.`, `$""`, tuple e altre scritture recenti

---

## Versione e verifica

Versione attuale **v1.0**. Il file scaricato lo puoi verificare con l'hash:

```powershell
Get-FileHash "AirLink ADB 安装程序.exe" -Algorithm SHA256
```

**Avvertenza**: fa tutto tramite le interfacce pubbliche di ADB; se il produttore cambia il sistema o arriva un aggiornamento importante di Android qualche funzione può risentirne, e in quel caso esce una versione aggiornata.
Questo progetto è solo per uso personale: rispetta i termini della tua zona e del produttore del dispositivo.
