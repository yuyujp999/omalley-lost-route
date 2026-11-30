# Pipeline de validación y liberación

El [workflow](https://github.com/yuyujp999/omalley-lost-route/blob/develop/.github/workflows/build.yml) se ejecuta en `ubuntu-latest` mediante pushes a `develop`, etiquetas `v*`, Pull Requests hacia `develop` y ejecución manual. La versión de Unity es `6000.6.2f1`; Unity Build Automation genera el paquete Windows x64.

## Etapas y controles

1. Validar la infraestructura y la sintaxis Python.
2. Evaluar la condición de compilación: evento distinto de Pull Request, referencia admitida y `UNITY_BUILDS_ENABLED=true`.
3. Obtener el proyecto con Git LFS y comprobar la revisión solicitada. El proceso puede reutilizar una compilación exitosa de la misma revisión o solicitar una nueva si corresponde.
4. Verificar el resultado y las pruebas EditMode; descargar el ZIP y comprobar contenido, CRC y SHA-256.
5. Publicar la versión únicamente si se habilita el trabajo de liberación y se cumplen sus controles.

La variable `UNITY_BUILDS_ENABLED` está en `false`. El trabajo de publicación automática está deshabilitado mediante `if: ${{ false }}`. La concurrencia se serializa en `unity-build-omalley`. Los permisos globales son `contents: read`; el trabajo de publicación declara `contents: write`.

## Configuración

Se utiliza `actions/checkout@v4`; el trabajo de compilación obtiene el historial completo y los archivos LFS. Las dependencias de Unity se declaran en `Packages/manifest.json` y `Packages/packages-lock.json` dentro del proyecto.

Los secretos referenciados son `UNITY_SERVICE_ACCOUNT_KEY_ID`, `UNITY_SERVICE_ACCOUNT_SECRET_KEY` y `DISCORD_WEBHOOK_URL`. Actions proporciona `github.token`. Los parámetros internos incluyen `BUILD_COMMIT`, `GITHUB_REF` y `RUNNER_TEMP`. No se publican valores de credenciales.

## Evidencias de ejecución

La [ejecución #83](https://github.com/yuyujp999/omalley-lost-route/actions/runs/46297719614) realizó compilación y validación. El paquete se recuperó de Unity Cloud; no se dispone de un artefacto asociado conservado en esa ejecución de GitHub Actions. La [ejecución #85](https://github.com/yuyujp999/omalley-lost-route/actions/runs/46302677343), activada por la etiqueta, omitió Unity con la variable deshabilitada.

La [Release v1.0.0](https://github.com/yuyujp999/omalley-lost-route/releases/tag/v1.0.0) se publicó manualmente con un ZIP validado y su SHA-256. No constituye evidencia de una publicación automática ejecutada. La nomenclatura admitida es `vX.Y.Z` para versiones estables y `vX.Y.Z-beta.N` para versiones preliminares; no se acredita una publicación beta ejecutada.

## Automatización propuesta

El [PR #7](https://github.com/yuyujp999/omalley-lost-route/pull/7) propone una publicación de artefactos existentes sin solicitar nuevas compilaciones. Permanece separado del workflow integrado. Sus siete pruebas locales con dobles no acreditan una publicación real. El candidato requiere el ZIP original de Unity; el paquete de distribución v1.0.0 excluye un respaldo, por lo que no debe considerarse idéntico al original para ese control. La ruta de publicación requiere validación independiente antes de integrarse.
