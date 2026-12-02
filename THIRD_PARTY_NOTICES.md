# Licencias y créditos de terceros — O’Malley: Lost Route

**Borrador de auditoría para revisión de titulares. Fecha: 1 de diciembre de 2026.**

Este inventario distingue evidencia local, atribuciones públicas y autorizaciones pendientes. No constituye una certificación de cumplimiento ni concede derechos de terceros. La licencia propuesta del juego solo se refiere a contenidos originales cuyos titulares la aprueben; no sustituye ni restringe las licencias de recursos externos.

## Revisión de coherencia documental

La reserva de derechos de `LICENSE.txt` se limita a las aportaciones originales protegidas de Three Captains Studio cuyos titulares aprueben el borrador. No constituye una declaración de autoría sobre audios, imágenes, fuentes, efectos, paquetes ni recursos pendientes de identificar. Los permisos de las licencias externas prevalecen respecto de cada recurso; las restricciones del juego no los reducen.

`THIRD_PARTY_CREDITS.txt` reúne los agradecimientos generales a las diez plataformas, las atribuciones de Salty Ditty y Menu_Select_00.wav, el reconocimiento voluntario de Underwater World y el aviso completo de Liberation Sans. Su presencia en el repositorio no prueba su inclusión en las distribuciones existentes ni satisface por sí sola todas las obligaciones de los demás recursos y dependencias.

Las observaciones de ausencia de créditos en documentación anterior describen el estado inspeccionado durante la investigación, no la ausencia de este nuevo documento. Se conservan íntegros los resultados, evidencias, coincidencias probables y pendientes, incluidos los 30 audios no identificados. La licencia sigue como borrador; no se certifica cumplimiento legal completo ni autorización de los recursos pendientes.

## Alcance y método

Se revisaron los archivos presentes en `OmalleyLostRoute/Assets`, sus nombres y metadatos, scripts de créditos y carga, escenas serializadas, `manifest.json`, `packages-lock.json`, licencias de la caché de paquetes y documentación de `docs/`. Se consultaron las páginas oficiales enlazadas en este documento. No se accedió a cuentas privadas, contratos, comprobantes de compra ni proyectos de generación de IA. La última fase incluye inspección estática de dos paquetes máster locales identificados por SHA-256; no se acredita su identidad con adjuntos publicados ni se ejecutó el juego.

El anexo registra cada archivo multimedia local; su presencia no demuestra uso efectivo en una build. No encontrar referencias no autoriza su eliminación. Los `.meta` aportan identificadores e información de importación, pero sus campos `licenseType` no acreditan licencias de contenido. El estado no se deduce de nombres de carpetas ni de créditos generales.

Estados: **documentada localmente** = existe un aviso aplicable junto al recurso; **fuente externa comprobada, correspondencia pendiente** = se verificó una ficha sin demostrar identidad del archivo local; **pendiente** = falta evidencia suficiente. Ningún estado implica que se hayan satisfecho todas las obligaciones en los binarios distribuidos.

## Tipografías

