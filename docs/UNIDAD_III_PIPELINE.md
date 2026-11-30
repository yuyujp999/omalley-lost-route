# Pipeline de validación y liberación

El [workflow](https://github.com/yuyujp999/omalley-lost-route/blob/develop/.github/workflows/build.yml) usa `ubuntu-latest`; Unity Build Automation ejecuta Unity `6000.6.2f1` para Windows x64. Se activa por push a `develop`, etiquetas `v*`, Pull Requests hacia `develop` y ejecución manual.

```mermaid
flowchart TD
 E[Push, etiqueta, PR o ejecución manual] --> V[Validar infraestructura]
 V --> G{Evento y variable permiten Unity}
 G -->|No| O[Omitir Unity]
 G -->|Sí| U[Comprobar revisión y reutilizar o solicitar build]
 U --> T[Validar resultado y EditMode]
 T --> Z[Verificar ZIP, CRC y SHA-256]
 Z --> P[Publicación automática deshabilitada]
 R[Publicación manual v1.0.0] --> D[Descarga y checksum]
```

| Función requerida | Archivo | Control principal |
|---|---|---|
| Pipeline | `.github/workflows/build.yml` | Orquestación, condiciones y permisos |
| Entorno | `.github/scripts/prepare-unity-build.py` | Revisión, versión del motor y comprobaciones de entorno |
| Pruebas | `.github/scripts/run-unity-tests.py` | Resultado y pruebas de la compilación de Unity |
| Empaquetado y despliegue | `.github/scripts/package-unity-build.py` | Contenido del ZIP, CRC, SHA-256 y controles de publicación |

## Configuración

`UNITY_BUILDS_ENABLED=false` omite Unity. La publicación automática permanece bloqueada por `if: ${{ false }}`. Los permisos globales son `contents: read`; el trabajo de publicación declara `contents: write`. Concurrencia: `unity-build-omalley`.

Se usa `actions/checkout@v4`, Git LFS e historial completo en el trabajo de compilación. Dependencias: `OmalleyLostRoute/Packages/manifest.json` y `packages-lock.json`. Parámetros: `BUILD_COMMIT`, `GITHUB_REF`, `RUNNER_TEMP`; salida: número de build y revisión.

Secretos referenciados: `UNITY_SERVICE_ACCOUNT_KEY_ID`, `UNITY_SERVICE_ACCOUNT_SECRET_KEY` y `DISCORD_WEBHOOK_URL`; Actions proporciona `github.token`. Sus valores no forman parte de la documentación.

## Resultados y límites

La [ejecución #83](https://github.com/yuyujp999/omalley-lost-route/actions/runs/46297719614) completó compilación y validación. El ZIP se recuperó de Unity Cloud; no se conserva un artefacto asociado en esa ejecución de Actions. La [#85](https://github.com/yuyujp999/omalley-lost-route/actions/runs/46302677343) omitió Unity.

Unity Cloud #6 registra 21 pruebas EditMode aprobadas, cero fallos y ninguna prueba PlayMode ejecutada; el resumen del Player informa cero errores y 30 advertencias. La [Release v1.0.0](https://github.com/yuyujp999/omalley-lost-route/releases/tag/v1.0.0) se publicó manualmente; no acredita despliegue automático. La estrategia de versiones está en [Flujo de versionamiento](../FLUJO_VERSIONAMIENTO.md).

El [PR #7](https://github.com/yuyujp999/omalley-lost-route/pull/7) propone un publicador de artefactos existentes: siete pruebas locales con dobles, sin integración ni publicación real acreditadas. Exige el ZIP original de Unity; el distribuido en v1.0.0 excluye un respaldo y no es idéntico al original.
