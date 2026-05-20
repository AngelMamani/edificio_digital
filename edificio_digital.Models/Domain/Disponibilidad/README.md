# Domain · Disponibilidad

Módulo de **franjas horarias y disponibilidad por ambiente** (RF08, RF09). Las tablas viven en esquema BD `seguridad`; el dominio se organiza por concepto de negocio.

## Árbol

```text
Domain/Disponibilidad/
├── README.md
├── FranjasHorarias/
└── DisponibilidadesAmbiente/

Disponibilidad/
├── FranjasHorarias/
└── DisponibilidadesAmbiente/
```

## Relaciones (solo Guid entre módulos)

```text
franjas_horarias ── disponibilidades_ambiente ── ambientes (Estructura)
```

## Progreso

| Carpeta | Tabla BD | RF | Estado |
|---------|----------|-----|--------|
| `FranjasHorarias/` | `seguridad.franjas_horarias` | RF09 | Listo |
| `DisponibilidadesAmbiente/` | `seguridad.disponibilidades_ambiente` | RF08 | Listo |

## Namespaces

| Rol | Ejemplo |
|-----|---------|
| Entidad + puertos | `edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias` |
| DTOs | `edificio_digital.Models.Disponibilidad.FranjasHorarias` |

Rutas: `AppConstants.ApiRoutes.Disponibilidad.*` y `BlazorRoutes.Admin.*`.

Consulta pública: `AppConstants.ApiRoutes.Publico.Ambientes.Disponibilidad` (Presentation futura).
