# Infrastructure · Seguridad

Persistencia PostgreSQL de roles, permisos, tabla puente y asignaciones usuario-rol.

## Repositorios

| Clase | Puertos Domain |
|-------|----------------|
| `PostgreSqlRolRepository` | `IRol*` (3) |
| `PostgreSqlPermisoRepository` | `IPermiso*` (3) |
| `PostgreSqlRolPermisoRepository` | `IRolPermiso*` (3) |
| `PostgreSqlUsuarioRolRepository` | `IUsuarioRol*` (3) |

## Registro DI

```csharp
services.AddSeguridadRepositories();
```

El host también debe llamar `AddSeguridadApplicationServices()` desde `edificio_digital.Service`.

## Reglas

- Solo mapeo EF ↔ dominio; sin validaciones de negocio.
- `soloVigentes` en usuario-rol usa el mismo criterio UTC que `PostgreSqlUsuarioRepository`.
- `ReemplazarPermisosDelRolAsync` sustituye todas las filas del rol en una transacción.
