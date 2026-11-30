# Plan de mejora continua

Las acciones son propuestas basadas en la sesión histórica de [Monitoreo](MONITOREO.md). Sus efectos sobre rendimiento y estabilidad requieren medición posterior. Responsable técnico: **Yuleisy Nohemi Ocañas González**, en programación, DevOps y QA.

| Evidencia | Diagnóstico e impacto | Acción | Prioridad | Criterio de aceptación |
|---|---|---|---|---|
| 83.981 mensajes de animación sin Animator; 4.890 en una sesión anterior antes de saturarse | Posible configuración o referencia incorrecta; ruido de registro | Reproducir y localizar los objetos causantes | Alta | Cero ocurrencias en recorrido comparable y evaluación del impacto |
| 15 errores de `CangrejoMovimiento` y 15 advertencias de `Collider2D` | Posibles componentes o referencias ausentes; impacto funcional sin cuantificar | Verificar referencias y comportamiento del enemigo | Alta | Ausencia de mensajes y colisiones comprobadas |
| 12.428 eventos descartados en una sesión anterior; 84.692 ocurrencias en 285 grupos sin descartes reportados en la final | Pérdida histórica de contexto; persiste el volumen de mensajes | Reducir la causa de mensajes repetitivos y vigilar descartes | Alta | Sin descartes y menor volumen sin perder eventos relevantes |
| 285 grupos del Player sin pila; traza controlada capturada en Editor | Falta de localización de archivo y línea en la partida | Verificar pilas entregadas por Unity en Player y cobertura de mensajes nativos | Alta | Traza útil con escena, script y línea cuando esté disponible; límites documentados |
| Máximo instantáneo de 621,89 FPS y diferencia temporal de 0,529 s | Posibles efectos de transición de foco y carga | Contrastar el reloj y la clasificación temporal | Media | Diferencias explicadas y extremos validados |
| 48,73 % del tiempo a 60 FPS o más; RAM máxima muestreada de 1.443,84 MiB | Objetivo no alcanzado; cuello de botella sin identificar | Perfilar CPU, GPU y memoria por escena y equipo objetivo | Media | Línea base reproducible y comparación con los SLO |
| 22 mensajes de shaders, incluidos 17 de Bloom | Posible incompatibilidad o exclusión en compilación | Verificar configuración y efectos en el equipo objetivo | Media | Efectos comprobados y ausencia de mensajes inesperados |
| Una sesión normal; sin disponibilidad mensual ni tiempo de parche medido | Cobertura insuficiente para evaluar confiabilidad y disponibilidad | Clasificar sesiones por versión y registrar acceso e incidentes | Media | SLI con periodo, denominador y exclusiones verificables |
