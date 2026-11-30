# Niveles de servicio y presupuesto de errores

Los siguientes SLI, SLO y SLA se definen para O'Malley Lost Route conforme a la rúbrica. Los SLO son objetivos internos y los SLA son compromisos definidos para el usuario; no constituyen resultados alcanzados. La implementación de monitoreo del [PR #4](https://github.com/yuyujp999/omalley-lost-route/pull/4) está integrada en develop mediante el commit `56f129c5`. Las mediciones y sus limitaciones se conservan en [MONITOREO.md](MONITOREO.md); su evaluación corresponde al punto 2.5.

| Dimensión | SLI (Indicador Medible) | SLO (Objetivo Interno) | SLA (Compromiso Usuario) | Presupuesto de Errores |
|---|---|---|---|---|
| Rendimiento (Fluidez) | Porcentaje de tiempo ejecutándose a 60 FPS o más. | Mínimo 95 % de la sesión a 60 FPS o más en equipo recomendado. | Experiencia estable de al menos 30 FPS en equipo mínimo. | Máximo 5 % del tiempo por debajo de 60 FPS. |
| Confiabilidad (Estabilidad) | Porcentaje de sesiones sin cierres inesperados por versión. | 99,5 % de sesiones libres de crashes por versión. | 99 % de sesiones estables y parche crítico en menos de 48 horas. | Máximo 0,5 % de sesiones con crashes; al agotar el presupuesto se congelan nuevas funcionalidades. |
| Disponibilidad (Descarga) | Porcentaje de tiempo disponible de la Release publicada en GitHub y su ejecutable descargable. | 99,5 % de disponibilidad mensual. | 99 % de disponibilidad de acceso al ejecutable publicado. | Máximo 3,6 horas de inactividad por cada periodo de 30 días. |

## Definiciones de medición

- **Fluidez:** `SLI = 100 × tiempo a 60 FPS o más / tiempo elegible de la sesión`. El tiempo elegible es juego con foco, sin pausa y fuera de cargas instrumentadas; estas exclusiones deben informarse y usarse tanto en el SLI como en el presupuesto. `Presupuesto = 0,05 × tiempo elegible`. No se sustituye porcentaje de tiempo por porcentaje de fotogramas. La evaluación requiere especificar los perfiles de equipo mínimo y recomendado.
- **Estabilidad:** `SLI = 100 × sesiones finalizadas verificadas sin crash / total de sesiones finalizadas de la versión`. Las sesiones abiertas no se incluyen; los finales desconocidos se registran por separado e impiden afirmar una tasa definitiva completa. La ausencia de cierre observado o de un evento de Windows no basta para clasificar una sesión. `Presupuesto = 0,005 × total de sesiones`, sin redondear al alza el número de crashes permitidos. El plazo del parche crítico se mide desde la confirmación del incidente hasta su disponibilidad para descarga.
- **Descarga:** `SLI = 100 × tiempo disponible / tiempo total del periodo`. Se comprueba periódicamente el acceso a la Release y al adjunto ejecutable; se registran frecuencia, resultados y duración de los intervalos. Las interrupciones y los periodos sin comprobaciones se distinguen: la falta de datos no demuestra disponibilidad. Para este acuerdo, la ventana mensual de referencia es de 30 días: `30 × 24 = 720 h`; `720 × (1 − 0,995) = 3,6 h`.

Los presupuestos internos derivan de los SLO, no de los SLA menos exigentes. El SLA de disponibilidad del 99 % permite hasta 7,2 horas en la misma ventana de 30 días; mantener el presupuesto interno de 3,6 horas es coherente y más estricto. Este documento no califica el cumplimiento observado de los objetivos.
