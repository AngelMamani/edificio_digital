# Domain · Usuarios (RF10)

Capa **Domain** (`edificio_digital.Models`). Sin EF, sin HTTP, sin referencias a otros proyectos.

## Fundamento de esta carpeta

| Qué va aquí | Qué NO va aquí |
|-------------|----------------|
| Entidad `Usuario` y reglas estables (`ValidarDatosBasicos`) | Lógica de flujo (“si email existe → error”) → **Application** |
| Puertos (`IUsuario*Repository`) | Implementación Postgres → **Infrastructure** |
| DTOs en `Usuarios/` (raíz del proyecto) | Controllers, Blazor, cookies → **Presentation** |

## Archivos

### Entidades y reglas

- `Usuario.cs` — administración de usuarios (sin contraseña).
- `UsuarioTipos.cs` — valores permitidos de `Tipo` (`EsValido`).
- `UsuarioRolesProyeccion.cs` — roles de la lista en memoria (`admin`, `solicitante`); roles formales en `seguridad.usuarios_roles`.
- `UserCredential` (carpeta `Auth/`) — solo autenticación, incluye hash de contraseña.

### Puertos (contratos para Infrastructure)

| Interfaz | Responsabilidad | Estado |
|----------|-----------------|--------|
| `IUsuarioRepository` | `ListAsync` | En uso por capas externas |
| `IUsuarioQueryRepository` | `GetById`, `ExistsByEmail`, `ExistsByNombreUsuario` | Listo · implementar en **Entity** |
| `IUsuarioCommandRepository` | `Add`, `Update`, `SetActivo`, `ReplaceRoles` | Listo · implementar en **Entity** |

### DTOs (`Usuarios/`)

| DTO | Uso |
|-----|-----|
| `UsuarioListItemDto` | Listado admin (sin contraseña) |
| `UsuarioDetailDto` | Detalle / formulario edición |
| `CrearUsuarioRequestDto` | Alta (incluye contraseña solo en request) |
| `ActualizarUsuarioRequestDto` | Modificación (sin contraseña) |
| `AsignarRolesUsuarioRequestDto` | Cambio de roles |
| `UsuarioOperationResultDto` | Respuesta de casos de uso |

Rutas API: `AppConstants.ApiRoutes.Usuarios.*`  
Rutas Blazor: `AppConstants.BlazorRoutes.Admin.UsuariosList` (listado), `UsuariosNuevo`, `UsuariosEditar`

## Application (`edificio_digital.Service`)

`UsuarioService` implementa:

| Método | Descripción |
|--------|-------------|
| `ListAsync` | Listado admin |
| `GetByIdAsync` | Detalle |
| `CreateAsync` | Alta + hash (`IPasswordHasher`) + roles |
| `UpdateAsync` | Edición + reemplazo de roles |

Infrastructure: `PostgreSqlUsuarioRepository` implementa `IUsuarioRepository`, `IUsuarioQueryRepository`, `IUsuarioCommandRepository`.
