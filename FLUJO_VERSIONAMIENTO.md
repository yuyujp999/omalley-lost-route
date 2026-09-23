# O'Malley: Lost Route
## Flujo de trabajo para el control de versiones y estrategia de despliegue

### 1. Plataforma y herramientas utilizadas

El proyecto O'Malley: Lost Route es un videojuego 2D desarrollado utilizando Unity y C#.

Para el control de versiones se utilizará:

- Git como sistema de control de versiones.
- GitHub como plataforma para alojar el repositorio.
- Git LFS (Large File Storage) para gestionar archivos pesados.
- Unity como motor gráfico.
- C# como lenguaje de programación.

El repositorio utilizado para el proyecto es:

https://github.com/yuyujp999/omalley-lost-route

---

### 2. Estructura de ramas

Se utilizará una estrategia basada en ramas para mantener organizado el desarrollo.

#### main
Es la rama principal y contiene las versiones estables del proyecto.

No se deben realizar cambios experimentales directamente sobre esta rama.

#### develop
Es la rama destinada al desarrollo e integración de nuevas funcionalidades antes de incorporarlas a main.

#### Ramas de trabajo
Para nuevas funcionalidades, correcciones o cambios específicos se podrán crear ramas a partir de develop.

Ejemplos:

- feature/movimiento-personaje
- feature/nivel-1
- feature/menu-principal
- fix/error-colisiones

Una vez terminado el trabajo, los cambios se integrarán nuevamente en develop.

---

### 3. Flujo de trabajo

El flujo de trabajo será el siguiente:

1. Crear o seleccionar una rama de trabajo.
2. Realizar los cambios en Unity y C#.
3. Probar los cambios dentro del proyecto.
4. Realizar un commit describiendo claramente el cambio.
5. Subir los cambios al repositorio de GitHub.
6. Integrar los cambios a la rama develop.
7. Realizar pruebas de integración.
8. Cuando la versión sea estable, integrar develop en main.

Este flujo permite mantener separadas las versiones estables de las versiones que todavía se encuentran en desarrollo.

---

### 4. Convención para los commits

Los commits deberán tener mensajes claros y relacionados con el cambio realizado.

Ejemplos:

- Add: agregar sistema de movimiento
- Add: agregar nuevo nivel
- Fix: corregir colisión del personaje
- Fix: corregir error del menú
- Update: actualizar escenario
- Update: modificar interfaz
- Docs: actualizar documentación

Esto permite identificar fácilmente qué cambios se realizaron en cada versión.

---

### 5. Gestión de recursos pesados

El proyecto puede contener recursos que ocupan mucho espacio, como:

- Modelos y archivos 3D.
- Imágenes y texturas.
- Archivos PSD.
- Archivos FBX.
- Archivos Blender.
- Archivos de audio WAV, MP3 y OGG.
- Videos MP4 y MOV.
- Archivos propios del proyecto de Unity.

Para estos recursos se utilizará Git LFS (Git Large File Storage).

El archivo `.gitattributes` del repositorio se utiliza para indicar qué tipos de archivos deben ser administrados mediante Git LFS.

Esto evita manejar archivos pesados de la misma manera que el código fuente y ayuda a mantener organizado el repositorio.

---

### 6. Archivos que no deben versionarse

Los archivos temporales y carpetas generadas automáticamente por Unity no deberán almacenarse en el repositorio cuando no sean necesarios.

Se utilizará el archivo `.gitignore` para excluir archivos y carpetas como:

- Library/
- Temp/
- Logs/
- obj/
- Builds/
- UserSettings/

Los archivos fuente importantes del proyecto sí deberán mantenerse en el repositorio.

---

### 7. Estrategia de despliegue

Durante el desarrollo se manejarán diferentes versiones del videojuego.

#### Versión de desarrollo

Se utilizará la rama develop para integrar nuevas funciones y realizar pruebas.

#### Versión de prueba

Cuando exista una versión suficientemente estable, se generará una compilación para pruebas internas.

#### Pruebas beta

Posteriormente se podrá realizar un lanzamiento controlado para un grupo reducido de beta testers.

Esta versión permitirá detectar errores y recopilar comentarios antes de realizar un lanzamiento general.

#### Lanzamiento estable

Después de corregir los errores encontrados durante las pruebas, se integrará la versión estable en main y se generará una versión de lanzamiento.

---

### 8. Estrategia de lanzamiento canario

Como estrategia futura se podrá utilizar un lanzamiento canario.

El lanzamiento canario consiste en distribuir una versión de prueba a un grupo reducido de usuarios antes de ponerla a disposición de todos.

El flujo sería:

develop
   ↓
Versión de prueba
   ↓
Grupo reducido de beta testers
   ↓
Corrección de errores
   ↓
Nueva versión estable
   ↓
main

Esto permitirá detectar problemas en un entorno controlado antes de realizar un lanzamiento general.

---

### 9. Objetivo del flujo de versionamiento

El objetivo es mantener organizado el desarrollo del videojuego, conservar un historial de cambios, evitar la pérdida de código y administrar correctamente los recursos pesados.

El uso conjunto de Git, GitHub y Git LFS permitirá mantener el código fuente, los recursos del proyecto y las diferentes versiones del videojuego bajo un mismo sistema de control de versiones.
