# Roles, contribuciones y flujo de GitHub — Unidad III

Universidad Tecnológica de Santa Catarina, Campus Montemorelos · Ingeniería en Desarrollo y Gestión de Software · décimo cuatrimestre · docente Eugenio Espronceda Cavazos. O’Malley Lost Route utiliza Unity; la Release validada es Windows x64.

| Integrante y usuario | Responsabilidades reales | Carpetas y evidencias |
|---|---|---|
| **Yuleisy Sinemia Cañas González** · [@yuyujp999](https://github.com/yuyujp999) | Líder y programadora; también realizó DevOps, QA/Release y documentación. **Responsable de la revisión, integración y mantenimiento de la escena `MainMenu.unity`.** | `OmalleyLostRoute/Assets/ESCENAS/MainMenu.unity`, su `.meta`, `Assets/Scripts`, `.github` y `docs`. [Monitor 5d039fe2](https://github.com/yuyujp999/omalley-lost-route/commit/5d039fe2), [pipeline 80d08136](https://github.com/yuyujp999/omalley-lost-route/commit/80d08136), [documentación 685b3c63](https://github.com/yuyujp999/omalley-lost-route/commit/685b3c63). Subió los iconos en [3d2f9be2](https://github.com/yuyujp999/omalley-lost-route/commit/3d2f9be2); la responsable del equipo indica que su diseño es de Roberto. |
| **Juan Ángel Alejandro Cantú Reina** · [@juanangelcantu24-droid](https://github.com/juanangelcantu24-droid) | Multimedia: efectos, imágenes e iconos; participó con comentarios de revisión. | `OmalleyLostRoute/Assets/AUDIOS`, `Assets/ICONOS` y `Assets/IMAGENES`; [4730abb0](https://github.com/yuyujp999/omalley-lost-route/commit/4730abb0), [93f87c5b](https://github.com/yuyujp999/omalley-lost-route/commit/93f87c5b); [revisión comentada de PR #3](https://github.com/yuyujp999/omalley-lost-route/pull/3#pullrequestreview-6103987248). |
| **Roberto de la Cruz González** · [@Robertgz04](https://github.com/Robertgz04) | Multimedia: música, audio, controles visuales y créditos. **Diseñador, según la responsable del equipo, y responsable futuro de mantenimiento de los dos iconos Android ajustados.** | `Assets/AUDIOS`, `Assets/CONTROLES_ANDROID`, `Assets/IMAGENES/PANTALLA_INICIO/creditos`, `Assets/ICONOS/Android_background_ajustado.png` y `Assets/ICONOS/Android_foreground_ajustado.png`. [Música 1024afc0](https://github.com/yuyujp999/omalley-lost-route/commit/1024afc0), [controles 91ab6358](https://github.com/yuyujp999/omalley-lost-route/commit/91ab6358). En la ref histórica local `f0981da1`, Roberto modificó la escena del menú y añadió cuatro scripts C# de créditos; `31ee2f8f`, alcanzable desde main, contiene los mismos blobs de scripts, con Yuleisy como autora Git y Roberto como committer. No se infiere quién escribió originalmente cada línea. |

El testimonio de la responsable acredita la atribución informada del diseño; por sí solo no cambia la autoría del commit ni constituye una confirmación directa de Roberto. Las responsabilidades futuras quedan documentadas, no impuestas por CODEOWNERS. Roberto deberá realizar personalmente cualquier cambio futuro de sus iconos desde su cuenta; Yuleisy revisará e integrará los cambios de la escena desde la suya. Se preservan las atribuciones históricas y los metadatos Unity.


## Flujo y revisión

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

Los PR #3–#5 fueron integrados en develop y el PR #2 llevó develop a main. El PR #6 permanece pendiente de revisión. La revisión COMMENTED de Juan en PR #3 y su comentario general en #4 no equivalen a aprobaciones. No hay evidencia suficiente para afirmar tres PR formalmente revisados. Las consultas previas no devolvieron rulesets ni CODEOWNERS en ubicaciones habituales; no demuestra ausencia de toda política organizacional.

**Corrección histórica:** [3d2f9be2](https://github.com/yuyujp999/omalley-lost-route/commit/3d2f9be2) registra a Yuleisy como autora del commit que subió los iconos; según la responsable del equipo los diseñó Roberto. [f0981da1](https://github.com/yuyujp999/omalley-lost-route/commit/f0981da1) registra a Roberto como autor del commit que modificó la escena para créditos. El equipo asigna a Yuleisy la responsabilidad futura de la escena. Estas aclaraciones no alteran el historial y no eliminan los cruces observados bajo la regla estricta de la rúbrica; corresponde al docente valorar sus implicaciones.
