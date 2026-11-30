# Liberación y despliegue continuo

El workflow [build.yml](../.github/workflows/build.yml) separa la compilación de Unity del despliegue de una distribución ya validada. La reutilización reduce el consumo de Unity y permite comprobar CD sin volver a generar el videojuego.

```mermaid
flowchart TD
 S[Código fuente y workflow en GitHub] --> V[Validación de sintaxis Python]
 V --> G{UNITY_BUILDS_ENABLED}
 G -->|true y evento permitido| C[Unity Cloud: preparar revisión, reutilizar o compilar]
 C --> T[Comprobar revisión y resultados EditMode]
 T --> Z[Verificar ZIP, CRC y SHA-256]
 G -->|false y ejecución manual| R[Recuperar distribución v1.0.0 de Build 6]
 R --> H[Verificar tag 2b5e81c8, SHA-256, CRC y contenido]
 H --> A[Artefacto de preproducción Windows y procedencia]
 A --> P{Publicación autorizada}
 P -->|No| F[Conservar validación sin publicar]
 P -->|Sí| D[Revalidar y crear Release Beta en borrador]
 D --> U[Publicar automáticamente con ZIP, checksum y procedencia]
 U --> Q[Comprobar Release pública]
```

## Entorno y configuración

| Parámetro | Configuración vigente |
|---|---|
| Runner de Actions | `ubuntu-latest`; no se instala Unity en este runner |
| Compilación del juego | Unity Build Automation, Windows x64, Unity `6000.6.2f1` |
| SDK y dependencias | C# y módulos del editor Unity; paquetes fijados en `OmalleyLostRoute/Packages/manifest.json` y `packages-lock.json`; Test Framework `1.8.0`. La ruta CD usa Python 3 y GitHub CLI preinstalados; no requiere Android SDK |
| Triggers | Push a `develop`, etiquetas `v*`, PR hacia `develop`, `workflow_dispatch` |
| Control de gasto Unity | Variable de repositorio `UNITY_BUILDS_ENABLED=false`; omite el job de compilación |
| Entradas manuales | `publish_release=false` por defecto; `release_tag` vacío por defecto. Publicar requiere activación explícita y etiqueta `v1.0.1-beta.N` nueva |
| Variables de ejecución | `GH_REPO`, `GH_TOKEN`, `RUNNER_TEMP`, `GITHUB_SHA`, `GITHUB_RUN_ID`, `RELEASE_TAG`, `ENABLE_RELEASE_PUBLICATION`; compilación: `BUILD_COMMIT`, `GITHUB_REF` |
| Secrets utilizados | `UNITY_SERVICE_ACCOUNT_KEY_ID`, `UNITY_SERVICE_ACCOUNT_SECRET_KEY` para Unity; `DISCORD_WEBHOOK_URL` para la notificación existente |
| Secrets heredados configurados | `UNITY_EMAIL`, `UNITY_PASSWORD`, `UNITY_LICENSE`; no los utiliza la ruta CD de reutilización |
| Permisos | `contents: read` por defecto; solo el job de Release usa `contents: write` con `github.token`. Checkout sin credenciales persistentes |
| Artefacto intermedio | `windows-build-6-verified`, paquete completo, checksum y `provenance.json`; retención de un día. Un fallo de cuota detiene el despliegue |
| Concurrencia | `unity-build-omalley`, sin cancelación automática |

La compilación permanece bloqueada mientras la variable sea falsa. La ruta CD solo descarga archivos existentes de GitHub y no llama a Unity. La notificación existente depende del job de compilación; no se ejecuta al reutilizar el paquete.

## Procedencia y comprobaciones

La distribución autorizada procede de Unity Cloud Build #6, asociada a `2b5e81c86f703702f1373ed40ee8def58b9a8800` por confirmación visual de la responsable. Se verifica que el tag `v1.0.0` conserva ese commit.

- SHA-256 de distribución: `57f810b1acce589f9acb0e9da54df4be86e77af27d516da9a11c3e51c6ae5e81`.
- ZIP original de Unity: `51acb56cec42bac59eecfebe3e6b1cace72225751fbb5621ad4fec03025e2a75`. Son paquetes distintos: la distribución excluye el respaldo que Unity indica que no debe enviarse.
- Build #6: 21 pruebas EditMode aprobadas, cero fallos; ninguna PlayMode ejecutada. El resumen Player informa cero errores y 30 advertencias.
- [Actions #83](https://github.com/yuyujp999/omalley-lost-route/actions/runs/46297719614) acredita compilación y validación previas. La ruta de reutilización comprueba integridad y contenido; no vuelve a ejecutar pruebas del juego.
- El despliegue rechaza hashes incorrectos, rutas inseguras, entradas duplicadas, archivos Unity ausentes y tags o Releases ya existentes. El paquete se revalida después de pasar por el artefacto intermedio.

## Versiones y resultados

[Flujo de versionamiento](../FLUJO_VERSIONAMIENTO.md) define Beta, Stable y MAJOR.MINOR.PATCH. La ruta reutilizable solo permite una Beta de verificación de CD, sin cambios funcionales; no acredita un parche nuevo del juego. Las actualizaciones funcionales necesitan un artefacto nuevo correspondiente al commit de esas modificaciones.

### Changelog v1.0.0

La [Release Stable v1.0.0](https://github.com/yuyujp999/omalley-lost-route/releases/tag/v1.0.0) contiene la integración de monitoreo y la distribución Windows de Build #6; fue publicada manualmente. Sus notas todavía usan lenguaje de propuesta y describen el ZIP original. El checksum del adjunto publicado es el de distribución indicado arriba; no se modifica esta Release sin autorización.

La [ejecución #94](https://github.com/yuyujp999/omalley-lost-route/actions/runs/46363070365) validó y conservó el paquete de preproducción sin publicar. La [ejecución #96](https://github.com/yuyujp999/omalley-lost-route/actions/runs/46363182922) completó validación, artefacto intermedio y publicación real de [v1.0.1-beta.1](https://github.com/yuyujp999/omalley-lost-route/releases/tag/v1.0.1-beta.1). Los tres adjuntos fueron publicados por `github-actions[bot]`; Unity y Discord quedaron omitidos.

La Beta redistribuye exactamente el ZIP validado de v1.0.0, con SHA-256 idéntico, checksum y `provenance.json`. El tag nuevo apunta al commit del videojuego `2b5e81c8`; la implementación CD ejecutada corresponde a `0a7240ff`, registrada por separado en la procedencia. No contiene un parche funcional. La Release y el tag v1.0.0 permanecen intactos.

Este resultado acredita despliegue automático real reutilizando Build #6. La compilación y las pruebas del juego son evidencia histórica; no demuestra que una única ejecución haya compilado, probado y desplegado un cambio nuevo. Para acreditar ese ciclo completo con código modificado se requiere un artefacto de ese nuevo commit; no puede afirmarse sin generarlo. La retención de un día solo afecta al artefacto intermedio, no a los adjuntos permanentes de la Release.
