# Monitoreo de O'Malley Lost Route

## Alcance

Ejecutable instrumentado: `Windows64-20261129-085500/OmalleyMonitoring.exe`, Unity 6000.6.2f1, Direct3D 11, Intel Core i3-1215U e Intel UHD Graphics. Estos resultados no se atribuyen al ZIP Stable: la identidad binaria de ambas compilaciones es diferente.

El 30 de noviembre de 2026 se realizaron tres sesiones consecutivas, sin instancias simultáneas: una partida manual (568,73 s), una prueba autónoma de navegación por Ajustes y Tienda (75,43 s), y una prueba autónoma de carga, reinicio, pausa y regreso al menú (109,11 s). No se modificó código ni se recompiló.

## Resultados de la partida manual

| Medida | Resultado |
|---|---:|
| FPS promedio / mínimo instantáneo de la sesión | 59,62 / 1,33 |
| Mínimo en IslaPirata / IslaTesoro | 6,63 / 10,80 FPS |
| RAM de trabajo, promedio / máximo | 1.083,60 / 1.473,18 MiB |
| CPU del proceso, promedio / máximo | 6,84 / 11,77 % |
| CPU del sistema, promedio / máximo | 48,42 / 71,07 % |
| Motor 3D del proceso, promedio / máximo | 10,51 / 21,00 % |
| Memoria GPU compartida, promedio / máximo | 708,16 / 1.046,06 MiB |
| Memoria GPU dedicada registrada | 0 bytes |

El tiempo observado a 60 FPS o más fue 49,8589 % de 538,043286 s registrados. El tiempo elegible total fue 538,616127 s: quedan 0,572840 s sin clasificación; el SLI temporal está entre 49,8059 % y 49,9122 %. El tiempo observado a 30 FPS o más fue 98,8795 %. La evaluación de objetivos se presenta en [PLAN_DE_MEJORA_CONTINUA.md](PLAN_DE_MEJORA_CONTINUA.md).

Los FPS corresponden a fotogramas con foco, sin pausa y fuera de cargas instrumentadas; el mínimo general ocurrió en MainMenu. Los recursos usan promedios aritméticos de muestras, no ponderados por tiempo: 113 muestras de RAM/CPU del proceso, 112 de CPU del sistema y 101 de GPU. La CPU del proceso está normalizada por ocho núcleos lógicos. GPU significa un motor 3D identificado, no la suma de motores ni la carga global del equipo. La Intel UHD utiliza memoria compartida; los 6.006 MB reportados por Unity son capacidad, no consumo de VRAM dedicada.

## Cargas y eventos

| Escena | Duraciones registradas en las tres sesiones |
|---|---|
| MainMenu | 0,50–0,56 s; carga inicial sin inicio instrumentado |
| PantallaCarga | 0,04–0,12 s |
| IslaPirata | 3,88 y 3,93 s; recargas de 0,03–0,05 s |
| IslaTesoro | 3,80–3,81 s; recargas de 0,03–0,04 s |

Se registraron 297 eventos de recogida de monedas, siete muertes, un evento de daño, un fin de nivel, una misión completada y una compra. Se acreditó la transición de IslaPirata a IslaTesoro. Ataques, saltos y enemigos derrotados no disponen de contadores específicos; no se afirma una cantidad de combates o bajas.

## Cierres, registros y trazas

Las tres sesiones registraron `closed_cleanly` y `session_end`: **100 % de cierres normales observados en esta cohorte de tres pruebas**. Dos procesos devolvieron código de salida 0; en el primero no estuvo disponible. Windows Application Error fue consultable y no registró eventos 1000 coincidentes por proceso y periodo. Esto no prueba una tasa crash-free general ni ausencia absoluta de fallos: dos sesiones fueron breves y el monitor no clasifica automáticamente cualquier interrupción como crash.

Los diagnósticos contienen 38.863 ocurrencias de error, 49 advertencias y 859 mensajes informativos; no se capturaron excepciones. Hay 38.833 ocurrencias del error de animación no Legacy sin Animator y 30 del mensaje de componente CangrejoMovimiento ausente. Se conservan 420 grupos, sin descartes declarados. Los errores permanecen sin corregir porque esta actividad no modifica el juego.

Las tres sesiones anteriores conservan sus 420 grupos sin pila; sus datos no se alteraron. En una única prueba posterior, exclusivamente diagnóstica, el mismo ejecutable se inició con `-stackTraceLogType Full` y un log independiente. Se reprodujo el fallo existente al cargar IslaTesoro, sin inyectar errores, modificar código ni recompilar.

La prueba `682f525b683046cab9167f449c42ab28` terminó con cierre limpio y código 0. Sus 21 grupos contienen pilas. La prueba duró 60,96 s y registró 8.464 ocurrencias del fallo de animación. El fallo de animación registra `scene=IslaTesoro` después de la notificación de carga y la cadena real `PezSalta.Update → IniciarVisualSalto → ActualizarVisualSalto → ReproducirChapuzon → MostrarChapuzon → AnimationClip.SampleAnimation`. El script identificado es `Assets/Scripts/ENEMIES/PECES/PezSalta.cs`. La llamada de MostrarChapuzon está en la línea 310 del fuente actual: esta ubicación se obtiene por correlación con el método; el Player no emitió el número de línea.

El requisito de traza que identifica script y escena queda acreditado mediante un fallo real del Player. También se capturó `Cangrejo.Awake`, pero su escena activa figura como PantallaCarga durante la inicialización; no se usa ese caso para afirmar el origen exacto del objeto. Las direcciones nativas permanecen parcialmente sin simbolizar y no se atribuyen líneas de fuente al binario. Los errores quedan sin corregir para el plan de mejora.

La [traza controlada histórica de Editor](../OmalleyLostRoute/evidencia-rubrica/02_3_monitoreo/traza-controlada-editor.diagnostics.json) se conserva por separado. Esta prueba diagnóstica no se incorpora a los promedios de rendimiento ni a la cohorte anterior de tres cierres.

## Evidencias conservadas

- [Log ampliado de la prueba de trazas](../OmalleyLostRoute/evidencia-rubrica/02_3_monitoreo/diagnostico-traza-20261130.Player.log): fallo real de animacion en IslaTesoro con pila de PezSalta.
- [Resultados y verificaciones SHA-256](../OmalleyLostRoute/evidencia-rubrica/02_3_monitoreo/resultados-sesiones-20261130.json): valores por sesión, eventos, diagnósticos y alcance.
- [Archivos originales de las tres sesiones](../OmalleyLostRoute/evidencia-rubrica/02_3_monitoreo/sesiones-20261130/): session, samples, events, diagnostics, Player.log y correlación de Windows.
- [Contadores externos](../OmalleyLostRoute/evidencia-rubrica/02_3_monitoreo/sistema-sesiones-20261130.jsonl): RAM/CPU y GPU por PID; no se transmitió telemetría.
- Archivos `salida-proceso-*.json`: observación del cierre de los tres procesos.
- La sesión histórica `03c7476864f042848db95c473c95c274`, sus datos y la [gráfica anterior](../OmalleyLostRoute/evidencia-rubrica/02_3_monitoreo/rendimiento-sesion-historica.png) permanecen intactos; sus métricas no se mezclan con esta cohorte.

Las evidencias originales permanecen excluidas localmente de Git; los enlaces locales requieren disponer del archivo de evidencias. Las capturas finales y el PDF no forman parte de esta actualización.
