# Monitoreo de O'Malley Lost Route

## Alcance y estado de integración

La implementación de monitoreo se encuentra en el [PR #4](https://github.com/yuyujp999/omalley-lost-route/pull/4), **pendiente de integración en `develop`**. Este documento describe las evidencias de la versión instrumentada; no supone que el código del PR ya esté disponible en esta rama. La corrección del agrupador de trazas se validó en el editor después de generar el ejecutable utilizado en la partida.

La última partida manual se realizó el 29 de noviembre de 2026 con `Windows64-20261129-085500`, versión 1.0, Unity 6000.6.2f1 y Direct3D 11, en un equipo Intel Core i3-1215U de 8 núcleos lógicos e Intel UHD Graphics. La sesión fue `03c7476864f042848db95c473c95c274`, PID 51952. Se recorrieron menú, tienda, IslaTropical, pausa y misión completada. El estado observado fue `closed_cleanly`; esto acredita el cierre normal de esta sesión, no una tasa de confiabilidad por versión.

El monitor local registra muestras de fotogramas, memoria y CPU; eventos de sesión, cargas y jugador; y diagnósticos agrupados por tipo, escena y mensaje. Un script adicional consulta contadores de GPU de Windows. Los archivos se guardan localmente, sin envío de telemetría. Los datos originales permanecen en `Monitoring/Player`, bajo el directorio persistente de la identidad temporal `OMalleyMonitoringIsolated/OMalleyLostRoute_Monitoring`; el archivo de contadores es `gpu-partida-final.jsonl`. La evidencia contiene identificadores y rutas locales que deben revisarse antes de compartirla.

## Duración y rendimiento

| Medida | Resultado |
|---|---:|
| Duración total | 430,40 s |
| Tiempo activo | 209,87 s |
| Tiempo sin foco | 203,14 s |
| Tiempo pausado | 8,74 s |
| Tiempo en cargas instrumentadas | 8,65 s |
| Tiempo de fotogramas observado | 209,34 s |
| Fotogramas observados | 12.352 |
| FPS promedio / mínimo / máximo instantáneo | 59,00 / 1,44 / 621,89 |
| Tiempo observado a 60 FPS o más | 48,73 % |
| Tiempo observado a 30 FPS o más | 97,82 % |
| Fotogramas inferiores a 60 FPS | 48,70 % |

Los porcentajes de FPS cubren el tiempo observado con foco, sin pausa y fuera de cargas instrumentadas, no la sesión completa. Las categorías de tiempo suman 430,3975 s, coherente con la duración de 430,3983 s; el tiempo activo supera en 0,529 s al tiempo de fotogramas observado. Los extremos son instantáneos: el máximo de 621,89 FPS debe interpretarse con cautela, pues los cambios de foco y carga también actualizan el reloj. La clasificación da prioridad a tiempo sin foco, seguido de pausa y carga.

| Recurso | Promedio | Máximo | Muestras disponibles |
|---|---:|---:|---:|
| RAM de trabajo del proceso | 1.161,88 MiB | 1.443,84 MiB | 53 |
| CPU del proceso, normalizada por núcleos lógicos | 6,60 % | 10,75 % | 53 |
| CPU del sistema | 40,53 % | 71,79 % | 52 |
| Motor 3D de GPU del proceso | 7,94 % | 19,03 % | 27 |
| Memoria GPU compartida del proceso | 712,45 MiB | 1.110,44 MiB | 27 |

Son promedios aritméticos de muestras, no ponderados por tiempo; los máximos son máximos muestreados. El registro de GPU cubre aproximadamente de 15:30:22 a 15:35:20 UTC, una parte de la sesión; una de sus 28 entradas no dispone del contador de motor 3D. El valor GPU corresponde al motor 3D del proceso, no al uso global de la GPU. La Intel UHD utiliza memoria compartida: esta es RAM del sistema empleada por la GPU, no VRAM dedicada. El contador dedicado registró cero y los 6.006 MB informados por Unity son capacidad reportada, no consumo medido de VRAM.

## Cargas y eventos

| Escena | Duraciones registradas |
|---|---|
| MainMenu | Carga inicial no disponible por falta de inicio instrumentado; posteriores: 0,51 s y 0,51 s. |
| PantallaCarga | 0,12 s y 0,06 s. |
| IslaTropical | 4,11 s; 0,05 s; 3,70 s; 0,04 s; 0,03 s. |

Los tiempos van desde el inicio instrumentado hasta la notificación de escena cargada; no necesariamente incluyen toda la espera visible posterior. El resumen de escena conserva la última duración y el archivo de eventos contiene las transiciones individuales.

Se registraron 220 eventos de recogida de monedas, 7 de daño, 3 muertes —dos por agua y una por serpiente—, un fin de nivel y una misión completada con 4 fragmentos. Los archivos también contienen cambios de foco y escena. La visita a tienda y la pausa fueron parte del recorrido manual, pero no hay un evento específico que demuestre cada interacción.

## Diagnósticos y trazas

La sesión contiene 285 grupos con 84.692 ocurrencias: 83.996 errores, 24 advertencias y 672 mensajes informativos; no se capturaron excepciones. Entre ellos hay 83.981 ocurrencias agrupadas del error de animación no Legacy sin Animator; 15 errores de `CangrejoMovimiento` no encontrado y 15 advertencias por ausencia de `Collider2D`; 8 advertencias del panel de derrota; 1 advertencia del botón de tienda en pausa; y 22 mensajes informativos de shaders de posprocesado. La escena registrada es la activa cuando llega el mensaje y puede corresponder a una transición.

La sesión informa `dropped_events = 0` y `discarded_occurrences = 0`. Son los descartes reportados por el monitor; no prueban que se haya capturado toda información posible. Los 285 campos `stack_trace` de la partida están vacíos. Los mensajes permiten asociar una escena y, en algunos casos, nombran un componente, pero no son trazas que identifiquen un archivo y línea.

Una **prueba diagnóstica controlada en el editor**, no un error espontáneo de la partida, simuló una primera ocurrencia sin pila y emitió después un error administrado del mismo grupo. La corrección conserva la primera pila no vacía recibida; el diagnóstico guardó `MainMenu`, dos ocurrencias y la traza `MonitorTraceControlledDiagnostic.EmitControlledError`, archivo `Assets/Editor/MonitorTraceControlledDiagnostic.cs`, línea 47. La prueba demuestra la captura en el editor, no en el ejecutable de la partida. El defecto del agrupador no explica por sí solo por qué las 285 trazas de la partida estaban vacías: no se sabe si Unity entregó alguna pila posterior. `ScriptOnly` solicita trazas administradas; ciertos mensajes nativos pueden carecer de una pila administrada útil.

La agrupación mejora la conservación de información; no elimina los errores de animación ni constituye una optimización del juego. Las 21 pruebas EditMode se repitieron después de la corrección, con Direct3D 11: 21 aprobadas, 0 fallidas y 0 omitidas.