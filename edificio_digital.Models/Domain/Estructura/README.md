# Domain · Estructura

Módulo de **infraestructura física** (esquema BD `estructura`). Cada entidad del DER tiene **su propia carpeta**.

## Árbol de carpetas

```text
Domain/Estructura/
├── README.md
├── Sedes/
├── Edificios/
├── Pisos/
├── Dependencias/
└── Ambientes/         ← RF02, RF04, RF06, RF11 (publicable)

Estructura/
├── Sedes/
├── Edificios/
├── Pisos/
├── Dependencias/
└── Ambientes/
```

## Jerarquía del negocio

```text
sedes → edificios → pisos → ambientes
         dependencias ────────┘ (asignación RF05)
```

## Progreso — módulo completo en Domain

| Carpeta | Tabla DER | RF | Estado |
|---------|-----------|-----|--------|
| `Sedes/` | `sedes` | RF01 | Listo |
| `Edificios/` | `edificios` | RF01 | Listo |
| `Pisos/` | `pisos` | RF01 | Listo |
| `Dependencias/` | `dependencias` | RF05 | Listo |
| `Ambientes/` | `ambientes` | RF02, RF04, RF06, RF11 | Listo |

## Namespaces

| Capa en Models | Ejemplo |
|----------------|---------|
| Entidad + puertos | `edificio_digital.Models.Domain.Estructura.Ambientes` |
| DTOs | `edificio_digital.Models.Estructura.Ambientes` |

## Ambientes — detalle

### Entidad y constantes

- `Ambiente.cs` — `PisoId`, `DependenciaId`, aforo, estado, `Publicable`, observación.
- `TipoAmbiente` / `TipoAmbienteCatalogoSeed` — catálogo en BD (AULA, LABORATORIO, AUDITORIO + los que agregue el admin).
- `AmbienteTipos` — alias de constantes del seed (defaults en DTOs).
- `AmbienteEstados` — ACTIVO, BLOQUEADO, INACTIVO.

### Puertos

| Interfaz | Métodos |
|----------|---------|
| `IAmbienteRepository` | `ListAsync(pisoId?, dependenciaId?, soloPublicables)` |
| `IAmbienteQueryRepository` | `GetByIdAsync`, `ExistsByCodigoEnPisoAsync` |
| `IAmbienteCommandRepository` | `AddAsync`, `UpdateAsync`, `SetEstadoAsync` |

### Rutas

- Admin: `AppConstants.ApiRoutes.Estructura.Ambientes`
- Público (futuro RF11): `AppConstants.ApiRoutes.Publico.Ambientes.Disponibilidad`
- UI admin: `BlazorRoutes.Admin.Ambientes`
- UI público: `BlazorRoutes.Publico.AmbientesDisponibles`

## Siguiente capa del proyecto

1. **Application** — casos de uso por módulo (Usuarios, luego Estructura).
2. **Infrastructure** — implementar puertos en Entity.
3. **Presentation** — API + Blazor.

Otros módulos DER (fuera de Estructura): **Reservas**, **Recursos/Equipos**, **Seguridad**, **Auditoría**.
