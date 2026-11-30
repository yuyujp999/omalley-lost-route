# Pipeline y despliegue real

```mermaid
flowchart TD
 P[push develop / tag v* / PR / dispatch] --> V[ubuntu-latest: checkout y AST Python]
 V --> G{No PR y UNITY_BUILDS_ENABLED=true y develop o tag}
 G -->|No| SK[Unity omitido]
 G -->|S?| C[checkout LFS y validar commit/tag]
 C --> E[preparar entorno Unity 6000.6.2f1]
 E --> U[Unity: reutilizar build exacto o solicitar build]
 U --> T[verificar resultado y EditMode]
 T --> Z[descargar ZIP de Unity; CRC, archivos, SHA-256]
 Z --> L[publicaci?n autom?tica: bloqueada if false]
 R[Release v1.0.0 manual] --> DL[ZIP y SHA-256 p?blicos]
```

El pipeline valida c?digo, controla que la revisi?n de Unity corresponda al commit y comprueba el paquete; el trabajo de publicaci?n est? deshabilitado deliberadamente mediante `if: ${{ false }}`. La Release v1.0.0 fue publicada manualmente con el paquete validado, no por el job autom?tico. #83 ejecut? compilaci?n y validaci?n, pero GitHub Actions no conserva artefacto asociado; el paquete se recuper? de Unity Cloud. #85 fue provocado por el tag y omiti? Unity porque la variable era false.

Runner `ubuntu-latest`; triggers push a develop, tags `v*`, PR hacia develop y workflow_dispatch. Permisos globales `contents: read`; job de Release pide `contents: write`, pero est? bloqueado. Concurrencia serializada `unity-build-omalley`. `actions/checkout@v4`, LFS y fetch completo en el job de build. Secretos referenciados por nombre: `UNITY_SERVICE_ACCOUNT_KEY_ID`, `UNITY_SERVICE_ACCOUNT_SECRET_KEY`, `DISCORD_WEBHOOK_URL`; `GITHUB_TOKEN` es proporcionado por Actions como `github.token`. No se muestran valores. Variable: `UNITY_BUILDS_ENABLED`. Par?metros internos: `BUILD_COMMIT`, `GITHUB_REF`, `RUNNER_TEMP`; salida `build_number` y revisi?n. Unity 6000.6.2f1 y target Windows definido en Unity Build Automation. Paquetes y dependencias de Unity est?n en `Packages/manifest.json` y `packages-lock.json`; Git LFS es necesario.

El c?digo de build comprueba si hay otra compilaci?n activa y reutiliza una exitosa de la misma revisi?n; si no la hay, puede solicitar una nueva. No ejecutar con la variable en true durante esta misi?n. El empaquetador comprueba estado, revisi?n, EditMode, ZIP, CRC y SHA-256; requiere autorizaci?n, tag remoto y revisi?n para el modo de publicaci?n. El YAML bloquea esa ruta incluso si se cumple lo dem?s. Etiquetas admitidas `vX.Y.Z` y `vX.Y.Z-beta.N`; el canal beta configura prerelease y no latest si se habilitara. No existe evidencia de una beta o publicaci?n autom?tica realmente ejecutada.

## Candidato aislado

`release_segura_candidata.py` y `test_release_segura.py` est?n propuestos en el [PR #7](https://github.com/yuyujp999/omalley-lost-route/pull/7) y copiados en esta carpeta local; no est?n conectados al workflow ni integrados. Con `--publish` exige autorizaci?n expl?cita, credenciales de Unity/GitHub, lectura GET de build exitosa y revisi?n exacta, prueba EditMode, descarga del artefacto original de Unity con hash id?ntico, tag remoto y ausencia de Release, crea borrador, comprueba digest que devuelve GitHub y publica. Fallos despu?s de crear borrador lo conservan para inspecci?n. Nunca solicitar? una compilaci?n. El ZIP de distribuci?n v1.0.0 excluy? un archivo de respaldo de Unity; por ello el candidato exige el original de Unity y **no valida ese ZIP modificado como id?ntico al original**. Su modo sin `--publish` fue ejecutado como simulaci?n local; no consulta procedencia ni publica. Se probaron siete casos locales con dobles. La ruta real de publicaci?n no fue probada ni revisada y requiere revisi?n independiente y pruebas adicionales antes de integrarse. No presentarla como CD productivo terminado.

[Workflow](https://github.com/yuyujp999/omalley-lost-route/blob/develop/.github/workflows/build.yml) ? [#83](https://github.com/yuyujp999/omalley-lost-route/actions/runs/46297719614) ? [#85](https://github.com/yuyujp999/omalley-lost-route/actions/runs/46302677343) ? [Release](https://github.com/yuyujp999/omalley-lost-route/releases/tag/v1.0.0).
