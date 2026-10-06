# GLogic Catálogo API

API REST para la gestión de un catálogo de ropa. El proyecto está construido con ASP.NET Core y Entity Framework Core, y expone sus endpoints mediante Swagger/OpenAPI.

## Tecnologías

- .NET 8 y ASP.NET Core Web API
- Entity Framework Core 8
- SQL Server
- Swagger / OpenAPI

## Estructura

```text
CatalogoAPI/
├── Context/       # Configuración del acceso a datos
├── Controllers/   # Endpoints HTTP
├── Models/        # Entidades del dominio
├── Services/      # Lógica de aplicación
├── Program.cs     # Configuración del host y servicios
└── appsettings.json
```

## Requisitos

- .NET SDK 8
- SQL Server

## Puesta en marcha

1. Clona el repositorio.
2. Actualiza la cadena de conexión en `CatalogoAPI/appsettings.json` o mediante secretos/variables de entorno locales.
3. Desde la raíz del repositorio, restaura y ejecuta la solución:

```bash
dotnet restore
dotnet run --project CatalogoAPI/CatalogoAPI.csproj
```

## Documentación de la API

En desarrollo, Swagger queda disponible en la ruta `/swagger` indicada por el perfil de inicio local.

## Base de datos

El proyecto utiliza SQL Server. Mantén las credenciales fuera del control de versiones y no subas archivos de configuración con secretos.

## Estado

Proyecto de catálogo compuesto para trabajar junto con el cliente web `GLogic-CatalogoUI`.
