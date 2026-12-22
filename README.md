
<div align="center">

# 📚 BOOKCASE V2

### Sistema de gestión de libros y autores

![Version](https://img.shields.io/badge/Version-2.0-7955B5?style=for-the-badge)
![Vue](https://img.shields.io/badge/Vue.js-3-42B883?style=for-the-badge&logo=vuedotjs)
![TypeScript](https://img.shields.io/badge/TypeScript-6-3178C6?style=for-the-badge&logo=typescript)
![NET](https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=dotnet)
![SQLite](https://img.shields.io/badge/SQLite-Database-003B57?style=for-the-badge&logo=sqlite)
![JWT](https://img.shields.io/badge/JWT-Authentication-black?style=for-the-badge)

**Proyecto integrador — Programación Web II**

Universidad Federico Henríquez y Carvajal (UFHEC)

</div>

---

## 🎓 Información académica

| Información | Detalle |
|---|---|
| Estudiante | Abdiel de Jesús |
| Matrícula | LR-2023-06049 |
| Carrera | Ingeniería de Software |
| Asignatura | Programación Web II |
| Profesor | Jaime Vilorio |
| Proyecto | Bookcase V2 |
| Fecha | 21 de diciembre de 2026 |

## 📖 Descripción

Bookcase V2 es una aplicación web desarrollada para gestionar un catálogo digital de libros y autores mediante una arquitectura cliente-servidor.

El proyecto integra autenticación de usuarios, operaciones CRUD, persistencia de datos y una interfaz moderna que facilita la administración y consulta de información bibliográfica.

La segunda versión incorpora mejoras visuales y funcionales que enriquecen la experiencia del usuario.

## 🚀 Funcionalidades

### Gestión de libros

- Creación, consulta, actualización y eliminación.
- Portadas de libros.
- Géneros literarios.
- Sinopsis.
- Año de publicación.
- Cantidad de páginas.
- Asociación con autores.
- Vista individual de libros.

### Gestión de autores

- Creación, consulta, actualización y eliminación.
- Fotografías de autores.
- Biografías.
- Nacionalidad.
- Galería de autores.

### Autenticación y seguridad

- Registro de usuarios.
- Inicio y cierre de sesión.
- Autenticación mediante JWT.
- Cookies HttpOnly.
- Hashing de contraseñas con BCrypt.
- Rutas protegidas.
- Validación de formularios.
- Configuración de CORS.

## 🛠️ Tecnologías utilizadas

| Tecnología | Propósito |
|---|---|
| Vue.js | Interfaz de usuario |
| TypeScript | Desarrollo frontend |
| Vite | Entorno de desarrollo |
| Pinia | Gestión del estado |
| Vue Router | Navegación |
| Axios | Comunicación HTTP |
| VeeValidate | Validación de formularios |
| Zod | Validación de datos |
| ASP.NET Core | API REST |
| C# | Desarrollo backend |
| Entity Framework Core | Acceso a datos |
| SQLite | Persistencia |
| JWT | Autenticación |
| BCrypt | Hashing de contraseñas |
| Git y GitHub | Control de versiones |

## 🏗️ Arquitectura

```mermaid
flowchart TD
    U[Usuario] --> F[Frontend Vue.js]
    F --> A[Axios HTTP]
    A --> B[ASP.NET Core API]
    B --> C[Modulos de negocio]
    C --> E[Entity Framework Core]
    E --> D[(SQLite)]
    B --> J[Autenticacion JWT]
```

La arquitectura separa la presentación, la lógica de negocio y la persistencia de datos, facilitando el mantenimiento y la evolución del sistema.

## 📂 Estructura del proyecto

```text
bookcase-app/
├── Backend/
│   ├── Data/
│   ├── Migrations/
│   ├── Modules/
│   │   ├── Auth/
│   │   ├── Authors/
│   │   └── Books/
│   ├── Properties/
│   ├── appsettings.json
│   ├── BackEnd.csproj
│   └── Program.cs
├── Frontend/
│   ├── src/
│   ├── package.json
│   └── vite.config.ts
└── README.md
```

## ⚙️ Instalación y ejecución

### Requisitos

- .NET SDK 10.
- Node.js 24 LTS recomendado.
- npm.
- Git.
- PowerShell.
- Visual Studio Code o editor equivalente.

No es necesario instalar un servidor de base de datos externo.

### 1. Clonar el repositorio

```powershell
git clone --branch feature/bookcase-v2 https://github.com/AbdielDJ/bookcase-app.git
cd bookcase-app
```

### 2. Preparar el backend

Abrir una terminal de PowerShell:

```powershell
cd Backend
dotnet restore
```

### 3. Configurar la clave JWT

Ejecutar el siguiente bloque completo:

```powershell
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$env:Jwt__Key = [Convert]::ToBase64String($bytes)
$rng.Dispose()
```

Este procedimiento genera una clave criptográfica sin necesidad de modificar el archivo appsettings.json ni publicar secretos en GitHub.

### 4. Ejecutar el backend

En la misma terminal:

```powershell
dotnet run
```

Dirección de la API:

```text
http://localhost:5270/api
```

Mantener abierta esta terminal durante la ejecución del sistema.

### 5. Preparar el frontend

Abrir una segunda terminal desde la raíz del proyecto:

```powershell
cd Frontend
npm install
```

Configurar la dirección de la API:

```powershell
$env:VITE_API_URL = "http://localhost:5270/api"
```

Iniciar la aplicación:

```powershell
npm run dev
```

### 6. Acceder al sistema

Abrir en el navegador:

```text
http://localhost:5173
```

Registrar una cuenta e iniciar sesión para acceder a las funcionalidades del sistema.

## 🗄️ Base de datos

El sistema utiliza SQLite y Entity Framework Core.

La base de datos se almacena localmente en el archivo bookcase.db.

En el entorno de desarrollo, las migraciones pendientes se aplican automáticamente durante el inicio del backend.

### Entidades principales

- Usuarios.
- Autores.
- Libros.

### Relación entre autores y libros

```mermaid
erDiagram
    AUTHOR ||--o{ BOOK : posee
```

Un autor puede estar asociado a múltiples libros.

## 🔐 Flujo de autenticación

```mermaid
sequenceDiagram
    participant U as Usuario
    participant F as Frontend
    participant A as API
    participant D as SQLite

    U->>F: Credenciales
    F->>A: Solicitud de login
    A->>D: Consultar usuario
    D-->>A: Datos registrados
    A->>A: Validar contraseña
    A->>A: Generar JWT
    A-->>F: Cookie HttpOnly
    F-->>U: Acceso al sistema
```

Las contraseñas se protegen mediante BCrypt y los tokens JWT se transportan mediante cookies HttpOnly.

La clave JWT debe mantenerse fuera del repositorio.

## 🧪 Validación funcional

El sistema contempla las siguientes pruebas:

- Registro e inicio de sesión.
- Creación y consulta de autores.
- Creación y consulta de libros.
- Actualización y eliminación de registros.
- Persistencia de información.
- Protección de rutas.
- Asociación entre libros y autores.

Durante las pruebas locales se confirmó el arranque del backend en el puerto 5270 y la creación de autores y libros.

## 🔧 Solución de problemas

### Error de conexión con la API

Verificar que el backend esté ejecutándose en el puerto 5270 y que el frontend utilice:

```text
http://localhost:5270/api
```

### Error relacionado con JWT

Generar nuevamente la clave JWT mediante el procedimiento anterior y ejecutar el backend desde la misma terminal.

### Error de dependencias

Backend:

```powershell
dotnet restore
```

Frontend:

```powershell
npm install
```

## 📈 Mejoras de la versión 2.0

- Rediseño de la biblioteca digital.
- Incorporación de portadas.
- Galería de autores.
- Fotografías y biografías.
- Información bibliográfica ampliada.
- Vista individual de libros.
- Mejoras en la presentación visual.
- Actualización del modelo de datos.

## 📌 Repositorio

[Acceder a Bookcase V2](https://github.com/AbdielDJ/bookcase-app/tree/feature/bookcase-v2)

---

<div align="center">

### Desarrollado por Abdiel de Jesús

**Ingeniería de Software | UFHEC**

© 2026 — Bookcase V2

</div>
