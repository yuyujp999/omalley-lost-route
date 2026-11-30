# Responsabilidades y trazabilidad del punto 1

- Yuleisy (@yuyujp999): programación, escenas, mecánicas, liderazgo, DevOps, QA y documentación. La responsable confirma que programó los cuatro scripts del menú de `31ee2f8f` y realizó la integración técnica de `Attack_Lalo.anim` en `95b054ae`.
- Roberto (@Robertgz04): multimedia. Ayudó con los iconos Android; no se atribuye toda su creación exclusivamente a Roberto. Se conserva su responsabilidad futura de mantenimiento.
- Juan (@juanangelcantu24-droid): multimedia.

## Clasificación técnica comprobada

`8d293214` añade los dos PNG Android; Juan figura como autor Git y Yuleisy como committer. `31ee2f8f` incorpora escena, scripts y recursos de créditos; Yuleisy figura como autora Git y Roberto como committer. La programación de los cuatro scripts corresponde a Yuleisy según la responsable. Estos campos no identifican por sí solos la cuenta que hizo push.

El diff de `Attack_Lalo.anim` en `95b054ae` solo añade un evento a los 0,625 segundos que llama a `ReproducirEspada` para sincronizar el sonido. No cambia la secuencia de sprites; el daño se calcula por separado. El archivo completo es visual con comportamiento; el cambio concreto corresponde a integración técnica de programación/audio. La rúbrica no detalla este caso híbrido.

## Alcance del historial y normalización

`main` en `6ad68b75` contiene `develop` en `2b5e81c8`; tienen el mismo árbol. `multimedia` en `2f3c2a4c` conserva commits propios y las mismas carpetas actuales de imágenes, iconos, audio, animaciones y controles Android. No se integra automáticamente su historial anterior.

Los commits locales `3d2f9be2` y `f0981da1` no son ancestros de las puntas vigentes de main/develop y no se presentan como infracciones de esas ramas. El inventario previo de todas las referencias incluía respaldos locales y no equivale al historial público vigente.

`.mailmap` unifica la presentación de Yuleisy y Yuleisy González usando el mismo correo ya registrado; no modifica autores ni objetos históricos, ni demuestra quién hizo push. No se confirma una infracción personal en los tres casos examinados; tampoco se certifica el 100 % de segregación por cuenta sin esa evidencia.

Este cambio solo actualiza identidad y documentación. Conserva escenas, scripts, recursos, referencias Unity, ramas y Release v1.0.0. No se ejecuta una compilación.
