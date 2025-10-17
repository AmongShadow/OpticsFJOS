## 👓 CUN Óptica — Sistema de Gestión Documental
Proyecto desarrollado como parte de un proceso de transformación digital para el sector óptico, enfocado en la gestión documental, historias clínicas y procesos administrativos.

El sistema integra tanto el backend (API .NET Core con autenticación JWT) como el frontend (interfaz Razor Pages) dentro de una misma solución modular.

## 🚀 Tecnologías utilizadas
- .NET 8
- ASP.NET Core (Web API y Razor Pages)
- Entity Framework Core
- SQL Server
- JWT (JSON Web Tokens) — Autenticación
- Bootstrap, jQuery, HTML5, CSS3

## 🧱 Estructura del proyecto
CUN_Optica/
- backend/
  - Core/
    - Cun.Optica.Core.Application/
      - Const/
      - DTOs/
      - Services/
    - Cun.Optica.Core.Domain/
      - Entities/
  - Infrastructure/
    - Cun.Optica.Infrastructure.DataAccess/
      - Configurations/
      - Persistence/
  - Presentation/
    - Cun.Optica.Presentation.Api/
      - Controllers/
      - Helpers/
      - appsettings.json
      - Program.cs
- frontend/
  - Presentation/
    - Cun.Optica.Presentation.Web/
      - Pages/
      - Models/
      - Services/
      - Utils/
      - wwwroot/
      - appsettings.json
- DBOtpicaCUN.sql
- CUN_Optica.sln
## ⚙️ Configuración inicial

1️⃣ Crear la base de datos
- Ejecutar el script DBOpticaCUN.sql en SQL Server.
El script incluye las instrucciones para crear y usar la base de datos:

  --CREATE DATABASE Optics

  --USE Optics

  Además, inserta un usuario inicial que se usa para autenticación mediante JWT.

2️⃣ Configurar la cadena de conexión
- Editar el archivo: (backend/Presentation/Cun.Optica.Presentation.Api/appsettings.json) y ajustar el parámetro connectionDb con los datos de tu servidor SQL local:
  - "connectionDb": "Server=localhost;Database=Optics;User Id=sa;Password=TuPassword123;"

3️⃣ Restaurar dependencias y compilar
- Abrir la solución CUN_Optica.sln en Visual Studio 2022 Community (recomendado) y restaurar los paquetes NuGet automáticamente con:
  - Ctrl + Shift + B

  o desde la terminal:
  - dotnet restore

4️⃣ Ejecutar el proyecto
- Ejecutar la API Backend (proyecto Cun.Optica.Presentation.Api) y el Frontend Razor (Cun.Optica.Presentation.Web) desde Visual Studio (F5) o CLI:

  - dotnet run --project backend/Presentation/Cun.Optica.Presentation.Api
  - dotnet run --project frontend/Presentation/Cun.Optica.Presentation.Web

## 🔐 Autenticación JWT
El sistema utiliza autenticación basada en tokens JWT.

Usar el endpoint de (login) disponible en Swagger para autenticarse.

El login valida contra el usuario inicial insertado por el script SQL.

Una vez obtenido el token, incluirlo en las solicitudes posteriores:
- Authorization: Bearer {token}

Esto habilita el acceso a los demás endpoints protegidos con [Authorize].

## 🧩 Arquitectura
El proyecto sigue un enfoque basado en arquitectura limpia / onion architecture, separando las responsabilidades en capas:

- Core.Domain: Entidades puras del dominio.
- Core.Application: DTOs, reglas de negocio y servicios.
- Infrastructure.DataAccess: Contexto de datos, persistencia y configuración.
- Presentation.Api: Endpoints públicos (controladores REST + Swagger).
- Presentation.Web: Interfaz web en Razor Pages.

## 💻 Requisitos previos
Visual Studio 2022 Community
SQL Server (local o remoto)
.NET SDK 8.0
Git (para clonar el repositorio)

🧾 Licencia
Proyecto académico y de desarrollo profesional — libre para uso educativo y demostrativo.

## 👥 Colaboradores
Proyecto desarrollado en colaboración con:
- Francy Johanna Guauta Baquero
- John Albert Ardila Espitia
- Orley Jose Jr. Rosado Segovia

## 📌 Autor
Sebastián Díaz Cárdenas

🎓 Proyecto de Especialización en Transformación Digital

🏫 Corporación Unificada Nacional de Educación Superior (CUN)
