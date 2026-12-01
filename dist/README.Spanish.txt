AirLink ADB · Asistente ADB inalámbrico v1.0
================================

Herramienta ADB inalámbrica para Windows que se ejecuta en local: conecta con dispositivos Android, envía texto del ordenador al portapapeles del dispositivo y admite control de pantalla, línea de comandos ADB, subida de archivos, instalación de APK, descarga e instalación con un clic desde la tienda de apps, gestión de archivos del dispositivo y limpieza de archivos innecesarios.

【Instalar en otro ordenador】
Opción 1 (versión de instalación, recomendada): copia «AirLink ADB 安装程序.exe» al ordenador de destino y haz doble clic para ejecutarlo.
1. La ubicación de instalación predeterminada es %LOCALAPPDATA%\Programs\AirLink ADB; puedes pulsar «Examinar…» para cambiarla a otra (por ejemplo, D:\Tools\AirLink ADB).
2. Opcional: crear un acceso directo en el escritorio, crear un acceso directo en el menú Inicio y ejecutar la aplicación al terminar la instalación (todas marcadas por defecto).
3. Pulsa «Instalar»; cuando la barra de progreso termine y muestre «Listo», pulsa «Cerrar» para cerrar la ventana.
4. El paquete de instalación ya incluye adb, así que no hace falta instalar ADB, SDK ni el entorno de ejecución de .NET por separado (Windows 10/11 incluye .NET 4.8; en Windows 7 SP1 hay que instalar .NET 4.8).
5. La instalación no requiere permisos de administrador y no escribe en Program Files ni en los directorios del sistema; si el programa está en ejecución, el instalador lo cierra automáticamente antes de actualizar.
6. Desinstalar: busca «AirLink ADB · Asistente ADB inalámbrico» en «Configuración → Aplicaciones → Aplicaciones instaladas» y pulsa «Desinstalar», o ejecuta «Desinstalar AirLink ADB.exe» desde el directorio de instalación.
   La desinstalación elimina los archivos del programa, los accesos directos del escritorio y del menú Inicio y la información de desinstalación del registro; la configuración y los registros (%APPDATA%\AirLinkADB) se conservan por defecto, y solo se borran si marcas «Eliminar también la configuración y los registros».
Opción 2 (versión portátil): descomprime «AirLink ADB 便携版.zip»; obtendrás la carpeta AirLink ADB, haz doble clic en AirLink ADB.exe dentro de ella y se ejecuta directamente, sin escribir en el registro ni crear accesos directos; puedes llevarla en un USB.

【Idioma de la interfaz / Language】
En la esquina superior derecha de la barra de título hay un botón de idioma (muestra el idioma actual, por ejemplo «简体中文» o «English»); al pulsarlo puedes elegir:
  简体中文 / English / Français / Italiano / Deutsch / Español / 繁體中文
Al elegir uno, la interfaz cambia por completo al instante, sin reiniciar; la elección se guarda en lang= de config.ini y se mantiene la próxima vez que abras la aplicación.
La primera vez se sigue el idioma del sistema Windows (zh → 简体中文, zh-TW/zh-HK → 繁體中文, otros → el idioma correspondiente; los idiomas del sistema no incluidos vuelven a English).
Los nombres de las aplicaciones (por ejemplo, bin.mt.plus → MT管理器 / MT Manager) y la interfaz del instalador y del desinstalador también cambian de idioma.
Si solo quieres cambiarlo temporalmente, sin que afecte al próximo arranque, puedes cambiarlo y volver a dejarlo como estaba.
【Inicio】
Haz doble clic en AirLink ADB.exe. No requiere instalación; puedes copiar toda la carpeta a cualquier ubicación.
Incluye adb 29.0.5; en el primer arranque inicia un servicio ADB independiente en el puerto 16037 de tu equipo, que no interfiere con otras herramientas adb.

【Primera conexión (se recomienda el arranque por USB)】
1. Móvil / caja de TV: Ajustes → Acerca de → pulsa varias veces sobre el número de compilación para activar las opciones de desarrollador; después activa «Depuración USB».
2. Conecta el dispositivo al ordenador con un cable de datos; cuando el dispositivo muestre «¿Permitir depuración USB?», pulsa Permitir.
3. Abre AirLink y pulsa «Activar inalámbrico con un clic (USB)».
4. Cuando veas «Depuración inalámbrica activada», desconecta el cable de datos y el dispositivo mantendrá la conexión inalámbrica.
   Si no se detecta la IP automáticamente, también puedes introducir a mano la IP del dispositivo (Ajustes → WLAN → red actual) y el puerto 5555, y pulsar Conectar.

