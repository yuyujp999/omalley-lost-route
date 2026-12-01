# Auditoría de roles y evidencias de Unidad III

## Alcance y límites

Esta recuperación conserva la evidencia académica de `docs/evidencias-unidad-iii` y de la auditoría detallada del commit `c9df1487`, sin modificar objetos históricos ni atribuciones. La [matriz de roles](../UNIDAD_III_ROLES_Y_FLUJO.md) mantiene programación, QA, DevOps, liderazgo y documentación en Yuleisy; Roberto y Juan mantienen multimedia.

Referencias comprobadas antes de recuperar estos documentos: `main=6ad68b75`, `develop=7e4d492e`, `multimedia=2f3c2a4c`. No tienen el mismo árbol actual: develop contiene automatización y documentación posteriores. La comparación histórica que equiparaba main con develop `2b5e81c8` no debe presentarse como estado actual.

El autor, el committer y la cuenta que realiza el push son conceptos distintos. Los metadatos Git no identifican por sí solos al creador material de cada recurso ni la cuenta que lo subió. Los casos siguientes no acreditan segregación estricta completa ni prueban por sí solos una infracción personal. La recuperación no elimina estas limitaciones.

## Participación y casos de atribución

En main `6ad68b75`, el conteo Git sin merges y con las identidades normalizadas es: Yuleisy 76 commits, Roberto 52 y Juan 52. Es una fotografía de esa referencia, no un total del develop posterior ni una prueba de quién realizó los pushes. Consultar [Contributors](https://github.com/yuyujp999/omalley-lost-route/graphs/contributors) y el historial por archivo; una actualización de la rama predeterminada puede cambiar sus conteos.

| Commit | Autor / committer registrados | Contenido y atribución sustentada | Límite que se conserva |
|---|---|---|---|
| [8d293214](https://github.com/yuyujp999/omalley-lost-route/commit/8d293214) | Juan / Yuleisy | Dos iconos Android; el registro histórico menciona participación de Roberto | No está acreditada la aportación creativa exacta de cada persona |
| [31ee2f8f](https://github.com/yuyujp999/omalley-lost-route/commit/31ee2f8f) | Yuleisy / Roberto | Escena, cuatro scripts y recursos visuales de créditos; programación atribuida a Yuleisy | Commit mixto y atribución creativa incompleta de los recursos; no equivale a un push de código acreditado a Roberto |
| [95b054ae](https://github.com/yuyujp999/omalley-lost-route/commit/95b054ae) | Yuleisy / Yuleisy | Entre sus cambios: evento de `Attack_Lalo.anim` a 0,625 s que llama a `ReproducirEspada`; ese evento no cambia sprites ni el cálculo separado del daño | Integración técnica en un recurso híbrido; no demuestra segregación estricta de todo el commit |
| [74508d7a](https://github.com/yuyujp999/omalley-lost-route/commit/74508d7a) | Yuleisy / Yuleisy | Metadatos de iconos, scripts y configuración Android | La modificación de metadatos no demuestra creación del arte final |

La auditoría histórica incluyó 742 commits y 28.576 registros contando respaldos. No representan solo las ramas públicas ni un número de infracciones. El filtro de rutas señaló 41 commits no merge de Yuleisy con rutas multimedia en main; incluyó metadatos e integraciones y no confirmó 41 cruces indebidos. Los commits `3d2f9be2` y `f0981da1` no eran ancestros de las puntas main/develop examinadas. Estos inventarios históricos no se presentan como una nueva medición.

Multimedia conserva 13 commits no alcanzables desde main o develop, incluidos merges y normalización LFS: no equivalen a 13 funcionalidades faltantes. La auditoría histórica encontró coincidencia de las carpetas audiovisuales entonces comparadas; ello no acredita autoría creativa completa. Los respaldos `safety/*` pertenecen a historiales anteriores y no se suman a las contribuciones de las ramas permanentes.

## Pull Requests revisados

| PR integrado | Evidencia de aprobación formal |
|---|---|
| [#3: despliegue](https://github.com/yuyujp999/omalley-lost-route/pull/3) | [Juan](https://github.com/yuyujp999/omalley-lost-route/pull/3#pullrequestreview-6106944139) |
| [#4: monitoreo](https://github.com/yuyujp999/omalley-lost-route/pull/4) | [Juan](https://github.com/yuyujp999/omalley-lost-route/pull/4#pullrequestreview-6106951437) |
| [#5: servicio y mejora](https://github.com/yuyujp999/omalley-lost-route/pull/5) | [Roberto](https://github.com/yuyujp999/omalley-lost-route/pull/5#pullrequestreview-6104726921) |

Se acredita el mínimo de tres PR revisados; comentarios generales o estados COMMENTED no se cuentan como aprobaciones. El [PR #9](https://github.com/yuyujp999/omalley-lost-route/pull/9) fue validado por CI e integrado, pero no se le atribuye aprobación independiente. Las consultas de la auditoría no identificaron rulesets ni CODEOWNERS en ubicaciones habituales y mostraron las ramas sin protección; no se acredita una política completa de protección.

## Pipeline integrado y Release Beta

[Actions #101](https://github.com/yuyujp999/omalley-lost-route/actions/runs/46545831147), activada por push del tag [v1.0.2-beta.1](https://github.com/yuyujp999/omalley-lost-route/tree/v1.0.2-beta.1), terminó con éxito sobre el commit `7e4d492ee568dd451bffceaca5680f634649149d`. El resultado corresponde a una compilación nueva, Unity Build Automation #7, de Unity 6000.6.2f1 para Windows x64: 21 EditMode aprobadas, cero fallos y cero PlayMode ejecutadas.

Validación de infraestructura, compilación/pruebas, publicación Beta y notificación finalizaron correctamente. Los dos jobs de reutilización antigua se omitieron por diseño. El artefacto de preproducción `windows-current-build-verified` tuvo retención de un día; no se debe prometer su descarga después de vencer esa retención. La [Release](https://github.com/yuyujp999/omalley-lost-route/releases/tag/v1.0.2-beta.1) conserva el ZIP, su checksum y `provenance.json`, publicados por `github-actions[bot]`.

SHA-256 del ZIP: `9776e980a327512f1276d6aaa35f7f2ad06fc6a8b4953a275225594cd42b683b`. La descarga local coincidió con el digest de GitHub, el checksum y la procedencia; CRC válido y 224 entradas. La prueba de arranque registró carga de MainMenu, sesión `closed_cleanly` y salida 0. Fue una prueba de ventana oculta sin foco: no acredita navegación, jugabilidad visual ni rendimiento. No se realizó comprobación visual.

Los cuatro scripts ejecutados son `.github/workflows/build.yml`, `.github/scripts/prepare-unity-build.py`, `.github/scripts/run-unity-tests.py` y `.github/scripts/package-unity-build.py`. El resultado de #101 supera la evidencia histórica separada de #83 y #96; la Stable v1.0.0 y la Beta v1.0.1-beta.1 permanecen como versiones anteriores. `UNITY_BUILDS_ENABLED=false` quedó restaurada tras la ejecución para limitar consumo.

## Métricas y acuerdos sin mezclar compilaciones

La [medición vigente](../MONITOREO.md) corresponde al ejecutable instrumentado `Windows64-20261129-085500/OmalleyMonitoring.exe`, no al binario de la nueva Beta. La partida manual registró 59,62 FPS promedio, mínimo instantáneo 1,33 FPS y RAM de trabajo de 1.083,60 MiB promedio / 1.473,18 MiB máxima. El SLI temporal elegible fue 49,8059–49,9122 % a 60 FPS o más, inferior al objetivo del 95 % y con presupuesto de fluidez superado. Falta definir el perfil de equipo recomendado para acreditar ese SLO específico.

Las tres sesiones tuvieron cierres normales observados; no demuestran el 99,5 % de estabilidad por versión. La disponibilidad mensual no es evaluable sin serie temporal. La traza real separada localiza `PezSalta` en IslaTesoro; sus resultados diagnósticos no se mezclan con la partida manual. Los [niveles de servicio](../NIVELES_DE_SERVICIO.md) y el [plan de mejora](../PLAN_DE_MEJORA_CONTINUA.md) conservan fórmulas, responsables y límites. No se presentan optimizaciones propuestas como mejoras ya medidas.

Las evidencias originales permanecen locales en `OmalleyLostRoute/evidencia-rubrica/`, incluida `pipeline-integrado-20261130/` con logs de Actions, procedencia, integridad y arranque. No se afirma que esos archivos locales estén publicados en GitHub. La documentación histórica de las ramas cerradas y los PR #6–#8 se conserva en dos respaldos externos verificados, incluida la versión detallada de `c9df1487`.
