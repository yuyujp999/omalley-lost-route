# Matriz de roles y responsabilidades — punto 1

O’Malley Lost Route · [Repositorio](https://github.com/yuyujp999/omalley-lost-route) · Unity · Windows x64. Los nombres y roles constan en la información suministrada por la responsable. Las atribuciones se distinguen del historial de commits.

| Integrante y usuario | Responsabilidades reales | Carpetas y evidencias |
|---|---|---|
| **Yuleisy Sinemia Cañas González** · [@yuyujp999](https://github.com/yuyujp999) | Líder y programadora; también realizó DevOps, QA/Release y documentación. **Responsable de la revisión, integración y mantenimiento de la escena `MainMenu.unity`.** | `OmalleyLostRoute/Assets/ESCENAS/MainMenu.unity`, su `.meta`, `Assets/Scripts`, `.github` y `docs`. [Monitor 5d039fe2](https://github.com/yuyujp999/omalley-lost-route/commit/5d039fe2), [pipeline 80d08136](https://github.com/yuyujp999/omalley-lost-route/commit/80d08136), [documentación 685b3c63](https://github.com/yuyujp999/omalley-lost-route/commit/685b3c63). Roberto ayudó a Yuleisy con los iconos; su participación exacta está pendiente. Yuleisy programó los cuatro scripts de menú y realizó el cambio de Attack_Lalo.anim, según confirma la responsable. |
| **Juan Ángel Alejandro Cantú Reina** · [@juanangelcantu24-droid](https://github.com/juanangelcantu24-droid) | Multimedia: efectos, imágenes e iconos; participó con comentarios de revisión. | `OmalleyLostRoute/Assets/AUDIOS`, `Assets/ICONOS` y `Assets/IMAGENES`; [4730abb0](https://github.com/yuyujp999/omalley-lost-route/commit/4730abb0), [93f87c5b](https://github.com/yuyujp999/omalley-lost-route/commit/93f87c5b); [revisión comentada de PR #3](https://github.com/yuyujp999/omalley-lost-route/pull/3#pullrequestreview-6103987248). |
| **Roberto de la Cruz González** · [@Robertgz04](https://github.com/Robertgz04) | Multimedia: música, audio, controles visuales y créditos. **Ayudó con los iconos según la responsable; participación exacta pendiente. Responsable futuro de mantenimiento.** | `Assets/AUDIOS`, `Assets/CONTROLES_ANDROID`, `Assets/IMAGENES/PANTALLA_INICIO/creditos`, `Assets/ICONOS/Android_background_ajustado.png` y `Assets/ICONOS/Android_foreground_ajustado.png`. [Música 1024afc0](https://github.com/yuyujp999/omalley-lost-route/commit/1024afc0), [controles 91ab6358](https://github.com/yuyujp999/omalley-lost-route/commit/91ab6358). `31ee2f8f`, alcanzable desde main, registra los cuatro scripts programados por Yuleisy, con Yuleisy como autora Git y Roberto como committer. La responsable confirma que Yuleisy programó los cuatro scripts; no se identifica quién hizo push. |

La responsable informa que Roberto ayudó a Yuleisy con los iconos sin precisar todavía su aportación exacta; esto no cambia la autoría Git ni identifica la cuenta que hizo push. Las responsabilidades futuras quedan documentadas, no impuestas por CODEOWNERS. Roberto deberá realizar personalmente cualquier cambio futuro de sus iconos desde su cuenta; Yuleisy revisará e integrará los cambios de la escena desde la suya. Se preservan las atribuciones históricas y los metadatos Unity.

## Carpetas permitidas y restringidas según la rúbrica

| Rol aplicado | Permitidas según función | Restringidas según la guía |
|---|---|---|
| Programación — Yuleisy | `Assets/Scripts/`, escenas, prefabs y pruebas de lógica | Subir arte final, sprites, modelos o empaque ajenos al rol. |
| Multimedia — Juan y Roberto | Imágenes, iconos, audio, texturas, UI/HUD y recursos visuales con sus `.meta` | Actualizaciones de código fuente, scripts de lógica y pipeline CI/CD; las escenas figuran en la columna de programación. |
| DevOps/QA/Release — actividades reales de Yuleisy | `.github/workflows/`, `.github/scripts/`, pruebas de liberación y monitoreo | Cambios directos en arte o lógica sin revisión/PR del responsable correspondiente. |
| Liderazgo/documentación — actividades reales de Yuleisy | `docs/`, README, gestión y revisión | Subir masivamente código o arte creado por otros; no atribuirse trabajo ajeno. |

Estas columnas describen la rúbrica, no reglas técnicas impuestas en GitHub. La acumulación de roles por Yuleisy y la valoración del historial requieren criterio del docente. Los metadatos `.meta` deben acompañar a los recursos originales; no mover ni regenerar archivos para aparentar cumplimiento.

## Aclaraciones vigentes de contribuciones

Roberto ayudó a Yuleisy con los iconos Android, según informa la responsable; la participación exacta de Roberto está pendiente de confirmar. Esta aclaración sustituye cualquier atribución anterior del diseño completo a Roberto. Yuleisy programó los cuatro scripts del menú incluidos en `31ee2f8f` y realizó el cambio de `Attack_Lalo.anim` en `95b054ae`, según confirma la responsable.

El clip contiene sprites, pero ese commit solo añadió un evento en 0,625 s que llama a `ReproducirEspada` para sincronizar el sonido de espada. No cambió los sprites y el daño se calcula por separado. El cambio concreto es integración técnica de programación/audio; el archivo completo es un recurso visual con comportamiento. La rúbrica no especifica este caso híbrido y corresponde al docente evaluarlo.


## Identificación Git

`.mailmap` unifica las variantes Yuleisy y Yuleisy González con el mismo correo Git registrado. Es una normalización de presentación; conserva autores y committers originales.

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

