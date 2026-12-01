AirLink ADB · Assistant ADB sans fil v1.0
================================

Un outil ADB sans fil pour Windows, exécuté localement : connectez un appareil Android, envoyez du texte depuis l'ordinateur vers le presse-papiers de l'appareil, avec en complément le contrôle de l'écran, la ligne de commande ADB, l'envoi de fichiers, l'installation d'APK, le téléchargement et l'installation en un clic depuis la boutique d'applis, la gestion des fichiers de l'appareil et le nettoyage des fichiers inutiles.

【Installer sur un autre ordinateur】
Méthode 1 (version avec installateur, recommandée) : copiez « AirLink ADB 安装程序.exe » sur l'ordinateur cible, puis double-cliquez dessus.
1. L'emplacement d'installation par défaut est %LOCALAPPDATA%\Programs\AirLink ADB ; vous pouvez cliquer sur « Parcourir… » pour choisir un autre dossier (par exemple D:\Tools\AirLink ADB).
2. Facultatif : créer un raccourci sur le Bureau, créer un raccourci dans le menu Démarrer, lancer l'application immédiatement après l'installation (toutes ces cases sont cochées par défaut).
3. Cliquez sur « Démarrer l'installation » ; une fois la barre de progression terminée, « Installation terminée » s'affiche ; cliquez sur « Terminé » pour fermer la fenêtre.
4. Le programme d'installation intègre déjà adb : inutile d'installer ADB, le SDK ou le runtime .NET séparément (Windows 10/11 fournit .NET 4.8 ; Windows 7 SP1 nécessite l'installation de .NET 4.8).
5. L'installation ne nécessite pas de droits administrateur et n'écrit ni dans Program Files ni dans les répertoires système ; si le programme est en cours d'exécution, le programme d'installation le ferme automatiquement avant la mise à jour.
6. Désinstallation : dans « Paramètres → Applications → Applications installées », trouvez « AirLink ADB · Assistant ADB sans fil » et cliquez sur « Désinstaller », ou exécutez « Désinstaller AirLink ADB.exe » dans le répertoire d'installation.
    La désinstallation supprime les fichiers du programme, les raccourcis du Bureau et du menu Démarrer ainsi que les informations de désinstallation dans le registre ; la configuration et les journaux (%APPDATA%\AirLinkADB) sont conservés par défaut ; cochez « Supprimer aussi les réglages et journaux » pour les supprimer aussi.
Méthode 2 (version portable) : décompressez « AirLink ADB 便携版.zip » pour obtenir le dossier AirLink ADB, puis double-cliquez sur AirLink ADB.exe à l'intérieur pour lancer directement l'application ; elle n'écrit rien dans le registre, ne crée aucun raccourci et peut être emportée sur une clé USB.

【Langue de l'interface / Language】
En haut à droite de la barre de titre se trouve un bouton de langue (il affiche la langue actuelle, par exemple « 简体中文 » ou « English ») ; cliquez dessus pour choisir :
  简体中文 / English / Français / Italiano / Deutsch / Español / 繁體中文
Une fois la langue choisie, toute l'interface bascule immédiatement, sans redémarrage ; le choix est enregistré dans la valeur lang= de config.ini et sera conservé à la prochaine ouverture.
Au premier lancement, la langue suit par défaut celle de Windows (zh → 简体中文, zh-TW/zh-HK → 繁體中文, les autres → la langue correspondante, les langues système non prises en charge revenant à English).
Le nom de l'application (par exemple bin.mt.plus → MT管理器 / MT Manager), l'interface du programme d'installation et celle du programme de désinstallation changent également de langue.
Si vous souhaitez seulement changer temporairement de langue, sans impact sur le prochain démarrage, vous pouvez revenir à la langue initiale après votre modification.
【Lancement】
Double-cliquez sur AirLink ADB.exe. Aucune installation n'est nécessaire ; le dossier entier peut être copié à n'importe quel emplacement.
adb 29.0.5 est intégré ; au premier lancement, un service ADB indépendant démarre sur le port 16037 de la machine locale, sans interférer avec les autres outils adb.

【Première connexion (amorçage USB recommandé)】
1. Téléphone/boîtier : dans Paramètres → À propos, appuyez plusieurs fois sur le numéro de version pour activer les options de développement, puis activez « Débogage USB ».
2. Reliez l'ordinateur et l'appareil avec un câble de données ; lorsque l'appareil affiche « Autoriser le débogage USB ? », appuyez sur « Autoriser ».
3. Ouvrez AirLink, puis cliquez sur « Activer le sans-fil en un clic via USB ».
4. Une fois « Débogage sans fil activé » affiché, débranchez le câble de données ; l'appareil conserve la connexion sans fil.
    Si l'IP ne peut pas être lue automatiquement, vous pouvez saisir manuellement l'IP de l'appareil (Paramètres → WLAN → Réseau actuel) et le port 5555, puis cliquer sur « Connecter ».

【Connexion sans fil (débogage sans fil 5555 déjà activé)】
Dans la page « Connecter l'appareil », saisissez l'IP et le port 5555, puis cliquez sur « Connecter ».

【Envoyer du texte】
1. Cliquez sur « Transfert de texte » à gauche.
2. Collez ou saisissez le texte (prise en charge du chinois, des emoji et des textes longs).
3. Cliquez sur « Copier dans le presse-papiers de l'appareil ».
    L'outil ouvre une page de copie locale sur l'appareil via adb reverse, puis clique automatiquement sur « Copier dans le presse-papiers ».
    Si le navigateur de l'appareil n'effectue pas le clic automatique, appuyez manuellement sur le bouton de la page.
4. Vous pouvez ensuite appuyer longuement dans n'importe quel champ de saisie de l'appareil pour coller le texte.

【Autres fonctions】
- Contrôle de l'écran : dans la page « Infos appareil », cliquez sur « Contrôle de l'écran » pour ouvrir une fenêtre indépendante affichant l'écran de l'appareil en temps réel ; un clic sur l'image = appui bref, maintenir et faire glisser = balayage ; des boutons Retour/Accueil/Menu/Volume sont également disponibles, avec prise en charge de la pause, de la sauvegarde de l'image courante et du plein écran (F11 / Esc). Désactivez « Contrôle : activé » pour passer en mode affichage seul et éviter les appuis accidentels.
  Le mode haute fréquence privilégie le flux vidéo H.264 (960×540, généralement environ 5–10 fps selon l'appareil et le réseau local) et nécessite ffmpeg ; le programme recherche automatiquement ffmpeg dans le même répertoire, dans le PATH ou dans la version fournie avec Bilibili. S'il ne le trouve pas, il revient automatiquement au mode capture d'écran (environ 0.5–1 fps).
- Ligne de commande ADB : dans la page « Ligne de commande / Envoi » à gauche, saisissez une commande Shell pour l'appareil (par exemple `getprop ro.product.model`, `pm list packages`), puis appuyez sur Entrée ou cliquez sur « Exécuter » ; la sortie s'affiche en dessous et peut être copiée ou effacée. Inutile de saisir le préfixe `adb shell` : l'outil le supprime automatiquement.
- Envoi de fichiers : sur la même page, cliquez sur « Choisir un fichier », confirmez le chemin sur l'appareil (par défaut `/sdcard/Download/AirLink/`), puis cliquez sur « Envoyer vers l'appareil » ; tous les types de fichiers sont acceptés ; les fichiers volumineux peuvent prendre plusieurs minutes.
- Installer une appli : dans la page « Installer une appli » à gauche, cliquez sur « Choisir un APK », sélectionnez le fichier `.apk` sur l'ordinateur, puis cliquez sur « Installer sur l'appareil ». Une installation de remplacement conserve les données de l'appli ; après une installation réussie, la liste des applis est actualisée automatiquement.
- Liste des applis de l'appareil : la même page liste par défaut les applis tierces ; activez « Inclure les applis système » pour lister toutes les applis ; le filtrage par nom d'appli ou nom de package est pris en charge. La liste affiche les noms d'applis tout en conservant le nom de package et le type ; une table de correspondance des noms d'applis courants est intégrée et, pour les applis inconnues, un nom lisible est généré à défaut. Après sélection, « Ouvrir la sélection » est disponible ; pour les applis tierces, « Désinstaller la sélection » l'est également (une confirmation est demandée, la désinstallation est irréversible). Aucune donnée interne des applis n'est lue.
- Actions sur les applis (disponibles après sélection d'une appli) :
  « Vider le cache » supprime le cache externe de l'appli dans `/sdcard/Android/data/<pkg>/cache`, `files/cache` et `files/tmp`, puis indique l'espace libéré (le cache privé interne à l'appli nécessite root ; ADB standard ne peut pas le supprimer).
  « Effacer les données » équivaut à `pm clear` : l'appli est réinitialisée à l'état juste après l'installation ; l'état de connexion, les paramètres et le cache sont tous effacés, sans restauration possible ; une fenêtre de confirmation s'affiche donc ; les applis système ne l'autorisent généralement pas.
  « Forcer l'arrêt » équivaut à `am force-stop` : le processus de l'appli est arrêté directement, ce qui est utile en cas de blocage ou avant un nettoyage.
  « Exporter l'APK » récupère le package d'installation actuel de l'appli vers l'ordinateur et l'enregistre sous le nom « <nom de l'appli>.apk » ; en cas de doublon, un numéro est ajouté automatiquement ; une fois l'export réussi, le fichier est automatiquement sélectionné dans l'Explorateur de fichiers. L'export des applis dont le package est volumineux (plusieurs centaines de Mo) peut être plus lent.
- Boutique d'applis : la page « Boutique d'applis » à gauche contient une liste d'applis courantes (VLC, Kodi, Termux, F-Droid, NewPipe, Aurora Store, LocalSend, Neo Backup, AntennaPod, Port Authority, SmartTube, Jellyfin TV, mpv-android). Sélectionnez une ligne et cliquez sur « Télécharger et installer » ; l'outil interroge automatiquement la source officielle F-Droid ou les GitHub Releases du projet pour trouver la dernière version, choisit le package correspondant à l'architecture de l'appareil (arm64-v8a / armeabi-v7a), le télécharge dans un répertoire temporaire local, puis l'installe sur l'appareil via ADB ; une fois l'installation terminée, l'outil tente automatiquement de l'ouvrir et actualise la liste des applis.
  Le téléchargement et l'installation s'effectuent entièrement en arrière-plan ; l'état s'affiche en haut à droite de la carte (pourcentage de téléchargement → installation en cours → installé). Les packages sont obtenus uniquement depuis F-Droid et les adresses officielles GitHub, jamais via des sites de téléchargement tiers ; les packages déjà téléchargés sont réutilisés depuis le cache et ne sont pas retéléchargés.
  Le bouton « Site officiel » ouvre la page officielle de l'appli dans le navigateur ; un double-clic sur une ligne de la liste équivaut à « Télécharger et installer ».
- Gestionnaire de fichiers : la page « Gestionnaire de fichiers » à gauche permet de parcourir directement le système de fichiers de l'appareil ; `/sdcard` (stockage interne) est ouvert par défaut.
  Le bouton de bascule « Stockage interne / Clé USB » en haut à gauche permet de passer d'un stockage à l'autre : cliquez sur « Stockage interne » pour revenir à `/sdcard`, cliquez sur « Clé USB » pour accéder au stockage externe inséré dans l'appareil (clé USB ou carte SD ; les points de montage courants tels que `/storage/XXXX-XXXX`, `/mnt/media_rw/…`, `/mnt/usbhost*`, `/mnt/udisk*` sont détectés automatiquement).
  Lorsqu'aucune clé USB n'est insérée, cette option est grisée et un clic affiche « Aucune clé USB détectée » ; après insertion, cliquez une fois sur « Actualiser » pour relancer le scan ; le texte à côté du bouton de bascule indique l'espace libre et la capacité totale de la partition actuelle.
  Le bouton de bascule ne suit que le premier stockage externe détecté ; si plusieurs clés USB sont branchées en même temps, vous pouvez saisir directement le chemin complet dans le champ de chemin en haut (par exemple `/storage/1A2B-3C4D`) pour accéder aux autres.
  En haut, le champ de chemin permet de saisir directement n'importe quel chemin de l'appareil (par exemple `/sdcard/Download`, `/storage/emulated/0/DCIM`) puis d'appuyer sur Entrée ; les boutons « Niveau supérieur » et « Actualiser », ainsi que les raccourcis « Téléchargements / Répertoire racine / Données d'application » sont également disponibles.
  La liste affiche le nom, la taille, la date de modification et les permissions ; les dossiers apparaissent en premier ; un double-clic sur un dossier permet d'y entrer et un double-clic sur un fichier le télécharge sur l'ordinateur (vous pouvez aussi utiliser « Ouvrir la sélection »).
  « Télécharger sur l'ordinateur » permet de choisir l'emplacement d'enregistrement, puis récupère la sélection (sélection multiple possible ; les dossiers sont téléchargés intégralement de manière récursive) sur la machine locale et ouvre automatiquement le dossier concerné à la fin.
  « Envoyer ici » envoie des fichiers de l'ordinateur vers le répertoire actuel ; la sélection de plusieurs fichiers à la fois est prise en charge ; les fichiers de même nom sont écrasés.
  « Nouveau dossier », « Renommer » et « Supprimer » s'exécutent sur l'appareil (la suppression demande une confirmation et est irréversible) ; « Copier le chemin » copie le chemin complet de l'appareil dans le presse-papiers de l'ordinateur.
  Raccourcis : Entrée ouvrir · Backspace niveau supérieur · F5 actualiser · Del supprimer.
  Les répertoires système (par exemple `/data`) sont généralement inaccessibles et affichent directement « Permission denied » ; le transfert de fichiers volumineux par Wi-Fi peut prendre plusieurs minutes, mais l'interface ne se bloque pas pendant l'opération.
- Nettoyer les fichiers inutiles : à l'ouverture de la page « Nettoyer les fichiers inutiles » à gauche, un scan automatique des fichiers inutiles de l'appareil est lancé ; ils sont listés du plus volumineux au plus petit ; cochez-les, puis cliquez sur « Nettoyer la sélection » pour les supprimer par lot ; un nouveau scan est lancé automatiquement après la suppression.
  Portée du scan : caches d'applis (`/sdcard/Android/data/*/cache`, `*/files/cache`), vignettes (`.thumbnails`), fichiers temporaires (`*.tmp` `*.temp` `*.log` `*.bak`, résidus `.part` de téléchargements interrompus dans le répertoire de téléchargement), corbeilles (`.trash`, `recyclebin`, etc.), packages d'installation résiduels (`.apk` à la racine et dans le répertoire de téléchargement), répertoire temporaire ADB (`/data/local/tmp`).
  Les caches, vignettes, fichiers temporaires et corbeilles sont cochés par défaut (ils sont recréés automatiquement après suppression) ; « Packages d'installation » n'est pas coché par défaut ; cochez-le après vérification afin d'éviter de supprimer des fichiers d'installation dont vous avez encore besoin.
  « Tout sélectionner / Tout désélectionner / Sélectionner uniquement les éléments sûrs » permet d'ajuster la sélection en un clic ; dans la liste, cliquez sur la case à cocher la plus à gauche pour basculer un élément ; la barre d'espace permet également de basculer la ligne sélectionnée.
  « Ouvrir le répertoire » ouvre la page Gestionnaire de fichiers et se positionne sur le répertoire de l'élément, ce qui vous permet de vérifier avant de décider de le supprimer.
  Le nettoyage exécute directement `rm -rf` ; aucun envoi vers la corbeille, aucune récupération possible ; un clic sur « Nettoyer la sélection » demande une confirmation (liste des chemins à supprimer et taille totale).
  Remarque : sans root, seuls le stockage externe (`/sdcard`) et `/data/local/tmp` peuvent être nettoyés ; le cache privé interne aux applis (`/data/data/...`) nécessite root et ne fait pas partie de la portée du scan.
- Partager vers une appli : ouvre le panneau de partage d'Android (pour les textes très longs, utilisez le presse-papiers ou enregistrez le texte dans un fichier).
- Enregistrer dans un fichier : enregistre dans /sdcard/Download/AirLink/ sur l'appareil.
- Ouvrir uniquement la page web : ouvre seulement la page de copie, sans clic automatique.
- Infos appareil : affiche le modèle, la version d'Android, la résolution, le niveau de batterie, le stockage et l'IP.
- Capturer l'écran sur le Bureau : enregistre dans le dossier « Capture d'écran AirLink » du Bureau.
- Copier les infos appareil : copie dans le presse-papiers de l'ordinateur.

【Questions fréquentes】
- Appareil non autorisé : regardez l'écran de l'appareil, appuyez sur « Autoriser », puis cochez « Toujours autoriser ».
- Échec de connexion : vérifiez que l'ordinateur et l'appareil sont sur le même réseau Wi-Fi ; si l'isolation AP est activée sur le routeur, les appareils ne peuvent pas communiquer entre eux.
- La page de copie ne s'ouvre pas : vérifiez que l'appareil est déverrouillé et dispose d'un navigateur système (certains boîtiers TV n'en ont pas ; utilisez le partage ou l'enregistrement dans un fichier).
- Port occupé / réinitialisation nécessaire : fermez puis rouvrez AirLink ; le port du service ADB est fixé à 16037.
- « Code d'appairage du débogage sans fil » d'Android 11+ : cet outil utilise l'amorçage USB pour activer le débogage sans fil 5555 ; aucun code d'appairage n'est nécessaire.

【Données et confidentialité】
Tous les textes sont transmis uniquement entre la machine locale et l'appareil via le canal inverse ADB ; ils ne sont pas envoyés vers le cloud.
La boutique d'applis télécharge les packages uniquement depuis F-Droid et les adresses officielles GitHub ; les APK téléchargés sont stockés dans le dossier AirLinkApps du répertoire temporaire du système et peuvent être supprimés manuellement après l'installation.
Fichier de configuration : %APPDATA%\AirLinkADB\config.ini
Journal d'exécution : %APPDATA%\AirLinkADB\airlink.log

【Structure des fichiers】
AirLink ADB.exe   Programme principal (7 langues d'interface)
AirLink ADB 安装程序.exe  Programme d'installation (inclut tous les fichiers ; installation possible sur un autre ordinateur)
AirLink ADB 便携版.zip    Package portable (décompression et utilisation immédiates, sans écriture dans le registre)
adb\              Outils ADB intégrés
ffmpeg.exe        Facultatif : placez-le dans le répertoire du programme pour activer le contrôle d'écran à haute fréquence
预览.png           Aperçu de l'interface
屏幕控制预览.png    Aperçu de la fonction de contrôle d'écran
安装应用预览.png    Aperçu de la fonction d'installation d'applis
应用市场预览.png    Aperçu de la fonction Boutique d'applis
文件管理预览.png    Aperçu de la fonction Gestionnaire de fichiers
清理无用文件预览.png Aperçu de la fonction Nettoyer les fichiers inutiles
命令行上传预览.png  Aperçu des fonctions Ligne de commande / Envoi
README.English.txt / README.French.txt / README.Italian.txt / README.German.txt / README.Spanish.txt / README.TraditionalChinese.txt   manuels dans les autres langues
使用说明.txt       Ce fichier
