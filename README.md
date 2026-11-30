# O’Malley Lost Route

Videojuego 2D de aventura y plataformas desarrollado con Unity y C#. El capitán Thomas «El Rojo» O’Malley recorre islas, supera obstáculos y reúne fragmentos de un mapa para regresar a casa.

El diseño contempla carrera automática, salto, deslizamiento, gancho, monedas y potenciadores. La planificación de cuatro islas y dieciséis fragmentos no constituye una verificación de cobertura de la versión publicada.

## Instalación

Para jugar, descarga el paquete Windows x64 y su SHA-256 desde la [Release v1.0.0](https://github.com/yuyujp999/omalley-lost-route/releases/tag/v1.0.0).

Para desarrollar se requieren Git, Git LFS, Unity Hub, Unity 6000.6.2f1 y un editor C#:

```powershell
git clone git@github.com:yuyujp999/omalley-lost-route.git
cd omalley-lost-route
git lfs pull
```

En Unity Hub, agrega la carpeta `OmalleyLostRoute`, que contiene `Assets`, `Packages` y `ProjectSettings`. Unity genera `Library` localmente.

## Documentación

- [Flujo de versionamiento](FLUJO_VERSIONAMIENTO.md).
- [Matriz de roles](docs/UNIDAD_III_ROLES_Y_FLUJO.md) y [control de cambios](docs/UNIDAD_III_RESPONSABILIDADES.md).
- [Pipeline y liberación](docs/UNIDAD_III_PIPELINE.md).
- [Monitoreo](docs/MONITOREO.md).
- [Niveles de servicio](docs/NIVELES_DE_SERVICIO.md) y [mejora continua](docs/PLAN_DE_MEJORA_CONTINUA.md).
- [Evidencias de auditoría](docs/evidencias/AUDITORIA_ROLES.md).
