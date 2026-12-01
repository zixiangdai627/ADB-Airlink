# AirLink ADB · Assistant ADB sans fil

[简体中文](README.md) · [繁體中文](README.zh-Hant.md) · [English](README.en.md) · **Français** · [Deutsch](README.de.md) · [Español](README.es.md) · [Italiano](README.it.md)

Branchez un appareil Android à l'ordinateur et travaillez en Wi-Fi : envoyer du texte dans le presse-papiers de l'appareil, voir et piloter l'écran, lancer des commandes Shell, transférer des fichiers, installer des APK, télécharger et installer depuis la boutique d'applis, gérer les fichiers de l'appareil, supprimer les fichiers inutiles.

Téléphone, tablette ou boîtier TV, peu importe. Côté ordinateur, pas d'ADB à installer, pas de SDK, pas de droits administrateur. Interface en 7 langues.

Version **v1.0** · Windows uniquement · adb 29.0.5 intégré · installeur 4 Mo

---

## Ce qu'il fait

- Connecter l'appareil sans fil : Wi-Fi direct, ou un simple passage en USB qui ouvre tout seul le débogage sans fil sur 5555, ensuite vous débranchez
- Le texte de l'ordinateur part dans le presse-papiers de l'appareil en un clic. Chinois, emoji, textes longs : tout passe
- Voir l'écran en direct. Cliquer l'image = toucher l'appareil, maintenir et glisser = balayer. Plus retour / accueil / menu / volume
- Lancer les commandes Shell de l'appareil depuis l'ordinateur, la sortie se copie
- Fichiers vers l'appareil, fichiers vers l'ordinateur : les deux sens
- Installer des APK. Lister toutes les applis installables de l'appareil, avec un nom lisible en clair (`bin.mt.plus` → MT管理器)
- Boutique d'applis : un clic et elle va chercher le paquet sur le site officiel, l'installe sur l'appareil, l'ouvre
- Sur une appli sélectionnée : vider le cache, effacer les données, arrêt forcé, exporter l'APK
- Gestionnaire de fichiers de l'appareil : bascule Stockage interne / Clé USB en un clic, envoi, téléchargement, création, renommage, suppression
- Balayer les fichiers inutiles de l'appareil, triés par taille, à cocher avant suppression
- 7 langues d'interface, un clic dans la barre de titre et ça bascule, sans redémarrage

---

## Installation

1. Téléchargez `AirLink ADB 安装程序.exe` depuis [Releases](../../releases)
2. Double-cliquez. La fenêtre indique où et quoi installer
3. Cochez selon besoin :
   - **Créer un raccourci sur le bureau**
   - **Créer un raccourci dans le menu Démarrer**
   - **Lancer tout de suite après l'installation**
4. Cliquez « Installer », puis « Terminé » une fois la barre à bout

Par défaut, tout va dans `%LOCALAPPDATA%\Programs\AirLink ADB` (dossier de l'utilisateur courant, donc pas d'administrateur).
Pour changer, cliquez « Parcourir… » et choisissez un dossier, par exemple `D:\Tools\AirLink ADB`.

**Pas besoin d'installer.** Dézippez `AirLink ADB 便携版.zip` et double-cliquez le `AirLink ADB.exe` qu'il contient.
Aucune écriture au registre, aucun raccourci : copiez le dossier sur une clé USB, il suit.
La config vit dans `%APPDATA%\AirLinkADB\config.ini`. En changeant d'ordinateur, copiez ce dossier avec : la liste des appareils et la dernière IP restent.

---

## En cinq minutes

1. **Activez le débogage** : Réglages → À propos → tapez plusieurs fois sur le numéro de version pour ouvrir les options développeur → activez « Débogage USB »
2. **Branchez** : câble USB vers l'ordinateur, puis acceptez « Autoriser le débogage USB ? » sur l'appareil (cochez « Toujours autoriser », ça évite de recommencer)
3. **Un clic** : ouvrez AirLink, cliquez « Débogage sans fil en un clic (USB) »
4. **Débranchez** : dès « Débogage sans fil activé », retirez le câble, l'appareil reste en sans-fil
5. **Envoyez du texte** : à gauche « Transfert de texte », collez le texte, cliquez « Copier dans le presse-papiers de l'appareil »
6. **Collez** : sur l'appareil, appui long dans n'importe quel champ → Coller

