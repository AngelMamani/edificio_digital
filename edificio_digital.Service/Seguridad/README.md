# Application · Seguridad (RF13)

Roles, permisos y asignaciones. **Application depende de Domain** (`ValidarDatosBasicos` en entidades); orquestación de existencia y unicidad en servicios.

## Servicios

| Servicio | Dominio |
|----------|---------|
| `RolService` | `Domain.Seguridad.Roles` |
| `PermisoService` | `Domain.Seguridad.Permisos` |
| `RolPermisoService` | `Domain.Seguridad.RolesPermisos` |
| `UsuarioRolService` | `Domain.Seguridad.UsuariosRoles` (+ consulta `IUsuarioQueryRepository`) |

## Registro DI

```csharp
services.AddSeguridadApplicationServices();
```

## Nota

`UsuarioService` sigue usando `ReplaceRoles` con códigos `admin`/`solicitante` para auth rápido. `UsuarioRolService` modela la tabla con vigencias del DER.