| Nombre y ruta | Autor o titular | Procedencia y enlace original | Licencia | Condiciones y estado |
| --- | --- | --- | --- | --- |
| Liberation Sans — `OmalleyLostRoute/Assets/TextMesh Pro/Fonts/LiberationSans.ttf` | Google Corporation (datos digitalizados, 2010); Red Hat, Inc. (2012), según aviso incluido | Integración de TextMesh Pro/Unity; descarga exacta no registrada. [Proyecto Liberation Fonts](https://github.com/liberationfonts/liberation-fonts) | SIL OFL 1.1, documentada junto al archivo en `LiberationSans - OFL.txt` | Permite uso, modificación y distribución, también con software comercial; conservar copyright y licencia, respetar nombres reservados y no vender la fuente por sí sola. No aplicar las restricciones del juego a esta fuente. Licencia documentada localmente; cotejo de descarga original e inclusión de avisos en cada entrega pendientes. |
| Georgia Bold — `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/FUENTES/georgiab.ttf` | Microsoft Corporation; diseño de Matthew Carter según ficha oficial de la familia; versión y titular del archivo local por cotejar | [Microsoft: Georgia](https://learn.microsoft.com/en-us/typography/font-list/georgia); vía de adquisición local desconocida | Propietaria; no se encontró autorización específica de redistribución | **Pendiente prioritario.** Tener Windows o poder renderizar texto no demuestra permiso para distribuir el TTF dentro del repositorio o del juego. Revisar también atlas y derivados. [FAQ de redistribución](https://learn.microsoft.com/en-us/typography/fonts/font-faq). |

La [OFL oficial](https://openfontlicense.org/open-font-license-official-text/) respalda las condiciones de Liberation Sans. El texto íntegro aplicable ya se conserva junto a la fuente. No debe eliminarse ni sustituirse por `LICENSE.txt` del juego.

## Investigación de procedencia multimedia — 1 de diciembre de 2026

### Criterios de coincidencia

- **Confirmada:** identidad del archivo local con una descarga de la fuente oficial comprobada por igualdad de bytes y SHA-256; autor y licencia obtenidos de la ficha oficial. Esto acredita correspondencia, no cumplimiento de todas las obligaciones en una distribución.
- **Probable:** varios indicios concretos concordantes (por ejemplo, XMP, firma del autor, nombre y tamaño), sin cotejo del archivo original. No equivale a autorización acreditada.
- **No identificada:** no hay correspondencia suficiente. Un candidato con nombre parecido, una categoría de sonidos o un agradecimiento genérico no bastan. Se mantiene pendiente el autor, la licencia y el permiso de distribución del archivo local.

### Coincidencias de audio confirmadas

| Archivo local / obra | Autor y plataforma | Fuente original y licencia | Evidencia de identidad | Permisos y obligaciones |
| --- | --- | --- | --- | --- |
| `OmalleyLostRoute/Assets/AUDIOS/CREDITOS/Underwater World.mp3` — Underwater World | Indieteur, según OpenGameArt; etiqueta del MP3: `JamMusix` | [Ficha oficial](https://opengameart.org/content/underwater-world); [MP3 original](https://opengameart.org/sites/default/files/Underwater%20World_0.mp3); [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) | **Confirmada**: 4.818.367 bytes; SHA-256 local y descargado `d11feae76249b8f151edabfe98a81175ff494d0168bdbde72293cc7a045d94f6`; igualdad binaria | Reutilización, modificación y distribución, incluida comercial, bajo CC0; la ficha indica que el crédito es voluntario. La identidad personal entre Indieteur y JamMusix no se presupone. |
| `OmalleyLostRoute/Assets/AUDIOS/FONDO/fondo_3.mp3` — Salty Ditty | Kevin MacLeod / Incompetech | [Ficha oficial, ISRC USUAN1600053](https://incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN1600053); [MP3 original](https://incompetech.com/music/royalty-free/mp3-royaltyfree/Salty%20Ditty.mp3); [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) según oferta oficial actual | **Confirmada**: 4.099.901 bytes; SHA-256 local y descargado `a23e21018ef8942ebf49834f95c71d655a3b1fb9df343aa66e3cab3208b3efd3`; igualdad binaria; título, artista e ISRC en metadatos | Permite uso y distribución, también comercial, con atribución, enlace a licencia e indicación de cambios. No imponer restricciones adicionales a esta pista. |

**Atribución individual para conservar con Salty Ditty:**

> “Salty Ditty” — Kevin MacLeod (incompetech.com). Licencia Creative Commons Atribución 4.0 Internacional: https://creativecommons.org/licenses/by/4.0/. Fuente: https://incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN1600053. Archivo incorporado como `fondo_3.mp3`; el MP3 coincide con la descarga oficial. No se han acreditado aquí otras transformaciones en las mezclas o distribuciones.

No se encontró esa atribución individual en los scripts, textos serializados de escenas, README ni documentación anterior consultada. Se añade a este aviso, sin modificar el juego. **Pendiente:** comprobar e incorporar, mediante una contribución futura autorizada cuando corresponda, el crédito y avisos exigidos en los canales y binarios distribuidos. La existencia de una licencia adecuada no demuestra que las entregas anteriores hayan cumplido sus condiciones.

`docs/CREDITOS-MUSICA.md` documenta la integración de Underwater World en la cinemática y su continuidad en créditos. La identificación del MP3 no regulariza las demás músicas, voces o efectos de un montaje ni acredita su licencia conjunta.

### Metadatos e historial local

Se releyeron los 33 audios actuales con FFmpeg y extracción ID3/RIFF. `fondo_3.mp3` contiene ID3v2.2: título `Salty Ditty`, artista `Kevin MacLeod`, ISRC `USUAN1600053`, fecha `2016` y tempo `90`. El extractor histórico de `tools/auditar_audio.py` solo procesa ID3v2.3/v2.4 y RIFF INFO; por eso su resultado vacío no probaba ausencia de metadatos. Se documenta esta limitación sin modificar la herramienta.

Underwater World conserva título, artista `JamMusix`, álbum `Record 1`, pista `7`, año `2017` y género `Ambient`. Otros registros solo identifican software o datos técnicos: `cañon.wav`, REAPER y fecha `2019-07-12`; `fragmentomapa.wav`, Logic Pro y fecha `2026-02-22`; `sonido_interfaz.wav`, Pro Tools y fecha `2015-03-09`; varios MP3, etiquetas `Lavf...`. Esos programas y fechas no identifican un autor ni conceden derechos. El `encoder=Lavf63.1.102` que aparece en la salida de análisis es añadido por el FFmpeg utilizado para exportar metadatos: no debe atribuirse automáticamente al archivo original.

Se consultó `git log --all` para localizar cambios relevantes y `git log HEAD --follow --diff-filter=A` por archivo para rastrear su incorporación en la línea actual, incluidos renombrados. Las personas que incorporan archivos a Git no se consideran por ello sus creadores o titulares:

- `88f88c8b`: incorporación inicial de varios efectos y `fondo_3.mp3`; `c149bb25`: sustitución de monedas.
- `f900d059`: audio de muerte, entre otros; `cb12218d`: traslado a `FONDO`.
- `f5049000`: agua, interfaz y pasos; `c228c6c0`: `Jump1.wav`.
- `b5ad2e43`: lote de efectos bajo `Assets/Scripts/AUDIOS/AUDIOS_Roberto/...`; `ba01410e` traslada recursos a `Assets/AUDIOS/...` y `6857afed` mueve banners a su carpeta actual. Son movimientos de recursos, no licencias.
- `4730abb0`: cañón, fragmento y otros efectos; `1024afc0`: música de créditos.

La tabla siguiente conserva por archivo la huella, metadatos útiles y commit de incorporación detectado. La cuenta es la autoría del commit, **no una atribución de copyright sobre el audio**. No se publican correos de los colaboradores.

### Registro individual de los 33 audios

Para los estados **no identificada**, autor/titular, plataforma y enlace original siguen sin comprobarse; licencia y permiso para distribuir el juego o el archivo fuente **pendientes**. Las fichas candidatas de la sección posterior no se asignan como fuente de estos archivos.

| Ruta relativa a `OmalleyLostRoute/Assets/AUDIOS/` | Estado / autor de la obra y licencia | Evidencia local | Incorporación en Git | SHA-256 |
| --- | --- | --- | --- | --- |
| `Agua.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 7.104 bytes; duración del contenedor 00:00:00.38; sin etiquetas de autor/licencia detectadas | `f5049000` — `juanangelcantu24-droid` | `92b7bf5a35ef6b75b082c38d1aa21191d9c8c9dbd98c31a28f479da09e866596` |
| `Agua2.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 49.420 bytes; duración del contenedor 00:00:01.75; TSSE=Lavf58.76.100 | `f5049000` — `juanangelcantu24-droid` | `0244cd5cf0aa1906aa9bbda2e9f48eda0bdd4e684ced3959604478a9dbf1607d` |
| `Agua3.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 105.161 bytes; duración del contenedor 00:00:03.25; TSSE=Lavf58.76.100 | `f5049000` — `juanangelcantu24-droid` | `3be53e66fb071ec83e792dac4cea2df355da4a8e4e98d04499f8a8bd375b48b5` |
| `AUDIOS_Roberto/AUDIOS_Roberto/01_Interfaz_y_partida/inicio_partida.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 69.589 bytes; duración del contenedor 00:00:02.83; sin etiquetas de autor/licencia detectadas | `b5ad2e43` — `Robertgz04` | `81a6215bfd29fa094f5eb0633fa20ef27c097c124e31e9d061529545b781d91a` |
| `AUDIOS_Roberto/AUDIOS_Roberto/02_Combate_y_enemigos/cangrejo_volteado.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 12.537 bytes; duración del contenedor 00:00:00.45; sin etiquetas de autor/licencia detectadas | `b5ad2e43` — `Robertgz04` | `c70ea65070e4e54c4ba4575e87cc2495dc42d3c42db55ce10c88128dac38fff6` |
| `AUDIOS_Roberto/AUDIOS_Roberto/02_Combate_y_enemigos/espada_ataque.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 30.720 bytes; duración del contenedor 00:00:00.77; sin etiquetas de autor/licencia detectadas | `b5ad2e43` — `Robertgz04` | `9b1910cf2e2ae52c82dea561f22d55e9b823e0c572db44d31523ca61e281a1eb` |
| `AUDIOS_Roberto/AUDIOS_Roberto/02_Combate_y_enemigos/golpe_cangrejo.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 73.152 bytes; duración del contenedor 00:00:03.00; sin etiquetas de autor/licencia detectadas | `b5ad2e43` — `Robertgz04` | `7b6986c7df07200e7a0479aa26c4f12701fcab6e0a89442b66b9ccb639e90b73` |
| `AUDIOS_Roberto/AUDIOS_Roberto/02_Combate_y_enemigos/muerte_omalley.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 77.739 bytes; duración del contenedor 00:00:03.18; sin etiquetas de autor/licencia detectadas | `b5ad2e43` — `Robertgz04` | `2269d89c915968a11dfbba354f432a3ccbf43ed286e753416c57362aebfe0b22` |
| `AUDIOS_Roberto/AUDIOS_Roberto/03_Monedas_y_logros/bolsa_monedas_dobles.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 13.791 bytes; duración del contenedor 00:00:00.51; sin etiquetas de autor/licencia detectadas | `b5ad2e43` — `Robertgz04` | `1f280e6032850c25fd0ad369e40c3c77d5cb0a748c2e2d41447d12f5b44062da` |
| `AUDIOS_Roberto/AUDIOS_Roberto/03_Monedas_y_logros/logro_monedas_dobles.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 25.703 bytes; duración del contenedor 00:00:01.00; sin etiquetas de autor/licencia detectadas | `b5ad2e43` — `Robertgz04` | `1585d8dd0bf6a0e242ef89dd5687db78050528cbc0b918444e9fee2a7046a50f` |
| `BANNER/banner_aparece.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 12.672 bytes; duración del contenedor 00:00:00.48; sin etiquetas de autor/licencia detectadas | `b5ad2e43` — `Robertgz04` | `976fb81fea34709a63fef745712b5928cd570940a12c4d4e2df465045ff69255` |
| `BANNER/banner_desaparece.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 13.248 bytes; duración del contenedor 00:00:00.50; sin etiquetas de autor/licencia detectadas | `b5ad2e43` — `Robertgz04` | `9316d78849f7db01da187c865dbb1c775261fa039559ee96d61d406e9290c0c8` |
| `BOTONES/boton.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 5.646 bytes; duración del contenedor 00:00:00.62; TSSE=Lavf58.76.100 | `f5049000` — `juanangelcantu24-droid` | `9886bcbb3c7134d58142b7e27a8c4eb1c3060d6a1224442a2c0ee278e1e9bf76` |
| `CANGREO/muerte_cangrejo.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 20.160 bytes; duración del contenedor 00:00:00.79; sin etiquetas de autor/licencia detectadas | `b5ad2e43` — `Robertgz04` | `2faa7ce13bff36f769d0b82735a3f0db1d6e5896e1912194c0fcfd3e6907cd56` |
| `CANGREO/pegar_cangrejo_nuevo.wav` | No identificada; autor, fuente, licencia y permisos pendientes | 46.854 bytes; duración del contenedor 00:00:00.17; sin etiquetas de autor/licencia detectadas | `4730abb0` — `juanangelcantu24-droid` | `c7841b586a0da76cd9bd19353f6dd8c1cdc4b4dc804a40560dcec108759bfeb6` |
| `CANGREO/Stomp_Cangrejo_OMalley.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 13.835 bytes; duración del contenedor 00:00:00.52; TSSE=Lavf61.7.103 | `4730abb0` — `juanangelcantu24-droid` | `8b8be94d7f11d5e72cbfa7188fb78e03a0268f06faa8089b214d57a6ac969194` |
| `CAÑON/cañon.wav` | No identificada; autor, fuente, licencia y permisos pendientes | 175.204 bytes; duración del contenedor 00:00:00.99; REAPER; fecha 2019-07-12; Cannon hit no confirmado por comparación | `4730abb0` — `juanangelcantu24-droid` | `758675f71a7792a680ee3688993f877219cf419628b49a7fb4e5f6280f54a972` |
| `COLECCIONABLES/bolsa_monedas.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 67.709 bytes; duración del contenedor 00:00:02.12; sin etiquetas de autor/licencia detectadas | `88f88c8b` — `juanangelcantu24-droid` | `7484f0b76a89128096e1e42d9703a932a18c700ea3d9bbd46214b4efa48c8392` |
| `COLECCIONABLES/coin.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 385.358 bytes; duración del contenedor 00:00:12.04; sin etiquetas de autor/licencia detectadas | `c149bb25` — `juanangelcantu24-droid` | `a5e9f76dccb71fb5a4ccbef3dde2864ef60815890b7b2b1bad7d7f6c84d3c807` |
| `COLECCIONABLES/coin_2.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 43.467 bytes; duración del contenedor 00:00:01.36; sin etiquetas de autor/licencia detectadas | `c149bb25` — `juanangelcantu24-droid` | `c22bc689e7f25e670bfd6136109da405bc17dd39ea5bd9f32b101a7e80a901ad` |
| `COLECCIONABLES/escudo.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 259.134 bytes; duración del contenedor 00:00:08.10; sin etiquetas de autor/licencia detectadas | `88f88c8b` — `juanangelcantu24-droid` | `5d2915c3835f438746bb1ef439afb4dc5a7e533c557bd0f0afb9431491f2a2b1` |
| `COLECCIONABLES/escudo_vol_2.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 18.720 bytes; duración del contenedor 00:00:00.94; sin etiquetas de autor/licencia detectadas | `88f88c8b` — `juanangelcantu24-droid` | `1d5ddfd6152152b5284165f1b1c907f814fceb5764753f5e659fcccc4ee5e467` |
| `CREDITOS/Underwater World.mp3` | **Confirmada**; Indieteur según ficha / JamMusix en metadatos; CC0 1.0 | 4.818.367 bytes; duración del contenedor 00:02:30.50; título, artista, álbum, año y pista; igualdad binaria con OpenGameArt | `1024afc0` — `Robertgz04` | `d11feae76249b8f151edabfe98a81175ff494d0168bdbde72293cc7a045d94f6` |
| `ESPADA/sonido_espada.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 35.987 bytes; duración del contenedor 00:00:02.19; TSSE=Lavf62.3.100 | `88f88c8b` — `juanangelcantu24-droid` | `2e28e20df548f48f403e5bf0ea0f3afcae45002ce0fef9f95efe6f10b0794334` |
| `FONDO/fondo_3.mp3` | **Confirmada**; Kevin MacLeod; Salty Ditty; CC BY 4.0; atribución de entregas pendiente | 4.099.901 bytes; duración del contenedor 00:02:08.05; ID3v2.2: título, artista e ISRC; igualdad binaria con Incompetech | `88f88c8b` — `juanangelcantu24-droid` | `a23e21018ef8942ebf49834f95c71d655a3b1fb9df343aa66e3cab3208b3efd3` |
| `FONDO/muerte_vol_1.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 63.154 bytes; duración del contenedor 00:00:03.89; TSSE=Lavf62.3.100 | `f900d059` — `Robertgz04` | `ebbffe036701093c7a812eac114a13973ba8fed98edb70a027d1c4f840dfbe1f` |
| `FRAGMENTOS/fragmentomapa.wav` | No identificada; autor, fuente, licencia y permisos pendientes | 398.572 bytes; duración del contenedor 00:00:01.50; Logic Pro; fecha 2026-02-22; sin autor/licencia | `4730abb0` — `juanangelcantu24-droid` | `2d44fbb79f0839b8450e570a076154822b53ab31987ed2e8590d42792eb0a4d3` |
| `FRAGMENTOS/logro.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 79.239 bytes; duración del contenedor 00:00:05.83; TSSE=Lavf58.76.100 | `f5049000` — `juanangelcantu24-droid` | `4416dcaee414a15bb3eb9478762f2f2b44ef05a263c40a6a572cdc6ea24387e5` |
| `META/llegada_meta.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 270.720 bytes; duración del contenedor 00:00:11.22; sin etiquetas de autor/licencia detectadas | `b5ad2e43` — `Robertgz04` | `d624229241c8e4ad4bb140d72665f2bc6b6c8e8b5f56905c94609f029781caa9` |
| `PLAYER/Jump1.wav` | No identificada; autor, fuente, licencia y permisos pendientes | 13.630 bytes; duración del contenedor 00:00:00.15; sin etiquetas de autor/licencia detectadas | `c228c6c0` — `Robertgz04` | `ad934ab6bd9e6af0f43c8b23faec4eb7242db1f311d11303fd5c7a896fcb96b0` |
| `PLAYER/pasos-1.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 4.317 bytes; duración del contenedor 00:00:00.15; TSSE=Lavf58.76.100 | `f5049000` — `juanangelcantu24-droid` | `67e88c54a9be35e195b3deeff1b88bd240e71160fcb4c3b245ce951f5df6c175` |
| `SERPIENTE/muerte_serpiente.mp3` | No identificada; autor, fuente, licencia y permisos pendientes | 16.926 bytes; duración del contenedor 00:00:00.64; sin etiquetas de autor/licencia detectadas | `b5ad2e43` — `Robertgz04` | `7302124f5c8bde26e68c186866ef4fd482389d3239a02798cf68cf06e94988a9` |
| `sonido_interfaz.wav` | **Confirmada**; Menu_Select_00, Little Robot Sound Factory; CC BY 3.0; atribución de entregas pendiente | 21.428 bytes; 0,13875 s; RIFF regn Menu_Select_00; igualdad binaria con el WAV de Fantasy Sound Effects Library | `4730abb0` — `juanangelcantu24-droid` | `780f10073ddd8d74325f71ac8bfa26337c6564bc9aeded0befd1cae09d719705` |

### Fuentes y candidatos contrastados

| Plataforma / candidato | Evidencia obtenida | Resultado para el proyecto y distribución |
| --- | --- | --- |
| OpenGameArt — [Cannon hit, Thimras](https://opengameart.org/content/cannon-hit) | Ficha CC0; original `cannon_hit_0.ogg`, 327.787 bytes, SHA-256 `fd116464dda58e5c94436d17f0e76437b475b5f773603d4aaf8fa21c5f2d3b9e`, duración decodificada aproximada 4,936 s | **No identificada** la fuente de `CAÑON/cañon.wav`. El WAV local dura aproximadamente 0,989 s. La correlación normalizada máxima en valor absoluto, usando toda la señal más corta en mono a 8 kHz, fue aproximadamente 0,317. No respalda identidad ni simple conversión/recorte; no descarta transformaciones más complejas. El crédito existente no confirma uso de esta obra ni permite etiquetar el WAV como CC0. |
| OpenGameArt — [Platformer Jumping Sounds, dklon](https://opengameart.org/content/platformer-jumping-sounds) | Descargado `platformer_jumping.zip`; comparados once WAV; la ficha oficial actual indica **CC BY 3.0**, no CC0, y pide crédito a dklon | No hubo igualdad binaria ni correlación suficientemente alta en la comparación ensayada para confirmar `PLAYER/Jump1.wav` u otro audio local. No se asigna dklon ni CC BY a los archivos del juego. Se corrige expresamente cualquier inferencia de CC0 basada en créditos de otros juegos. |
| Freesound — [jump1.wav, LloydEvans09, ID 187025](https://freesound.org/people/LloydEvans09/sounds/187025/) | Ficha consultada: 0,134 s, estéreo, 23,2 KB, Attribution 4.0; nombre parecido al local de 0,154 s, mono y 13.630 bytes | Candidato nominal, **no coincidencia probable ni confirmada**. No se obtuvo el original para cotejar y no se infiere una conversión. No aplicar su autor/licencia al WAV local. |
| Freesound — [jump1.wav, plagasul, ID 20847](https://freesound.org/people/plagasul/sounds/20847/) | Ficha indexada de saltos humanos, 2,355 s y 608,8 KB | La homonimia no identifica el recurso local. Autor y licencia del archivo del proyecto siguen pendientes. |
| Pixabay — [Coin Collect sfx, JCI21](https://pixabay.com/sound-effects/film-special-effects-coin-collect-sfx-432524/) | Ficha de aproximadamente 12 s bajo Pixabay Content License; el archivo `COLECCIONABLES/coin.mp3` también tiene una duración próxima a 12 s | Candidato de búsqueda por temática/duración; **no coincidencia probable ni confirmada**. No se descargó una muestra válida para comparar; nombre y duración no bastan. No atribuir JCI21 ni su licencia al archivo local. |
| Pixabay — categorías y [licencia de contenido](https://pixabay.com/service/license-summary/) | Permite integración y adaptación con límites; prohíbe distribución independiente y advierte de derechos adicionales | No se identificó una descarga local concreta. Revisar por separado binarios y recursos fuente del repositorio; no aplicar CC0 a toda la plataforma. |
| Kenney — [Digital Audio](https://kenney.nl/assets/digital-audio), [Interface Sounds](https://kenney.nl/assets/interface-sounds), [UI Audio](https://kenney.nl/assets/ui-audio) | Fichas oficiales CC0. Los enlaces de archivos obtenidos devolvieron páginas HTML, no ZIP; el servicio público de enlace actualizado respondió HTTP 403 | **Sin cotejo de los paquetes**. No afirmar que se compararon sus sonidos ni que los audios locales son Kenney. El [soporte oficial](https://kenney.nl/support) confirma CC0 para sus assets, sin identificar cuáles están en el juego. |
| Mixkit — categorías [monedas](https://mixkit.co/free-sound-effects/coin/), [espada](https://mixkit.co/free-sound-effects/sword/), [salto](https://mixkit.co/free-sound-effects/jump/), [agua](https://mixkit.co/free-sound-effects/water/), [game over](https://mixkit.co/free-sound-effects/game-over/) e [interfaz](https://mixkit.co/free-sound-effects/interface/) | Se revisaron fichas y condiciones. Las solicitudes directas de las páginas para recuperar muestras respondieron HTTP 403; no se obtuvieron audios candidatos válidos | No se asigna ningún efecto local a Mixkit. La [licencia de efectos](https://mixkit.co/license/modal/sfxFree/) permite videojuegos como producto integrado, pero prohíbe redistribuir los efectos sueltos, como stock o con archivos fuente. La [licencia de música](https://mixkit.co/license/modal/musicFree/) **excluye videojuegos**. Esta diferencia es un riesgo condicional; no demuestra que exista música Mixkit en el juego. |
| BFXR — [sitio citado](https://www.bfxr.net/) y [repositorio del proyecto](https://github.com/increpare/bfxr) | Herramienta de síntesis basada en Sfxr; el sitio no respondió en la consulta; no se encontraron parámetros/proyectos de generación asociados a los audios en Assets | No hay correspondencia verificable entre herramienta y archivo. No se inventa autor ni licencia de salida basándose en la licencia del software o en su sonido retro. |
| JSFXR — [sitio oficial](https://sfxr.me/) | Generador que permite exportación WAV y anuncia uso comercial de sus sonidos generados; ofrece guardado de parámetros | Falta el registro de creación y autor de cada sonido. La autorización de la herramienta no identifica los archivos locales ni cubre muestras importadas de terceros. |

Las búsquedas se apoyaron en nombres actuales e históricos, metadatos y temática, incluyendo `Underwater World`, `Jump1.wav`, `Stomp_Cangrejo_OMalley`, `fondo_3.mp3`, monedas, espada, agua e interfaz. No se extrajo una identidad de los demás nombres genéricos. Se compararon señales de trece archivos originales válidos (once saltos, Cannon hit y Underwater World), además de comprobar por bytes el MP3 oficial de Salty Ditty. La comparación no incluye cambios de tono/velocidad, mezclas, todo el catálogo de las plataformas ni muestras protegidas por acceso. No se intentó eludir restricciones de descarga.

### Conciliación con la auditoría anterior

El inventario histórico tenía 33 audios; el actual también contiene **33**, no 34. Los banners cambiaron de ruta a `BANNER/`, `CANGREO/pegar_cangrejo.mp3` ya no figura en Assets y se añadió `CREDITOS/Underwater World.mp3`. Se describe el estado observado y su historial, sin mover ni eliminar archivos. Los antiguos JSON/CSV siguen siendo evidencia histórica, no un registro actualizado de autores/licencias: [AUDIO-INVENTARIO.json](docs/AUDIO-INVENTARIO.json), [AUDIO-PENDIENTES.csv](docs/AUDIO-PENDIENTES.csv), [AUDIO-LICENCIAS.md](docs/AUDIO-LICENCIAS.md).

**Balance de audio:** tres coincidencias confirmadas; ninguna probable suficientemente respaldada; 30 audios no identificados. Para estos 30 siguen pendientes autor, fuente, licencia, cambios y permisos tanto para integrar en el juego como para distribuir el recurso fuente. La atribución de Salty Ditty y Menu_Select_00 no se localizó en los textos de créditos ni documentos inspeccionados de los paquetes máster; su incorporación y verificación en entregas sigue pendiente. Los créditos a Juan Cantú y Roberto González expresan responsabilidades del equipo y no sustituyen la atribución de los autores externos identificados.

### Última revisión: audios históricos, BWF/iXML y distribuciones

Se amplió el análisis con Mutagen (ID3v2.2/v2.3/v2.4 y etiquetas reconocidas), lectura de bloques RIFF/BWF/iXML y revisión de todos los contenidos de audio accesibles en la historia local de Git. **47 contenidos distintos disponibles y verificados por SHA-256:** 33 actuales y 14 retirados; se leyeron los objetos LFS existentes sin restaurarlos a Assets ni descargar historia adicional. Los nombres históricos disponibles son etiquetas de incorporación al repositorio, no necesariamente nombres originales del creador.

#### Nuevo audio confirmado: Menu_Select_00

`OmalleyLostRoute/Assets/AUDIOS/sonido_interfaz.wav` coincide **byte por byte** con `Fantasy Sound Library/Wav/Menu_Select_00.wav`: **21.428 bytes**, SHA-256 `780f10073ddd8d74325f71ac8bfa26337c6564bc9aeded0befd1cae09d719705`. La pista de búsqueda fue el nombre de región `Menu_Select_00` conservado en su bloque RIFF `regn`.

- Autor: **Little Robot Sound Factory**.
- Fuente cotejada: [Fantasy Sound Effects Library en OpenGameArt](https://opengameart.org/node/40530); [ZIP original](https://opengameart.org/sites/default/files/Fantasy%20Sound%20Library.zip).
- Licencia de esa oferta: **[CC BY 3.0](https://creativecommons.org/licenses/by/3.0/)**. Permite integrar, adaptar y distribuir, incluso comercialmente, conservando atribución, fuente y licencia e indicando cambios cuando correspondan. No aplicar a este recurso las restricciones sobre contenidos originales del juego.
- El ZIP completo recuperado tiene **31.024.230 bytes**, SHA-256 `5649523e6be5180f81141bc00f9a1597a1297f193896b7295e6ffebaeb41bb53`. La primera descarga se interrumpió; se reanudó mediante HTTP Range y se verificaron sus miembros completos. Se compararon sus 90 archivos de audio (45 MP3 y 45 WAV), excluyendo los metadatos de macOS, con los audios locales. El conjunto final ensayado fue de 103 muestras originales, más el cotejo binario independiente de Salty Ditty; no se confirmó otro de los efectos pendientes.
- La [ficha de Freesound ID 270401](https://freesound.org/people/LittleRobotSoundFactory/sounds/270401/) muestra otra oferta del mismo título bajo CC BY 4.0. La identificación binaria de esta revisión se hizo contra OpenGameArt: se registra **CC BY 3.0**, sin combinar arbitrariamente versiones ni afirmar que la descarga histórica proviniera de una cuenta concreta.

**Atribución documental incorporada:**

> “Menu_Select_00.wav”, de Little Robot Sound Factory, del paquete Fantasy Sound Effects Library: https://opengameart.org/node/40530. Licencia CC BY 3.0: https://creativecommons.org/licenses/by/3.0/. Sitio del autor indicado en la ficha: http://www.littlerobotsoundfactory.com/. Archivo incorporado como `sonido_interfaz.wav`, sin cambios de bytes respecto al WAV cotejado.

Este aviso no se ha añadido al código ni a los paquetes ya existentes. Su incorporación en las entregas, junto con la atribución de Salty Ditty, requiere una tarea posterior autorizada.

#### Nuevas pistas sin identificación concluyente

- `CANGREO/pegar_cangrejo_nuevo.wav`: iXML indica proyecto `Untitled1`, fecha `2017-04-12`, salida `Stereo Out` y `Cubase LE AI Elements`, versión `9.0.10`. No contiene autor, ficha de recurso o licencia que permita identificarlo. El nombre del software no se interpreta como titularidad ni permiso.
- `FRAGMENTOS/fragmentomapa.wav`: BWF y bloque comprimido `ResU` contienen datos de Logic Pro, duración de 1,5 s, tempo 120 y compás 4/4; no una atribución ni licencia.
- `CAÑON/cañon.wav`: conserva REAPER y fecha 2019-07-12; la comparación con Cannon hit sigue sin confirmar correspondencia.
- Los restantes nombres y etiquetas de conversión no aportaron identificadores de autor o URL original. Se conservan los hashes y estados individuales. Las diferencias entre duración del contenedor, cuadros MP3, muestras decodificadas y silencios de codificación no se tratan como prueba de identidad por sí solas.

Se compararon los **31 efectos inicialmente pendientes** con los **14 contenidos retirados**, utilizando toda la señal más corta, mono a 8 kHz, sin cambiar tono ni velocidad. No hubo identidad binaria ni una coincidencia concluyente con los retirados; el mayor valor absoluto de correlación fue aproximadamente 0,747 entre `coin_2.mp3` y el antiguo `coin_vol_1.mp3`. Esa similitud no identifica una obra ni demuestra derivación, y tampoco permite certificar que no exista ninguna transformación o muestra común.

#### Archivos retirados revisados

Las rutas son históricas; **no se restauró ni borró ningún recurso**. Su ausencia actual no elimina su presencia en la historia de Git. Salvo evidencia expresamente señalada, autor, fuente y licencia de estos antecedentes siguen sin identificar.

| Ruta histórica | Duración leída por Mutagen (s) | Etiquetas relevantes / resultado | SHA-256 |
| --- | ---: | --- | --- |
| `OmalleyLostRoute/Assets/AUDIOS/CANGREO/pegar_cangrejo.mp3` | 0.365687 | `TCON=Other` | `84945194d89d019d5b33cc619cad95265159ef69824bdf2d0f470b93d1794e3b` |
| `OmalleyLostRoute/Assets/AUDIOS/cerrar-menu.mp3` | 1.044898 | `TSSE=Lavf58.76.100` | `a6aa546586fa59cde56e80e6afc1cef31c2aa31ef68faa7ec16c44521c47940f` |
| `OmalleyLostRoute/Assets/AUDIOS/click.mp3` | 0.648000 | Sin etiquetas de autor/licencia detectadas | `62a6776808c42b5f8987551a0d87eb34ebb5431207889ae471457c0912945f9b` |
| `OmalleyLostRoute/Assets/AUDIOS/click_vol_3.mp3` | 0.600816 | `TSSE=Lavf62.3.100` | `2befc13dd2ab6758b0858246ab592dde035f5828816e009bb55ba1c5029bfe19` |
| `OmalleyLostRoute/Assets/AUDIOS/PLAYER/jump.wav` | 0.458549 | Sin etiquetas de autor/licencia detectadas | `8f4580df1df67f34806441bdaa9ac0ee05ffb21aee3530c67c88166387ab4ef0` |
| `OmalleyLostRoute/Assets/AUDIOS/Pixel_jump.mp3` | 0.261219 | Sin etiquetas de autor/licencia detectadas | `d21dda8acfce39d47ce7e4d18459b8878f99214e866082b1dec2ab19762ea47a` |
| `OmalleyLostRoute/Assets/AUDIOS/Retro_jump.mp3` | 0.470187 | Sin etiquetas de autor/licencia detectadas | `7dbb30a671638bd179eaca4bc88460f35e10e35dd45ef11706782d6c51dac60f` |
| `OmalleyLostRoute/Assets/AUDIOS/salto_omalley.mp3` | 0.496327 | `TSSE=Lavf62.3.100` | `389a1742aa72039f14f7d2ac01b271f90c83def9f0b2ba7a80fad3830f226c50` |
| `OmalleyLostRoute/Assets/Scripts/AUDIOS/pasos-2.mp3` | 0.216000 | `TSSE=Lavf58.76.100` | `ded97dc10080202a30f1c3d1f461bbe12ae068a04934079ad02e1a7377a05e0a` |
| `OmalleyLostRoute/Assets/AUDIOS/arrr (1).mp3` | 1.384490 | Sin etiquetas de autor/licencia detectadas | `c9840387e56a2528c7f8ac61ec278f2e72a902cce1a3d6c2c2dca356666896d8` |
| `OmalleyLostRoute/Assets/AUDIOS/click_vol_2.mp3` | 1.018776 | `TSSE=Lavf62.3.100` | `29cf7598cbfadc7dd8b555aae3a25f2546293a13a91746ffd6217ea81c8da705` |
| `OmalleyLostRoute/Assets/AUDIOS/salto_omalley_vol_2.mp3` | 0.705300 | Sin etiquetas de autor/licencia detectadas | `c9e60794485d4f5907465d1187ff03378fff817ee871b58e8239f60117e1bfe7` |
| `OmalleyLostRoute/Assets/AUDIOS/coin_vol_1.mp3` | 0.992653 | `TXXX:comment=http://themushroomkingdom.net`; fecha 2010-02-10; procedencia exacta y permiso sin confirmar | `5128ed28c6449a95256e11f76348cdb95160fb834f199e66f1f9fbc6e3d82fe3` |
| `OmalleyLostRoute/Assets/AUDIOS/coin_vol_2.mp3` | 0.653061 | Comentario de Clipchamp; identifica un editor, no el recurso ni su licencia | `ef9981e2c130145aeaad01aed82955e65bbc7be5682acc6287db9b7a82e1c5fe` |

La referencia de `coin_vol_1.mp3` lleva al catálogo de [The Mushroom Kingdom](https://themushroomkingdom.net/wav.shtml), que contiene sonidos de juegos comerciales; no identifica qué sonido concreto se utilizó ni acredita permiso para reutilizarlo. Se registra como **riesgo histórico pendiente**, sin atribuir automáticamente una obra o titular al MP3 y sin extenderlo a `coin.mp3`, `coin_2.mp3` u otros archivos actuales. Fue retirado en `c149bb25`; no se ha purgado de la historia.

La búsqueda de nombres históricos encontró [Pixel Jump, Lumora_Studios, Pixabay](https://pixabay.com/sound-effects/film-special-effects-pixel-jump-319167/), pero no se cotejó una descarga contra `Pixel_jump.mp3`: sigue siendo un candidato nominal, sin asignación de autor o licencia al archivo histórico. Los títulos Retro Jump, Jump y Click tienen múltiples homónimos y no identifican una fuente. Se mantienen las limitaciones de descarga de las plataformas descritas arriba; no se eludieron bloqueos ni se usaron credenciales privadas.

#### Atribución en el proyecto actual y paquetes máster

**Resultado verificable:** la atribución de Salty Ditty **no se encontró en los créditos ni en los textos/documentos inspeccionados** del proyecto actual o de los dos paquetes máster locales siguientes. Tampoco se localizó la nueva atribución de Little Robot Sound Factory. Los créditos recuperados mencionan al equipo, incluida la fila `Juan Cantú / Roberto González`, pero eso no sustituye a los autores externos.

Se inspeccionaron estáticamente, sin ejecutarlos ni modificar sus bytes, los archivos de `Omalley_Lost_Route_Entrega_Final/01_Ejecutable_Master/`:

| Paquete máster local | SHA-256 | Alcance y resultado |
| --- | --- | --- |
| `OmalleyLostRoute_v1.0.0_Windows.zip` | `44198346d403a3e98dea113ea0c7677b458828bf1499d81135a79a754e737ae3` | 223 archivos (240 entradas ZIP incluidas carpetas); 1134 cadenas extraídas de objetos y TextAssets; sin documentos con nombres README/LICENSE/NOTICE/CREDIT ni términos de atribución buscados |
| `OmalleyLostRoute.apk` | `58d3c61d380551526a4889f14ac913d423074c37682ca5247aa3470ad3646573` | 411 archivos (411 entradas ZIP incluidas carpetas); 1155 cadenas extraídas de objetos y TextAssets; sin documentos con nombres README/LICENSE/NOTICE/CREDIT ni términos de atribución buscados |

El ZIP Windows se leyó con sus escenas `level0`–`level5`, recursos, assets y ensamblados; el APK, con `assets/bin/Data/data.unity3d` descomprimido en memoria y sus metadatos IL2CPP. Se buscaron `Salty Ditty`, `Kevin MacLeod`, `incompetech` y enlaces de atribución; se recuperaron cadenas de créditos en ambos contenedores y objetos `AudioClip` llamados `fondo_3` y `sonido_interfaz`. Los nombres de AudioClip corroboran su presencia nominal, sin sustituir una comparación acústica de las pistas empaquetadas.

**Límites:** algunos MonoBehaviour no tienen un árbol de tipos completo legible; se complementó con extracción de cadenas Unity con longitud prefijada y búsquedas UTF-8/UTF-16. No se ejecutó el juego, no se certificó qué textos llegan a mostrarse y no se hizo OCR de todos los fotogramas de videos o imágenes. No se acredita identidad entre estos máster locales y los adjuntos vigentes de itch.io/GitHub; sus hashes delimitan exactamente lo revisado. Añadir un aviso al repositorio ahora no modifica estos paquetes ni subsana por sí solo entregas anteriores.

**Pendiente concreto de distribución:** incorporar y verificar las atribuciones individuales de Salty Ditty (CC BY 4.0) y Menu_Select_00 (CC BY 3.0) en los avisos/créditos que acompañen futuras entregas autorizadas, además de resolver los demás recursos pendientes. No se modificaron los paquetes para hacerlo.

#### Licencias gráficas: comprobación final

- **Mucho Pixels:** la [ficha del autor](https://muchopixels.itch.io/pirate-town-tileset-pack) permite edición e integración en productos comerciales y excluye redistribución directa o uso como logo/marca. Remite a [GameDev Market, 4.1–4.2](https://www.gamedevmarket.net/terms-conditions/): para quien adquiere la licencia, se distingue el producto integrado de compartir el recurso para uso fuera de él. **No se documentó adquisición por el equipo, versión contractual ni autorización para publicar los PNG fuente.** Se conserva el estado probable de Edificios_Exterior y el pendiente de autorización; no se presume que todo archivo vecino sea del mismo autor.
- **Omniclause:** [Spikes](https://omniclause.itch.io/spikes) permite usar y modificar los sprites en proyectos y dispensa el crédito. La [página de descarga](https://omniclause.itch.io/spikes/purchase) ofrece el archivo gratis con contribución opcional. No se encontró allí una licencia estándar ni una cláusula inequívoca de redistribución independiente del PNG: **no se declara CC0/MIT ni autorización comprobada para compartir el archivo fuente**. Sigue pendiente cotejar el original y documentar ese alcance.

Esta verificación distingue condiciones públicas y permiso efectivo del proyecto; no presume infracción confirmada ni cumplimiento completo.

## Coincidencias gráficas probables

| Archivo local | Autor / procedencia probable | Fuente y licencia documentada en la fuente | Evidencia y estado de autorización |
| --- | --- | --- | --- |
| `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Edificios_Exterior.png` | Mucho Pixels; paquete Pirate Town Tileset Pack. Vía de adquisición local desconocida; XMP remite a GameDev Market | [Ficha del autor en itch.io](https://muchopixels.itch.io/pirate-town-tileset-pack); [sitio del autor](https://www.muchopixels.com/); [condiciones indicadas en XMP](https://www.gamedevmarket.net/terms-conditions/#pro-licence) | **Probable, con evidencia fuerte:** XMP `dc:creator=Mucho Pixels`, `dc:title=mp_pirate_town_tileset_pack`, `photoshop:AuthorsPosition=Pirate Town Tileset Pack`, `dc:rights=Pro Licence`; pie visible de Mucho Pixels y BLUE PACK. La ficha permite editar e integrar en productos comerciales y prohíbe redistribuir directamente los assets. Falta archivo original, versión, licencia de adquisición y comprobante. **No se acredita permiso para entregar el PNG fuente en un repositorio público.** |
| `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/16-bit-spike-Sheet.png` | Omniclause / itch.io | [Spikes, ficha del autor](https://omniclause.itch.io/spikes) | **Probable:** nombre exacto y tamaño local de 568 bytes coinciden con la ficha. El autor permite uso y modificación en proyectos y no exige crédito; no presenta en la ficha consultada una licencia estándar que deba llamarse CC0 o MIT. Falta cotejar la descarga y aclarar el alcance de redistribución del archivo fuente. |

La ficha de Pirate Town Tileset Pack y sus condiciones se consultaron en la fecha de esta revisión. [GameDev Market, apartados 4.1–4.2](https://www.gamedevmarket.net/terms-conditions/) distingue integración en un producto de entrega/extracción del recurso para uso fuera de él. Se debe recuperar la licencia realmente adquirida por el equipo; no se afirma infracción ni se presume compra. El historial de `Edificios_Exterior.png` apunta a `ff7f4f20` (incorporación) y `37276ceb` (reorganización); el de Spikes, a `c53ab9a3`. La cuenta que incorpora esos recursos no sustituye al autor externo.

No se extiende automáticamente esta procedencia a otras imágenes de la misma carpeta. Se inspeccionaron los bloques textuales PNG de las 450 imágenes locales: se localizó XMP en Edificios_Exterior; ausencia de texto en las demás no prueba creación propia ni ausencia de derechos. Los cinco videos conservan principalmente datos de contenedor/procesado, sin atribución de autor o licencia encontrada en los metadatos leídos. Los indicios `ChatGPT Image` de `.meta` y la declaración pública de IA se mantienen en su sección; tampoco prueban que todas las imágenes sean generadas.

## Imágenes, sprites, iconos y materiales audiovisuales

No se encontró un registro completo que relacione cada imagen, sprite, icono o video con su creador, origen y autorización. Las dos coincidencias gráficas probables descritas arriba aportan indicios concretos, pero sus permisos de adquisición/distribución siguen pendientes. Se incluyen todas las imágenes locales en el anexo, sin afirmar que sean externas o propias. Esto abarca logotipo, icono de aplicación, fondos, interfaz, controles Android, personajes, enemigos y conjuntos de tienda. Los recursos originales del equipo requieren confirmación de sus creadores y de posibles fuentes incorporadas.

Los cinco MP4 se registran por separado en el anexo. Debe verificarse la autorización de imagen, música, efectos y voces integradas, incluso si una pista también existe como MP3. `docs/CREDITOS-MUSICA.md` documenta sonido integrado en la cinemática final y la relación con la música de créditos; no concede permisos de explotación.

Los recursos derivados de TextMesh Pro (atlas, materiales y shaders) y el material de bienvenida de Unity conservan sus derechos de origen. La licencia OFL de Liberation Sans no cubre automáticamente shaders, software ni otras fuentes.

## Recursos generados o asistidos por inteligencia artificial

La [declaración oficial de itch.io](https://yule-26.itch.io/omalley-lost-route), consultada el 1 de diciembre de 2026, declara gráficos generados con IA, voces generadas con IA en las cinemáticas y programación original combinada con asistencia de Codex. No identifica proveedores de voces, modelos, planes, fechas, términos aplicables ni archivos de salida.

Algunos `.meta` contienen nombres de sub-sprites con `ChatGPT Image`; se señala ese indicio en el inventario sin tratarlo como certificado. No se infiere que todas las imágenes usen el mismo proveedor ni que todo audio sea IA. Tampoco se atribuye automáticamente copyright exclusivo sobre salidas generadas.

**Pendiente:** vincular cada salida a su creador responsable, proveedor/modelo y fecha; conservar condiciones aplicables al plan usado, registros de generación y fuentes de entrada, así como autorizaciones de voz/identidad si corresponden. Revisar posibles derechos de terceros incorporados. La asistencia en código no permite descartar obligaciones sobre fragmentos externos sin analizar su procedencia.

## Paquetes y dependencias

La tabla siguiente se genera a partir de todas las entradas de `packages-lock.json`, incluidas dependencias transitivas y módulos. Ruta de declaración: `OmalleyLostRoute/Packages/manifest.json` o `packages-lock.json`; ruta de instalación local: `OmalleyLostRoute/Library/PackageCache/<paquete>@<identificador>/`. La caché no se versiona y sus rutas pueden cambiar.

Se inspeccionaron `package.json` y los avisos de licencia disponibles. El titular principal de los paquetes `com.unity.*` es Unity Technologies o su entidad indicada en cada aviso; los subcomponentes pueden tener titulares y licencias diferentes. Plataforma de procedencia: registro de paquetes Unity o módulos incluidos con el editor. Los enlaces de documentación identifican el paquete; no prueban una descarga histórica concreta.

Condiciones: para Unity Companion License, revisar su alcance para proyectos dependientes de Unity; para Unity Package Distribution License o términos del editor, aplicar el texto correspondiente. Preservar por separado avisos MIT, BSD, Apache, Boost, SGI u otros de componentes incluidos. No declarar que todos los paquetes son MIT ni que la licencia del juego los sustituye. La presencia del paquete no prueba inclusión de todos sus archivos en el ejecutable.

| Paquete y versión resuelta | Ruta local de evidencia | Plataforma / enlace | Licencia identificada | Condición y estado |
| --- | --- | --- | --- | --- |
| `com.unity.2d.animation` 16.0.1 | `OmalleyLostRoute/Library/PackageCache/com.unity.2d.animation@899988b542b9/LICENSE.md`, `OmalleyLostRoute/Library/PackageCache/com.unity.2d.animation@899988b542b9/Third Party Notices.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.2d.animation@16.0.1/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.2d.aseprite` 6.0.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.2d.aseprite@ab909e3e9b5f/LICENSE.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.2d.aseprite@6.0.0/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.2d.common` 15.0.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.2d.common@b779c433ed47/LICENSE.md`, `OmalleyLostRoute/Library/PackageCache/com.unity.2d.common@b779c433ed47/Third Party Notices.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.2d.common@15.0.0/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.2d.psdimporter` 15.0.1 | `OmalleyLostRoute/Library/PackageCache/com.unity.2d.psdimporter@e02a9153d8d9/LICENSE.md`, `OmalleyLostRoute/Library/PackageCache/com.unity.2d.psdimporter@e02a9153d8d9/Third Party Notices.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.2d.psdimporter@15.0.1/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.2d.sprite` 1.0.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.2d.sprite@947350d67f82/LICENSE.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.2d.sprite@1.0.0/index.html) | Unity Package Distribution License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.2d.spriteshape` 16.0.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.2d.spriteshape@42798c9d35d3/LICENSE.md`, `OmalleyLostRoute/Library/PackageCache/com.unity.2d.spriteshape@42798c9d35d3/Third Party Notices.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.2d.spriteshape@16.0.0/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.2d.tilemap` 1.0.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.2d.tilemap@2c6966496615/LICENSE.md`, `OmalleyLostRoute/Library/PackageCache/com.unity.2d.tilemap@2c6966496615/Third Party Notices.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.2d.tilemap@1.0.0/index.html) | Unity Package Distribution License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.2d.tilemap.extras` 9.0.1 | `OmalleyLostRoute/Library/PackageCache/com.unity.2d.tilemap.extras@9446f3c60919/LICENSE.md`, `OmalleyLostRoute/Library/PackageCache/com.unity.2d.tilemap.extras@9446f3c60919/Third Party Notices.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.2d.tilemap.extras@9.0.1/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.2d.tooling` 4.0.1 | `OmalleyLostRoute/Library/PackageCache/com.unity.2d.tooling@4e93af4036ee/LICENSE.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.2d.tooling@4.0.1/index.html) | Texto específico del paquete; revisar aviso | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.burst` 2.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.burst@2.0.0/index.html) | Sin licencia localizada; pendiente | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.collab-proxy` 2.13.6 | `OmalleyLostRoute/Library/PackageCache/com.unity.collab-proxy@4628d2ba6ea4/LICENSE.md`, `OmalleyLostRoute/Library/PackageCache/com.unity.collab-proxy@4628d2ba6ea4/Third Party Notices.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.collab-proxy@2.13.6/index.html) | Unity Package Distribution License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.collections` 6.6.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.collections@10fff0607388/LICENSE.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.collections@6.6.0/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.editorcoroutines` 6.6.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.editorcoroutines@8cd72baa102a/LICENSE.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.editorcoroutines@6.6.0/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.ext.nunit` 2.1.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.ext.nunit@0198eae3b53e/LICENSE.md`, `OmalleyLostRoute/Library/PackageCache/com.unity.ext.nunit@0198eae3b53e/Third Party Notices.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.ext.nunit@2.1.0/index.html) | Unity Package Distribution License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.graph-authoring` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.graph-authoring@1.0.0/index.html) | Sin licencia localizada; pendiente | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.ide.rider` 3.0.38 | `OmalleyLostRoute/Library/PackageCache/com.unity.ide.rider@1f60b3138684/LICENSE.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.ide.rider@3.0.38/index.html) | MIT (revisar texto y componentes) | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.ide.visualstudio` 2.0.26 | `OmalleyLostRoute/Library/PackageCache/com.unity.ide.visualstudio@a99d56dec63f/LICENSE.md`, `OmalleyLostRoute/Library/PackageCache/com.unity.ide.visualstudio@a99d56dec63f/ThirdPartyNotices.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.ide.visualstudio@2.0.26/index.html) | MIT (revisar texto y componentes) | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.inputsystem` 1.20.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.inputsystem@7a4e1a2a8194/LICENSE.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20.0/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.learn.iet-framework` 6.0.7 | `OmalleyLostRoute/Library/PackageCache/com.unity.learn.iet-framework@96330db47073/LICENSE.md`, `OmalleyLostRoute/Library/PackageCache/com.unity.learn.iet-framework@96330db47073/Third Party Notices.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.learn.iet-framework@6.0.7/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.mathematics` 1.4.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.mathematics@8306a64d0cd6/LICENSE.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.mathematics@1.4.0/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.modules.accessibility` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.accessibility@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.adaptiveperformance` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.adaptiveperformance@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.ai` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.ai@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.androidjni` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.androidjni@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.animation` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.animation@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.assetbundle` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.assetbundle@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.audio` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.audio@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.cloth` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.cloth@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.director` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.director@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.hierarchycore` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.hierarchycore@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.imageconversion` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.imageconversion@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.imgui` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.imgui@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.jsonserialize` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.jsonserialize@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.particlesystem` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.particlesystem@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.physics` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.physics@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.physics2d` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.physics2d@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.physicscore2d` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.physicscore2d@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.screencapture` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.screencapture@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.subsystems` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.subsystems@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.terrain` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.terrain@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.terrainphysics` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.terrainphysics@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.tetgen` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.tetgen@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.tilemap` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.tilemap@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.timelinefoundation` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.timelinefoundation@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.ui` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.ui@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.uielements` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.uielements@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.umbra` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.umbra@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.unityanalytics` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.unityanalytics@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.unitywebrequest` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.unitywebrequest@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.unitywebrequestassetbundle` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.unitywebrequestassetbundle@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.unitywebrequestaudio` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.unitywebrequestaudio@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.unitywebrequesttexture` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.unitywebrequesttexture@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.unitywebrequestwww` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.unitywebrequestwww@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.vectorgraphics` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.vectorgraphics@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.vehicles` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.vehicles@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.video` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.video@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.wind` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.wind@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.modules.xr` 1.0.0 | `OmalleyLostRoute/Packages/packages-lock.json` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.modules.xr@1.0.0/index.html) | Términos del editor Unity; sin LICENSE separado localizado | Revisar términos aplicables y distribución; pendiente. |
| `com.unity.nuget.mono-cecil` 1.11.6 | `OmalleyLostRoute/Library/PackageCache/com.unity.nuget.mono-cecil@ecb9724e46ff/LICENSE.md`, `OmalleyLostRoute/Library/PackageCache/com.unity.nuget.mono-cecil@ecb9724e46ff/Third Party Notices.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.nuget.mono-cecil@1.11.6/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.profiling.core` 1.0.3 | `OmalleyLostRoute/Library/PackageCache/com.unity.profiling.core@8a49f7027d06/LICENSE.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.profiling.core@1.0.3/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.render-pipelines.core` 17.6.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.render-pipelines.core@a14850be21a6/LICENSE.md`, `OmalleyLostRoute/Library/PackageCache/com.unity.render-pipelines.core@a14850be21a6/THIRD PARTY NOTICES.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.render-pipelines.core@17.6.0/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.render-pipelines.universal` 17.6.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.render-pipelines.universal@1e1cf3dcbd40/LICENSE.md`, `OmalleyLostRoute/Library/PackageCache/com.unity.render-pipelines.universal@1e1cf3dcbd40/Third Party Notices.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.6.0/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.render-pipelines.universal-config` 17.6.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.render-pipelines.universal-config@561422b74439/LICENSE.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal-config@17.6.0/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.searcher` 4.9.5 | `OmalleyLostRoute/Library/PackageCache/com.unity.searcher@a463122f2c00/LICENSE.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.searcher@4.9.5/index.html) | Texto específico del paquete; revisar aviso | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.settings-manager` 2.1.1 | `OmalleyLostRoute/Library/PackageCache/com.unity.settings-manager@0b8638c5ce86/LICENSE.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.settings-manager@2.1.1/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.shadergraph` 17.6.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.shadergraph@96a7923f6bed/LICENSE.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.6.0/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.test-framework` 1.8.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.test-framework@7a3849e09bd0/LICENSE.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.test-framework@1.8.0/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.test-framework.performance` 6.6.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.test-framework.performance@0a60b857a52e/LICENSE.md`, `OmalleyLostRoute/Library/PackageCache/com.unity.test-framework.performance@0a60b857a52e/Third Party Notices.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.test-framework.performance@6.6.0/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.testtools.codecoverage` 1.3.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.testtools.codecoverage@19a841221620/LICENSE.md`, `OmalleyLostRoute/Library/PackageCache/com.unity.testtools.codecoverage@19a841221620/Third Party Notices.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.testtools.codecoverage@1.3.0/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.timeline` 6.6.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.timeline@c56d56b0070b/LICENSE.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.timeline@6.6.0/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.ugui` 2.6.0 | `OmalleyLostRoute/Library/PackageCache/com.unity.ugui@0f30cee369f3/LICENSE.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.ugui@2.6.0/index.html) | Unity Companion License | Aviso local localizado; distribución y avisos de la entrega pendientes. |
| `com.unity.visualscripting` 1.9.12 | `OmalleyLostRoute/Library/PackageCache/com.unity.visualscripting@4edfcc09512f/LICENSE.md`, `OmalleyLostRoute/Library/PackageCache/com.unity.visualscripting@4edfcc09512f/Third Party Notices.md` | Unity / [paquete](https://docs.unity3d.com/Packages/com.unity.visualscripting@1.9.12/index.html) | Unity Package Distribution License | Aviso local localizado; distribución y avisos de la entrega pendientes. |

### Subcomponentes con avisos separados

Se localizaron los avisos siguientes. Cada uno puede contener varios titulares, licencias y textos obligatorios; esta enumeración no los sustituye. Antes de distribuir debe determinarse qué componentes llegan a cada build y acompañar los avisos exigidos por sus licencias. Los textos completos permanecen en las rutas locales indicadas; no se certifica aquí que ya estén incluidos en las descargas.

| Paquete | Componentes identificados en su aviso | Ruta del aviso completo |
| --- | --- | --- |
| `com.unity.2d.animation` | Clipper; Eigen; libigl | `OmalleyLostRoute/Library/PackageCache/com.unity.2d.animation@899988b542b9/Third Party Notices.md` |
| `com.unity.2d.common` | cdt2d | `OmalleyLostRoute/Library/PackageCache/com.unity.2d.common@b779c433ed47/Third Party Notices.md` |
| `com.unity.2d.psdimporter` | Photoshop PSD FileType Plugin for Paint.NET; Yet Another PSD Parser | `OmalleyLostRoute/Library/PackageCache/com.unity.2d.psdimporter@e02a9153d8d9/Third Party Notices.md` |
| `com.unity.2d.spriteshape` | LibTessDotNet | `OmalleyLostRoute/Library/PackageCache/com.unity.2d.spriteshape@42798c9d35d3/Third Party Notices.md` |
| `com.unity.2d.tilemap` | Bresenham's Line Algorithm in C# | `OmalleyLostRoute/Library/PackageCache/com.unity.2d.tilemap@2c6966496615/Third Party Notices.md` |
| `com.unity.2d.tilemap.extras` | Line Brush public static IEnumerable GetPointsOnLine(Vector2Int p1, Vector2Int p2); Line Brush; Animation Tile; Coordinate Brush; Weighted Random Tile; Rule Tile Editor; Weighted Random Tile; Rule Override Tile; Rule Override Tile Editor; Rule Tile; Rule Tile Editor; Custom Rule Tile; Create Asset Menus; Rule Tile; Rule Tile Editor | `OmalleyLostRoute/Library/PackageCache/com.unity.2d.tilemap.extras@9446f3c60919/Third Party Notices.md` |
| `com.unity.collab-proxy` | File System Watcher; Zlib64; LZ4 Library/LZ4x64; Antlr3/Antlr; Log4Net | `OmalleyLostRoute/Library/PackageCache/com.unity.collab-proxy@4628d2ba6ea4/Third Party Notices.md` |
| `com.unity.ext.nunit` | Nunit 3.5 | `OmalleyLostRoute/Library/PackageCache/com.unity.ext.nunit@0198eae3b53e/Third Party Notices.md` |
| `com.unity.ide.visualstudio` | VSWhere; benbuck/EnvDTE | `OmalleyLostRoute/Library/PackageCache/com.unity.ide.visualstudio@a99d56dec63f/ThirdPartyNotices.md` |
| `com.unity.learn.iet-framework` | SerializableCallback; SearchableEnum | `OmalleyLostRoute/Library/PackageCache/com.unity.learn.iet-framework@96330db47073/Third Party Notices.md` |
| `com.unity.nuget.mono-cecil` | Mono.Cecil | `OmalleyLostRoute/Library/PackageCache/com.unity.nuget.mono-cecil@ecb9724e46ff/Third Party Notices.md` |
| `com.unity.render-pipelines.core` | RadeonRays 4.1; Bullet Physics SDK; Sobol sampler | `OmalleyLostRoute/Library/PackageCache/com.unity.render-pipelines.core@a14850be21a6/THIRD PARTY NOTICES.md` |
| `com.unity.render-pipelines.universal` | FXAA3_11.h (renamed to FXAA3_11.hlsl) | `OmalleyLostRoute/Library/PackageCache/com.unity.render-pipelines.universal@1e1cf3dcbd40/Third Party Notices.md` |
| `com.unity.test-framework.performance` | Perfolizer | `OmalleyLostRoute/Library/PackageCache/com.unity.test-framework.performance@0a60b857a52e/Third Party Notices.md` |
| `com.unity.testtools.codecoverage` | **ReportGenerator**; **OpenCover**; **Cyclomatic Complexity calculation from MonoTools**; **Mono.Reflection**; **SixLabors.Fonts**, **SixLabors.ImageSharp** | `OmalleyLostRoute/Library/PackageCache/com.unity.testtools.codecoverage@19a841221620/Third Party Notices.md` |
| `com.unity.visualscripting` | AQN Parser; Deep Copy; DotNetZip; FatCow Icons; Full Serializer; Iconmonstr Icons; MD4 Managed Implementation; Reorderable List; SQLite; SQLite .NET; YamlDotNet; Ensure.That; NCalc; Antlr 3 Runtime | `OmalleyLostRoute/Library/PackageCache/com.unity.visualscripting@4edfcc09512f/Third Party Notices.md` |

## Pendientes y posibles conflictos

1. **Georgia Bold:** posible redistribución de una fuente propietaria sin autorización documentada. Distinguir uso de texto renderizado de entrega del archivo TTF y de atlas derivados. Recuperar licencia específica o decidir una sustitución en una tarea posterior autorizada.
2. **Audio, imágenes y videos:** quedan 30 audios sin identificar y numerosos recursos gráficos/audiovisuales pendientes. Las dos músicas y el efecto de interfaz confirmados, y las dos coincidencias gráficas probables se detallan arriba; no se generaliza su estado al resto. En particular, revisar los recursos de Mucho Pixels y la distribución de PNG fuente. Gratuidad y finalidad educativa no sustituyen permisos de distribución. Las licencias pueden distinguir incorporación al juego y entrega de archivos sueltos en un repositorio público.
3. **Atribución:** Salty Ditty está identificado bajo la oferta oficial CC BY 4.0 y Menu_Select_00 bajo la descarga cotejada CC BY 3.0. Conservar ambas atribuciones individuales e incorporarlas/verificarlas en las entregas; para otros recursos CC BY que se identifiquen, conservar autor, título cuando corresponda, URL, licencia y cambios. Si aparece CC BY-NC, revisar su alcance antes de monetización o uso comercial; no asumir compatibilidad por publicar gratis. No se ha probado que un archivo concreto tenga esa licencia.
4. **IA:** faltan términos históricos, trazabilidad de entradas/salidas y autorizaciones de voces cuando procedan. No se certifica titularidad ni ausencia de similitud con obras ajenas.
5. **Paquetes:** conservar avisos principales y de subcomponentes según lo efectivamente distribuido. La revisión del proyecto no certifica el contenido de los ZIP/APK publicados.
6. **Licencia propuesta:** sus restricciones deben quedar limitadas a contenidos originales de titulares que la aprueben. No deben impedir derechos OFL, CC0 u otros concedidos por terceros. No publicar el borrador sin aprobación de los titulares.

Para cerrar cada pendiente: aportar archivo original o hash, ficha de descarga, autor/titular, licencia y versión/fecha, comprobante o permiso si corresponde, modificaciones realizadas y condiciones de distribución tanto del juego como del recurso fuente. Registrar evidencia por ruta; un agradecimiento genérico no basta. No se declara una infracción confirmada ni cumplimiento legal completo.

## Inventario individual de multimedia

Las rutas son relativas a la raíz de Git. Para todas las filas **P**, autor/titular, plataforma, enlace original y licencia están **no documentados**, salvo indicio expresamente señalado; condiciones de uso/distribución **no comprobadas**. Debe confirmarse si el recurso es original, externo, derivado o generado. **OFL** remite al registro de Liberation Sans; **G** al pendiente de Georgia; **C** al cañón de fuente no identificada tras contrastar Cannon hit. **Confirmada/Probable** remiten a los registros de investigación anteriores. Cada archivo se registra aunque no haya referencias serializadas detectadas.

| Nombre | Ruta | Estado / evidencia |
| --- | --- | --- |
| Agua.mp3 | `OmalleyLostRoute/Assets/AUDIOS/Agua.mp3` | P — pendiente de procedencia, licencia y distribución |
| Agua2.mp3 | `OmalleyLostRoute/Assets/AUDIOS/Agua2.mp3` | P — pendiente de procedencia, licencia y distribución |
| Agua3.mp3 | `OmalleyLostRoute/Assets/AUDIOS/Agua3.mp3` | P — pendiente de procedencia, licencia y distribución |
| inicio_partida.mp3 | `OmalleyLostRoute/Assets/AUDIOS/AUDIOS_Roberto/AUDIOS_Roberto/01_Interfaz_y_partida/inicio_partida.mp3` | P — pendiente de procedencia, licencia y distribución |
| cangrejo_volteado.mp3 | `OmalleyLostRoute/Assets/AUDIOS/AUDIOS_Roberto/AUDIOS_Roberto/02_Combate_y_enemigos/cangrejo_volteado.mp3` | P — pendiente de procedencia, licencia y distribución |
| espada_ataque.mp3 | `OmalleyLostRoute/Assets/AUDIOS/AUDIOS_Roberto/AUDIOS_Roberto/02_Combate_y_enemigos/espada_ataque.mp3` | P — pendiente de procedencia, licencia y distribución |
| golpe_cangrejo.mp3 | `OmalleyLostRoute/Assets/AUDIOS/AUDIOS_Roberto/AUDIOS_Roberto/02_Combate_y_enemigos/golpe_cangrejo.mp3` | P — pendiente de procedencia, licencia y distribución |
| muerte_omalley.mp3 | `OmalleyLostRoute/Assets/AUDIOS/AUDIOS_Roberto/AUDIOS_Roberto/02_Combate_y_enemigos/muerte_omalley.mp3` | P — pendiente de procedencia, licencia y distribución |
| bolsa_monedas_dobles.mp3 | `OmalleyLostRoute/Assets/AUDIOS/AUDIOS_Roberto/AUDIOS_Roberto/03_Monedas_y_logros/bolsa_monedas_dobles.mp3` | P — pendiente de procedencia, licencia y distribución |
| logro_monedas_dobles.mp3 | `OmalleyLostRoute/Assets/AUDIOS/AUDIOS_Roberto/AUDIOS_Roberto/03_Monedas_y_logros/logro_monedas_dobles.mp3` | P — pendiente de procedencia, licencia y distribución |
| banner_aparece.mp3 | `OmalleyLostRoute/Assets/AUDIOS/BANNER/banner_aparece.mp3` | P — pendiente de procedencia, licencia y distribución |
| banner_desaparece.mp3 | `OmalleyLostRoute/Assets/AUDIOS/BANNER/banner_desaparece.mp3` | P — pendiente de procedencia, licencia y distribución |
| boton.mp3 | `OmalleyLostRoute/Assets/AUDIOS/BOTONES/boton.mp3` | P — pendiente de procedencia, licencia y distribución |
| muerte_cangrejo.mp3 | `OmalleyLostRoute/Assets/AUDIOS/CANGREO/muerte_cangrejo.mp3` | P — pendiente de procedencia, licencia y distribución |
| pegar_cangrejo_nuevo.wav | `OmalleyLostRoute/Assets/AUDIOS/CANGREO/pegar_cangrejo_nuevo.wav` | P — pendiente de procedencia, licencia y distribución |
| Stomp_Cangrejo_OMalley.mp3 | `OmalleyLostRoute/Assets/AUDIOS/CANGREO/Stomp_Cangrejo_OMalley.mp3` | P — pendiente de procedencia, licencia y distribución |
| cañon.wav | `OmalleyLostRoute/Assets/AUDIOS/CAÑON/cañon.wav` | C — **No identificada**; comparación con Cannon hit no confirma correspondencia; licencia y permisos pendientes |
| bolsa_monedas.mp3 | `OmalleyLostRoute/Assets/AUDIOS/COLECCIONABLES/bolsa_monedas.mp3` | P — pendiente de procedencia, licencia y distribución |
| coin.mp3 | `OmalleyLostRoute/Assets/AUDIOS/COLECCIONABLES/coin.mp3` | P — pendiente de procedencia, licencia y distribución |
| coin_2.mp3 | `OmalleyLostRoute/Assets/AUDIOS/COLECCIONABLES/coin_2.mp3` | P — pendiente de procedencia, licencia y distribución |
| escudo.mp3 | `OmalleyLostRoute/Assets/AUDIOS/COLECCIONABLES/escudo.mp3` | P — pendiente de procedencia, licencia y distribución |
| escudo_vol_2.mp3 | `OmalleyLostRoute/Assets/AUDIOS/COLECCIONABLES/escudo_vol_2.mp3` | P — pendiente de procedencia, licencia y distribución |
| Underwater World.mp3 | `OmalleyLostRoute/Assets/AUDIOS/CREDITOS/Underwater World.mp3` | **Confirmada** — Indieteur según OpenGameArt; JamMusix en ID3; CC0 1.0; igualdad de bytes/SHA-256 |
| sonido_espada.mp3 | `OmalleyLostRoute/Assets/AUDIOS/ESPADA/sonido_espada.mp3` | P — pendiente de procedencia, licencia y distribución |
| fondo_3.mp3 | `OmalleyLostRoute/Assets/AUDIOS/FONDO/fondo_3.mp3` | **Confirmada** — Salty Ditty, Kevin MacLeod; oferta oficial CC BY 4.0; igualdad de bytes/SHA-256; atribución de entregas pendiente |
| muerte_vol_1.mp3 | `OmalleyLostRoute/Assets/AUDIOS/FONDO/muerte_vol_1.mp3` | P — pendiente de procedencia, licencia y distribución |
| fragmentomapa.wav | `OmalleyLostRoute/Assets/AUDIOS/FRAGMENTOS/fragmentomapa.wav` | P — pendiente de procedencia, licencia y distribución |
| logro.mp3 | `OmalleyLostRoute/Assets/AUDIOS/FRAGMENTOS/logro.mp3` | P — pendiente de procedencia, licencia y distribución |
| llegada_meta.mp3 | `OmalleyLostRoute/Assets/AUDIOS/META/llegada_meta.mp3` | P — pendiente de procedencia, licencia y distribución |
| Jump1.wav | `OmalleyLostRoute/Assets/AUDIOS/PLAYER/Jump1.wav` | P — pendiente de procedencia, licencia y distribución |
| pasos-1.mp3 | `OmalleyLostRoute/Assets/AUDIOS/PLAYER/pasos-1.mp3` | P — pendiente de procedencia, licencia y distribución |
| muerte_serpiente.mp3 | `OmalleyLostRoute/Assets/AUDIOS/SERPIENTE/muerte_serpiente.mp3` | P — pendiente de procedencia, licencia y distribución |
| sonido_interfaz.wav | `OmalleyLostRoute/Assets/AUDIOS/sonido_interfaz.wav` | **Confirmada** — Menu_Select_00, Little Robot Sound Factory; CC BY 3.0; igualdad binaria; atribución de entregas pendiente |
| Agacharse.png | `OmalleyLostRoute/Assets/CONTROLES_ANDROID/Resources/ControlesAndroid/Agacharse.png` | P — pendiente de procedencia, licencia y distribución |
| Ataque.png | `OmalleyLostRoute/Assets/CONTROLES_ANDROID/Resources/ControlesAndroid/Ataque.png` | P — pendiente de procedencia, licencia y distribución |
| Derecha.png | `OmalleyLostRoute/Assets/CONTROLES_ANDROID/Resources/ControlesAndroid/Derecha.png` | P — pendiente de procedencia, licencia y distribución |
| Izquierda.png | `OmalleyLostRoute/Assets/CONTROLES_ANDROID/Resources/ControlesAndroid/Izquierda.png` | P — pendiente de procedencia, licencia y distribución |
| Salto.png | `OmalleyLostRoute/Assets/CONTROLES_ANDROID/Resources/ControlesAndroid/Salto.png` | P — pendiente de procedencia, licencia y distribución |
| Android_adaptive_background.png | `OmalleyLostRoute/Assets/ICONOS/Android_adaptive_background.png` | P — pendiente de procedencia, licencia y distribución |
| Android_adaptive_foreground.png | `OmalleyLostRoute/Assets/ICONOS/Android_adaptive_foreground.png` | P — pendiente de procedencia, licencia y distribución |
| Android_background_ajustado.png | `OmalleyLostRoute/Assets/ICONOS/Android_background_ajustado.png` | P — pendiente de procedencia, licencia y distribución |
| Android_foreground_ajustado.png | `OmalleyLostRoute/Assets/ICONOS/Android_foreground_ajustado.png` | P — pendiente de procedencia, licencia y distribución |
| botones_andorid.png | `OmalleyLostRoute/Assets/IMAGENES/botones_andorid.png` | P — pendiente de procedencia, licencia y distribución |
| abajo_azul.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoAzul/abajo_azul.png` | P — pendiente de procedencia, licencia y distribución |
| ahogado_azul.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoAzul/ahogado_azul.png` | P — pendiente de procedencia, licencia y distribución |
| atacar_azul.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoAzul/atacar_azul.png` | P — pendiente de procedencia, licencia y distribución |
| caminando_azul.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoAzul/caminando_azul.png` | P — pendiente de procedencia, licencia y distribución |
| corriendo_azul.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoAzul/corriendo_azul.png` | P — pendiente de procedencia, licencia y distribución |
| en_espera_azul.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoAzul/en_espera_azul.png` | P — pendiente de procedencia, licencia y distribución |
| ataque_escudo_azul.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoAzul/Escudo/ataque_escudo_azul.png` | P — pendiente de procedencia, licencia y distribución |
| corriendo_escudo_azul.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoAzul/Escudo/corriendo_escudo_azul.png` | P — pendiente de procedencia, licencia y distribución |
| en_espera_escudo_azul.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoAzul/Escudo/en_espera_escudo_azul.png` | P — pendiente de procedencia, licencia y distribución |
| salto_escudo_azul.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoAzul/Escudo/salto_escudo_azul.png` | P — pendiente de procedencia, licencia y distribución |
| muerte_azul.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoAzul/muerte_azul.png` | P — pendiente de procedencia, licencia y distribución |
| saltar_azul.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoAzul/saltar_azul.png` | P — pendiente de procedencia, licencia y distribución |
| subiendo_2_azul.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoAzul/subiendo_2_azul.png` | P — pendiente de procedencia, licencia y distribución |
| subiendo_azul.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoAzul/subiendo_azul.png` | P — pendiente de procedencia, licencia y distribución |
| abajo_carmesi.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoCarmesi/abajo_carmesi.png` | P — pendiente de procedencia, licencia y distribución |
| ahogado_carmesi.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoCarmesi/ahogado_carmesi.png` | P — pendiente de procedencia, licencia y distribución |
| atacar_carmesi.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoCarmesi/atacar_carmesi.png` | P — pendiente de procedencia, licencia y distribución |
| caminando_carmesi.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoCarmesi/caminando_carmesi.png` | P — pendiente de procedencia, licencia y distribución |
| corriendo_carmesi.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoCarmesi/corriendo_carmesi.png` | P — pendiente de procedencia, licencia y distribución |
| en_espera_carmesi.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoCarmesi/en_espera_carmesi.png` | P — pendiente de procedencia, licencia y distribución |
| ataque_escudo_carmesi.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoCarmesi/Escudo/ataque_escudo_carmesi.png` | P — pendiente de procedencia, licencia y distribución |
| corriendo_escudo_carmesi.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoCarmesi/Escudo/corriendo_escudo_carmesi.png` | P — pendiente de procedencia, licencia y distribución |
| en_espera_escudo_carmesi.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoCarmesi/Escudo/en_espera_escudo_carmesi.png` | P — pendiente de procedencia, licencia y distribución |
| salto_escudo_carmesi.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoCarmesi/Escudo/salto_escudo_carmesi.png` | P — pendiente de procedencia, licencia y distribución |
| muerte_carmesi.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoCarmesi/muerte_carmesi.png` | P — pendiente de procedencia, licencia y distribución |
| saltar_carmesi.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoCarmesi/saltar_carmesi.png` | P — pendiente de procedencia, licencia y distribución |
| subiendo_2_carmesi.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoCarmesi/subiendo_2_carmesi.png` | P — pendiente de procedencia, licencia y distribución |
| subiendo_carmesi.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoCarmesi/subiendo_carmesi.png` | P — pendiente de procedencia, licencia y distribución |
| abajo_imperial.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoImperial/abajo_imperial.png` | P — pendiente de procedencia, licencia y distribución |
| ahogado_imperial.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoImperial/ahogado_imperial.png` | P — pendiente de procedencia, licencia y distribución |
| atacar_imperial.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoImperial/atacar_imperial.png` | P — pendiente de procedencia, licencia y distribución |
| caminando_imperial.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoImperial/caminando_imperial.png` | P — pendiente de procedencia, licencia y distribución |
| corriendo_imperial.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoImperial/corriendo_imperial.png` | P — pendiente de procedencia, licencia y distribución |
| en_espera_imperial.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoImperial/en_espera_imperial.png` | P — pendiente de procedencia, licencia y distribución |
| ataque_escudo_imperial.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoImperial/Escudo/ataque_escudo_imperial.png` | P — pendiente de procedencia, licencia y distribución |
| corriendo_escudo_imperial.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoImperial/Escudo/corriendo_escudo_imperial.png` | P — pendiente de procedencia, licencia y distribución |
| en_espera_escudo_imperial.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoImperial/Escudo/en_espera_escudo_imperial.png` | P — pendiente de procedencia, licencia y distribución |
| salto_escudo_imperial.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoImperial/Escudo/salto_escudo_imperial.png` | P — pendiente de procedencia, licencia y distribución |
| muerte_imperial.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoImperial/muerte_imperial.png` | P — pendiente de procedencia, licencia y distribución |
| saltar_imperial.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoImperial/saltar_imperial.png` | P — pendiente de procedencia, licencia y distribución |
| subiendo_2_imperial.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoImperial/subiendo_2_imperial.png` | P — pendiente de procedencia, licencia y distribución |
| subiendo_imperial.png | `OmalleyLostRoute/Assets/IMAGENES/ConjuntosTienda/ConjuntoImperial/subiendo_imperial.png` | P — pendiente de procedencia, licencia y distribución |
| btn_saltar_cinematica.png | `OmalleyLostRoute/Assets/IMAGENES/FINAL/btn_saltar_cinematica.png` | P — pendiente de procedencia, licencia y distribución |
| CinematicaFinal_OMalley.mp4 | `OmalleyLostRoute/Assets/IMAGENES/FINAL/CinematicaFinal_OMalley.mp4` | P — pendiente de procedencia, licencia y distribución |
| icono_de_app.png | `OmalleyLostRoute/Assets/IMAGENES/icono_de_app.png` | P — pendiente de procedencia, licencia y distribución |
| fondo_pirata.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/fondo_pirata.png` | P — pendiente de procedencia, licencia y distribución |
| bandera_pirata_caida.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/CUEVA_PIRATA/bandera_pirata_caida.png` | P — pendiente de procedencia, licencia y distribución |
| bandera_pirata_fija.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/CUEVA_PIRATA/bandera_pirata_fija.png` | P — pendiente de procedencia, licencia y distribución |
| cueva_pirata.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/CUEVA_PIRATA/cueva_pirata.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_ATTACK_000.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/ATTACK/1_entity_000_ATTACK_000.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_ATTACK_001.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/ATTACK/1_entity_000_ATTACK_001.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_ATTACK_002.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/ATTACK/1_entity_000_ATTACK_002.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_ATTACK_003.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/ATTACK/1_entity_000_ATTACK_003.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_ATTACK_004.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/ATTACK/1_entity_000_ATTACK_004.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_ATTACK_005.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/ATTACK/1_entity_000_ATTACK_005.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_ATTACK_006.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/ATTACK/1_entity_000_ATTACK_006.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_DIE_000.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/DIE/1_entity_000_DIE_000.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_DIE_001.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/DIE/1_entity_000_DIE_001.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_DIE_002.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/DIE/1_entity_000_DIE_002.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_DIE_003.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/DIE/1_entity_000_DIE_003.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_DIE_004.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/DIE/1_entity_000_DIE_004.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_DIE_005.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/DIE/1_entity_000_DIE_005.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_DIE_006.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/DIE/1_entity_000_DIE_006.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_HURT_000.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/HURT/1_entity_000_HURT_000.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_HURT_001.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/HURT/1_entity_000_HURT_001.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_HURT_002.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/HURT/1_entity_000_HURT_002.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_HURT_003.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/HURT/1_entity_000_HURT_003.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_HURT_004.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/HURT/1_entity_000_HURT_004.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_HURT_005.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/HURT/1_entity_000_HURT_005.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_HURT_006.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/HURT/1_entity_000_HURT_006.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_IDLE_000.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/IDLE/1_entity_000_IDLE_000.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_IDLE_001.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/IDLE/1_entity_000_IDLE_001.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_IDLE_002.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/IDLE/1_entity_000_IDLE_002.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_IDLE_003.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/IDLE/1_entity_000_IDLE_003.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_IDLE_004.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/IDLE/1_entity_000_IDLE_004.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_IDLE_005.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/IDLE/1_entity_000_IDLE_005.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_IDLE_006.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/IDLE/1_entity_000_IDLE_006.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_JUMP_000.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/JUMP/1_entity_000_JUMP_000.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_JUMP_001.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/JUMP/1_entity_000_JUMP_001.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_JUMP_002.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/JUMP/1_entity_000_JUMP_002.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_JUMP_003.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/JUMP/1_entity_000_JUMP_003.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_JUMP_004.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/JUMP/1_entity_000_JUMP_004.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_JUMP_005.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/JUMP/1_entity_000_JUMP_005.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_JUMP_006.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/JUMP/1_entity_000_JUMP_006.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_RUN_000.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/RUN/1_entity_000_RUN_000.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_RUN_001.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/RUN/1_entity_000_RUN_001.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_RUN_002.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/RUN/1_entity_000_RUN_002.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_RUN_003.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/RUN/1_entity_000_RUN_003.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_RUN_004.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/RUN/1_entity_000_RUN_004.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_RUN_005.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/RUN/1_entity_000_RUN_005.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_RUN_006.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/RUN/1_entity_000_RUN_006.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_WALK_000.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/WALK/1_entity_000_WALK_000.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_WALK_001.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/WALK/1_entity_000_WALK_001.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_WALK_002.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/WALK/1_entity_000_WALK_002.png` | P — pendiente de procedencia, licencia y distribución |
| 1_entity_000_WALK_003.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LALO/WALK/1_entity_000_WALK_003.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_ATTACK_000.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/ATTACK/2_entity_000_ATTACK_000.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_ATTACK_001.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/ATTACK/2_entity_000_ATTACK_001.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_ATTACK_002.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/ATTACK/2_entity_000_ATTACK_002.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_ATTACK_003.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/ATTACK/2_entity_000_ATTACK_003.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_ATTACK_004.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/ATTACK/2_entity_000_ATTACK_004.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_ATTACK_005.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/ATTACK/2_entity_000_ATTACK_005.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_ATTACK_006.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/ATTACK/2_entity_000_ATTACK_006.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_DIE_000.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/DIE/2_entity_000_DIE_000.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_DIE_001.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/DIE/2_entity_000_DIE_001.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_DIE_002.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/DIE/2_entity_000_DIE_002.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_DIE_003.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/DIE/2_entity_000_DIE_003.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_DIE_004.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/DIE/2_entity_000_DIE_004.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_DIE_005.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/DIE/2_entity_000_DIE_005.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_DIE_006.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/DIE/2_entity_000_DIE_006.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_HURT_000.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/HURT/2_entity_000_HURT_000.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_HURT_001.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/HURT/2_entity_000_HURT_001.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_HURT_002.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/HURT/2_entity_000_HURT_002.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_HURT_003.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/HURT/2_entity_000_HURT_003.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_HURT_004.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/HURT/2_entity_000_HURT_004.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_HURT_005.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/HURT/2_entity_000_HURT_005.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_HURT_006.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/HURT/2_entity_000_HURT_006.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_IDLE_000.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/IDLE/2_entity_000_IDLE_000.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_IDLE_001.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/IDLE/2_entity_000_IDLE_001.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_IDLE_002.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/IDLE/2_entity_000_IDLE_002.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_IDLE_003.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/IDLE/2_entity_000_IDLE_003.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_IDLE_004.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/IDLE/2_entity_000_IDLE_004.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_IDLE_005.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/IDLE/2_entity_000_IDLE_005.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_IDLE_006.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/IDLE/2_entity_000_IDLE_006.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_JUMP_000.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/JUMP/2_entity_000_JUMP_000.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_JUMP_001.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/JUMP/2_entity_000_JUMP_001.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_JUMP_002.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/JUMP/2_entity_000_JUMP_002.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_JUMP_003.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/JUMP/2_entity_000_JUMP_003.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_JUMP_004.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/JUMP/2_entity_000_JUMP_004.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_JUMP_005.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/JUMP/2_entity_000_JUMP_005.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_JUMP_006.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/JUMP/2_entity_000_JUMP_006.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_RUN_000.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/RUN/2_entity_000_RUN_000.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_RUN_001.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/RUN/2_entity_000_RUN_001.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_RUN_002.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/RUN/2_entity_000_RUN_002.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_RUN_003.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/RUN/2_entity_000_RUN_003.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_RUN_004.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/RUN/2_entity_000_RUN_004.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_RUN_005.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/RUN/2_entity_000_RUN_005.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_RUN_006.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/RUN/2_entity_000_RUN_006.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_WALK_000.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/WALK/2_entity_000_WALK_000.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_WALK_001.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/WALK/2_entity_000_WALK_001.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_WALK_002.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/WALK/2_entity_000_WALK_002.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_WALK_003.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/WALK/2_entity_000_WALK_003.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_WALK_004.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/WALK/2_entity_000_WALK_004.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_WALK_005.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/WALK/2_entity_000_WALK_005.png` | P — pendiente de procedencia, licencia y distribución |
| 2_entity_000_WALK_006.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/MAPA/ENEMIGOS/PIRATA_LISA/WALK/2_entity_000_WALK_006.png` | P — pendiente de procedencia, licencia y distribución |
| 16-bit-spike-Sheet.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/16-bit-spike-Sheet.png` | **Probable** — Omniclause / Spikes; nombre y tamaño concordantes; permiso particular de ficha; cotejo y redistribución fuente pendientes |
| Anclas_y_Canones.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Anclas_y_Canones.png` | P — pendiente de procedencia, licencia y distribución |
| Banderas.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Banderas.png` | P — pendiente de procedencia, licencia y distribución |
| Barriles_y_Cajas.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Barriles_y_Cajas.png` | P — pendiente de procedencia, licencia y distribución |
| bola_canon.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/bola_canon.png` | P — pendiente de procedencia, licencia y distribución |
| Casas Piratas en Cuadrícula Pixel Art.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Casas Piratas en Cuadrícula Pixel Art.png` | P — pendiente de procedencia, licencia y distribución |
| cuadro.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/cuadro.png` | P — pendiente de procedencia, licencia y distribución |
| cuerda 1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/cuerda 1.png` | P — pendiente de procedencia, licencia y distribución |
| cuerda.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/cuerda.png` | P — pendiente de procedencia, licencia y distribución |
| Decoracion_Interiores.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Decoracion_Interiores.png` | P — pendiente de procedencia, licencia y distribución |
| Edificios_Exterior.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Edificios_Exterior.png` | **Probable** — Mucho Pixels / Pirate Town Tileset Pack; XMP y firma visible; Pro Licence; adquisición y redistribución fuente pendientes |
| escalera.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/escalera.png` | P — pendiente de procedencia, licencia y distribución |
| escaleras.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/escaleras.png` | P — pendiente de procedencia, licencia y distribución |
| Estructuras piratas de muelle en píxeles.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Estructuras piratas de muelle en píxeles.png` | P — pendiente de procedencia, licencia y distribución |
| Fondos_y_Sombras.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Fondos_y_Sombras.png` | P — pendiente de procedencia, licencia y distribución |
| Grúa_del_Muelle.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Grúa_del_Muelle.png` | P — pendiente de procedencia, licencia y distribución |
| Letreros_y_Postes.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Letreros_y_Postes.png` | P — pendiente de procedencia, licencia y distribución |
| Mapa_Completo.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Mapa_Completo.png` | P — pendiente de procedencia, licencia y distribución |
| Mastiles_y_Velas.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Mastiles_y_Velas.png` | P — pendiente de procedencia, licencia y distribución |
| plataformas.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/plataformas.png` | P — pendiente de procedencia, licencia y distribución |
| Plataformas_y_Escaleras.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Plataformas_y_Escaleras.png` | P — pendiente de procedencia, licencia y distribución |
| postes.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/postes.png` | P — pendiente de procedencia, licencia y distribución |
| puente.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/puente.png` | P — pendiente de procedencia, licencia y distribución |
| Puertas.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Puertas.png` | P — pendiente de procedencia, licencia y distribución |
| Puesto_Mercado.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Puesto_Mercado.png` | P — pendiente de procedencia, licencia y distribución |
| Redes_y_Cuerdas.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Redes_y_Cuerdas.png` | P — pendiente de procedencia, licencia y distribución |
| Terreno.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Terreno.png` | P — pendiente de procedencia, licencia y distribución |
| Tiburon.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Tiburon.png` | P — pendiente de procedencia, licencia y distribución |
| Tiburon_Espera.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Tiburon_Espera.png` | P — pendiente de procedencia, licencia y distribución |
| Vegetacion.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Vegetacion.png` | P — pendiente de procedencia, licencia y distribución |
| Ventanas.png | `OmalleyLostRoute/Assets/IMAGENES/ISLAPIRATA_2/Tiles/Tilesets_Piratas/Ventanas.png` | P — pendiente de procedencia, licencia y distribución |
| fondo_tesoro.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATESORO_3/fondo_tesoro.png` | P — pendiente de procedencia, licencia y distribución |
| cuerda.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATESORO_3/TILES/cuerda.png` | P — pendiente de procedencia, licencia y distribución |
| elementos_decoraciones.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATESORO_3/TILES/elementos_decoraciones.png` | P — pendiente de procedencia, licencia y distribución |
| madera.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATESORO_3/TILES/madera.png` | P — pendiente de procedencia, licencia y distribución |
| madera_2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATESORO_3/TILES/madera_2.png` | P — pendiente de procedencia, licencia y distribución |
| palmeras.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATESORO_3/TILES/palmeras.png` | P — pendiente de procedencia, licencia y distribución |
| palmeras_2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATESORO_3/TILES/palmeras_2.png` | P — pendiente de procedencia, licencia y distribución |
| rocas.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATESORO_3/TILES/rocas.png` | P — pendiente de procedencia, licencia y distribución |
| Tiles_1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATESORO_3/TILES/Tiles_1.png` | P — pendiente de procedencia, licencia y distribución |
| Tiles_2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATESORO_3/TILES/Tiles_2.png` | P — pendiente de procedencia, licencia y distribución |
| Tiles_3.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATESORO_3/TILES/Tiles_3.png` | P — pendiente de procedencia, licencia y distribución |
| Tiles_4.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATESORO_3/TILES/Tiles_4.png` | P — pendiente de procedencia, licencia y distribución |
| cuerda.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/COMPLETOS/cuerda.png` | P — pendiente de procedencia, licencia y distribución |
| elementos_decoraciones.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/COMPLETOS/elementos_decoraciones.png` | P — pendiente de procedencia, licencia y distribución |
| madera.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/COMPLETOS/madera.png` | P — pendiente de procedencia, licencia y distribución |
| madera_2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/COMPLETOS/madera_2.png` | P — pendiente de procedencia, licencia y distribución |
| palmeras.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/COMPLETOS/palmeras.png` | P — pendiente de procedencia, licencia y distribución |
| palmeras_2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/COMPLETOS/palmeras_2.png` | P — pendiente de procedencia, licencia y distribución |
| rocas.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/COMPLETOS/rocas.png` | P — pendiente de procedencia, licencia y distribución |
| bandera_tamaño_grande.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/OBJ_MADERA/bandera_tamaño_grande.png` | P — pendiente de procedencia, licencia y distribución |
| bandera_tamaño_pequeño.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/OBJ_MADERA/bandera_tamaño_pequeño.png` | P — pendiente de procedencia, licencia y distribución |
| barril_forma_1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/OBJ_MADERA/barril_forma_1.png` | P — pendiente de procedencia, licencia y distribución |
| caja.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/OBJ_MADERA/caja.png` | P — pendiente de procedencia, licencia y distribución |
| escaleras_1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/OBJ_MADERA/escaleras_1.png` | P — pendiente de procedencia, licencia y distribución |
| puente_forma_1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/OBJ_MADERA/puente_forma_1.png` | P — pendiente de procedencia, licencia y distribución |
| puente_forma_2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/OBJ_MADERA/puente_forma_2.png` | P — pendiente de procedencia, licencia y distribución |
| palmera.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/PLANTAS/palmera.png` | P — pendiente de procedencia, licencia y distribución |
| palmera_tamaño_grande.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/PLANTAS/palmera_tamaño_grande.png` | P — pendiente de procedencia, licencia y distribución |
| palmera_tamaño_mediano.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/PLANTAS/palmera_tamaño_mediano.png` | P — pendiente de procedencia, licencia y distribución |
| pasto_1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/PLANTAS/pasto_1.png` | P — pendiente de procedencia, licencia y distribución |
| pasto_2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/PLANTAS/pasto_2.png` | P — pendiente de procedencia, licencia y distribución |
| pasto_forma_1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/PLANTAS/pasto_forma_1.png` | P — pendiente de procedencia, licencia y distribución |
| pasto_forma_2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/PLANTAS/pasto_forma_2.png` | P — pendiente de procedencia, licencia y distribución |
| piedra_pasto_forma_1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/PLANTAS/piedra_pasto_forma_1.png` | P — pendiente de procedencia, licencia y distribución |
| piedra_pasto_forma_2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/PLANTAS/piedra_pasto_forma_2.png` | P — pendiente de procedencia, licencia y distribución |
| piedra_pasto_forma_3.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/DECORACIONES/PLANTAS/piedra_pasto_forma_3.png` | P — pendiente de procedencia, licencia y distribución |
| cangrejo_ataque.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ENEMIGOS/CANGREJOS/cangrejo_ataque.png` | P — pendiente de procedencia, licencia y distribución; indicio de ChatGPT Image en .meta, sin registro original |
| Cangrejo_Caminar_Izquierda 1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ENEMIGOS/CANGREJOS/Cangrejo_Caminar_Izquierda 1.png` | P — pendiente de procedencia, licencia y distribución |
| Cangrejo_Caminar_Izquierda.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ENEMIGOS/CANGREJOS/Cangrejo_Caminar_Izquierda.png` | P — pendiente de procedencia, licencia y distribución |
| cangrejo_muerte.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ENEMIGOS/CANGREJOS/cangrejo_muerte.png` | P — pendiente de procedencia, licencia y distribución |
| cangrejo_volteado.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ENEMIGOS/CANGREJOS/cangrejo_volteado.png` | P — pendiente de procedencia, licencia y distribución |
| cangrejo_volteado_vol2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ENEMIGOS/CANGREJOS/cangrejo_volteado_vol2.png` | P — pendiente de procedencia, licencia y distribución |
| muerte_pez_naranja 1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ENEMIGOS/PECES/muerte_pez_naranja 1.png` | P — pendiente de procedencia, licencia y distribución |
| muerte_pez_naranja.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ENEMIGOS/PECES/muerte_pez_naranja.png` | P — pendiente de procedencia, licencia y distribución |
| muerte_pez_verde.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ENEMIGOS/PECES/muerte_pez_verde.png` | P — pendiente de procedencia, licencia y distribución |
| pezsalto.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ENEMIGOS/PECES/pezsalto.png` | P — pendiente de procedencia, licencia y distribución |
| PezSalto_Verde.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ENEMIGOS/PECES/PezSalto_Verde.png` | P — pendiente de procedencia, licencia y distribución |
| Serpiente_Ataque_Mordida.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ENEMIGOS/SERPIENTE/Serpiente_Ataque_Mordida.png` | P — pendiente de procedencia, licencia y distribución |
| serpiente_izquierda_derecha.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ENEMIGOS/SERPIENTE/serpiente_izquierda_derecha.png` | P — pendiente de procedencia, licencia y distribución |
| Serpiente_Muerte.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ENEMIGOS/SERPIENTE/Serpiente_Muerte.png` | P — pendiente de procedencia, licencia y distribución |
| Serpiente_Reposo.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ENEMIGOS/SERPIENTE/Serpiente_Reposo.png` | P — pendiente de procedencia, licencia y distribución |
| Serpiente_salto_arriba.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ENEMIGOS/SERPIENTE/Serpiente_salto_arriba.png` | P — pendiente de procedencia, licencia y distribución |
| Banner_de_Isla_Fallida.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HAS_PERDIDO/Banner_de_Isla_Fallida.png` | P — pendiente de procedencia, licencia y distribución |
| marco_perdio 1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HAS_PERDIDO/marco_perdio 1.png` | P — pendiente de procedencia, licencia y distribución |
| muerte_agua.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HAS_PERDIDO/muerte_agua.png` | P — pendiente de procedencia, licencia y distribución |
| muerte_cangrejo.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HAS_PERDIDO/muerte_cangrejo.png` | P — pendiente de procedencia, licencia y distribución |
| muerte_estructura.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HAS_PERDIDO/muerte_estructura.png` | P — pendiente de procedencia, licencia y distribución |
| muerte_pirata.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HAS_PERDIDO/muerte_pirata.png` | P — pendiente de procedencia, licencia y distribución |
| muerte_serpiente .png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HAS_PERDIDO/muerte_serpiente .png` | P — pendiente de procedencia, licencia y distribución |
| reintentar_1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HAS_PERDIDO/reintentar_1.png` | P — pendiente de procedencia, licencia y distribución |
| fondo_0.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HUD/fondo_0.png` | P — pendiente de procedencia, licencia y distribución |
| banner_pausa.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HUD/HUD_PAUSA/banner_pausa.png` | P — pendiente de procedencia, licencia y distribución |
| continuar_2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HUD/HUD_PAUSA/continuar_2.png` | P — pendiente de procedencia, licencia y distribución |
| dormir_1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HUD/HUD_PAUSA/dormir_1.png` | P — pendiente de procedencia, licencia y distribución |
| dormir_2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HUD/HUD_PAUSA/dormir_2.png` | P — pendiente de procedencia, licencia y distribución |
| icono_pausa.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HUD/HUD_PAUSA/icono_pausa.png` | P — pendiente de procedencia, licencia y distribución |
| icono_play.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HUD/HUD_PAUSA/icono_play.png` | P — pendiente de procedencia, licencia y distribución |
| marco_2_pausa.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HUD/HUD_PAUSA/marco_2_pausa.png` | P — pendiente de procedencia, licencia y distribución |
| menu_principal_2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HUD/HUD_PAUSA/menu_principal_2.png` | P — pendiente de procedencia, licencia y distribución |
| reintentar_1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HUD/HUD_PAUSA/reintentar_1.png` | P — pendiente de procedencia, licencia y distribución |
| tienda.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HUD/HUD_PAUSA/tienda.png` | P — pendiente de procedencia, licencia y distribución |
| HUD_fragmentos.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HUD/HUD_PIEZAS_MAPA/HUD_fragmentos.png` | P — pendiente de procedencia, licencia y distribución |
| numeros_fragmentos.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HUD/HUD_PIEZAS_MAPA/numeros_fragmentos.png` | P — pendiente de procedencia, licencia y distribución |
| corazon_lleno.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HUD/HUD_VIDAS/corazon_lleno.png` | P — pendiente de procedencia, licencia y distribución |
| corazon_vacio.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HUD/HUD_VIDAS/corazon_vacio.png` | P — pendiente de procedencia, licencia y distribución |
| marco_hud.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/HUD/HUD_VIDAS/marco_hud.png` | P — pendiente de procedencia, licencia y distribución |
| banner_isla_completada.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ISLA_COMPLETADA/banner_isla_completada.png` | P — pendiente de procedencia, licencia y distribución |
| gano_1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ISLA_COMPLETADA/gano_1.png` | P — pendiente de procedencia, licencia y distribución |
| gano_2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ISLA_COMPLETADA/gano_2.png` | P — pendiente de procedencia, licencia y distribución |
| gano_3.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ISLA_COMPLETADA/gano_3.png` | P — pendiente de procedencia, licencia y distribución |
| marco_complletadoo.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ISLA_COMPLETADA/marco_complletadoo.png` | P — pendiente de procedencia, licencia y distribución |
| menu_principal.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ISLA_COMPLETADA/menu_principal.png` | P — pendiente de procedencia, licencia y distribución |
| monedas_2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ISLA_COMPLETADA/monedas_2.png` | P — pendiente de procedencia, licencia y distribución |
| partes_mapa.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ISLA_COMPLETADA/partes_mapa.png` | P — pendiente de procedencia, licencia y distribución |
| reintentar_1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ISLA_COMPLETADA/reintentar_1.png` | P — pendiente de procedencia, licencia y distribución |
| siguiente 1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ISLA_COMPLETADA/siguiente 1.png` | P — pendiente de procedencia, licencia y distribución |
| tienda_1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ISLA_COMPLETADA/tienda_1.png` | P — pendiente de procedencia, licencia y distribución |
| tienda_2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/ISLA_COMPLETADA/tienda_2.png` | P — pendiente de procedencia, licencia y distribución |
| banner_mision_completada.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/BANNER_MISION/banner_mision_completada.png` | P — pendiente de procedencia, licencia y distribución |
| banner_tu_mision.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/BANNER_MISION/banner_tu_mision.png` | P — pendiente de procedencia, licencia y distribución |
| bandera_cae.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/CUEVA/bandera_cae.png` | P — pendiente de procedencia, licencia y distribución |
| bandera_fija.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/CUEVA/bandera_fija.png` | P — pendiente de procedencia, licencia y distribución |
| cueva.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/CUEVA/cueva.png` | P — pendiente de procedencia, licencia y distribución |
| ataque_escudo.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/ESCUDO/ataque_escudo.png` | P — pendiente de procedencia, licencia y distribución |
| banner_escudo.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/ESCUDO/banner_escudo.png` | P — pendiente de procedencia, licencia y distribución |
| barra_escudo.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/ESCUDO/barra_escudo.png` | P — pendiente de procedencia, licencia y distribución |
| corriendo_escudo.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/ESCUDO/corriendo_escudo.png` | P — pendiente de procedencia, licencia y distribución |
| en_espera_escudo.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/ESCUDO/en_espera_escudo.png` | P — pendiente de procedencia, licencia y distribución |
| escudo.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/ESCUDO/escudo.png` | P — pendiente de procedencia, licencia y distribución |
| ficha_barras_vacia.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/ESCUDO/ficha_barras_vacia.png` | P — pendiente de procedencia, licencia y distribución |
| salto_escudo.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/ESCUDO/salto_escudo.png` | P — pendiente de procedencia, licencia y distribución |
| fragento_4.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/FRAGMENTOS/fragento_4.png` | P — pendiente de procedencia, licencia y distribución |
| fragmento_1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/FRAGMENTOS/fragmento_1.png` | P — pendiente de procedencia, licencia y distribución |
| fragmento_2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/FRAGMENTOS/fragmento_2.png` | P — pendiente de procedencia, licencia y distribución |
| fragmento_3.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/FRAGMENTOS/fragmento_3.png` | P — pendiente de procedencia, licencia y distribución |
| pieza_1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/FRAGMENTOS/pieza_1.png` | P — pendiente de procedencia, licencia y distribución |
| banner_monedas.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/MONEDAS/banner_monedas.png` | P — pendiente de procedencia, licencia y distribución |
| barra_monedas.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/MONEDAS/barra_monedas.png` | P — pendiente de procedencia, licencia y distribución |
| ficha_barras_vacia.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/MONEDAS/ficha_barras_vacia.png` | P — pendiente de procedencia, licencia y distribución |
| moneda.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/MONEDAS/moneda.png` | P — pendiente de procedencia, licencia y distribución |
| monedas_dobles.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/MONEDAS/monedas_dobles.png` | P — pendiente de procedencia, licencia y distribución |
| saco_dinero.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/MAPA/MONEDAS/saco_dinero.png` | P — pendiente de procedencia, licencia y distribución |
| abajo.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/PLAYER/abajo.png` | P — pendiente de procedencia, licencia y distribución |
| ahogado.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/PLAYER/ahogado.png` | P — pendiente de procedencia, licencia y distribución |
| atacar.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/PLAYER/atacar.png` | P — pendiente de procedencia, licencia y distribución |
| caminando.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/PLAYER/caminando.png` | P — pendiente de procedencia, licencia y distribución |
| corriendo.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/PLAYER/corriendo.png` | P — pendiente de procedencia, licencia y distribución |
| en_espera.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/PLAYER/en_espera.png` | P — pendiente de procedencia, licencia y distribución |
| muerte.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/PLAYER/muerte.png` | P — pendiente de procedencia, licencia y distribución |
| saltar.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/PLAYER/saltar.png` | P — pendiente de procedencia, licencia y distribución |
| subiendo.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/PLAYER/subiendo.png` | P — pendiente de procedencia, licencia y distribución |
| subiendo_2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/PLAYER/subiendo_2.png` | P — pendiente de procedencia, licencia y distribución |
| ladrillo.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/ladrillo.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles1.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles1.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles10.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles10.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles11.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles11.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles12.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles12.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles13.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles13.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles14.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles14.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles15.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles15.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles16.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles16.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles17.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles17.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles18.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles18.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles19.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles19.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles2.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles2.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles20.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles20.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles21.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles21.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles22.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles22.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles23.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles23.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles24.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles24.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles25.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles25.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles26.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles26.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles27.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles27.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles28.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles28.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles29.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles29.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles3.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles3.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles30.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles30.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles31.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles31.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles32.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles32.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles33.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles33.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles34.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles34.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles35.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles35.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles36.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles36.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles37.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles37.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles38.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles38.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles39.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles39.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles4.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles4.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles40.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles40.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles41.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles41.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles42.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles42.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles43.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles43.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles44.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles44.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles5.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles5.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles6.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles6.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles7.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles7.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles8.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles8.png` | P — pendiente de procedencia, licencia y distribución |
| TinyTropicalTiles9.png | `OmalleyLostRoute/Assets/IMAGENES/ISLATROPICAL_1/TILES/INDIVIDUALES/TinyTropicalTiles9.png` | P — pendiente de procedencia, licencia y distribución |
| ajustes_barra.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/AJUSTES/ajustes_barra.png` | P — pendiente de procedencia, licencia y distribución |
| ajustes_barra_verde.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/AJUSTES/ajustes_barra_verde.png` | P — pendiente de procedencia, licencia y distribución |
| ajustes_boton_barra.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/AJUSTES/ajustes_boton_barra.png` | P — pendiente de procedencia, licencia y distribución |
| ajustes_pergamino.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/AJUSTES/ajustes_pergamino.png` | P — pendiente de procedencia, licencia y distribución |
| btn_regresar_menu.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/AJUSTES/btn_regresar_menu.png` | P — pendiente de procedencia, licencia y distribución |
| btn_regresar_menu_verde.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/AJUSTES/btn_regresar_menu_verde.png` | P — pendiente de procedencia, licencia y distribución |
| btn_restaurar_ajustes.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/AJUSTES/btn_restaurar_ajustes.png` | P — pendiente de procedencia, licencia y distribución |
| btn_verde_restaurar_ajustes.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/AJUSTES/btn_verde_restaurar_ajustes.png` | P — pendiente de procedencia, licencia y distribución |
| FondoAjustesAnimado.mp4 | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/AJUSTES/FondoAjustesAnimado.mp4` | P — pendiente de procedencia, licencia y distribución |
| musica.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/AJUSTES/musica.png` | P — pendiente de procedencia, licencia y distribución |
| separador_ajustes.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/AJUSTES/separador_ajustes.png` | P — pendiente de procedencia, licencia y distribución |
| vol_general.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/AJUSTES/vol_general.png` | P — pendiente de procedencia, licencia y distribución |
| btn_ajustes_pantalla_inicio.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/btn_ajustes_pantalla_inicio.png` | P — pendiente de procedencia, licencia y distribución |
| btn_ajustes_verde_pantalla_inicio.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/btn_ajustes_verde_pantalla_inicio.png` | P — pendiente de procedencia, licencia y distribución |
| btn_creditos_pantalla_inicio.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/btn_creditos_pantalla_inicio.png` | P — pendiente de procedencia, licencia y distribución |
| btn_creditos_verde_pantalla_inicio.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/btn_creditos_verde_pantalla_inicio.png` | P — pendiente de procedencia, licencia y distribución |
| btn_jugar_pantalla_inicio.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/btn_jugar_pantalla_inicio.png` | P — pendiente de procedencia, licencia y distribución |
| btn_jugar_verde_pantalla_inicio.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/btn_jugar_verde_pantalla_inicio.png` | P — pendiente de procedencia, licencia y distribución |
| btn_tienda_pantalla_inicio.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/btn_tienda_pantalla_inicio.png` | P — pendiente de procedencia, licencia y distribución |
| btn_tienda_verde_pantalla_inicio.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/btn_tienda_verde_pantalla_inicio.png` | P — pendiente de procedencia, licencia y distribución |
| bandera_pirata_transparent.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/bandera_pirata_transparent.png` | P — pendiente de procedencia, licencia y distribución |
| barco_transparent.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/barco_transparent.png` | P — pendiente de procedencia, licencia y distribución |
| barrel_back_transparent.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/barrel_back_transparent.png` | P — pendiente de procedencia, licencia y distribución |
| barrel_fg_left_transparent.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/barrel_fg_left_transparent.png` | P — pendiente de procedencia, licencia y distribución |
| barrel_fg_right_transparent.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/barrel_fg_right_transparent.png` | P — pendiente de procedencia, licencia y distribución |
| btn_regresar_menu.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/btn_regresar_menu.png` | P — pendiente de procedencia, licencia y distribución |
| btn_regresar_menu_verde.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/btn_regresar_menu_verde.png` | P — pendiente de procedencia, licencia y distribución |
| crates_transparent.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/crates_transparent.png` | P — pendiente de procedencia, licencia y distribución |
| Creditos_OMalley.mp4 | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/Creditos_OMalley.mp4` | P — pendiente de procedencia, licencia y distribución |
| doble polvo.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/doble polvo.png` | P — pendiente de procedencia, licencia y distribución |
| farol_+_caja_transparent.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/farol_+_caja_transparent.png` | P — pendiente de procedencia, licencia y distribución |
| fondo_original_limpio_mar_cielo.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/fondo_original_limpio_mar_cielo.png` | P — pendiente de procedencia, licencia y distribución |
| fondo_sin_boton.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/fondo_sin_boton.png` | P — pendiente de procedencia, licencia y distribución |
| georgiab.ttf | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/FUENTES/georgiab.ttf` | G — autorización de redistribución pendiente |
| home_leaves_transparent.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/home_leaves_transparent.png` | P — pendiente de procedencia, licencia y distribución |
| pergamino_transparent.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/pergamino_transparent.png` | P — pendiente de procedencia, licencia y distribución |
| pirata_juan.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/pirata_juan.png` | P — pendiente de procedencia, licencia y distribución |
| pirata_roberto.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/pirata_roberto.png` | P — pendiente de procedencia, licencia y distribución |
| pirata_yuleisy.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/pirata_yuleisy.png` | P — pendiente de procedencia, licencia y distribución |
| polvo.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/polvo.png` | P — pendiente de procedencia, licencia y distribución |
| poste_bambu_bandera.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/poste_bambu_bandera.png` | P — pendiente de procedencia, licencia y distribución |
| poste_bambu_pergamino.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/poste_bambu_pergamino.png` | P — pendiente de procedencia, licencia y distribución |
| poste_muelle_madera.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/poste_muelle_madera.png` | P — pendiente de procedencia, licencia y distribución |
| puente_completo_transparente.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/puente_completo_transparente.png` | P — pendiente de procedencia, licencia y distribución |
| separador_creditos.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/separador_creditos.png` | P — pendiente de procedencia, licencia y distribución |
| tablon_transparent.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/CREDITOS/tablon_transparent.png` | P — pendiente de procedencia, licencia y distribución |
| creditos.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/creditos.png` | P — pendiente de procedencia, licencia y distribución |
| creditos_verde_1.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/creditos_verde_1.png` | P — pendiente de procedencia, licencia y distribución |
| divisor_pantalla_inicio.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/divisor_pantalla_inicio.png` | P — pendiente de procedencia, licencia y distribución |
| FondoMenuAnimado.mp4 | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/FondoMenuAnimado.mp4` | P — pendiente de procedencia, licencia y distribución |
| btn_regresar_menu.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/ISLAS/btn_regresar_menu.png` | P — pendiente de procedencia, licencia y distribución |
| btn_regresar_menu_verde.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/ISLAS/btn_regresar_menu_verde.png` | P — pendiente de procedencia, licencia y distribución |
| FondoAjustesAnimado.mp4 | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/ISLAS/FondoAjustesAnimado.mp4` | P — pendiente de procedencia, licencia y distribución |
| isla_pirata_bloq.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/ISLAS/isla_pirata_bloq.png` | P — pendiente de procedencia, licencia y distribución |
| isla_pirata_elige.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/ISLAS/isla_pirata_elige.png` | P — pendiente de procedencia, licencia y distribución |
| isla_tesoro_bloq.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/ISLAS/isla_tesoro_bloq.png` | P — pendiente de procedencia, licencia y distribución |
| isla_tesoro_elige.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/ISLAS/isla_tesoro_elige.png` | P — pendiente de procedencia, licencia y distribución |
| isla_tropical_bloq.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/ISLAS/isla_tropical_bloq.png` | P — pendiente de procedencia, licencia y distribución |
| isla_tropical_elige.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/ISLAS/isla_tropical_elige.png` | P — pendiente de procedencia, licencia y distribución |
| islas_completada.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/ISLAS/islas_completada.png` | P — pendiente de procedencia, licencia y distribución |
| islas_no_completadas.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/ISLAS/islas_no_completadas.png` | P — pendiente de procedencia, licencia y distribución |
| pergamino_islas.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/ISLAS/pergamino_islas.png` | P — pendiente de procedencia, licencia y distribución |
| islas.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/islas.png` | P — pendiente de procedencia, licencia y distribución |
| islas_verde.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/islas_verde.png` | P — pendiente de procedencia, licencia y distribución |
| logo.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/logo.png` | P — pendiente de procedencia, licencia y distribución |
| barra_dorada.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/PANTALLA_ESPERA/barra_dorada.png` | P — pendiente de procedencia, licencia y distribución |
| barra_gris.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/PANTALLA_ESPERA/barra_gris.png` | P — pendiente de procedencia, licencia y distribución |
| espera_1.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/PANTALLA_ESPERA/espera_1.png` | P — pendiente de procedencia, licencia y distribución |
| espera_2.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/PANTALLA_ESPERA/espera_2.png` | P — pendiente de procedencia, licencia y distribución |
| frase_1.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/PANTALLA_ESPERA/frase_1.png` | P — pendiente de procedencia, licencia y distribución |
| frase_2.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/PANTALLA_ESPERA/frase_2.png` | P — pendiente de procedencia, licencia y distribución |
| HUD_ESPERA.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/PANTALLA_ESPERA/HUD_ESPERA.png` | P — pendiente de procedencia, licencia y distribución |
| 1000.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/1000.png` | P — pendiente de procedencia, licencia y distribución |
| 500.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/500.png` | P — pendiente de procedencia, licencia y distribución |
| 750.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/750.png` | P — pendiente de procedencia, licencia y distribución |
| azul.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/azul.png` | P — pendiente de procedencia, licencia y distribución |
| banner_azul.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/banner_azul.png` | P — pendiente de procedencia, licencia y distribución |
| banner_carmesi.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/banner_carmesi.png` | P — pendiente de procedencia, licencia y distribución |
| banner_clasico.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/banner_clasico.png` | P — pendiente de procedencia, licencia y distribución |
| banner_imperial.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/banner_imperial.png` | P — pendiente de procedencia, licencia y distribución |
| banner_monedas_insuficientes.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/banner_monedas_insuficientes.png` | P — pendiente de procedencia, licencia y distribución |
| banner_texto_conjunto_azul.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/banner_texto_conjunto_azul.png` | P — pendiente de procedencia, licencia y distribución |
| banner_texto_conjunto_carmesi.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/banner_texto_conjunto_carmesi.png` | P — pendiente de procedencia, licencia y distribución |
| banner_texto_conjunto_clasico.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/banner_texto_conjunto_clasico.png` | P — pendiente de procedencia, licencia y distribución |
| banner_texto_conjunto_imperial.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/banner_texto_conjunto_imperial.png` | P — pendiente de procedencia, licencia y distribución |
| base_colocado.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/base_colocado.png` | P — pendiente de procedencia, licencia y distribución |
| carmesi.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/carmesi.png` | P — pendiente de procedencia, licencia y distribución |
| clasico.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/clasico.png` | P — pendiente de procedencia, licencia y distribución |
| dinero_juntado.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/dinero_juntado.png` | P — pendiente de procedencia, licencia y distribución |
| equipado.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/equipado.png` | P — pendiente de procedencia, licencia y distribución |
| equipar_tienda.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/equipar_tienda.png` | P — pendiente de procedencia, licencia y distribución |
| imperial.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/imperial.png` | P — pendiente de procedencia, licencia y distribución |
| marco_personaje.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/marco_personaje.png` | P — pendiente de procedencia, licencia y distribución |
| marco_tienda.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/marco_tienda.png` | P — pendiente de procedencia, licencia y distribución |
| marco_vista_previa.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/marco_vista_previa.png` | P — pendiente de procedencia, licencia y distribución |
| obtenido.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/obtenido.png` | P — pendiente de procedencia, licencia y distribución |
| resplandor_dorado.png | `OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/TIENDA/resplandor_dorado.png` | P — pendiente de procedencia, licencia y distribución |
| btn_ajustes_cafe_alineado.png | `OmalleyLostRoute/Assets/MenuArcadeExclusivo/SpritesCorregidos/btn_ajustes_cafe_alineado.png` | P — pendiente de procedencia, licencia y distribución |
| btn_ajustes_verde_alineado.png | `OmalleyLostRoute/Assets/MenuArcadeExclusivo/SpritesCorregidos/btn_ajustes_verde_alineado.png` | P — pendiente de procedencia, licencia y distribución |
| btn_jugar_cafe_alineado.png | `OmalleyLostRoute/Assets/MenuArcadeExclusivo/SpritesCorregidos/btn_jugar_cafe_alineado.png` | P — pendiente de procedencia, licencia y distribución |
| btn_jugar_verde_alineado.png | `OmalleyLostRoute/Assets/MenuArcadeExclusivo/SpritesCorregidos/btn_jugar_verde_alineado.png` | P — pendiente de procedencia, licencia y distribución |
| btn_tienda_cafe_alineado.png | `OmalleyLostRoute/Assets/MenuArcadeExclusivo/SpritesCorregidos/btn_tienda_cafe_alineado.png` | P — pendiente de procedencia, licencia y distribución |
| btn_tienda_verde_alineado.png | `OmalleyLostRoute/Assets/MenuArcadeExclusivo/SpritesCorregidos/btn_tienda_verde_alineado.png` | P — pendiente de procedencia, licencia y distribución |
| LiberationSans.ttf | `OmalleyLostRoute/Assets/TextMesh Pro/Fonts/LiberationSans.ttf` | OFL — licencia documentada localmente; ver tabla de fuentes |
| 2d-template.png | `OmalleyLostRoute/Assets/Welcome/2d-template.png` | P — pendiente de procedencia, licencia y distribución |

## Otros archivos con procedencia externa o derivada por revisar

Se registran individualmente los recursos de TextMesh Pro y bienvenida que no son multimedia del anexo. Su presencia en carpetas conocidas es un indicio, no una autorización independiente. Titular/procedencia probable: Unity y los titulares de los componentes de TextMesh Pro; fuente: integración del editor/paquetes. El enlace de adquisición exacto y la correspondencia de versiones no están documentados. Condiciones: conservar avisos aplicables; no extender OFL a software. Estado: pendiente de cotejar con la versión original del paquete y de verificar la distribución.

| Archivo | Ruta | Estado |
| --- | --- | --- |
| LiberationSans - OFL.txt | `OmalleyLostRoute/Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt` | Pendiente de cotejo de procedencia y licencia del componente |
| LiberationSans SDF - Drop Shadow.mat | `OmalleyLostRoute/Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Drop Shadow.mat` | Pendiente de cotejo de procedencia y licencia del componente |
| LiberationSans SDF - Fallback.asset | `OmalleyLostRoute/Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Fallback.asset` | Pendiente de cotejo de procedencia y licencia del componente |
| LiberationSans SDF - Outline.mat | `OmalleyLostRoute/Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat` | Pendiente de cotejo de procedencia y licencia del componente |
| LiberationSans SDF.asset | `OmalleyLostRoute/Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset` | Pendiente de cotejo de procedencia y licencia del componente |
| LineBreaking Following Characters.txt | `OmalleyLostRoute/Assets/TextMesh Pro/Resources/LineBreaking Following Characters.txt` | Pendiente de cotejo de procedencia y licencia del componente |
| LineBreaking Leading Characters.txt | `OmalleyLostRoute/Assets/TextMesh Pro/Resources/LineBreaking Leading Characters.txt` | Pendiente de cotejo de procedencia y licencia del componente |
| Default Style Sheet.asset | `OmalleyLostRoute/Assets/TextMesh Pro/Resources/Style Sheets/Default Style Sheet.asset` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP Settings.asset | `OmalleyLostRoute/Assets/TextMesh Pro/Resources/TMP Settings.asset` | Pendiente de cotejo de procedencia y licencia del componente |
| SDFFunctions.hlsl | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/SDFFunctions.hlsl` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_Bitmap-Custom-Atlas.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_Bitmap-Custom-Atlas.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_Bitmap-Mobile.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_Bitmap-Mobile.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_Bitmap.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_Bitmap.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF Overlay.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF Overlay.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF SpaceWarp.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF SpaceWarp.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF SSD SpaceWarp.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF SSD SpaceWarp.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF SSD.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF SSD.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF-HDRP LIT.shadergraph | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF-HDRP LIT.shadergraph` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF-HDRP UNLIT.shadergraph | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF-HDRP UNLIT.shadergraph` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF-Mobile Masking.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF-Mobile Masking.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF-Mobile Overlay.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF-Mobile Overlay.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF-Mobile SpaceWarp.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF-Mobile SpaceWarp.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF-Mobile SSD SpaceWarp.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF-Mobile SSD SpaceWarp.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF-Mobile SSD.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF-Mobile SSD.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF-Mobile-2-Pass.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF-Mobile-2-Pass.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF-Mobile.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF-Mobile.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF-Surface-Mobile.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF-Surface-Mobile.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF-Surface.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF-Surface.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF-URP Lit.shadergraph | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF-URP Lit.shadergraph` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF-URP Unlit.shadergraph | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF-URP Unlit.shadergraph` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_SDF.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_SDF.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMP_Sprite.shader | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMP_Sprite.shader` | Pendiente de cotejo de procedencia y licencia del componente |
| TMPro.cginc | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMPro.cginc` | Pendiente de cotejo de procedencia y licencia del componente |
| TMPro_Mobile.cginc | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMPro_Mobile.cginc` | Pendiente de cotejo de procedencia y licencia del componente |
| TMPro_Properties.cginc | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMPro_Properties.cginc` | Pendiente de cotejo de procedencia y licencia del componente |
| TMPro_Surface.cginc | `OmalleyLostRoute/Assets/TextMesh Pro/Shaders/TMPro_Surface.cginc` | Pendiente de cotejo de procedencia y licencia del componente |
| NewWelcomePage.asset | `OmalleyLostRoute/Assets/Welcome/NewWelcomePage.asset` | Pendiente de cotejo de procedencia y licencia del componente |
| TutorialProjectSettings.asset | `OmalleyLostRoute/Assets/Welcome/TutorialProjectSettings.asset` | Pendiente de cotejo de procedencia y licencia del componente |
| Unity.2D.Welcome.asmdef | `OmalleyLostRoute/Assets/Welcome/Unity.2D.Welcome.asmdef` | Pendiente de cotejo de procedencia y licencia del componente |
| Welcome2DScript.asset | `OmalleyLostRoute/Assets/Welcome/Welcome2DScript.asset` | Pendiente de cotejo de procedencia y licencia del componente |
| Welcome2DScript.cs | `OmalleyLostRoute/Assets/Welcome/Welcome2DScript.cs` | Pendiente de cotejo de procedencia y licencia del componente |

Recuento de esta revisión: **490 archivos multimedia**; **72 entradas de dependencias resueltas**. El inventario no afirma que todos sean recursos de terceros ni que todos se incluyan en una build. No se modificaron ni eliminaron recursos.