Une page locale de copie s'ouvre un instant sur l'appareil pour écrire le presse-papiers, puis se ferme seule.
Certains boîtiers TV n'ont pas de navigateur système. Passez alors par « Partager vers une appli » ou « Enregistrer en fichier ».

---

## Interface

![Fenêtre principale](preview.png)

| Zone | Rôle |
| --- | --- |
| Barre de titre | Déplace la fenêtre ; à droite, bouton de langue, réduire, fermer |
| Navigation de gauche | 8 pages : Connecter l'appareil / Transfert de texte / Infos appareil / Ligne de commande / Installer une appli / Boutique d'applis / Gestionnaire de fichiers / Nettoyer les fichiers inutiles |
| Connecter l'appareil | Saisir IP et port ; sans-fil en un clic par USB ; se souvenir du dernier appareil |
| Barre d'état | Appareil courant, port du service ADB, état de la connexion |

![Infos appareil](device_page.png)

![Onglet](screenview_preview.png)

---

## Connecter l'appareil

| Méthode | Marche à suivre |
| --- | --- |
| **Amorçage USB (recommandé)** | Branchez le câble → autorisez le débogage sur l'appareil → cliquez « Débogage sans fil en un clic (USB) » → débranchez. Ensuite, sans-fil pour de bon |
| **IP directe** | Sur l'appareil, Réglages → WLAN → réseau courant, relevez l'IP. Saisissez-la dans « IP de l'appareil », port `5555`, cliquez « Connecter » |
| **Dernier appareil** | Déjà dans la liste à l'ouverture, un clic pour reconnecter |

L'amorçage USB passe par ADB pour activer `tcpip 5555` sur l'appareil. Pas de code d'appairage, y compris à partir d'Android 11.

---

## Transfert de texte

À gauche, « Transfert de texte » → collez le texte → « Copier dans le presse-papiers de l'appareil ».

Quatre façons d'envoyer :

| Méthode | Effet |
| --- | --- |
| **Copier dans le presse-papiers de l'appareil** | Le texte est dans le presse-papiers de l'appareil, appui long pour coller quand vous voulez |
| **Partager vers une appli** | Ouvre le panneau de partage d'Android, envoi direct à une appli (à utiliser quand le texte est trop long) |
| **Enregistrer en fichier** | Écrit dans `/sdcard/Download/AirLink/` sur l'appareil, pour les textes très longs |
| **Ouvrir la page seulement** | Ouvre la page de copie sans cliquer, filet de secours manuel |

---

## Contrôle de l'écran

