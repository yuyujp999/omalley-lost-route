<p align="center">
  <img src="OmalleyLostRoute/Assets/IMAGENES/PANTALLA_INICIO/logo.png" alt="Logotipo de O’Malley: Lost Route" width="520">
</p>

# O’Malley: Lost Route

**Una aventura pirata de plataformas 2D desarrollada por Three Captains Studio.**

[Descargar en itch.io](https://yule-26.itch.io/omalley-lost-route) · [GitHub Releases](https://github.com/yuyujp999/omalley-lost-route/releases) · [Ver tráiler](https://youtu.be/dsIvLjQr8dU)

## La ruta del capitán

Acompaña al capitán Thomas «El Rojo» O’Malley por tres islas en busca de los fragmentos de un mapa perdido. Explora escenarios, reúne monedas, supera plataformas y trampas y enfréntate a enemigos para completar su aventura.

Este proyecto universitario combina movimiento controlado por el jugador, saltos, combate con espada y personalización. La campaña implementada tiene **tres islas y doce fragmentos de mapa: cuatro por isla**.

| Isla | Escena del proyecto | Objetivo |
| --- | --- | --- |
| Isla Tropical | `IslaTropical` | Reunir cuatro fragmentos y alcanzar la meta. |
| Isla Pirata | `IslaPirata` | Reunir cuatro fragmentos y alcanzar la meta. |
| Isla del Tesoro | `IslaTesoro` | Completar los cuatro fragmentos restantes y acceder al final. |

## Cómo se juega

- **Movimiento y combate:** desplazamiento horizontal manual, salto, agacharse y ataque con espada.
- **Desafíos:** cangrejos, serpientes, piratas, peces, cañones, agua peligrosa y plataformas móviles o que caen.
- **Vidas:** tres vidas iniciales en las escenas de las islas; el daño reduce la reserva y puede terminar el intento. Algunas trampas provocan derrota inmediata.
- **Monedas:** se cuentan durante cada intento. Al terminar por victoria o derrota se acreditan al saldo de la tienda una sola vez; abandonar voluntariamente no acredita ese intento.
- **Escudo Pirata:** protección temporal con indicador de duración. No debe interpretarse como protección universal frente a todas las trampas.
- **Bolsa de Oro:** duplica temporalmente el valor de las monedas recogidas. Ambos potenciadores tienen una duración predeterminada de ocho segundos, configurable en sus componentes.
- **Tienda y personalización:** conjunto inicial y tres conjuntos adquiribles con monedas del juego; precios definidos en el código: 500, 750 y 1000 monedas. Permite comprar y equipar conjuntos adquiridos.
- **Interfaz:** selector de islas, pausa, ajustes de audio, resultados de intento, créditos y cinemática final.

## Progresión y guardado

Para completar una isla hay que llegar a su meta con sus cuatro fragmentos. Las islas se desbloquean en orden; el selector permite volver a las desbloqueadas. Completar las tres habilita el final.

El progreso de islas, saldo, compras y conjunto equipado se guardan localmente mediante `PlayerPrefs`; la tienda serializa sus datos como JSON. Continuar retoma la siguiente isla pendiente. No se guarda la posición ni un intento a mitad de nivel. El guardado no ofrece sincronización entre dispositivos y puede perderse al borrar los datos de la aplicación.

## Controles

| Acción | Teclado | Mando compatible con Unity Input System | Android táctil |
| --- | --- | --- | --- |
| Moverse | A / D o flechas izquierda / derecha | Cruceta o palanca izquierda | Botones izquierda / derecha |
| Saltar | W o espacio | Botón sur: A en Xbox / cruz en PlayStation | Botón de salto |
| Agacharse | Mantener S | Mantener botón este: B / círculo | Mantener botón de agacharse |
| Atacar | Q | Botón oeste: X / cuadrado | Botón de ataque |
| Pausar / reanudar | Esc | Start / menú | Botón de pausa de la interfaz |

Los menús admiten ratón o toque y navegación con mando; el botón sur confirma y el este cancela. Las etiquetas físicas pueden variar según el mando. La presencia de soporte en el código no certifica todos los modelos de control ni todos los dispositivos Android.

## Descargar e instalar

**Plataformas disponibles: Windows y Android.** La [página oficial de itch.io](https://yule-26.itch.io/omalley-lost-route) ofrece el ZIP de Windows y el APK de Android. [GitHub Releases](https://github.com/yuyujp999/omalley-lost-route/releases) es el canal de versiones del repositorio; consulta sus notas y adjuntos para cada entrega.

### Windows

1. Descarga el ZIP de Windows desde un canal oficial.
2. Extrae todo el contenido en una carpeta.
3. Ejecuta el `.exe` del juego conservando las carpetas de datos y bibliotecas junto a él.
4. Si la entrega incluye SHA-256, compara el archivo descargado con el valor publicado.

### Android

1. Descarga `OmalleyLostRoute.apk` desde itch.io.
2. Abre el archivo y, si Android lo solicita, permite a esa aplicación instalar el APK.
3. Completa la instalación y abre el juego. Puedes retirar después ese permiso de instalación.

Las descargas de itch.io y GitHub no se consideran binariamente idénticas sin una comparación de sus hashes. La versión del editor o del código actual tampoco prueba qué cambios incorpora un ejecutable publicado.

## Requerimientos del sistema

No hay una matriz completa de requisitos mínimos certificada para ambas distribuciones.

| Plataforma | Evidencia verificada o documentada | Orientación estimada, pendiente de validar |
| --- | --- | --- |
| Windows | La distribución documentada en GitHub es Windows x64. Una compilación instrumentada distinta de Stable se probó con Intel Core i3-1215U, Intel UHD Graphics y Direct3D 11; no acredita mínimos ni rendimiento de v1.0.0. | Windows de 64 bits, CPU de dos núcleos o superior, 8 GB de RAM, gráficos compatibles con Direct3D 11 y al menos 2 GB libres para extracción y juego. |
| Android | El proyecto actual establece API mínima 26 y ARM64. La tienda oficial ofrece un APK; no se ha verificado aquí su manifiesto ni una matriz de dispositivos físicos. | Android 8.0 o posterior, procesador ARM64, 4 GB de RAM y al menos 2 GB libres. La compatibilidad final depende del APK descargado. |

Los tamaños de descarga no equivalen al espacio instalado. Los valores estimados son una orientación de prueba, no una garantía. Consulta [monitoreo](docs/MONITOREO.md) y [validación de Android](docs/ANDROID-FASE-1.md) para conocer el alcance de las comprobaciones existentes.

## Tecnologías

- **Unity 6.6 — 6000.6.2f1**, revisión `770e33f6875c`, según `ProjectVersion.txt`.
- **C#**, Unity 2D, físicas 2D, Tilemaps, Animator y UI con TextMesh Pro.
- **Universal Render Pipeline 17.6.0**, **Input System 1.20.0**, **2D Animation 16.0.1** y **Unity Test Framework 1.8.0**.
- **Git, Git LFS y GitHub** para fuentes, recursos y seguimiento de versiones.

Las dependencias directas y resueltas se consultan en `OmalleyLostRoute/Packages/manifest.json` y `packages-lock.json`.

## Abrir el proyecto en Unity

Instala Git con Git LFS, Unity Hub y el editor **6000.6.2f1**. Para trabajar con una plataforma de destino instala su módulo correspondiente en Unity Hub.

```powershell
git lfs install
git clone https://github.com/yuyujp999/omalley-lost-route.git
cd omalley-lost-route
git lfs pull
```

En Unity Hub, selecciona **Add project from disk** y elige la subcarpeta `OmalleyLostRoute`, que contiene `Assets`, `Packages` y `ProjectSettings`. Espera la restauración de paquetes y la importación; abre `Assets/ESCENAS/MainMenu.unity` para explorar el flujo del juego. Si GitHub requiere acceso, utiliza tu cuenta autorizada.

Es indispensable descargar los objetos LFS: escenas, configuraciones y multimedia pueden estar representados por punteros en una copia incompleta. `Library`, `Temp` y `Logs` son archivos locales generados por Unity y no deben versionarse.

## Estructura del repositorio

```text
omalley-lost-route/
├── README.md
├── LICENSE.txt
├── THIRD_PARTY_CREDITS.txt
├── THIRD_PARTY_NOTICES.md
├── FLUJO_VERSIONAMIENTO.md
├── .github/                  # Automatización existente
├── docs/                     # Auditorías, validación y proceso
├── tools/                    # Herramientas de apoyo
└── OmalleyLostRoute/          # Proyecto que se abre en Unity Hub
    ├── Assets/
    │   ├── ESCENAS/
    │   ├── Scripts/
    │   ├── IMAGENES/
    │   ├── AUDIOS/
    │   ├── ANIMACIONES/
    │   ├── Resources/
    │   └── TESTS/
    ├── Packages/
    └── ProjectSettings/
```

## Three Captains Studio

Las responsabilidades siguientes proceden de los créditos activos de `MainMenu` y de la matriz descrita en `docs/PLAN_DE_MEJORA_CONTINUA.md`.

| Integrante | Responsabilidades documentadas |
| --- | --- |
| Yuleisy Nohemi Ocañas González — [@yuyujp999](https://github.com/yuyujp999) | Programación y desarrollo; liderazgo, integración, DevOps, QA y documentación. |
| Juan Ángel Alejandro Cantú Reyna — [@juanangelcantu24-droid](https://github.com/juanangelcantu24-droid) | Arte y recursos visuales; música y sonido. |
| Roberto Carlos de la Cruz González — [@Robertgz04](https://github.com/Robertgz04) | Arte y recursos visuales; música y sonido. |

Los créditos abreviados identifican a Yuleisy González, Juan Cantú y Roberto González. Los textos antiguos desactivados presentan variantes de nombres; se sigue la matriz documental actual. Las responsabilidades no acreditan la autoría ni la titularidad de cada recurso externo. Las menciones a arte, música y sonido describen tareas de selección, integración o creación según la documentación; no atribuyen al equipo obras de terceros ni convierten en originales los recursos pendientes de identificar.

## Versiones y contribuciones

**v1.0.0 es la versión Stable de referencia** y permanece inalterada. Las etiquetas `v1.0.1-beta.1` y `v1.0.2-beta.1` presentes en esta copia son versiones beta; no sustituyen automáticamente a Stable ni prueban la existencia de nuevos cambios funcionales en los binarios. Consulta siempre las notas y la procedencia de cada Release.

El proyecto usa versionamiento semántico: `vMAJOR.MINOR.PATCH` para Stable y `vMAJOR.MINOR.PATCH-beta.N` para Beta. `main` conserva versiones estables y `develop` integra el desarrollo. Las contribuciones parten de una rama de trabajo basada en `develop`, con commits acotados y revisión por Pull Request según los permisos de cada cuenta. No se debe publicar directamente en `main` ni agrupar documentación con cambios de configuración.

Para documentación, la convención existente admite `Docs: ...`. Selecciona explícitamente los archivos del commit y revisa el diff antes de subirlo. La publicación de builds y Releases requiere el flujo y las autorizaciones del equipo; una beta redistribuida no debe anunciarse como parche funcional sin evidencia.

Consulta [FLUJO_VERSIONAMIENTO.md](FLUJO_VERSIONAMIENTO.md) y [CI de Windows](docs/CI-WINDOWS.md).

## Licencia y recursos de terceros

La propuesta de [LICENSE.txt](LICENSE.txt) permite descargar, instalar y utilizar gratuitamente el videojuego con fines personales y educativos, respecto de los derechos de quienes la aprueben. La reserva de derechos y las restricciones de modificación, comercialización y redistribución se limitan a las aportaciones originales protegidas de Three Captains Studio. Los audios, imágenes, fuentes, efectos y demás recursos de terceros conservan su autoría y sus licencias, incluidos los permisos de modificación o distribución que estas concedan. **El texto se encuentra pendiente de aprobación de los titulares y no debe publicarse como licencia aprobada.**

[THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) registra evidencia y pendientes por recurso. No se certifica cumplimiento legal completo: faltan documentos de procedencia y autorización para numerosos recursos, incluida música, gráficos, una tipografía y materiales asistidos por IA.

La [declaración pública de itch.io](https://yule-26.itch.io/omalley-lost-route) indica uso de IA para recursos visuales y voces de las cinemáticas, y programación original combinada con asistencia de Codex. Esa declaración no sustituye las licencias ni acredita exclusividad sobre las salidas.

## Agradecimientos y recursos externos

Three Captains Studio agradece a las plataformas, comunidades y creadores que facilitan recursos y herramientas para el desarrollo de videojuegos. Durante el desarrollo y la investigación documental se identificaron las siguientes referencias:

- [Pixabay](https://pixabay.com/)
- [Freesound](https://freesound.org/)
- [Mixkit](https://mixkit.co/)
- [OpenGameArt](https://opengameart.org/)
- [Kenney](https://kenney.nl/)
- [BFXR](https://www.bfxr.net/)
- [JSFXR](https://sfxr.me/)
- [Incompetech](https://incompetech.com/)
- [Mucho Pixels](https://muchopixels.itch.io/)
- [Omniclause](https://omniclause.itch.io/)

Estos agradecimientos generales no acreditan que cada plataforma sea la procedencia de un recurso concreto ni confirman licencias o autorizaciones pendientes. Los recursos externos conservan los derechos de autor y las condiciones de sus respectivas licencias; su mención no atribuye su propiedad a Three Captains Studio ni restringe los permisos de sus titulares.

Las atribuciones individuales respaldadas por evidencia se recogen en [THIRD_PARTY_CREDITS.txt](THIRD_PARTY_CREDITS.txt). La investigación, sus límites y los recursos pendientes permanecen en [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md). Estos documentos no certifican cumplimiento legal completo ni acreditan que los ejecutables existentes incluyan los avisos requeridos.

## Enlaces oficiales

- [itch.io — descargas](https://yule-26.itch.io/omalley-lost-route)
- [GitHub Releases](https://github.com/yuyujp999/omalley-lost-route/releases)
- [Tráiler](https://youtu.be/dsIvLjQr8dU)
- [Instagram — Three Captains Studio](https://www.instagram.com/threecaptainsstudio/)
- [TikTok — Three Captains Studio](https://www.tiktok.com/@threecaptainsstud)
