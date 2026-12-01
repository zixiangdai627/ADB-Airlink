# AirLink ADB · Asistente ADB inalámbrico

[简体中文](README.md) · [繁體中文](README.zh-Hant.md) · [English](README.en.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · **Español** · [Italiano](README.it.md)

Conecta un dispositivo Android al ordenador y trabaja por Wi-Fi: manda texto al portapapeles del dispositivo, mira y controla la pantalla, ejecuta comandos de shell, pasa archivos, instala APK, descarga e instala desde la tienda de apps, gestiona los archivos del dispositivo y borra archivos basura.

Vale cualquier dispositivo: móvil, tablet o TV box. En el ordenador no hay que instalar ADB ni el SDK, no hace falta ser administrador y la interfaz está en 7 idiomas.

Versión **v1.0** · solo Windows · adb 29.0.5 incluido · instalador de 4 MB

---

## Qué hace

- Conexión inalámbrica: Wi-Fi directo, o enchufas el USB una vez y se activa solo el `tcpip 5555`; después quitas el cable
- El texto del ordenador va al portapapeles del dispositivo con un clic. Chino, emoji, textos largos, lo que sea
- Ves la pantalla del dispositivo en tiempo real: tocar la imagen = tocar el dispositivo, mantener y arrastrar = deslizar; también atrás/inicio/menú/volumen
- Ejecuta comandos de shell del dispositivo desde el ordenador; la salida se puede copiar
- Pasa archivos al dispositivo y tráelos de vuelta al ordenador, en los dos sentidos
- Instala APK; lista todas las apps instalables del dispositivo y traduce el nombre a algo legible (`bin.mt.plus` → MT管理器)
- En la tienda de apps, un clic: baja el paquete de la web oficial, lo instala en el dispositivo y lo abre al terminar
- Selecciona una app y limpia su caché, borra sus datos, la fuerzas a parar o exportas el APK
- Gestor de archivos del dispositivo: cambia entre almacenamiento interno y unidad USB con un clic; sube, baja, crea, renombra y borra
- Escanea archivos basura del dispositivo y los ordena por tamaño para que marques cuáles borrar
- 7 idiomas de interfaz; se cambia al instante desde la barra de título, sin reiniciar

---

## Instalación

1. Descarga `AirLink ADB 安装程序.exe` desde [Releases](../../releases)
2. Doble clic. La ventana te dice dónde se instala y qué instala
3. Marca lo que quieras:
   - **Crear acceso directo en el escritorio**
   - **Crear acceso directo en el menú Inicio**
   - **Ejecutar al terminar la instalación**
4. Pulsa «Instalar», cuando acabe la barra pulsa «Listo»

Por defecto se instala en `%LOCALAPPDATA%\Programs\AirLink ADB` (carpeta del usuario actual, así que no hace falta ser administrador).
Para cambiar la ubicación pulsa «Examinar…» y elige una carpeta, por ejemplo `D:\Tools\AirLink ADB`.

**También puedes no instalarlo.** Descomprime `AirLink ADB 便携版.zip` y ejecuta el `AirLink ADB.exe` de dentro.
No escribe en el registro ni crea accesos directos; copia la carpeta entera a un USB y llévatela.
La configuración vive en `%APPDATA%\AirLinkADB\config.ini`; si te llevas esa carpeta al cambiar de ordenador, la lista de dispositivos y la última IP siguen ahí.

---

## Cinco minutos para empezar

1. **Activa la depuración en el dispositivo**: Ajustes → Acerca de → toca el número de compilación varias veces para abrir las opciones de desarrollador → activa «Depuración USB»
2. **Enchufa el cable**: conecta el dispositivo al ordenador y, cuando pregunte «¿Permitir depuración USB?», acepta (marca «Permitir siempre» y te ahorras el paso)
3. **Un clic**: abre AirLink y pulsa «Activar inalámbrico por USB»
4. **Quita el cable**: cuando veas «Depuración inalámbrica activada», puedes desconectar; el dispositivo sigue conectado por Wi-Fi
5. **Manda texto**: a la izquierda pulsa «Transferencia de texto», pega el texto y pulsa «Copiar al portapapeles del dispositivo»
6. **Pega**: en el dispositivo, mantén pulsado cualquier campo de texto → Pegar

El dispositivo abre un momento una página local de copia para escribir el portapapeles; se cierra sola al terminar.
Algunos TV box no tienen navegador del sistema; en ese caso usa «Compartir con una app» o «Guardar como archivo».

---

## Interfaz

![Ventana principal](preview.png)

| Zona | Para qué sirve |
| --- | --- |
| Barra de título | Arrastra la ventana; a la derecha, botón de idioma, minimizar y cerrar |
| Navegación izquierda | 8 páginas: Conectar dispositivo / Transferencia de texto / Información del dispositivo / Línea de comandos / Instalar aplicación / Tienda de apps / Gestor de archivos / Limpiar archivos innecesarios |
| Conectar dispositivo | Mete IP y puerto para conectar; inalámbrico por USB con un clic; recuerda el último dispositivo |
| Barra de estado inferior | Dispositivo actual, puerto del servicio ADB, estado de la conexión |

![Información del dispositivo](device_page.png)

![Pestañas](screenview_preview.png)

---

## Conectar dispositivo

| Forma | Cómo |
| --- | --- |
| **Guía por USB (recomendado)** | Enchufa el cable → permite la depuración en el dispositivo → pulsa «Activar inalámbrico por USB» → quita el cable; a partir de ahí va siempre por Wi-Fi |
| **Poner la IP a mano** | Mira la IP en el dispositivo: Ajustes → WLAN → red actual, métela en «IP del dispositivo», puerto `5555`, pulsa «Conectar» |
| **Último dispositivo** | Ya está en la lista al abrir; pulsa para reconectar |

La guía por USB abre `tcpip 5555` en el dispositivo mediante ADB, sin código de emparejamiento; también funciona en Android 11 y posteriores.

---

## Transferencia de texto

A la izquierda pulsa «Transferencia de texto» → pega el texto → pulsa «Copiar al portapapeles del dispositivo».

Cuatro formas de enviarlo:

| Forma | Qué hace |
| --- | --- |
| **Copiar al portapapeles del dispositivo** | El texto queda en el portapapeles del dispositivo; mantén pulsado para pegar cuando quieras |
| **Compartir con una app** | Abre el panel de compartir de Android y lo manda a la app que elijas (úsalo si el texto es muy largo) |
| **Guardar como archivo** | Lo guarda en `/sdcard/Download/AirLink/` del dispositivo; va bien para textos larguísimos |
| **Solo abrir la web** | Solo abre la página de copia, sin pulsar nada; es el plan B manual |

---

## Control de pantalla

![Control de pantalla](screencontrol_preview.png)

En la página «Información del dispositivo» pulsa «Control de pantalla» y sale una ventana aparte con la pantalla del dispositivo en tiempo real.

| Acción | Efecto |
| --- | --- |
| Tocar la imagen | Toque |
| Mantener y arrastrar | Deslizar |
| Atrás / Inicio / Menú / Volumen − / Volumen + | La tecla correspondiente |
| Pausa | Congela la imagen para leer bien una línea |
| Guardar | Guarda el fotograma actual como PNG |
| Pantalla completa | F11 para entrar, Esc para salir |
| Control: on / off | Apagado solo miras, sin tocar; evita toques falsos |

El modo de alto framerate va por vídeo H.264 (960×540, normalmente 5–10 fps, según dispositivo y router) y necesita **ffmpeg**.
El programa lo busca en su misma carpeta, en el PATH y en el ffmpeg que trae Bilibili; si no lo encuentra, cae al modo captura (unos 0.5–1 fps): lento, pero siempre funciona.

---

## Línea de comandos / Subir

Página «Línea de comandos / Subir», a la izquierda:

- Escribe un comando de shell del dispositivo y pulsa Intro o «Ejecutar». No hace falta el prefijo `adb shell`; si lo pones, se quita
- Habituales: `getprop ro.product.model`, `pm list packages`, `dumpsys battery`, `wm size`
- La salida sale abajo; se puede copiar y vaciar
- En la misma página pulsa «Elegir archivo» → confirma la ruta en el dispositivo (por defecto `/sdcard/Download/AirLink/`) → pulsa «Subir al dispositivo»

![Línea de comandos](tools_preview.png)

---

## Instalar aplicación

![Instalar aplicación](apps_page_preview.png)

**Instalar un APK**: pulsa «Elegir APK», elige el `.apk` del ordenador y pulsa «Instalar en el dispositivo».
Instalar encima conserva los datos de la app; al terminar se refresca la lista de apps.

**Ver qué hay en el dispositivo**: la misma página lista por defecto las apps de terceros; activa «Incluir apps del sistema» para verlas todas.
Puedes filtrar por nombre de app o por paquete. La lista muestra el nombre traducido y mantiene el paquete y el tipo (terceros / sistema).

Con una app seleccionada puedes hacer esto:

| Acción | Qué hace | ¿Se puede deshacer? |
| --- | --- | --- |
| **Abrir selección** | Abre la app en el dispositivo | — |
| **Limpiar caché** | Borra `/sdcard/Android/data/<paquete>/cache`, `files/cache` y `files/tmp`; al terminar dice cuánto se liberó | Se reconstruye sola |
| **Limpiar datos** | Equivale a `pm clear`: vuelve al estado recién instalado y pierdes todas las sesiones | **No** |
| **Forzar detención** | Equivale a `am force-stop`: mata el proceso | Con volver a abrirla |
| **Exportar APK** | Trae el paquete al ordenador como «nombre de la app.apk», con número si se repite, y lo señala en el Explorador | — |
| **Desinstalar selección** | Solo para apps de terceros, con confirmación | **No** |

Limpiar caché y limpiar datos piden confirmación. Las apps del sistema normalmente no dejan limpiar datos.
No lee los datos internos de las apps; la caché privada de una app necesita root y con ADB normal no se borra.

![Acciones sobre apps](device_actions.png)

---

## Tienda de apps

A la izquierda «Tienda de apps», con 13 apps habituales dentro: VLC, Kodi, Termux, F-Droid, NewPipe, Aurora Store, LocalSend, Neo Backup, AntennaPod, Port Authority, SmartTube, Jellyfin TV, mpv-android.

Selecciona una fila y pulsa «Descargar e instalar»; el programa:

1. busca la última versión en la fuente oficial de F-Droid o en los GitHub Releases del proyecto
2. elige el paquete según la arquitectura del dispositivo (`arm64-v8a` primero, luego `armeabi-v7a`)
3. lo baja a una carpeta temporal del ordenador
4. lo instala en el dispositivo por ADB
5. al terminar intenta abrirlo y refresca la lista de apps

La descarga y la instalación van en segundo plano; el progreso sale arriba a la derecha de la tarjeta: porcentaje → instalando → instalada.
Solo baja de F-Droid y de las direcciones oficiales de GitHub, sin pasar por ninguna web de descargas de terceros; los paquetes ya bajados se reutilizan desde la caché.
Doble clic en una fila = «Descargar e instalar». El botón «Sitio oficial» abre la página oficial de la app en el navegador.

---

## Gestor de archivos

A la izquierda «Gestor de archivos», abre por defecto en `/sdcard` (almacenamiento interno).

**Cambio almacenamiento interno / unidad USB**: botón arriba a la izquierda; «Almacenamiento interno» vuelve a `/sdcard`, «Unidad USB» entra en el almacenamiento externo enchufado al dispositivo
(detecta solo `/storage/XXXX-XXXX`, `/mnt/media_rw/…`, `/mnt/usbhost*`, `/mnt/udisk*`).
Sin USB enchufado el botón está gris; al enchufarlo, pulsa «Actualizar» una vez y aparece. El texto junto al botón muestra lo que queda / el total de la partición.
Con varios USB enchufados, escribe la ruta completa en el campo de arriba para entrar en los demás.

| Acción | Qué hace |
| --- | --- |
| Campo de ruta | Escribe cualquier ruta del dispositivo y pulsa Intro, p. ej. `/sdcard/Download`, `/storage/emulated/0/DCIM` |
| Subir un nivel / Actualizar | Navegación normal |
| Descargar / raíz / datos de apps | Accesos rápidos |
| Doble clic en carpeta | Entra |
| Doble clic en archivo | Lo baja al ordenador |
| Descargar al ordenador | Multiselección; las carpetas bajan enteras y recursivas, y al terminar abre la carpeta contenedora |
| Subir aquí | Sube archivos del ordenador a la carpeta actual, multiselección, sobrescribe si coincide el nombre |
| Nueva carpeta / Cambiar nombre / Eliminar | Se ejecuta en el dispositivo; borrar pide confirmación |
| Copiar ruta | Copia la ruta completa del dispositivo al portapapeles del ordenador |

Atajos: Intro abrir · Backspace subir un nivel · F5 actualizar · Del eliminar.

Los directorios del sistema (como `/data`) normalmente no dan permiso: avisa con `Permission denied`.
Por Wi-Fi un archivo grande puede tardar minutos; la interfaz no se bloquea mientras.

---

## Limpiar archivos innecesarios

A la izquierda «Limpiar archivos innecesarios»; abre y escanea solo, lista de mayor a menor, marcas y pulsas «Limpiar selección», y al terminar vuelve a escanear.

| Categoría | Qué escanea | Marcado por defecto |
| --- | --- | --- |
| Caché de apps | `/sdcard/Android/data/*/cache`, `*/files/cache` | Sí |
| Miniaturas | `.thumbnails` | Sí |
| Archivos temporales | `*.tmp` `*.temp` `*.log` `*.bak`, y los `.part` que dejan las descargas cortadas | Sí |
| Papelera | `.trash`, `recyclebin`, etc. | Sí |
| APK sueltos | `.apk` en la raíz y en la carpeta de descargas | **No** |
| Carpeta temporal de ADB | `/data/local/tmp` | Sí |

La caché, las miniaturas, los temporales y la papelera se reconstruyen solos, por eso van marcados; **los APK no van marcados** por defecto, para no borrar un paquete que quieras guardar.

«Seleccionar todo / No seleccionar nada / Solo elementos seguros» lo ajusta de golpe; en la lista, la casilla de la izquierda cambia un elemento y con la fila seleccionada la barra espaciadora también.
«Abrir carpeta contenedora» salta al gestor de archivos y la señala; mira antes de decidir si borras.

La limpieza va directa con `rm -rf`, sin papelera y sin vuelta atrás; «Limpiar selección» pide una confirmación y lista las rutas y el tamaño total que se van a borrar.

> Sin root solo puedes limpiar el almacenamiento externo (`/sdcard`) y `/data/local/tmp`.
> La caché privada de las apps (`/data/data/...`) necesita root y queda fuera del escaneo.

---

## Idioma

El botón arriba a la derecha de la barra de título; al pulsarlo eliges: 简体中文 / English / Français / Italiano / Deutsch / Español / 繁體中文.
La interfaz cambia entera al momento, sin reiniciar; el estado de la conexión y lo que tengas escrito se mantienen.

Si no has elegido nunca, se usa el idioma del sistema: `zh` → 简体中文, `zh-TW` / `zh-HK` → 繁體中文, el resto usa su idioma y, si no hay, inglés.
Lo elegido se recuerda en `lang=` de `config.ini`; cambiar el idioma del sistema no lo revierte.

El nombre de las apps, la interfaz del instalador, la del desinstalador y el enlace al manual del menú Inicio también cambian.

---

## Archivo de configuración

`%APPDATA%\AirLinkADB\config.ini`; se escribe solo al cerrar el programa y también puedes editarlo con el Bloc de notas.

```ini
lastIp=192.168.1.89            # IP del último dispositivo
lastPort=5555                  # último puerto usado
autoTap=1                      # 1 = la página de copia pulsa sola «Copiar al portapapeles»
lastSerial=192.168.1.89:5555   # número de serie del último dispositivo, para reconectar solo
lang=zh                        # zh / en / fr / it / de / es / zh-tw
```

El log está en `airlink.log`, en la misma carpeta; si algo falla, mándalo y es lo más rápido.

---

## Preguntas frecuentes

**No conecta**
Primero confirma que el ordenador y el dispositivo están en la misma Wi-Fi. Si el router tiene **aislamiento AP** o red de invitados, los dispositivos no se ven entre sí; eso se desactiva en el router.
Luego mira si no aceptaste «Permitir depuración USB» en el dispositivo.

**El dispositivo dice «no autorizado»**
Mira la pantalla del dispositivo, pulsa «Permitir» y marca «Permitir siempre».

**La página de copia no abre**
El dispositivo tiene que estar desbloqueado y tener navegador del sistema. Muchos TV box no lo tienen; usa «Compartir con una app» o «Guardar como archivo».

**Puerto ocupado / conecta y no responde**
Cierra el programa y ábrelo otra vez. El servicio ADB usa siempre el puerto `16037` y no pelea con otras herramientas adb; da igual que otra tenga el 5037.

**El «código de emparejamiento» de Android 11 o superior**
No hace falta. Esta herramienta abre `tcpip 5555` por la vía USB; no necesita código.

**El control de pantalla va a 1 fps**
No encuentra ffmpeg. Instálalo en la carpeta del programa o en el PATH y reabre: ya va en modo de alto framerate.

**El antivirus lo marca**
Casi seguro es un falso positivo. Es un exe compilado al momento con el compilador del sistema; lanza procesos hijos para llamar a adb y se conecta a la red local, así que junta varios rasgos que se marcan fácil.
Lo más cómodo es ponerlo en la lista blanca; si no te fías, compila el código de abajo y compara el hash.

---

## Desinstalar

Dos formas, mismo resultado:

- En Windows, «Configuración → Aplicaciones → Aplicaciones instaladas», busca «AirLink ADB · Asistente ADB inalámbrico» y pulsa Desinstalar
- O ejecuta el desinstalador de la carpeta de instalación (en sistema chino es `卸载 AirLink ADB.exe`, en inglés `Uninstall AirLink ADB.exe`)

Borra los archivos del programa, los accesos directos del escritorio y del menú Inicio y la entrada de desinstalación del registro.
La configuración y los logs de `%APPDATA%\AirLinkADB` se **quedan** por defecto; si los quieres borrar también, marca «Eliminar también la configuración y los logs».

---

## Privacidad

- El texto solo viaja entre tu ordenador y tu dispositivo por el canal inverso de ADB, **no se sube a la nube**
- La tienda de apps solo conecta con F-Droid y las direcciones oficiales de GitHub; los APK descargados van a la carpeta `AirLinkApps` del directorio temporal del sistema y puedes borrarlos a mano al terminar
- Sin estadísticas, sin cuentas, sin telemetría
- La configuración y los logs están en local, en `%APPDATA%\AirLinkADB`, y los puedes borrar cuando quieras
- No lee los datos internos de las apps ni recoge nada del dispositivo

---

## Compilar desde el código

Necesitas Windows 7 SP1 o superior + .NET Framework 4.8 (viene con Windows 10/11); solo `csc.exe`, sin MSBuild y sin dependencias de NuGet.

```powershell
# compila el programa principal → dist\AirLink ADB.exe
powershell -ExecutionPolicy Bypass -File .\build.ps1 -OutDir .\dist

# compila el instalador → dist\AirLink ADB 安装程序.exe
powershell -ExecutionPolicy Bypass -File .\installer\build-setup.ps1 -Output "AirLink ADB 安装程序.exe" -OutDir .\dist
```

Cuatro trampas al tocar el código:

- `Strings.g.cs` y `AppNames.g.cs` tienen que guardarse en **UTF-8 con BOM**, o el compilador lee el chino como basura; el resto de fuentes sin BOM
- Los textos de la interfaz usan «el chino original es la key»: `L.T("中文")`, y la tabla de traducciones busca por el chino. Añadir un texto = tocar el chino + añadir 6 traducciones; los pasos están en [i18n/README.md](i18n/README.md)
- No metas `L.T(...)` en `const`, en regex, en comparaciones `==` / `IndexOf`, en etiquetas `case` ni en cadenas literales
- El código es C# 5: nada de `?.`, `$""`, tuplas ni sintaxis nueva

---

## Versión y verificación

Versión actual **v1.0**. Puedes comprobar el hash del archivo que descargues:

```powershell
Get-FileHash "AirLink ADB 安装程序.exe" -Algorithm SHA256
```

**Aviso**: todo va por la interfaz pública de ADB; si el fabricante cambia el sistema o hay una actualización grande de Android, alguna función puede fallar, y en ese caso se saca versión nueva.
Esto es solo para uso personal; respeta las condiciones de tu región y del fabricante de tu dispositivo.
