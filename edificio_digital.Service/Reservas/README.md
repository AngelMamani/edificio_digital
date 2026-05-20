# Application · Reservas (RF10, RF11, RF12)

Prioridades, solicitudes, calendario y uso real de ambientes. **Application depende de Domain**; referencias cruzadas solo por `Guid`.

## Servicios

| Servicio | Casos de uso |
|----------|----------------|
| `PrioridadReservaService` | List, Get, Create, Update, SetActivo |
| `ReservaService` | List, Get, Create (`solicitanteId` del usuario autenticado), Update, `CambiarEstado` |
| `ReservaCalendarioDiaService` | List, Get, Create, Update, `CambiarEstado`; reserva en estado APROBADA o EN_USO |
| `HistorialUsoAmbienteService` | List, Get, `RegistrarInicio`, `CerrarUso` |

## Registro DI

```csharp
services.AddReservasApplicationServices();
```

## Notas Presentation (futuro)

- `ReservaService.CreateAsync` recibe `Guid solicitanteId` desde el usuario autenticado en el controller.
- `PrioridadAplicada` en alta se resuelve por `GetActivaPorTipoUsuarioAsync` del solicitante.

## Capas

| Capa | Responsabilidad |
|------|-----------------|
| Domain | `ValidarDatosBasicos`, `ValidarRegistroInicio` / `ValidarCierre`, catálogos, `PermiteGestionCalendario` |
| Application | Existencia de padres, ambiente activo, uso abierto único, prioridad aplicada, mapeo DTO |
