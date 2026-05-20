# Application · Auditoría (RF15)

Trazabilidad append-only: bitácora, login, configuración y movimientos globales. **Application depende de Domain** (`ValidarRegistro`).

## Servicios

| Servicio | Casos de uso |
|----------|----------------|
| `BitacoraAuditoriaService` | List, Get, `Registrar` (+ valida actor usuario si viene en request) |
| `HistorialLoginService` | List, Get, `Registrar` |
| `HistorialConfiguracionService` | List, Get, `Registrar` |
| `HistorialMovimientoGlobalService` | List, Get, `Registrar` |

No hay Update ni Delete: el dominio es solo consulta y alta.

## Registro DI

```csharp
services.AddAuditoriaApplicationServices();
```

## Integración futura

- `AuthService` puede llamar a `IHistorialLoginService.RegistrarAsync` tras login fallido/exitoso.
- Middleware o decoradores de repositorio pueden usar `IBitacoraAuditoriaService` / `IHistorialMovimientoGlobalService`.

## Capas

| Capa | Responsabilidad |
|------|-----------------|
| Domain | `ValidarRegistro`, `AuditoriaAcciones.EsValida`, normalizadores |
| Application | Filtros de listado, existencia de actor (bitácora), `FechaHora = UtcNow`, mapeo DTO |
