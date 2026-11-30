# Flujo de versionamiento

O’Malley Lost Route utiliza Git y GitHub; los recursos pesados se gestionan mediante Git LFS según `.gitattributes`.

| Rama | Propósito |
|---|---|
| `main` | Versión estable |
| `develop` | Integración y pruebas |
| Ramas por función o rol | Desarrollo, multimedia, DevOps y documentación |

Cada integrante actualiza su copia, trabaja en una rama apropiada, revisa los archivos de su rol, registra un commit descriptivo y propone la integración mediante Pull Request. Los mensajes identifican el propósito: `feat:`, `fix:`, `docs:`, `test:`, `ci:` o `asset:`.

No se versionan directorios generados como `Library/`, `Temp/`, `Logs/`, `obj/`, `Builds/` y `UserSettings/`. Los recursos fuente conservan sus archivos `.meta`.

```mermaid
flowchart LR
 R[Rama de trabajo] -->|Pull Request y revisión| D[develop]
 D -->|Validación e integración| M[main]
 M --> T[Etiqueta de versión]
 T --> V[Release]
```

Los PR [#3](https://github.com/yuyujp999/omalley-lost-route/pull/3), [#4](https://github.com/yuyujp999/omalley-lost-route/pull/4) y [#5](https://github.com/yuyujp999/omalley-lost-route/pull/5) se integraron en `develop`; el [PR #2](https://github.com/yuyujp999/omalley-lost-route/pull/2) integró su contenido en `main`. La [Release v1.0.0](https://github.com/yuyujp999/omalley-lost-route/releases/tag/v1.0.0) identifica el commit `2b5e81c8`.

Se emplea `vX.Y.Z` para versiones estables y se prevé `vX.Y.Z-beta.N` para pruebas controladas. No se acredita un lanzamiento beta o canario ejecutado. La liberación actual y su automatización se describen en el [pipeline](docs/UNIDAD_III_PIPELINE.md); las revisiones acreditadas y sus límites, en el [anexo de auditoría](docs/evidencias/AUDITORIA_ROLES.md).
