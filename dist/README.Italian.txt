AirLink ADB · Assistente ADB wireless v1.0
================================

Uno strumento ADB wireless per Windows che funziona in locale: collega dispositivi Android, invia il testo dal computer agli appunti del dispositivo e supporta il controllo dello schermo, la riga di comando ADB, il caricamento di file, l'installazione di APK, il download e l'installazione con un clic dallo store delle app, la gestione dei file del dispositivo e la pulizia dei file inutili.

【Installazione su un altro computer】
Metodo uno (versione con installer, consigliata): copia «AirLink ADB 安装程序.exe» sul computer di destinazione e fai doppio clic per avviarlo.
1. Il percorso di installazione predefinito è %LOCALAPPDATA%\Programs\AirLink ADB; puoi cliccare «Sfoglia…» per sceglierne un altro (ad esempio D:\Tools\AirLink ADB).
2. Opzionale: crea collegamento sul desktop, crea collegamento nel menu Start, avvia subito dopo l'installazione (tutti selezionati per impostazione predefinita).
3. Clicca «Installa»; quando la barra di avanzamento arriva in fondo e compare «Installazione completata», clicca «Fatto» per chiudere la finestra.
4. Il pacchetto di installazione include già adb: non serve installare ADB, SDK o .NET runtime separatamente (Windows 10/11 include .NET 4.8; Windows 7 SP1 richiede .NET 4.8).
5. L'installazione non richiede privilegi di amministratore e non scrive in Program Files né nelle directory di sistema; se il programma è in esecuzione, l'installer lo chiude automaticamente prima di aggiornarlo.
6. Disinstallazione: vai in «Impostazioni → App → App installate», trova «AirLink ADB · Assistente ADB wireless» e clicca Disinstalla, oppure esegui «Disinstalla AirLink ADB.exe» nella directory di installazione.
   La disinstallazione rimuove i file del programma, i collegamenti sul desktop e nel menu Start e le informazioni di disinstallazione nel registro; configurazione e log (%APPDATA%\AirLinkADB) vengono conservati per impostazione predefinita — solo se selezioni «Elimina anche impostazioni e log» vengono rimossi.
Metodo due (versione portatile): estrai «AirLink ADB 便携版.zip» per ottenere la cartella AirLink ADB, quindi fai doppio clic su AirLink ADB.exe all'interno per avviarlo direttamente; non scrive nel registro né crea collegamenti e può essere portato con te su una chiavetta USB.

【Lingua dell'interfaccia / Language】
Nell'angolo in alto a destra della barra del titolo c'è un pulsante della lingua (mostra la lingua corrente, ad esempio «简体中文» o «English»); cliccalo per scegliere:
  简体中文 / English / Français / Italiano / Deutsch / Español / 繁體中文
Dopo la scelta l'interfaccia cambia subito completamente, senza riavvio; la scelta viene salvata in config.ini alla voce lang= e la prossima volta l'app si apre ancora in quella lingua.
Al primo avvio la lingua segue quella di Windows (zh → 简体中文, zh-TW/zh-HK → 繁體中文, altre → la lingua corrispondente; le lingue di sistema non supportate ricadono su English).
Anche i nomi delle app (ad esempio bin.mt.plus → MT管理器 / MT Manager), l'interfaccia dell'installer e quella del disinstallatore cambiano di conseguenza.
Se vuoi cambiare lingua solo temporaneamente, senza influire sul prossimo avvio, puoi tornare alla lingua precedente dopo la modifica.
【Avvio】
Fai doppio clic su AirLink ADB.exe. Non serve installare nulla; l'intera cartella può essere copiata in qualsiasi posizione.
Include adb 29.0.5; al primo avvio viene avviato un servizio ADB dedicato sulla porta 16037 del computer, senza interferire con altri strumenti adb.

【Prima connessione (avvio guidato via USB, consigliato)】
1. Telefono/box TV: Impostazioni → Info sul dispositivo → tocca più volte «Numero build» per attivare le opzioni sviluppatore; poi attiva «Debug USB».
2. Collega il computer con un cavo dati e, quando il dispositivo mostra «Consentire il debug USB?», tocca Consenti.
3. Apri AirLink e clicca «Attiva wireless con un clic via USB».
4. Quando vedi «Debug wireless attivato», scollega il cavo: il dispositivo mantiene la connessione wireless.
   Se l'IP non viene letto automaticamente, puoi inserire manualmente l'IP del dispositivo (Impostazioni → WLAN → rete corrente) e la porta 5555, quindi cliccare Connetti.

