# Application · Estructura (RF01, RF02, RF05)

Casos de uso del árbol **sede → edificio → piso → ambiente** + **dependencias**.

## Servicios

| Servicio | Dominio | Casos de uso |
|----------|---------|--------------|
| `SedeService` | `Domain.Estructura.Sedes` | List, Get, Create, Update, SetActivo |
| `EdificioService` | `Domain.Estructura.Edificios` | + valida sede activa |
| `PisoService` | `Domain.Estructura.Pisos` | + valida edificio activo |
| `DependenciaService` | `Domain.Estructura.Dependencias` | + tipo FACULTAD / AREA_ADMINISTRATIVA |
| `AmbienteService` | `Domain.Estructura.Ambientes` | + piso/dependencia activos, SetEstado |

## Registro DI (capa host, cuando corresponda)

```csharp
// Infrastructure: AddEstructuraRepositories()
// Application:
services.AddEstructuraApplicationServices();
```

## Reglas aplicadas

- Solo referencia `edificio_digital.Models`.
- Errores de negocio → `*OperationResultDto` con `IsSuccess = false`.
- **Application depende de Domain**: normalización y `ValidarDatosBasicos` en entidades; aquí solo padre activo, unicidad y mapeo DTO.
