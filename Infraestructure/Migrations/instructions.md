# Migraciones

Hay dos DbContext, cada uno con sus propias migraciones:

- `EntityDbContext` (agregados de negocio) → `Infraestructure/Migrations`
- `IdentityAppDbContext` (ASP.NET Core Identity) → `Infraestructure/Migrations/IdentityAppDb`

```bash
# Crear migración del dominio
dotnet ef migrations add <Nombre> --project Infraestructure --startup-project Api --context EntityDbContext

# Aplicar migraciones (Identity primero, luego dominio)
dotnet ef database update --project Infraestructure --startup-project Api --context IdentityAppDbContext
dotnet ef database update --project Infraestructure --startup-project Api --context EntityDbContext
```
