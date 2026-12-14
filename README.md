# NET.10 Backend Seed — Línea base

Plantilla limpia para iniciar un nuevo proyecto con la misma arquitectura (DDD + Clean/Hexagonal + CQRS).
Solo incluye piezas transversales: autenticación, autorización, multi-tenant, base genérica CRUD/CQRS,
manejo global de errores, almacenamiento de imágenes y un módulo de ejemplo (`Test`) de punta a punta.

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | Agregados (`BoundedContext/*`), `DomainShared` (Entity, AggregateRoot, ValueObject, DomainException, PaginatedList, RolePermissionsPolicy, ModuleEnum) y **Ports** (repositorios, identidad, storage). |
| `Application` | DTOs, validadores (FluentValidation), mappers (AutoMapper), servicios de aplicación y CQRS con MediatR (handlers genéricos en `Base/Cqrs`). |
| `Infraestructure` | Adapters: EF Core (SQL Server) con contexto de escritura y de solo lectura (NoTracking), Identity + JWT, `CurrentUserService`, `LocalImageStorageService`. |
| `Api` | Controladores (`BaseController<ENT,DTO>` con CRUD autorizado), middleware global de excepciones, CORS, OpenAPI + Scalar. |
| `Test` | Pruebas unitarias (xUnit + FluentAssertions + Moq). |

## Qué se conserva

- **Auth** (`AuthController`): login, register (bootstrap del primer Administrator), roles, permisos por módulo, gestión de usuarios.
- **Autorización**: JWT Bearer + `[Authorize]` / `[Authorize(Roles = ...)]`; rol de plataforma `Administrator` y rol `Company Administrator`.
- **Multi-tenant** (`Tenancy/ManagementCompany`): el usuario pertenece a una empresa (`CompanyId` en el JWT);
  `ApplicationService` sella el `CompanyId` en los DTO que lo exponen y EF aplica un query filter por empresa.
- **Módulo de ejemplo `Test`**: ver `Api/Controllers/v1/TestController.cs`.

## Flujo de punta a punta (módulo Test)

```
HTTP → TestController → TestValidator → MediatR (CreateCommand<TestAgg,TestDto> | RenameTestCommand | WhoAmIQuery ...)
     → TestService / TestReadOnlyService → ITestRepository / ITestReadOnlyRepository (Ports)
     → TestRepository (EF Core, EntityDbContext / EntityReadOnlyDbContext) → SQL Server (tabla Tests)
```

Archivos del módulo:

- `Domain/BoundedContext/Sample/` — `TestAgg` + eventos de dominio
- `Domain/Ports/Repository/ITestRepository.cs`, `ITestReadOnlyRepository.cs`
- `Application/Test/` — Dto, Mapper, Service, Validator, Cqrs (Commands/Queries)
- `Infraestructure/Entity/Context/EntityConfigurations/TestConfig.cs`, `Infraestructure/Entity/Repository/Sample/`
- `Api/Controllers/v1/TestController.cs`, `Test/Sample/TestAggTests.cs`

## Agregar un nuevo agregado

1. Domain: agregado en `BoundedContext/<Contexto>/Aggregates`, ports de repositorio en `Ports/Repository`, valor en `ModuleEnum`.
2. Application: Dto, Mapper, Service + ReadOnlyService, Validator; registrar en `Application/DependencyInyection.cs`.
3. Infraestructure: `IEntityTypeConfiguration`, repositorios, `DbSet` + `ApplyConfiguration` (+ query filter si es tenant-scoped) en `EntityDBSets`; registrar en `Infraestructure/Entity/DependencyInjection.cs`.
4. Api: controlador que herede de `BaseController<ENT, DTO>`.
5. Migración: ver `Infraestructure/Migrations/instructions.md`.

También puedes usar el comando `.claude/commands/create_aggregate_cmd.md`.

## Arranque

1. `docker compose -f container/docker-compose.yml up -d` (SQL Server).
2. Aplicar migraciones (ver `Infraestructure/Migrations/instructions.md`).
3. `dotnet run --project Api` y abrir `/scalar` en Development. Ejemplos de requests en `Api/Api.http`.
