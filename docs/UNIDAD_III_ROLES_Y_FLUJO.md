# Matriz de roles y flujo de trabajo

O'Malley Lost Route es un videojuego de aventura y plataformas 2D desarrollado en C# con Unity 6000.6.2f1. La distribución validada es Windows x64. El repositorio es [yuyujp999/omalley-lost-route](https://github.com/yuyujp999/omalley-lost-route).

Las rutas `Assets/`, `Packages/` y `ProjectSettings/` de esta matriz corresponden a `OmalleyLostRoute/`; `.github/`, `docs/` y `README.md` corresponden a la raíz del repositorio.

| Integrante | GitHub | Roles asignados | Responsabilidades y rutas | Restricciones |
|---|---|---|---|---|
| Yuleisy Nohemi Ocañas González | [@yuyujp999](https://github.com/yuyujp999) | Programación, liderazgo, DevOps, QA, liberación y documentación | Mecánicas, escenas, prefabs y pruebas; `Assets/Scripts/`, `Assets/ESCENAS/`, `Packages/`, `ProjectSettings/`, `.github/`, `docs/` y `README.md` | No atribuirse arte final de otros integrantes; conservar la autoría y documentar la integración técnica de recursos híbridos |
| Roberto de la Cruz González | [@Robertgz04](https://github.com/Robertgz04) | Multimedia | Recursos propios en `Assets/AUDIOS/`, `Assets/IMAGENES/`, `Assets/ICONOS/`, `Assets/CONTROLES_ANDROID/` y sus metadatos | No modificar lógica, escenas de programación ni pipeline; no se le asigna retrospectivamente documentación o QA |
| Juan Ángel Alejandro Cantú Reina | [@juanangelcantu24-droid](https://github.com/juanangelcantu24-droid) | Multimedia | Recursos propios en `Assets/AUDIOS/`, `Assets/IMAGENES/`, `Assets/ICONOS/` y sus metadatos | No modificar lógica ni pipeline; no se le asigna retrospectivamente programación o QA |

Las carpetas multimedia compartidas no acreditan que ambos integrantes hayan creado todos sus archivos. La aportación individual requiere el historial y la explicación del responsable. La matriz expresa la asignación del equipo, no demuestra por sí sola segregación estricta de todos los commits. Los casos mixtos y los límites de acreditación se conservan en la [auditoría de roles](evidencias/AUDITORIA_ROLES.md).

## Ramas e integración

Las ramas permanentes acordadas son `main` (fuente estable), `develop` (integración y pruebas) y `multimedia` (trabajo audiovisual). Las ramas temporales se retiran después de integrar sus cambios o de conservar un respaldo verificable y aprobar su cierre. Un PR cerrado sin merge no equivale a integración.

Los [PR #3](https://github.com/yuyujp999/omalley-lost-route/pull/3), [#4](https://github.com/yuyujp999/omalley-lost-route/pull/4) y [#5](https://github.com/yuyujp999/omalley-lost-route/pull/5) integraron despliegue, monitoreo y niveles de servicio. El [PR #9](https://github.com/yuyujp999/omalley-lost-route/pull/9) conectó el ciclo de publicación Beta y fue integrado tras sus validaciones CI; no se presenta como un PR con aprobación independiente. Las tres aprobaciones formales exigidas por la rúbrica corresponden a #3, #4 y #5 y están enlazadas en la auditoría.

## Liberación y evidencia vigente

El push del tag [v1.0.2-beta.1](https://github.com/yuyujp999/omalley-lost-route/tree/v1.0.2-beta.1), sobre `7e4d492ee568dd451bffceaca5680f634649149d`, activó [Actions #101](https://github.com/yuyujp999/omalley-lost-route/actions/runs/46545831147). La ejecución validó infraestructura, produjo Unity Build Automation #7, comprobó 21 pruebas EditMode aprobadas y publicó automáticamente la [Release Beta](https://github.com/yuyujp999/omalley-lost-route/releases/tag/v1.0.2-beta.1). Ninguna prueba PlayMode se ejecutó.

`UNITY_BUILDS_ENABLED` se restauró a `false` después de esa ejecución para limitar consumo; ello no invalida el resultado histórico del ciclo completo. La publicación contiene ZIP, checksum y procedencia. Los detalles de contribuciones, métricas y límites se mantienen en la [auditoría](evidencias/AUDITORIA_ROLES.md), [monitoreo](MONITOREO.md), [niveles de servicio](NIVELES_DE_SERVICIO.md) y [plan de mejora](PLAN_DE_MEJORA_CONTINUA.md).
