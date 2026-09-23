# O'Malley: Lost Route

**Videojuego 2D de aventura y plataformas desarrollado en Unity y C#.**

---

## Descripción

**O'Malley: Lost Route** es un videojuego 2D de aventura y plataformas con una mecánica de **carrera automática**.

El jugador controla al **Capitán Thomas "El Rojo" O'Malley**, quien deberá recorrer diferentes islas, superar obstáculos, recolectar monedas y encontrar fragmentos de un antiguo mapa para poder regresar a casa.

---

## Mecánicas principales

El capitán correrá automáticamente durante los recorridos.

El jugador será responsable de controlar las acciones necesarias para superar los obstáculos.

### Movimiento

* **Carrera automática**
* **Saltar**
* **Agacharse / deslizarse**
* **Utilizar el gancho**

### Coleccionables

* **Monedas**
* **Fragmentos de mapa**

### Power-ups

* **Escudo Pirata**
* **Bolsa de Oro**

---

## Mapas

El juego contará con **cuatro mapas principales**:

| **Mapa** | **Nombre**          | **Descripción**                       |
| -------- | ------------------- | ------------------------------------- |
| **1**    | **Isla Tropical**   | Primera zona del juego                |
| **2**    | **Isla Pirata**     | Zona relacionada con piratas y barcos |
| **3**    | **Isla Volcánica**  | Zona con volcanes y lava              |
| **4**    | **Isla del Tesoro** | Última zona del juego                 |

Cada mapa contará con **4 fragmentos de mapa**, para un total de **16 fragmentos**.

---

## Tecnologías utilizadas

* **Unity**
* **C#**
* **Git**
* **GitHub**

---

## Requisitos

Para trabajar en el proyecto necesitarás:

* **Windows**
* **Git**
* **GitHub**
* **Unity Hub**
* **Unity 6.6 (6000.6.2f1)**
* **Visual Studio** o un editor compatible con **C#**

---

## Instalación del proyecto

### 1. Instalar Git

Si todavía no tienes Git instalado, descárgalo desde:

https://git-scm.com/downloads

Instálalo con las opciones predeterminadas.

---

### 2. Ir al Escritorio

Ve al **Escritorio de Windows**.

Haz **clic derecho** en un espacio vacío y selecciona:

**Abrir en Terminal**

Se abrirá una ventana de PowerShell.

---

### 3. Clonar el repositorio

En la terminal, ejecuta:

```powershell
git clone git@github.com:yuyujp999/omalley-lost-route.git
```

Presiona **Enter** y espera a que termine la descarga.

Esto creará una carpeta llamada:

**omalley-lost-route**

en el Escritorio.

---

### 4. Entrar al repositorio

Ejecuta:

```powershell
cd omalley-lost-route
```

Puedes comprobar que estás dentro del repositorio con:

```powershell
dir
```

Deberás encontrar una estructura similar a:

```text
omalley-lost-route
├── .git
├── OmalleyLostRoute
├── .gitignore
└── README.md
```

---

### 5. Abrir el proyecto en Unity

Abre **Unity Hub**.

Selecciona:

**Projects → Add → Add project from disk**

Busca la carpeta:

```text
omalley-lost-route\OmalleyLostRoute
```

Selecciona **OmalleyLostRoute** y ábrela.

**Importante:** debes seleccionar la carpeta **OmalleyLostRoute**, no la carpeta **omalley-lost-route**.

La carpeta correcta contiene:

```text
OmalleyLostRoute
├── Assets
├── Packages
└── ProjectSettings
```

---

### 6. Esperar a que Unity prepare el proyecto

La primera vez que abras el proyecto, **Unity puede tardar unos minutos preparando los archivos**.

Unity generará automáticamente la carpeta:

```text
Library
```

No es necesario descargarla ni subirla a GitHub.

Cada integrante del equipo tendrá su propia carpeta **Library**.

---

## Trabajo en equipo con Git

### Antes de empezar a trabajar

Antes de comenzar a modificar el proyecto, actualiza tu copia ejecutando:

```powershell
git pull
```

Esto descargará los últimos cambios realizados por los demás integrantes.

---

### Después de realizar cambios

Cuando termines tu trabajo, abre PowerShell dentro de:

```text
omalley-lost-route
```

### 1. Revisar los cambios

```powershell
git status
```

### 2. Agregar los cambios

```powershell
git add .
```

### 3. Crear un commit

```powershell
git commit -m "Descripción del cambio"
```

Ejemplo:

```powershell
git commit -m "Agrega movimiento del jugador"
```

### 4. Subir los cambios

```powershell
git push origin main
```

---

## Importante

**No subir la carpeta `Library`**

La carpeta:

```text
OmalleyLostRoute/Library
```

**no debe subirse a GitHub**.

Está incluida en el archivo **`.gitignore`** y Unity la genera automáticamente.

Cada integrante tendrá su propia carpeta `Library`.

---

## Flujo de trabajo

### Antes de trabajar

```powershell
git pull
```

### Después de trabajar

```powershell
git status
git add .
git commit -m "Descripción del cambio"
git push origin develop
```

**Recuerda:** antes de comenzar a trabajar siempre ejecuta `git pull` para tener la versión más reciente del proyecto.
