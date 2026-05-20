# Domain · Seguridad

Módulo de **roles, permisos y asignaciones** (RF13). Tablas en esquemas `usuario` y `seguridad`.

## Árbol

```text
Domain/Seguridad/
├── README.md
├── Roles/              ← usuario.roles
├── Permisos/           ← seguridad.permisos
├── RolesPermisos/      ← seguridad.roles_permisos
└── UsuariosRoles/      ← usuario.usuarios_roles

Seguridad/              ← DTOs
```

## Progreso Domain

| Carpeta | Tabla BD | Estado |
|---------|----------|--------|
| `Roles/` | `usuario.roles` | Listo |
| `Permisos/` | `seguridad.permisos` | Listo |
| `RolesPermisos/` | `seguridad.roles_permisos` | Listo |
| `UsuariosRoles/` | `usuario.usuarios_roles` | Listo |

## Notas

- Códigos de rol sistema: `UsuarioRolesProyeccion` (admin/solicitante). Nombres de seed: `RolNombresSistema`. `AppConstants.Roles` reexporta ambos para Presentation/Client.
- `IUsuarioCommandRepository.ReplaceRoles` en Usuarios puede orquestar asignaciones; `UsuariosRoles/` modela la tabla con vigencia.
- Referencias a `Usuario` solo por `UsuarioId` (Guid).

Rutas: `AppConstants.ApiRoutes.Seguridad.*`
