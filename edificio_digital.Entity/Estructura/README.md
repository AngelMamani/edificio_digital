# Infrastructure · Estructura

Persistencia PostgreSQL del árbol sede → edificio → piso → ambiente + dependencias.

## Repositorios

| Clase | Puertos Domain |
|-------|----------------|
| `PostgreSqlSedeRepository` | `ISedeRepository`, `ISedeQueryRepository`, `ISedeCommandRepository` |
| `PostgreSqlEdificioRepository` | `IEdificio*` (3) |
| `PostgreSqlPisoRepository` | `IPiso*` (3) |
| `PostgreSqlDependenciaRepository` | `IDependencia*` (3) |
| `PostgreSqlAmbienteRepository` | `IAmbiente*` (3) |

## Registro DI

```csharp
services.AddEstructuraRepositories();
```

Solo registra repositorios (no `I*Service`). El host también debe llamar `AddEstructuraApplicationServices()` desde `edificio_digital.Service`.

## Reglas

- Mapeo `MapToDomain` / `MapToEntity` entre `Entity.Model.*` y `Models.Domain.Estructura.*`.
- Sin validaciones de negocio (ya aplicadas en Application).
