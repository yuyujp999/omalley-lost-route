# Compilacion Windows y almacenamiento de Actions

El workflow trabaja con `develop` y `multimedia`. `main` queda reservada para la entrega final.

## Videos

El workflow anterior ejecutaba Unity en Ubuntu, aunque el destino fuera Windows64.
Los cinco MP4 existentes usan H.264; Unity Linux no soporta importar estos MP4.
`targetPlatform: StandaloneWindows64` no cambia el sistema operativo del editor.

La compilacion ahora usa Unity nativo en `windows-2022`, con la version y revision
exactas de `ProjectVersion.txt`. El script comprueba Media Foundation y el checkout
de LFS, instala el editor oficial y utiliza las escenas habilitadas y Player Settings
existentes. No convierte videos ni modifica sus `.meta`, dimensiones, fotogramas,
audio o referencias. La compilacion rechaza errores conocidos del importador incluso
si Unity deja un ejecutable en la carpeta de salida.

Se conserva la configuracion actual de importacion (`targetSettings: {}`). Para este
destino Windows no hace falta transcodificar los originales ni pasarlos a WebM.
No basta con instalar FFmpeg en Ubuntu: el importador utilizado sigue siendo el de Unity Linux.

## Licencia

Se reutiliza `secrets.UNITY_LICENSE` mediante la activacion manual oficial de Unity.
La primera ejecucion en GitHub debe confirmar que ese secreto permite activar Unity
en Windows. Si era una licencia especifica del entorno Linux o deja de ser valida,
el propietario debe configurar una licencia autorizada para este entorno en
Settings > Secrets and variables > Actions > UNITY_LICENSE. No publicar su contenido.
No se utilizan ni se alteran las credenciales guardadas UNITY_EMAIL/UNITY_PASSWORD.
El fichero temporal de licencia se retira al terminar; el log de activacion no se publica.

## Artefactos

- Los pushes compilan sin subir ejecutables y sin consumir cuota adicional de artefactos.
- Para descargar un ejecutable: Actions > Build O'Malley Lost Route > Run workflow;
  seleccionar `develop` o `multimedia` y activar `upload_build`.
- Los nuevos ejecutables expiran en **3 dias**. No hay limpieza automatica de los anteriores.
- La concurrencia cancela compilaciones antiguas de la misma rama si llega un nuevo push.
- La limpieza del disco temporal de un runner no libera almacenamiento de GitHub.
- Un error de cuota durante una publicacion manual sigue siendo un error; no se oculta.

Antes de borrar cualquier artefacto:

1. Revisar el almacenamiento de Actions en la facturacion del propietario del repositorio.
   La cuota puede incluir otros repositorios de esa cuenta.
2. En Actions, revisar las ejecuciones antiguas y descargar las entregas que deban conservarse.
3. Elegir expresamente los artefactos obsoletos que se pueden eliminar. No se ha eliminado ninguno.
4. Solo despues de esa revision, el propietario puede eliminarlos desde la seccion Artifacts
   de cada ejecucion. La eliminacion es irreversible.
5. Esperar a que GitHub actualice la cuota; su documentacion indica entre 6 y 12 horas.
   Despues, lanzar una ejecucion nueva sobre el commit con este workflow. Reejecutar
   una ejecucion antigua utiliza el workflow antiguo.

Reducir la retencion del workflow afecta a las nuevas subidas; no libera de inmediato
los artefactos ya acumulados. Tambien puede ajustarse la retencion general en
Settings > Actions > General > Artifact and log retention.

## Verificacion pendiente en GitHub

La validacion local de sintaxis y los ensayos con procesos simulados no sustituyen una
ejecucion del runner. Confirmar instalacion, licencia, importacion de los cinco videos,
generacion del ejecutable y, cuando haya cuota, una subida manual. En el ejecutable,
revisar los fondos animados de menu, ajustes, seleccion de islas, creditos y cinematica.
No se ha cambiado el juego ni se ha publicado o ejecutado el workflow desde esta revision.

## Referencias

- Unity: https://docs.unity.com/en-us/engine/6000.6/manual/video/sources/file-compatibility
- Unity CLI: https://docs.unity.com/en-us/engine/6000.0/manual/unity-editor/command-line-arguments/editor
- Instalacion: https://docs.unity.com/en-us/engine/6000.0/manual/get-started/install-and-upgrade/getting-started-installing-unity/installing-unity
- Artefactos: https://docs.github.com/en/actions/how-tos/manage-workflow-runs/remove-workflow-artifacts
- Cuota: https://docs.github.com/en/billing/concepts/product-billing/github-actions
