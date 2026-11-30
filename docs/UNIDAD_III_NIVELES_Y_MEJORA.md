# Niveles de servicio: propuesta y evaluaci?n

Los SLA son compromisos acad?micos propuestos, no garant?as contractuales activas. El resultado de rendimiento es de una sesi?n hist?rica no vinculada inequ?vocamente a la Release.

| Dimensi?n | SLI y denominador | SLO | SLA propuesto | Presupuesto de error y resultado |
|---|---|---|---|---|
| Rendimiento | 100 ? segundos observados a ?60 FPS / segundos observados con foco, sin pausa ni cargas | ?95 % en equipo recomendado | ?30 FPS estables en equipo m?nimo | Presupuesto consistente con el SLO: ?5 % del **tiempo observado** bajo 60 FPS. Observado 51,27 %; excede el presupuesto por 46,27 puntos porcentuales. El 48,73 % no alcanza el 95 % en esta muestra; la idoneidad del equipo no est? establecida. |
| Confiabilidad | 100 ? sesiones clasificadas sin cierre inesperado / sesiones clasificadas de la versi?n; excluir sesiones de desenlace desconocido y documentar exclusiones | ?99,5 % por versi?n | ?99,0 % estables; parche cr?tico en <48 h | ?0,5 % de sesiones clasificadas con crash. Solo hay una sesi?n normal documentada; no hay denominador representativo ni medici?n de parche. No evaluable. |
| Disponibilidad | 100 ? tiempo disponible del enlace de instalaci?n / tiempo total observado en el mes, usando comprobaciones peri?dicas y registro de interrupciones | ?99,5 % mensual | ?99,0 % de acceso | 0,5 % del periodo: 3,6 h de 30 d?as; para el SLA de 99 % ser?an 7,2 h. Una descarga puntual no mide el mes; no evaluable. |

La gu?a tambi?n ejemplifica ?5 % de **fotogramas** bajo 60 FPS. Se conserva como indicador complementario: la sesi?n observ? 48,70 % de fotogramas bajo 60. No es intercambiable con 51,27 % del tiempo observado porque los fotogramas duran cantidades distintas. Para el presupuesto del SLO elegido se usa tiempo. La muestra registra 97,82 % del tiempo observado ?30 FPS, pero no demuestra estabilidad continua ni clasificaci?n de equipo m?nimo.


# Plan de mejora continua propuesto

Responsabilidades propuestas para trabajo futuro, no actividades ya realizadas ni asignaciones aceptadas por los integrantes.

| Problema y evidencia | Causa | Acci?n y responsable propuesto | Prioridad / impacto esperado | Aceptaci?n / comprobaci?n |
|---|---|---|---|---|
| 83.981 mensajes Animator sin componente en Player hist?rico | Hip?tesis: configuraci?n o referencias de objetos; no confirmada | Yuleisy, programaci?n/QA: reproducir, localizar origen y corregir mediante rama y revisi?n | Alta; menos ruido y posible reducci?n de carga | Cero mensajes en recorrido comparable; contrastar diagn?sticos y FPS sin prometer mejora |
| 15 errores `CangrejoMovimiento` y 15 advertencias de `Collider2D` | Referencia o componente ausente; causa exacta no comprobada | Yuleisy, programaci?n: reproducir y revisar componentes | Alta; diagn?stico y posible impacto funcional | Cero ocurrencias en prueba comparable; validar enemigo y colisiones |
| 285 grupos sin pila en Player | No se sabe si Unity entreg? pila; prueba en Editor s? la captur? | Yuleisy, monitoreo: verificar mensajes administrados y configuraci?n de trazas | Alta; mejor localizaci?n | Mensaje controlado del Player aporta escena y script cuando Unity ofrece stack; registrar limitaciones |
| 48,73 % tiempo ?60 FPS; RAM pico muestreado 1.443,84 MiB | Cuello de botella no identificado | Yuleisy, QA: perfilar CPU, GPU y memoria por escena; proponer compresi?n o pooling solo si el perfil lo justifica | Media; rendimiento y memoria | Comparar recorrido y equipo, registrar muestra, m?tricas y regresiones; objetivo ?95 % en equipo recomendado |
| 22 mensajes sobre shaders de postproceso | Compatibilidad o stripping: hip?tesis | Yuleisy, render/QA: verificar configuraci?n y efectos antes de cambiar | Media; diagn?stico visual | Efectos comprobados y mensajes inesperados ausentes |
| Sin medici?n mensual ni muestra de confiabilidad por versi?n | Observabilidad insuficiente | Yuleisy, QA/operaci?n: observaciones peri?dicas, clasificar sesiones y registrar respuesta | Media; medir SLO | Periodos, denominadores y exclusiones reproducibles, sin convertir desconocidos en crashes |

Juan y Roberto pueden aportar personalmente las evidencias de multimedia que ellos identifiquen; ninguna optimizaci?n de arte se les atribuye como ya realizada.
