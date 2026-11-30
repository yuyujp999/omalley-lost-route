# Niveles de servicio y mejora continua

Los SLA se presentan como compromisos académicos propuestos. La muestra de rendimiento procede de una sesión histórica cuya correspondencia con la Release v1.0.0 no está acreditada.

## Indicadores y objetivos

| Dimensión | SLI | SLO | SLA propuesto | Presupuesto de error y evaluación |
|---|---|---|---|---|
| Rendimiento | Porcentaje del tiempo observado a 60 FPS o más, con foco y sin pausa ni cargas | Al menos 95 % en equipo recomendado | 30 FPS estables en equipo mínimo | Hasta 5 % del tiempo bajo 60 FPS. La muestra registra 51,27 %: excede el presupuesto en 46,27 puntos porcentuales. Se desconoce si el equipo cumple la especificación recomendada |
| Confiabilidad | Porcentaje de sesiones clasificadas sin cierre inesperado, por versión; excluir y documentar desenlaces desconocidos | Al menos 99,5 % | Al menos 99,0 %; parche crítico en menos de 48 horas | Hasta 0,5 % de sesiones clasificadas con cierre inesperado. Una sesión normal no constituye una muestra representativa; objetivo y tiempo de parche no evaluables |
| Disponibilidad | Porcentaje del tiempo mensual con enlace de instalación disponible, medido mediante comprobaciones periódicas | Al menos 99,5 % mensual | Al menos 99,0 % mensual | Hasta 3,6 horas de indisponibilidad en 30 días para el SLO; 7,2 horas para el SLA. Una descarga puntual no permite evaluar el mes |

La muestra registra 48,73 % del tiempo a 60 FPS o más y 97,82 % a 30 FPS o más. No demuestra estabilidad continua ni clasificación del equipo como mínimo. Como indicador complementario, 48,70 % de los fotogramas quedaron bajo 60 FPS; esta proporción no es intercambiable con la proporción de tiempo utilizada para el presupuesto.

## Plan de mejora

Las acciones siguientes son propuestas; sus efectos deben comprobarse mediante pruebas comparables.

| Evidencia | Diagnóstico | Acción y responsable | Prioridad | Criterio de aceptación |
|---|---|---|---|---|
| 83.981 mensajes de Animator sin componente | Posible configuración o referencia incorrecta; causa sin confirmar | Yuleisy Nohemi Ocañas González, programación y QA: reproducir y localizar el origen | Alta | Ausencia de mensajes en recorrido comparable y registro del impacto en rendimiento |
| 15 errores de `CangrejoMovimiento` y 15 advertencias de `Collider2D` | Posible referencia o componente ausente | Yuleisy Nohemi Ocañas González, programación: verificar componentes y comportamiento | Alta | Cero ocurrencias y validación del enemigo y sus colisiones |
| 285 grupos de mensajes sin pila en Player | Disponibilidad de trazas no determinada; el Editor sí capturó pila | Yuleisy Nohemi Ocañas González, monitoreo y QA: verificar mensajes administrados y configuración de trazas | Alta | Registrar escena y script cuando Unity proporcione la pila; documentar las limitaciones |
| 48,73 % del tiempo a 60 FPS o más; RAM máxima muestreada de 1.443,84 MiB | Cuello de botella no identificado | Yuleisy Nohemi Ocañas González, QA: perfilar CPU, GPU y memoria por escena | Media | Comparación reproducible de recorrido, equipo, métricas y regresiones frente al SLO |
| 22 mensajes sobre shaders de postproceso | Compatibilidad o exclusión durante compilación como hipótesis | Yuleisy Nohemi Ocañas González, programación y QA: verificar configuración y efectos | Media | Efectos validados y ausencia de mensajes inesperados |
| Sin medición mensual ni muestra representativa de confiabilidad | Cobertura insuficiente de observación | Yuleisy Nohemi Ocañas González, QA: registrar periodos, sesiones y tiempos de respuesta | Media | Denominadores y exclusiones reproducibles para evaluar los objetivos |