【Connessione wireless (debug wireless su 5555 già attivato)】
Nella pagina «Connetti dispositivo» inserisci IP e porta 5555, poi clicca «Connetti».

【Invio del testo】
1. Clicca «Trasferimento testo» a sinistra.
2. Incolla o inserisci il testo (supporta cinese, emoji e testi lunghi).
3. Clicca «Copia negli appunti del dispositivo».
   Lo strumento apre sul dispositivo una pagina di copia locale tramite adb reverse e clicca automaticamente «Copia negli appunti».
   Se il browser del dispositivo non clicca da solo, tocca manualmente il pulsante sulla pagina.
4. Ora puoi tenere premuto in qualsiasi campo di testo del dispositivo e incollare.

【Altre funzioni】
- Controllo schermo: nella pagina «Info dispositivo» clicca «Controllo schermo» per aprire una finestra separata e vedere lo schermo del dispositivo in tempo reale; clic sullo schermo = tocco, tieni premuto e trascina = scorrimento; ci sono anche i pulsanti Indietro/Home/Menu/Volume, oltre a pausa, salvataggio dell'immagine corrente e schermo intero (F11 / Esc). Disattivando «Controllo: attivo» puoi solo osservare ed evitare tocchi accidentali.
  La modalità ad alto frame rate preferisce il flusso video H.264 (960×540, in genere circa 5–10 fps, a seconda del dispositivo e della rete locale) e richiede ffmpeg; il programma cerca automaticamente ffmpeg nella stessa directory, nel PATH o in quello incluso in Bilibili. Se non lo trova, passa automaticamente alla modalità screenshot (circa 0.5–1 fps).
- Riga di comando ADB: nella pagina «Riga di comando / Caricamento» a sinistra inserisci un comando Shell del dispositivo (ad esempio `getprop ro.product.model`, `pm list packages`) e premi Invio o clicca «Esegui»; l'output appare sotto e puoi copiarlo o cancellarlo. Non serve il prefisso `adb shell`: lo strumento lo rimuove automaticamente.
- Carica file: nella stessa pagina clicca «Scegli file», conferma il percorso sul dispositivo (predefinito `/sdcard/Download/AirLink/`) e clicca «Carica sul dispositivo»; supporta qualsiasi tipo di file, i file grandi possono richiedere qualche minuto.
- Installa app: nella pagina «Installa app» a sinistra clicca «Scegli APK», seleziona il file `.apk` sul computer e clicca «Installa sul dispositivo». La reinstallazione mantiene i dati dell'app; dopo un'installazione riuscita l'elenco delle app si aggiorna automaticamente.
- Elenco app del dispositivo: la stessa pagina mostra per impostazione predefinita le app di terze parti; attivando «Includi app di sistema» vengono elencate tutte le app; puoi filtrare per nome dell'app o nome del pacchetto. L'elenco mostra il nome dell'app e conserva nome del pacchetto e tipo; è inclusa una mappatura dei nomi delle app più comuni e per le app sconosciute viene generato un nome leggibile come fallback. Dopo la selezione puoi «Apri selezionata»; per le app di terze parti è disponibile anche «Disinstalla selezionata» (con doppia conferma, la disinstallazione non è reversibile). Non legge i dati interni delle app.
- Azioni sulle app (disponibili dopo aver selezionato un'app):
  «Pulisci cache» elimina la cache esterna dell'app in `/sdcard/Android/data/<pkg>/cache`, `files/cache` e `files/tmp` e, al termine, indica quanto spazio è stato liberato (la cache privata interna all'app richiede root: con ADB normale non è possibile eliminarla).
  «Pulisci dati» equivale a `pm clear`: riporta l'app allo stato appena installata, cancellando stato di accesso, impostazioni e cache, in modo irreversibile; per questo viene mostrata una doppia conferma. Di solito non è consentito per le app di sistema.
  «Forza arresto» equivale a `am force-stop`: termina subito il processo dell'app, utile se è bloccata o prima di una pulizia.
  «Esporta APK» riporta sul computer il pacchetto di installazione attuale dell'app, salvandolo come «nome app.apk»; in caso di nome duplicato viene aggiunto automaticamente un numero. Al termine, Esplora file si apre sulla posizione del file. Per le app con pacchetti grandi (centinaia di MB) l'esportazione è più lenta.
