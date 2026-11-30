# Responsabilidades y verificación de integridad

## Asignación actual

- Diseño y mantenimiento de `OmalleyLostRoute/Assets/ICONOS/Android_background_ajustado.png` y `Android_foreground_ajustado.png`: Roberto de la Cruz González (@Robertgz04), según indicación de la responsable del equipo. Sus cambios futuros deberán ser contribuciones reales de Roberto. No se alteran los `.meta` ni las referencias.
- Programación y revisión/integración de `OmalleyLostRoute/Assets/ESCENAS/MainMenu.unity` y su `.meta`: Yuleisy (@yuyujp999). No se le atribuye el commit histórico de Roberto.

## Estado comprobado

- `origin/main`: `6ad68b75a3502221a14120f59f6ea2a7a422d38f`; `origin/develop`: `2b5e81c86f703702f1373ed40ee8def58b9a8800`.
- Las rutas de la escena, su `.meta` y `Assets/ICONOS` no difieren entre ambas referencias. No hay cambios locales detectados en esas rutas.
- SHA-256 del contenido local de la escena actual: `a231e9ff8b8055d97f9a58908bb2946a26493d774dea0454e222d585a344023f`.
- SHA-256 de `Android_background_ajustado.png`: `b5cea226605fba02b72e651f62b539d100ee36478bf5438fc84cf47208e51ed2`.
- SHA-256 de `Android_foreground_ajustado.png`: `7cc2431df039753266bad0e81e9312ccb3f4fc2373997f203cc566aa9f0620c8`.
- Estos hashes coinciden con los punteros Git LFS de la versión consultada. La comparación confirma contenido, no funcionamiento en el editor ni la corrección de todas las referencias.

## Integración futura sin modificar el juego ahora

La escena vigente ya existe en ambas ramas; no se recomienda aplicar el commit histórico `f0981da1` encima de ella. Si la programadora identifica una diferencia necesaria, debe comparar ambas escenas en Unity preservando GUID y `.meta`, revisar en una rama aislada y proponer únicamente el cambio imprescindible. No se ha establecido que falte una diferencia ni se ha ejecutado una prueba de la escena. Cualquier cambio funcional requiere revisión apropiada y pruebas antes de integrar. Las atribuciones históricas permanecen intactas.

## Aclaración tras auditoría por archivo

Los commits locales `f0981da1`, `da5c1737` y `4690c633`, atribuidos a Roberto en Git, también añaden cuatro scripts: `Assets/Scripts/Managers/MenuManager.cs`, `Assets/Scripts/UI/CreditosScroll.cs`, `PersonajeCorriendo.cs` y `PolvoAnimado.cs`, y sus metadatos. Los cuatro blobs coinciden con `origin/main`, donde el commit `31ee2f8f` registra a Yuleisy como autora y a Roberto como committer. Esa identidad no permite establecer la autoría intelectual ni quién hizo el push. Yuleisy queda responsable futura de escena y código; no se ha modificado ninguno de esos archivos.

Los iconos de `3d2f9be2` coinciden con los de `8d293214` en `origin/main`. El segundo identifica a Juan como autor Git y a Yuleisy como committer; Roberto es el diseñador indicado por la responsable. No se alteró ningún metadato Git para registrar esta distinción.