【Conexión inalámbrica (con la depuración inalámbrica 5555 ya activada)】
En la página «Conectar dispositivo», introduce la IP y el puerto 5555 y pulsa «Conectar».

【Enviar texto】
1. En el panel izquierdo, pulsa «Transferencia de texto».
2. Pega o escribe el texto (admite chino, emoji y textos largos).
3. Pulsa «Copiar al portapapeles del dispositivo».
   La herramienta abre en el dispositivo una página de copia local mediante adb reverse y pulsa automáticamente «Copiar al portapapeles».
   Si el navegador del dispositivo no pulsa automáticamente, pulsa tú el botón de la página.
4. Después ya puedes mantener pulsado cualquier campo de texto del dispositivo para pegar.

【Otras funciones】
- Control de pantalla: en la página «Información del dispositivo», pulsa «Control de pantalla» para abrir una ventana independiente y ver la pantalla del dispositivo en tiempo real; un clic en la imagen = toque, mantener pulsado y arrastrar = deslizamiento; también hay botones de atrás / inicio / menú / volumen, y admite pausa, guardar la imagen actual y pantalla completa (F11 / Esc). Desactiva «Control: activado» para solo ver la pantalla y evitar toques accidentales.
  El modo de alta velocidad de fotogramas usa preferentemente el flujo de vídeo H.264 (960×540, normalmente unos 5–10 fps, según el dispositivo y la red local) y necesita ffmpeg; el programa busca ffmpeg automáticamente en su propia carpeta, en PATH o en el que incluye Bilibili. Si no encuentra ffmpeg, vuelve automáticamente al modo de captura de pantalla (unos 0.5–1 fps).
- Línea de comandos ADB: en la página «Línea de comandos / Subir» del panel izquierdo, escribe un comando Shell del dispositivo (por ejemplo, `getprop ro.product.model`, `pm list packages`) y pulsa Intro o «Ejecutar»; la salida aparece debajo y puedes copiarla o borrarla. No hace falta escribir el prefijo `adb shell`; la herramienta lo quita automáticamente.
- Subir archivos: en la misma página, pulsa «Seleccionar archivo», confirma la ruta del dispositivo (por defecto `/sdcard/Download/AirLink/`) y pulsa «Subir al dispositivo»; admite cualquier tipo de archivo, y los archivos grandes pueden tardar varios minutos.
- Instalar aplicación: en la página «Instalar aplicación» del panel izquierdo, pulsa «Seleccionar APK», elige el archivo `.apk` del ordenador y pulsa «Instalar en el dispositivo». La instalación de reemplazo conserva los datos de la aplicación; al terminar correctamente se actualiza automáticamente la lista de aplicaciones.
- Lista de aplicaciones del dispositivo: la misma página muestra por defecto las aplicaciones de terceros; activa «Incluir aplicaciones del sistema» para mostrar todas, y puedes filtrar por nombre de aplicación o por nombre de paquete. La lista muestra el nombre de la aplicación y conserva el paquete y el tipo; incluye una asignación integrada de nombres de aplicaciones habituales, y las aplicaciones desconocidas reciben un nombre legible como respaldo. Al seleccionar una, puedes «Abrir la seleccionada» y, si es de terceros, «Desinstalar la seleccionada» (pide una segunda confirmación; la desinstalación no se puede deshacer). No se leen los datos internos de las aplicaciones.
- Acciones sobre la aplicación (disponibles tras seleccionar una):
  «Borrar caché» elimina la caché externa de la aplicación en `/sdcard/Android/data/<pkg>/cache`, `files/cache` y `files/tmp`, e informa al terminar de cuánto espacio se ha liberado (la caché privada interna de la aplicación requiere root y el ADB normal no puede borrarla).
  «Borrar datos» equivale a `pm clear`: restablece la aplicación al estado recién instalada y borra por completo el estado de sesión, los ajustes y la caché; no se puede deshacer, así que aparece una ventana de segunda confirmación; las aplicaciones del sistema normalmente no lo permiten.
  «Forzar detención» equivale a `am force-stop`: finaliza directamente el proceso de la aplicación, útil si se ha bloqueado o para detenerla antes de limpiar.
  «Exportar APK» trae al ordenador el paquete de instalación actual de la aplicación y lo guarda como «nombre de la aplicación.apk», añadiendo un número si el nombre ya existe; al terminar correctamente se abre el Explorador de archivos con el archivo seleccionado. Las aplicaciones con paquetes grandes (cientos de MB) tardan más en exportarse.