- Store delle app: la pagina «Store delle app» a sinistra contiene un elenco di app comuni (VLC, Kodi, Termux, F-Droid, NewPipe, Aurora Store, LocalSend, Neo Backup, AntennaPod, Port Authority, SmartTube, Jellyfin TV, mpv-android). Seleziona una riga e clicca «Scarica e installa»: lo strumento interroga automaticamente il repository ufficiale F-Droid o le GitHub Releases del progetto per la versione più recente, sceglie il pacchetto in base all'architettura del dispositivo (arm64-v8a / armeabi-v7a), lo scarica in una directory temporanea locale e lo installa sul dispositivo via ADB; al termine prova automaticamente ad aprirlo e aggiorna l'elenco delle app.
  Download e installazione avvengono interamente in background; lo stato compare nell'angolo in alto a destra della scheda (percentuale di download → installazione in corso → installata). I pacchetti vengono scaricati solo da F-Droid e dagli indirizzi ufficiali di GitHub, mai da siti di download di terze parti; i pacchetti già scaricati vengono riutilizzati dalla cache senza essere scaricati di nuovo.
  Il pulsante «Sito ufficiale» apre nel browser la pagina ufficiale dell'app; il doppio clic su una riga equivale a «Scarica e installa».
- Gestione file: la pagina «Gestione file» a sinistra permette di sfogliare direttamente il file system del dispositivo; si apre su `/sdcard` (memoria interna).
  Il pulsante di commutazione «Memoria interna / USB» in alto a sinistra serve a passare da uno storage all'altro: «Memoria interna» riporta a `/sdcard`, «USB» entra nello storage esterno collegato al dispositivo (chiavetta USB o scheda SD; vengono riconosciuti automaticamente i punti di mount comuni come `/storage/XXXX-XXXX`, `/mnt/media_rw/…`, `/mnt/usbhost*`, `/mnt/udisk*`).
  Se non è inserita una chiavetta USB, questa opzione è in grigio e cliccandola appare «Nessuna chiavetta USB rilevata»; dopo aver inserito la chiavetta, clicca una volta «Aggiorna» per ripetere la scansione. Accanto al pulsante di commutazione vengono mostrati lo spazio libero e la capacità totale della partizione corrente.
  Il pulsante di commutazione segue solo il primo storage esterno rilevato; se sono collegate più chiavette USB, puoi inserire il percorso completo nel campo in alto (ad esempio `/storage/1A2B-3C4D`) per accedere alle altre.
  Nel campo del percorso in alto puoi inserire qualsiasi percorso del dispositivo (ad esempio `/sdcard/Download`, `/storage/emulated/0/DCIM`) e premere Invio; sono disponibili i pulsanti «Su», «Aggiorna» e i collegamenti rapidi «Download / Directory principale / Dati app».
  L'elenco mostra nome, dimensione, data di modifica e permessi, con le cartelle in cima; doppio clic su una cartella per entrarci, doppio clic su un file per scaricarlo sul computer (oppure «Apri selezionato»).
  «Scarica sul computer» chiede dove salvare e trasferisce sul PC gli elementi selezionati (selezione multipla possibile; le cartelle vengono scaricate ricorsivamente per intero); al termine la cartella di destinazione si apre automaticamente.
  «Carica qui» trasferisce i file del computer nella directory corrente, con selezione multipla; i file con lo stesso nome vengono sovrascritti.
  «Nuova cartella», «Rinomina» ed «Elimina» agiscono sul dispositivo (l'eliminazione richiede una doppia conferma ed è irreversibile); «Copia percorso» copia il percorso completo del dispositivo negli appunti del computer.
  Scorciatoie: Invio apre · Backspace va al livello superiore · F5 aggiorna · Del elimina.
  Le directory di sistema (ad esempio `/data`) di solito non sono accessibili e mostrano direttamente «Permission denied»; il trasferimento di file grandi via Wi-Fi può richiedere qualche minuto, ma l'interfaccia non si blocca durante l'operazione.
- Pulisci file inutili: la pagina «Pulisci file inutili» a sinistra avvia automaticamente la scansione dei file inutili sul dispositivo e li elenca dal più grande al più piccolo; selezionali e clicca «Pulisci selezionati» per eliminarli in blocco, poi la scansione riparte automaticamente.
  Ambito della scansione: cache delle app (`/sdcard/Android/data/*/cache`, `*/files/cache`), miniature (`.thumbnails`), file temporanei (`*.tmp` `*.temp` `*.log` `*.bak`, residui `.part` di download interrotti nella directory Download), cestino (`.trash`, `recyclebin` ecc.), pacchetti di installazione residui (`.apk` nella directory principale e in Download), directory temporanea ADB (`/data/local/tmp`).
  Cache, miniature, file temporanei e cestino sono selezionati per impostazione predefinita (se eliminati vengono ricreati automaticamente); «Pacchetti di installazione» non è selezionato per impostazione predefinita: controlla tu prima di selezionarlo, per non cancellare file di installazione che ti servono ancora.
  «Seleziona tutto / Deseleziona tutto / Solo elementi sicuri» permettono di regolare la selezione con un clic; nell'elenco puoi cliccare la casella a sinistra per cambiare lo stato del singolo elemento, oppure selezionare una riga e premere la barra spaziatrice.
  «Apri directory contenente» porta alla pagina Gestione file e si posiziona sulla directory dell'elemento, così puoi dare un'occhiata prima di decidere se eliminarlo.
  La pulizia esegue direttamente `rm -rf`: nessun cestino, nessun recupero. Cliccando «Pulisci selezionati» viene chiesta una doppia conferma (con l'elenco dei percorsi da eliminare e la dimensione totale).
  Nota: senza root puoi pulire solo lo storage esterno (`/sdcard`) e `/data/local/tmp`; la cache privata interna alle app (`/data/data/...`) richiede root e non rientra nell'ambito della scansione.
- Condividi con un'app: apre il pannello di condivisione di Android (per testi molto lunghi usa gli appunti o salva su file).
- Salva come file: salva in /sdcard/Download/AirLink/ sul dispositivo.
- Apri solo la pagina web: apre solo la pagina di copia, senza clic automatico.
- Info dispositivo: mostra modello, versione Android, risoluzione, batteria, storage e IP.
- Screenshot sul desktop: salva nella cartella «Screenshot AirLink» sul desktop.
- Copia info dispositivo: copia negli appunti del computer.

【Domande frequenti】
- Dispositivo non autorizzato: guarda lo schermo del dispositivo, tocca «Consenti» e seleziona «Consenti sempre».
- Connessione non riuscita: verifica che computer e dispositivo siano sulla stessa Wi-Fi; se il router ha l'isolamento AP attivo, i dispositivi non possono comunicare tra loro.
- La pagina di copia non si apre: verifica che il dispositivo sia sbloccato e abbia un browser di sistema (alcuni box TV non hanno browser: usa la condivisione o salva su file).
- Porta occupata / serve un reset: chiudi AirLink e riaprilo; la porta del servizio ADB è fissa a 16037.
- «Codice di abbinamento del debug wireless» su Android 11+: questo strumento attiva il debug wireless su 5555 tramite avvio USB e non richiede il codice di abbinamento.

【Dati e privacy】
Tutti i testi vengono trasferiti solo tra il computer e il dispositivo attraverso il canale inverso ADB e non vengono mai caricati nel cloud.
Lo store delle app scarica i pacchetti solo da F-Droid e dagli indirizzi ufficiali di GitHub; gli APK scaricati vengono salvati nella cartella AirLinkApps della directory temporanea di sistema e possono essere eliminati manualmente al termine dell'installazione.
File di configurazione: %APPDATA%\AirLinkADB\config.ini
Log di esecuzione: %APPDATA%\AirLinkADB\airlink.log

【Struttura dei file】
AirLink ADB.exe   programma principale (supporta 7 lingue dell'interfaccia)
AirLink ADB 安装程序.exe  pacchetto di installazione (include tutti i file, installabile su altri computer)
AirLink ADB 便携版.zip    pacchetto portatile (estrai e usa, non scrive nel registro)
adb\              strumenti ADB inclusi
ffmpeg.exe        opzionale: nella directory del programma abilita il controllo schermo ad alto frame rate
预览.png           anteprima dell'interfaccia
屏幕控制预览.png    anteprima della funzione Controllo schermo
安装应用预览.png    anteprima della funzione Installa app
应用市场预览.png    anteprima della funzione Store delle app
文件管理预览.png    anteprima della funzione Gestione file
清理无用文件预览.png anteprima della funzione Pulisci file inutili
命令行上传预览.png  anteprima delle funzioni Riga di comando e Caricamento
README.English.txt / README.French.txt / README.Italian.txt / README.German.txt / README.Spanish.txt / README.TraditionalChinese.txt   manuali nelle altre lingue
使用说明.txt       questo file
