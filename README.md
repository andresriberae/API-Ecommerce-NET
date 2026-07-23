# Ecommerce API REST 🛒

API REST para un sistema Ecommerce desarrollada con **ASP.NET Core Web API**.

Actualmente el proyecto se encuentra en desarrollo.

## Tecnologías utilizadas

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- AutoMapper
- Swagger

## Características actuales

- ✅ Gestión de categorías
- ✅ Arquitectura basada en Repository Pattern
- ✅ Uso de DTOs
- ✅ Entity Framework Core para acceso a datos
- ✅ Documentación con Swagger

## Estructura del proyecto

```
Ecommerce
│
├── Controllers
├── Models
│   └── Dtos
├── Repository
│   └── IRepository
├── Mapping
├── Data
└── Program.cs
```

## Configuración

1. Clonar el repositorio:

```bash
git clone <repositorio>
```

2. Restaurar dependencias:

```bash
dotnet restore
```

3. Configurar la conexión a SQL Server en:

```
appsettings.json
```

4. Ejecutar migraciones:

```bash
dotnet ef database update
```

5. Ejecutar la API:

```bash
dotnet run
```

## Swagger

La documentación de la API está disponible en:

```
/swagger
```

Ejemplo:

```
http://localhost:5055/swagger
```

## Próximas mejoras

- [ ] CRUD completo de productos
- [ ] Autenticación con JWT
- [ ] Roles de usuario
- [ ] Validaciones
- [ ] Paginación
- [ ] Docker

---

Proyecto en desarrollo 🚧