- Tienda de apps: la página «Tienda de apps» del panel izquierdo incluye una lista de aplicaciones habituales (VLC, Kodi, Termux, F-Droid, NewPipe, Aurora Store, LocalSend, Neo Backup, AntennaPod, Port Authority, SmartTube, Jellyfin TV, mpv-android). Selecciona una fila y pulsa «Descargar e instalar»: la herramienta consulta la última versión en la fuente oficial de F-Droid o en los GitHub Releases del proyecto, elige el paquete según la arquitectura del dispositivo (arm64-v8a / armeabi-v7a), lo descarga en un directorio temporal local y lo instala en el dispositivo mediante ADB; al terminar intenta abrirlo y actualiza la lista de aplicaciones.
  La descarga y la instalación se ejecutan en segundo plano; el estado se muestra en la esquina superior derecha de la tarjeta (porcentaje de descarga → instalando → instalada). Los paquetes se obtienen solo de las direcciones oficiales de F-Droid y GitHub, nunca de sitios de descarga de terceros; los paquetes ya descargados se reutilizan desde la caché sin volver a descargarse.
  El botón «Sitio web» abre en el navegador la página oficial de la aplicación; hacer doble clic en una fila equivale a «Descargar e instalar».
- Gestor de archivos: la página «Gestor de archivos» del panel izquierdo permite explorar directamente el sistema de archivos del dispositivo; se abre en `/sdcard` (almacenamiento interno).
  El botón de alternancia «Almacenamiento interno / USB» de la esquina superior izquierda sirve para saltar entre los dos almacenamientos: «Almacenamiento interno» vuelve a `/sdcard` y «USB» entra en el almacenamiento externo conectado al dispositivo (USB o tarjeta SD; se detectan automáticamente puntos de montaje habituales como `/storage/XXXX-XXXX`, `/mnt/media_rw/…`, `/mnt/usbhost*` y `/mnt/udisk*`).
  Si no hay ningún USB conectado, esta opción está atenuada y, al pulsarla, avisa «No se ha detectado ningún USB»; cuando conectes el USB, pulsa una vez «Actualizar» para volver a escanear y se detectará; el texto junto al botón de alternancia muestra el espacio libre y la capacidad total de la partición actual.
  El botón de alternancia solo sigue el primer almacenamiento externo detectado; si hay varios USB conectados a la vez, puedes escribir la ruta completa en el campo de ruta superior (por ejemplo, `/storage/1A2B-3C4D`) para acceder a los demás.
  En el campo de ruta superior puedes escribir cualquier ruta del dispositivo (por ejemplo, `/sdcard/Download`, `/storage/emulated/0/DCIM`) y pulsar Intro; también están los botones «Subir un nivel» y «Actualizar», y los accesos rápidos «Descargas / Raíz / Datos de aplicaciones».
  La lista muestra nombre, tamaño, fecha de modificación y permisos, con las carpetas primero; haz doble clic en una carpeta para entrar y en un archivo para descargarlo al ordenador (también puedes usar «Abrir la seleccionada»).
  «Descargar al ordenador» te pide la ubicación de guardado y trae al equipo los elementos seleccionados (puedes seleccionar varios; las carpetas se descargan recursivamente completas); al terminar se abre automáticamente la carpeta.
  «Subir aquí» envía archivos del ordenador al directorio actual y permite seleccionar varios a la vez; los archivos con el mismo nombre se sobrescriben.
  «Nueva carpeta», «Renombrar» y «Eliminar» se ejecutan en el dispositivo (la eliminación pide una segunda confirmación y no se puede deshacer); «Copiar ruta» copia la ruta completa del dispositivo al portapapeles del ordenador.
  Atajos: Intro abrir · Backspace subir un nivel · F5 actualizar · Del eliminar.
  Los directorios del sistema (como `/data`) normalmente no tienen permisos y muestran directamente «Permission denied»; transferir archivos grandes por Wi-Fi puede tardar varios minutos, y la interfaz no se bloquea durante la operación.
