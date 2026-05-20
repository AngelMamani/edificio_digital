# Application · Recursos (RF03, RF06, RF09, RF10)

Equipamiento y trazabilidad. **Application depende de Domain**: normalización y `ValidarDatosBasicos` / `ValidarRegistro*` en entidades; aquí solo orquestación (existencia de padres, unicidad, sincronización entre agregados).

Consultas cruzadas a Estructura/Usuarios solo por `Guid` vía puertos.

## Servicios

| Servicio | Casos de uso |
|----------|----------------|
| `EquipoService` | CRUD + `SetEstado`; valida ambiente/dependencia activos |
| `HistorialTipoAmbienteService` | List, Get, `RegistrarCambio` (historial + actualiza tipo ambiente) |
| `BloqueoAmbienteService` | List, Get, `Crear` (usuario actor), `Desbloquear`; sincroniza estado ambiente |
| `HistorialUsoEquipoService` | List, Get, `RegistrarInicio`, `CerrarUso` |

## Registro DI

```csharp
services.AddRecursosApplicationServices();
```

## Notas Presentation (futuro)

- `Crear`/`Desbloquear` bloqueo reciben `Guid` del usuario autenticado desde el controller.
