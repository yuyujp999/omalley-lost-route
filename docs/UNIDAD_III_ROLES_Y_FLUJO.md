# Proyecto, matriz y flujo

Universidad Tecnol?gica de Santa Catarina, Campus Montemorelos ? Ingenier?a en Desarrollo y Gesti?n de Software ? D?cimo ? Gesti?n del Proceso de Desarrollo de Software ? docente Eugenio Espronceda Cavazos.

O?Malley Lost Route, Unity 6000.6.2f1, plataforma del paquete comprobado Windows x64. [Repositorio](https://github.com/yuyujp999/omalley-lost-route) ? [Release](https://github.com/yuyujp999/omalley-lost-route/releases/tag/v1.0.0).

| Integrante / cuenta | Rol confirmado | Contribuciones verificables y ejemplos | Cruce y l?mite |
|---|---|---|---|
| Juliey Sinemia Ca?as Gonz?lez ? @yuyujp999 | Liderazgo y programaci?n; tambi?n DevOps/QA/Release y documentaci?n | [Monitor](https://github.com/yuyujp999/omalley-lost-route/commit/5d039fe2), [pipeline](https://github.com/yuyujp999/omalley-lost-route/commit/80d08136), [documentaci?n](https://github.com/yuyujp999/omalley-lost-route/commit/685b3c63). Rutas: `Assets/Scripts/Monitoring`, `.github`, `docs`. | [3d2f9be2](https://github.com/yuyujp999/omalley-lost-route/commit/3d2f9be2) incluye im?genes de iconos Android y c?digo UI; cruce con la asignaci?n estricta de la r?brica. No se infiere qui?n cre? originalmente cada recurso. |
| Juan ?ngel Alejandro Cant? Reina ? @juanangelcantu24-droid | Multimedia | [4730abb0](https://github.com/yuyujp999/omalley-lost-route/commit/4730abb0): audio e iconos; [93f87c5b](https://github.com/yuyujp999/omalley-lost-route/commit/93f87c5b): im?genes y audio. Rutas `Assets/AUDIOS`, `Assets/ICONOS`, `Assets/IMAGENES`. | Tambi?n hay comentario de revisi?n; un comentario no es aprobaci?n. |
| Roberto de la Cruz Gonz?lez ? @Robertgz04 | Multimedia | [1024afc0](https://github.com/yuyujp999/omalley-lost-route/commit/1024afc0) m?sica; [91ab6358](https://github.com/yuyujp999/omalley-lost-route/commit/91ab6358) controles Android. | [f0981da1](https://github.com/yuyujp999/omalley-lost-route/commit/f0981da1) modifica `Assets/ESCENAS/MainMenu.unity` junto con im?genes. La r?brica asigna escenas al programador: posible cruce que debe explicarse al docente, sin atribuir una infracci?n concluyente sin contexto. |

La regla de la gu?a es estricta; no est? demostrado que la combinaci?n de roles o los cruces anteriores sean aceptables. Confirmar interpretaci?n con el docente. Los nombres provienen de la informaci?n proporcionada por la responsable, no de una verificaci?n de identidad.

[Insights ? Contributors](https://github.com/yuyujp999/omalley-lost-route/graphs/contributors) ? [historial](https://github.com/yuyujp999/omalley-lost-route/commits/develop/). Consultar el filtro de autor y capturar en GitHub para la entrega: no se ha generado una captura de Insights.

## Flujo real

```mermaid
flowchart LR
 D[devops/despliegue] -->|PR 3| DEV[develop]
 M[feat/monitoreo] -->|PR 4| DEV
 S[docs/niveles-servicio] -->|PR 5| DEV
 DEV -->|PR 2| MAIN[main]
 FIX[docs/corregir-integracion-pr4] -->|PR 6 pendiente| DEV
 DEV -->|commit 2b5e81c8| TAG[v1.0.0]
 TAG --> REL[Release manual]
```

La fecha de cada PR y sus bases reales se revisan en sus p?ginas. Main `6ad68b75` contiene develop `2b5e81c8` y ambos compart?an ?rbol al momento de la verificaci?n. Los PR 3?5 ya estaban integrados en develop antes de la integraci?n hacia main. `multimedia` es una rama existente, no se representa como PR sin evidencia de uno.

Al consultar la API autenticada, los rulesets devolvieron lista vac?a; las consultas de protecci?n de `main` y `develop` y las tres ubicaciones habituales de CODEOWNERS devolvieron 404. No constituye prueba de todas las posibles pol?ticas organizacionales. [PR #6](https://github.com/yuyujp999/omalley-lost-route/pull/6) abierto, sin revisi?n formal al consultar; Roberto fue solicitado. PR #3 contiene [revisi?n `COMMENTED` de Juan](https://github.com/yuyujp999/omalley-lost-route/pull/3#pullrequestreview-6103987248); el [comentario general de Juan en #4](https://github.com/yuyujp999/omalley-lost-route/pull/4#issuecomment-7259849074) no es revisi?n formal. Ninguno equivale a aprobaci?n. Solicitud pendiente tampoco equivale a revisi?n. No hay evidencia suficiente para afirmar tres PR revisados; verificar cada conversaci?n y revisi?n real con los integrantes.