- Limpiar archivos innecesarios: al abrir la página «Limpiar archivos innecesarios» del panel izquierdo se escanean automáticamente los archivos innecesarios del dispositivo y se listan de mayor a menor tamaño; marca los que quieras y pulsa «Limpiar seleccionados» para borrarlos en lote; al terminar se vuelve a escanear automáticamente.
  Alcance del escaneo: caché de aplicaciones (`/sdcard/Android/data/*/cache`, `*/files/cache`), miniaturas (`.thumbnails`), archivos temporales (`*.tmp` `*.temp` `*.log` `*.bak`, restos de descargas incompletas `.part` en el directorio de descargas), papelera (`.trash`, `recyclebin`, etc.), paquetes de instalación residuales (`.apk` en la raíz y en el directorio de descargas) y el directorio temporal de ADB (`/data/local/tmp`).
  La caché, las miniaturas, los archivos temporales y la papelera vienen marcados por defecto (se vuelven a crear automáticamente); los «paquetes de instalación» no vienen marcados, para que los confirmes tú y no borres sin querer un instalador que aún necesitas.
  «Seleccionar todo / No seleccionar nada / Solo elementos seguros» permite ajustar la selección con un clic; en la lista, pulsa la casilla de la izquierda para cambiar un elemento, y con una fila seleccionada también puedes usar la barra espaciadora.
  «Abrir el directorio» salta a la página de gestión de archivos y va al directorio del elemento, para que puedas echar un vistazo antes de decidir si lo borras.
  La limpieza ejecuta directamente `rm -rf`: no pasa por la papelera y no se puede deshacer; al pulsar «Limpiar seleccionados» aparece una segunda confirmación (con las rutas que se borrarán y el tamaño total).
  Nota: sin root solo se puede limpiar el almacenamiento externo (`/sdcard`) y `/data/local/tmp`; la caché privada interna de las aplicaciones (`/data/data/...`) requiere root y queda fuera del alcance del escaneo.
- Compartir en una aplicación: abre el panel de compartir del sistema Android (si el texto es muy largo, usa el portapapeles o guarda un archivo).
- Guardar como archivo: se guarda en el dispositivo en /sdcard/Download/AirLink/.
- Solo abrir la página web: abre únicamente la página de copia, sin pulsar automáticamente.
- Información del dispositivo: consulta modelo, versión de Android, resolución, batería, almacenamiento e IP.
- Captura de pantalla al escritorio: se guarda en la carpeta «Captura de pantalla de AirLink» del escritorio.
- Copiar información del dispositivo: se copia al portapapeles del ordenador.

【Preguntas frecuentes】
- Dispositivo no autorizado: mira la pantalla del dispositivo y pulsa «Permitir»; marca «Permitir siempre».
- Error de conexión: comprueba que el ordenador y el dispositivo están en la misma Wi-Fi; si el router tiene activado el aislamiento de AP, los dispositivos no pueden verse entre sí.
- La página de copia no se abre: comprueba que el dispositivo esté desbloqueado y tenga un navegador del sistema (algunas cajas de TV no tienen navegador; puedes usar Compartir o Guardar como archivo).
- Puerto ocupado o necesidad de reiniciar: cierra AirLink y vuelve a abrirlo; el puerto del servicio ADB es fijo, 16037.
- «Código de emparejamiento de la depuración inalámbrica» de Android 11+: esta herramienta usa el modo USB para activar la depuración inalámbrica en 5555 y no necesita código de emparejamiento.

【Datos y privacidad】
Todos los textos se transmiten solo entre tu equipo y el dispositivo por el canal inverso de ADB; nunca se suben a la nube.
La tienda de apps descarga los paquetes solo de las direcciones oficiales de F-Droid y GitHub; los APK descargados se guardan en la carpeta AirLinkApps del directorio temporal del sistema y puedes borrarlos a mano al terminar la instalación.
Archivo de configuración: %APPDATA%\AirLinkADB\config.ini
Registro de ejecución: %APPDATA%\AirLinkADB\airlink.log

【Estructura de archivos】
AirLink ADB.exe           Programa principal (admite 7 idiomas de interfaz)
AirLink ADB 安装程序.exe  Paquete de instalación (incluye todos los archivos; se puede instalar en otro ordenador)
AirLink ADB 便携版.zip    Paquete portátil (se usa al descomprimir, no escribe en el registro)
adb\                      Herramientas ADB integradas
ffmpeg.exe                Opcional: colócalo en la carpeta del programa para activar el control de pantalla de alta velocidad de fotogramas
预览.png                  Vista previa de la interfaz
屏幕控制预览.png          Vista previa del control de pantalla
安装应用预览.png          Vista previa de la función Instalar aplicación
应用市场预览.png          Vista previa de la tienda de apps
文件管理预览.png          Vista previa del gestor de archivos
清理无用文件预览.png      Vista previa de la limpieza de archivos innecesarios
命令行上传预览.png        Vista previa de línea de comandos y subida
README.English.txt / README.French.txt / README.Italian.txt / README.German.txt / README.Spanish.txt / README.TraditionalChinese.txt   manuales en otros idiomas
使用说明.txt              Este archivo
