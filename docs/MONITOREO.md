# Monitoreo de O’Malley Lost Route

El monitor local integrado mediante el [PR #4](https://github.com/yuyujp999/omalley-lost-route/pull/4) registra fotogramas, memoria, CPU, cargas, eventos y diagnósticos; un contador de Windows complementa la GPU. La agrupación de trazas se validó posteriormente en Editor. La herramienta ofrece datos locales sin envío de telemetría.

La sesión `03c7476864f042848db95c473c95c274` del 29 de noviembre de 2026 corresponde a `Windows64-20261129-085500`, versión 1.0, Unity 6000.6.2f1, Direct3D 11, PID 51952, Intel Core i3-1215U con ocho núcleos lógicos e Intel UHD Graphics. Incluyó menú, tienda, IslaTropical, pausa y misión completada. Su correspondencia con el ZIP de v1.0.0 no está acreditada.

## Métricas

| Medida | Resultado |
|---|---:|
| Duración total / tiempo activo | 430,40 / 209,87 s |
| Sin foco / pausa / cargas instrumentadas | 203,14 / 8,74 / 8,65 s |
| Tiempo de fotogramas observado / fotogramas | 209,34 s / 12.352 |
| FPS promedio / mínimo / máximo instantáneo | 59,00 / 1,44 / 621,89 |
| Tiempo observado a 60 FPS o más / a 30 FPS o más | 48,73 / 97,82 % |
| Fotogramas bajo 60 FPS | 48,70 % |

Los FPS excluyen periodos sin foco, pausa y cargas, en ese orden de prioridad. Las categorías suman 430,3975 s frente a 430,3983 s totales; el tiempo activo supera al observado en 0,529 s. Los extremos instantáneos pueden estar afectados por transiciones de foco o carga.

| Recurso | Promedio | Máximo muestreado | Muestras |
|---|---:|---:|---:|
| RAM de trabajo del proceso | 1.161,88 MiB | 1.443,84 MiB | 53 |
| CPU del proceso, normalizada por núcleos lógicos | 6,60 % | 10,75 % | 53 |
| CPU del sistema | 40,53 % | 71,79 % | 52 |
| Motor 3D de GPU del proceso | 7,94 % | 19,03 % | 27 |
| Memoria GPU compartida del proceso | 712,45 MiB | 1.110,44 MiB | 27 |

Son medias aritméticas de muestras. La GPU cubre de 15:30:22 a 15:35:20 UTC; una de 28 entradas carece del contador 3D. La memoria es compartida, no VRAM dedicada: el contador dedicado registró cero y los 6.006 MB informados por Unity representan capacidad, no consumo.

## Cargas y eventos

| Escena | Cargas registradas |
|---|---|
| MainMenu | Inicial sin inicio instrumentado; posteriores: 0,51 y 0,51 s |
| PantallaCarga | 0,12 y 0,06 s |
| IslaTropical | 4,11; 0,05; 3,70; 0,04 y 0,03 s |

Los tiempos llegan hasta la notificación de escena cargada y pueden excluir espera visible posterior. El archivo de eventos conserva cada transición; el resumen guarda la última duración.

Se registraron 220 recogidas de monedas, siete daños, tres muertes —dos por agua y una por serpiente—, un fin de nivel y una misión con cuatro fragmentos. Tienda y pausa forman parte del recorrido, sin evento específico para cada interacción. `closed_cleanly` acredita el cierre normal de esta sesión, no una tasa de confiabilidad por versión.

## Registros y trazas

Hubo 285 grupos y 84.692 ocurrencias: 83.996 errores, 24 advertencias y 672 mensajes informativos; sin excepciones capturadas. Incluyen 83.981 errores de animación sin Animator, 15 de `CangrejoMovimiento`, 15 advertencias de `Collider2D`, ocho del panel de derrota, una de tienda en pausa y 22 mensajes de shaders. La escena asociada es la activa al recibir el mensaje.

`dropped_events=0` y `discarded_occurrences=0` son los descartes reportados. Los 285 campos `stack_trace` están vacíos; no permiten identificar archivo y línea de los fallos del Player.

La prueba controlada en Editor conservó la primera pila no vacía del grupo: `MainMenu`, dos ocurrencias, `MonitorTraceControlledDiagnostic.EmitControlledError`, archivo `Assets/Editor/MonitorTraceControlledDiagnostic.cs`, línea 47. Demuestra captura en Editor, no en el Player. No determina si Unity había entregado pilas posteriores en la sesión histórica; ciertos mensajes nativos pueden carecer de pila administrada útil.

Las 21 pruebas EditMode posteriores aprobaron con Direct3D 11: cero fallos y cero omisiones. La mejora de registro no acredita una mejora de FPS ni estabilidad.

Los originales están en `Monitoring/Player`, bajo el directorio persistente `OMalleyMonitoringIsolated/OMalleyLostRoute_Monitoring`; los contadores están en `gpu-partida-final.jsonl`. Contienen identificadores y rutas locales. La evaluación de objetivos y las acciones se concentran en [niveles de servicio](NIVELES_DE_SERVICIO.md) y [mejora continua](PLAN_DE_MEJORA_CONTINUA.md).
