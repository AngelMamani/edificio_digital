# Domain · Recursos

Módulo de **equipamiento y trazabilidad** (esquema BD `recursos`). Cada entidad del DER tiene **su propia carpeta**.

## Árbol actual

```text
Domain/Recursos/
├── README.md
├── Equipos/
├── HistorialTipoAmbiente/
├── BloqueosAmbiente/
└── HistorialUsoEquipo/

Recursos/
├── Equipos/
├── HistorialTipoAmbiente/
├── BloqueosAmbiente/
└── HistorialUsoEquipo/
```

## Relación con Estructura y Usuarios

```text
ambientes ──┬── equipos ── historial_uso_equipo
            ├── historial_tipo_ambiente
            ├── bloqueos_ambiente ← usuarios (bloqueo/desbloqueo)
            └── historial_uso_equipo (ambiente_id)
dependencias ── equipos
```

Referencias entre módulos Domain solo por **Guid** (sin importar entidades de `Estructura` ni `Usuarios`).

## Progreso Domain — esquema recursos completo

| Carpeta | Tabla DER | RF | Escritura en Domain |
|---------|-----------|-----|---------------------|
| `Equipos/` | `equipos` | RF03 | CRUD + `SetEstadoAsync` |
| `HistorialTipoAmbiente/` | `historial_tipo_ambiente` | RF09 | Solo `AddAsync` |
| `BloqueosAmbiente/` | `bloqueos_ambiente` | RF06/RF12 | `AddAsync` + `RegistrarDesbloqueoAsync` |
| `HistorialUsoEquipo/` | `historial_uso_equipo` | RF10 | `AddAsync` + `CerrarUsoAsync` |

## Namespaces

| Rol | Ejemplo |
|-----|---------|
| Entidad + puertos | `edificio_digital.Models.Domain.Recursos.BloqueosAmbiente` |
| DTOs | `edificio_digital.Models.Recursos.BloqueosAmbiente` |

Rutas: `AppConstants.ApiRoutes.Recursos.*` y `AppConstants.BlazorRoutes.Admin.*`.
