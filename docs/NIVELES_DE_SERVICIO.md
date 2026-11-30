# Niveles de servicio y presupuesto de errores

Los SLA son compromisos académicos propuestos. La evaluación utiliza la sesión histórica `03c7476864f042848db95c473c95c274`, descrita en [Monitoreo](MONITOREO.md); su correspondencia con la Release v1.0.0 no está acreditada.

| Dimensión | SLI | SLO | SLA propuesto | Presupuesto y resultado |
|---|---|---|---|---|
| Rendimiento | Tiempo observado a 60 FPS o más / tiempo observado con foco, sin pausa ni cargas | Al menos 95 % en equipo recomendado | 30 FPS estables en equipo mínimo | Hasta 5 % del tiempo bajo 60 FPS. Se observó 51,27 %: exceso de 46,27 puntos porcentuales. Equipo sin clasificación acreditada |
| Confiabilidad | Sesiones sin cierre inesperado / sesiones clasificadas por versión | Al menos 99,5 % | Al menos 99 %; parche crítico en menos de 48 horas | Hasta 0,5 % de sesiones con cierre inesperado. Una sesión normal es insuficiente; objetivo y tiempo de parche no evaluables |
| Disponibilidad | Tiempo de acceso al instalador / tiempo mensual observado | Al menos 99,5 % mensual | Al menos 99 % mensual | 3,6 horas en 30 días para el SLO; 7,2 horas para el SLA. Sin observación mensual, no evaluable |

Los cocientes se multiplican por 100. Deben documentarse los periodos, denominadores y exclusiones; las sesiones de desenlace desconocido no se clasifican automáticamente como cierres inesperados.

Como indicador complementario de la rúbrica, 48,70 % de los fotogramas quedaron bajo 60 FPS. No equivale al 51,27 % del tiempo bajo ese umbral. El 97,82 % del tiempo a 30 FPS o más y el mínimo instantáneo de 1,44 FPS no demuestran estabilidad continua en un equipo mínimo. Para otros periodos, el presupuesto de disponibilidad del SLO es `horas observadas × 0,005`.

Las acciones derivadas se concentran en el [plan de mejora](PLAN_DE_MEJORA_CONTINUA.md).