![Contrôle de l'écran](screencontrol_preview.png)

Dans « Infos appareil », cliquez « Contrôle de l'écran » : une fenêtre séparée affiche l'image de l'appareil en direct.

| Action | Effet |
| --- | --- |
| Cliquer l'image | Une touche |
| Maintenir et glisser | Un balayage |
| Retour / Accueil / Menu / Volume − / Volume + | La touche correspondante |
| Pause | Fige l'image pour lire une ligne |
| Enregistrer | La frame courante en PNG |
| Plein écran | F11 pour entrer, Esc pour sortir |
| Contrôle : on / off | Coupé, on regarde sans cliquer, pour éviter les faux touchers |

Le mode haute fréquence passe par un flux H.264 (960×540, en général 5–10 fps selon l'appareil et le routeur), il faut **ffmpeg**.
Le programme cherche tout seul dans son dossier, dans le PATH, puis dans le ffmpeg fourni avec l'appli ; rien trouvé, retour au mode capture d'écran (environ 0,5–1 fps), lent mais toujours utilisable.

---

## Ligne de commande / Envoi

Page « Ligne de commande / Envoi », à gauche :

- Tapez une commande Shell de l'appareil, Entrée ou « Exécuter ». Pas besoin du préfixe `adb shell`, il est retiré s'il est là
- Les usuelles : `getprop ro.product.model`, `pm list packages`, `dumpsys battery`, `wm size`
- La sortie s'affiche dessous, copiable et effaçable
- Sur la même page, « Choisir un fichier » → vérifiez le chemin sur l'appareil (par défaut `/sdcard/Download/AirLink/`) → « Envoyer vers l'appareil »

![Ligne de commande](tools_preview.png)

---

## Installer une appli

![Installer une appli](apps_page_preview.png)

**Installer un APK** : « Choisir un APK », prenez le `.apk` sur l'ordinateur, puis « Installer sur l'appareil ».
Une réinstallation par-dessus garde les données de l'appli ; la liste se rafraîchit après.

**Voir ce qu'il y a sur l'appareil** : la page liste par défaut les applis tierces, « Inclure les applis système » montre tout.
Filtre par nom d'appli ou par nom de paquet. La liste affiche le nom traduit et garde le paquet et le type (tiers / système).

Une appli sélectionnée, vous pouvez :

| Action | Ce qu'elle fait | Réversible ? |
| --- | --- | --- |
| **Ouvrir la sélection** | Lance l'appli sur l'appareil | — |
| **Vider le cache** | Supprime `/sdcard/Android/data/<包名>/cache`, `files/cache`, `files/tmp`, puis annonce l'espace libéré | Se reconstruit seul |
| **Effacer les données** | Équivalent de `pm clear`, remet l'appli comme neuve, toutes les sessions perdues | **Non** |
| **Arrêt forcé** | Équivalent de `am force-stop`, tue le processus | Il suffit de relancer |
| **Exporter l'APK** | Rapatrie le paquet sur l'ordinateur sous « nom de l'appli.apk », numérote en cas de doublon, puis le sélectionne dans l'explorateur | — |
| **Désinstaller la sélection** | Uniquement pour les applis tierces, avec confirmation | **Non** |

Vider le cache et effacer les données demandent confirmation. Les applis système refusent en général l'effacement des données.
Aucune lecture des données internes des applis ; leur cache privé demande root, ADB seul n'y touche pas.

![Actions sur les applis](device_actions.png)

---

## Boutique d'applis

À gauche, « Boutique d'applis » : 13 applis courantes incluses — VLC, Kodi, Termux, F-Droid, NewPipe, Aurora Store, LocalSend, Neo Backup, AntennaPod, Port Authority, SmartTube, Jellyfin TV, mpv-android.

Sélectionnez une ligne, cliquez « Télécharger et installer ». Le programme :

1. va voir la dernière version sur le dépôt officiel F-Droid ou dans les GitHub Releases du projet
2. choisit le paquet selon l'architecture de l'appareil (`arm64-v8a` d'abord, puis `armeabi-v7a`)
3. le télécharge dans le dossier temporaire de la machine
4. l'installe sur l'appareil via ADB
5. tente de l'ouvrir après l'installation et rafraîchit la liste des applis

Téléchargement et installation tournent en arrière-plan, la progression s'affiche en haut à droite de la carte : pourcentage → installation → installé.
Les paquets viennent uniquement de F-Droid et des adresses GitHub officielles, jamais d'un site de téléchargement tiers ; un paquet déjà pris reste en cache et n'est pas retéléchargé.
Double-clic sur une ligne = « Télécharger et installer ». Le bouton « Site officiel » ouvre la page officielle de l'appli dans le navigateur.

---

## Gestionnaire de fichiers

À gauche, « Gestionnaire de fichiers », ouvert par défaut sur `/sdcard` (stockage interne).

**Bascule Stockage interne / Clé USB** : bouton en haut à gauche, « Stockage interne » ramène à `/sdcard`, « Clé USB » entre dans le stockage externe branché sur l'appareil
(détection auto de `/storage/XXXX-XXXX`, `/mnt/media_rw/…`, `/mnt/usbhost*`, `/mnt/udisk*`).
Sans clé USB, le bouton est grisé ; une fois branchée, un « Actualiser » suffit à la voir. Le texte à côté du bouton donne l'espace libre / total de la partition courante.
Plusieurs clés à la fois : saisissez le chemin complet dans le champ du haut pour accéder aux autres.

| Action | Détail |
| --- | --- |
| Champ de chemin | Un chemin d'appareil, Entrée, par exemple `/sdcard/Download`, `/storage/emulated/0/DCIM` |
| Dossier parent / Actualiser | Navigation de base |
| Téléchargements / Racine / Données d'applis | Accès rapides |
| Double-clic sur un dossier | Y entrer |
| Double-clic sur un fichier | Le télécharger sur l'ordinateur |
| Télécharger sur l'ordinateur | Multi-sélection, un dossier descend en entier, le dossier d'arrivée s'ouvre à la fin |
| Envoyer ici | Fichiers de l'ordinateur vers le dossier courant, multi-sélection, écrasement à nom égal |
| Nouveau dossier / Renommer / Supprimer | Tout s'exécute sur l'appareil, la suppression demande confirmation |
| Copier le chemin | Le chemin complet de l'appareil part dans le presse-papiers de l'ordinateur |

Raccourcis : Entrée ouvre · Backspace remonte · F5 actualise · Del supprime.

Les dossiers système (comme `/data`) n'ont en général pas les droits et répondent `Permission denied`.
Un gros fichier en Wi-Fi peut prendre des minutes, l'interface ne bloque pas pendant ce temps.

---

## Nettoyer les fichiers inutiles

À gauche, « Nettoyer les fichiers inutiles » : le scan démarre à l'ouverture, tri par taille décroissante, cochez puis « Nettoyer la sélection », rescanné automatiquement après.

| Catégorie | Ce qui est scanné | Coché par défaut |
| --- | --- | --- |
| Cache des applis | `/sdcard/Android/data/*/cache`, `*/files/cache` | Oui |
| Vignettes | `.thumbnails` | Oui |
| Fichiers temporaires | `*.tmp` `*.temp` `*.log` `*.bak`, les `.part` laissés par un téléchargement interrompu | Oui |
| Corbeille | `.trash`, `recyclebin`, etc. | Oui |
| Paquets oubliés | Les `.apk` de la racine et du dossier de téléchargement | **Non** |
| Dossier temporaire ADB | `/data/local/tmp` | Oui |

Cache, vignettes, fichiers temporaires et corbeille se reconstruisent seuls, d'où la coche par défaut ; **les paquets ne sont pas cochés**, pour ne pas effacer celui que vous gardez.

« Tout sélectionner / Tout désélectionner / Éléments sûrs uniquement » en un clic ; dans la liste, la case à gauche bascule un élément, la barre d'espace aussi sur la ligne sélectionnée.
« Ouvrir le dossier » saute au gestionnaire de fichiers et s'y place : regardez avant de décider.

Le nettoyage fait un `rm -rf` direct, sans corbeille et sans retour. « Nettoyer la sélection » demande confirmation et liste les chemins et la taille totale.

> Sans root, seuls le stockage externe (`/sdcard`) et `/data/local/tmp` sont nettoyables.
> Le cache privé des applis (`/data/data/...`) demande root et reste hors du scan.

---

## Langue

Le bouton en haut à droite de la barre de titre, choisissez : 简体中文 / English / Français / Italiano / Deutsch / Español / 繁體中文.
L'interface bascule d'un coup, sans redémarrage ; l'état de connexion et ce que vous avez saisi restent.

Sans choix explicite, la langue système décide : `zh` → 简体中文, `zh-TW` / `zh-HK` → 繁體中文, les autres langues prennent la leur, et l'anglais sert de repli.
Un choix explicite est retenu, écrit dans `lang=` de `config.ini`, et changer la langue du système ne le remet pas en cause.

Les noms d'applis, l'installeur, le désinstalleur et le lien vers la doc dans le menu Démarrer suivent.

---

## Fichier de configuration

`%APPDATA%\AirLinkADB\config.ini`, écrit à la fermeture, modifiable directement au Bloc-notes.

```ini
lastIp=192.168.1.89            # IP du dernier appareil connecté
lastPort=5555                  # port utilisé la dernière fois
autoTap=1                      # 1 = la page de copie clique « Copier dans le presse-papiers »
lastSerial=192.168.1.89:5555   # numéro de série du dernier appareil, pour la reconnexion auto
lang=zh                        # zh / en / fr / it / de / es / zh-tw
```

Le journal est `airlink.log`, dans le même dossier. En cas de souci, l'envoyer va plus vite que tout.

---

## Questions fréquentes

**Ça ne se connecte pas**
Vérifiez d'abord que l'ordinateur et l'appareil sont sur le même Wi-Fi. Avec l'**isolation AP** ou un réseau invité activé sur le routeur, les appareils ne se voient pas : il faut couper l'isolation dans le routeur.
Regardez ensuite si « Autoriser le débogage USB » n'a pas été refusé sur l'appareil.

**L'appareil affiche « non autorisé »**
Regardez l'écran de l'appareil, « Autoriser », et cochez « Toujours autoriser ».

**La page de copie ne s'ouvre pas**
L'appareil doit être déverrouillé et avoir un navigateur système. Beaucoup de boîtiers TV n'en ont pas : « Partager vers une appli » ou « Enregistrer en fichier ».

**Port occupé / connecté mais rien ne répond**
Fermez le programme et relancez. Le service ADB utilise toujours le port `16037`, sans se battre avec les autres outils adb ; qu'un autre outil tienne 5037 ne gêne pas.

**Le « code d'appairage du débogage sans fil » d'Android 11 et plus**
Inutile. Cet outil passe par l'amorçage USB pour activer `tcpip 5555`, sans code d'appairage.

**Le contrôle de l'écran reste à 1 fps**
ffmpeg introuvable. Installez-le dans le dossier du programme ou dans le PATH, relancez, et le mode haute fréquence prend.

**L'antivirus crie au virus**
Faux positif très probablement. L'exe est compilé à la volée avec le compilateur du système, il lance des sous-processus pour appeler adb, il parle au réseau local : la combinaison se fait mal voir.
La liste blanche est le plus simple ; sinon, compilez votre copie depuis les sources ci-dessous et comparez les hashes.

---

## Désinstallation

Deux façons, même résultat :

- Dans Windows « Paramètres → Applications → Applications installées », trouvez « AirLink ADB · Assistant ADB sans fil » et cliquez Désinstaller
- Ou lancez le désinstalleur du dossier d'installation (système chinois : `卸载 AirLink ADB.exe`, anglais : `Uninstall AirLink ADB.exe`)

Sont supprimés : les fichiers du programme, les raccourcis bureau et menu Démarrer, l'entrée de désinstallation du registre.
La config et les journaux de `%APPDATA%\AirLinkADB` sont **conservés** par défaut ; cochez « Supprimer aussi la configuration et les journaux » pour tout enlever.

---

## Confidentialité

- Le texte circule seulement entre votre ordinateur et l'appareil par le canal inverse d'ADB, **rien ne part dans le cloud**
- La boutique ne contacte que F-Droid et les adresses GitHub officielles ; les APK téléchargés vont dans `AirLinkApps`, le dossier temporaire du système, et se suppriment à la main après
- Pas de statistiques, pas de compte, pas de télémétrie
- Config et journaux restent en local dans `%APPDATA%\AirLinkADB`, supprimables à tout moment
- Aucune lecture des données internes des applis, rien n'est collecté sur l'appareil

---

## Compiler depuis les sources

Il faut Windows 7 SP1 ou plus + .NET Framework 4.8 (fourni avec Windows 10/11), et seulement `csc.exe`. Pas de MSBuild, pas de dépendance NuGet.

```powershell
# compile le programme principal → dist\AirLink ADB.exe
powershell -ExecutionPolicy Bypass -File .\build.ps1 -OutDir .\dist

# compile l'installeur → dist\AirLink ADB 安装程序.exe
powershell -ExecutionPolicy Bypass -File .\installer\build-setup.ps1 -Output "AirLink ADB 安装程序.exe" -OutDir .\dist
```

Quatre pièges quand vous touchez au code :

- `Strings.g.cs` et `AppNames.g.cs` doivent être enregistrés en **UTF-8 avec BOM**, sinon le compilateur lit le chinois en charabia ; les autres sources restent sans BOM
- Les libellés suivent la règle « le chinois d'origine est la clé » : `L.T("中文")`, la table de traduction se cherche par le chinois. Ajouter un libellé = modifier le chinois + ajouter 6 traductions, la marche à suivre est dans [i18n/README.md](i18n/README.md)
- Ne mettez pas de `L.T(...)` dans un `const`, une regex, une comparaison `==` / `IndexOf`, une étiquette `case` ou une chaîne verbatim
- Les sources sont en syntaxe C# 5 : pas de `?.`, de `$""` ni de tuples

---

## Version et vérification

Version courante **v1.0**. Le fichier téléchargé se vérifie par son hash :

```powershell
Get-FileHash "AirLink ADB 安装程序.exe" -Algorithm SHA256
```

**Avertissement** : tout passe par les interfaces publiques d'ADB. Un changement de ROM constructeur ou une grosse mise à jour d'Android peut casser une fonction ; la version suivra.
Projet pour usage personnel uniquement. Respectez les conditions de votre région et du fabricant de l'appareil.
