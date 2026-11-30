# Matriz de roles y flujo de trabajo

Proyecto: O’Malley Lost Route. Motor: Unity. Plataforma de la versión publicada: Windows x64. Repositorio: [yuyujp999/omalley-lost-route](https://github.com/yuyujp999/omalley-lost-route).

Las rutas `Assets/`, `Packages/` y `ProjectSettings/` son relativas a `OmalleyLostRoute/`. Las rutas `.github/` y `docs/` son relativas a la raíz del repositorio.

| Nombre completo | Cuenta de GitHub | Roles asignados | Responsabilidades | Archivos y carpetas permitidos | Restricciones |
|---|---|---|---|---|---|
| Yuleisy Nohemi Ocañas González | [@yuyujp999](https://github.com/yuyujp999) | Programación; liderazgo; DevOps; QA; documentación | Implementar y mantener lógica, mecánicas, escenas e integraciones de Unity; administrar CI, pruebas y monitoreo; coordinar revisiones y mantener documentación | `Assets/Scripts/`, `Assets/ESCENAS/`, prefabs, pruebas, configuración técnica de `Packages/` y `ProjectSettings/`, `.github/`, `docs/`, `README.md` y `.mailmap`; metadatos e integraciones técnicas necesarios para estas funciones | No incorporar arte final de otros integrantes como contribución propia. Los cambios artísticos corresponden a multimedia. La integración debe conservar la atribución y pasar por el flujo de revisión aplicable |
| Roberto de la Cruz González | [@Robertgz04](https://github.com/Robertgz04) | Multimedia | Elaborar y mantener música, audio, recursos visuales, controles gráficos y elementos de créditos | `Assets/AUDIOS/`, `Assets/IMAGENES/`, `Assets/ICONOS/`, `Assets/CONTROLES_ANDROID/` y recursos visuales de animación, con sus metadatos | No modificar scripts de lógica, mecánicas, escenas de programación ni pipeline CI/CD. Coordinar la integración funcional con programación |
| Juan Ángel Alejandro Cantú Reina | [@juanangelcantu24-droid](https://github.com/juanangelcantu24-droid) | Multimedia | Elaborar y mantener efectos de sonido, imágenes, sprites e iconos | `Assets/AUDIOS/`, `Assets/IMAGENES/`, `Assets/ICONOS/` y sus metadatos | No modificar scripts de lógica, mecánicas, escenas de programación ni pipeline CI/CD. Coordinar la integración funcional con programación |

## Flujo de ramas

`main` contiene la versión estable; `develop` concentra la integración. Las ramas de funcionalidad, multimedia, DevOps y documentación proponen cambios mediante Pull Requests hacia la rama correspondiente. Las etiquetas identifican versiones liberadas.

Los [PR #3](https://github.com/yuyujp999/omalley-lost-route/pull/3), [#4](https://github.com/yuyujp999/omalley-lost-route/pull/4) y [#5](https://github.com/yuyujp999/omalley-lost-route/pull/5) se integraron en `develop`; el [PR #2](https://github.com/yuyujp999/omalley-lost-route/pull/2) integró `develop` en `main`. La versión [v1.0.0](https://github.com/yuyujp999/omalley-lost-route/releases/tag/v1.0.0) corresponde al commit `2b5e81c8`.

El procedimiento de segregación se define en [Responsabilidades y control de cambios](UNIDAD_III_RESPONSABILIDADES.md). Las evidencias de contribuciones y las limitaciones de verificación se registran en el [anexo de auditoría](evidencias/AUDITORIA_ROLES.md).
