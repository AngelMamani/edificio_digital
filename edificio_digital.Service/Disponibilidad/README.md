# Application · Disponibilidad (RF08, RF09)

Franjas horarias y ventanas de disponibilidad por ambiente. **Application depende de Domain**; consultas a Estructura solo por `Guid`.

## Servicios

| Servicio | Casos de uso |
|----------|----------------|
| `FranjaHorariaService` | List, Get, Create, Update; unicidad día + horario |
| `DisponibilidadAmbienteService` | List, Get, Create, Update, `SetDisponible`; valida ambiente activo y franja existente |

## Registro DI

```csharp
services.AddDisponibilidadApplicationServices();
```

## Reglas en capas

| Capa | Responsabilidad |
|------|-----------------|
| Domain | `FranjaHoraria.ValidarDatosBasicos`, `DisponibilidadAmbiente.ValidarDatosBasicos`, `EstaVigenteEn` |
| Application | Existencia de ambiente/franja, ambiente activo, unicidad franja, mapeo DTO |

Infrastructure (repos PostgreSQL) y `Program.cs` se registran en su fase.
