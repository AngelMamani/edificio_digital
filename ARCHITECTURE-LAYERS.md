# Arquitectura limpia — edificio_digital

## Capas (4 proyectos + host)

| Capa | Proyecto | Responsabilidad |
|------|----------|-----------------|
| **Domain + contratos** | `edificio_digital.Models` | Entidades de dominio, DTOs, excepciones, `AppConstants` (API, roles, claims). Sin UI ni EF. |
| **Application** | `edificio_digital.Service` | Casos de uso (`I*Service`), reglas de aplicación. Solo depende de Models. |
| **Infrastructure** | `edificio_digital.Entity` | EF Core, repositorios PostgreSQL, seeders, migraciones. Implementa puertos del dominio. |
| **Presentation (host)** | `edificio_digital` | API REST, JWT, composición DI, `Controllers` delgados → `I*Service`. |
| **Presentation (client)** | `edificio_digital.Client` | Blazor WASM, layouts, navegación, HTTP al host. Solo referencia **Models** (no Service ni Entity). |

## Dirección de dependencias

```
Client  ──► Models ◄── Service ◄── Entity
              ▲
              └── Host (API)
```

- **Prohibido**: Models → Service / Entity / Client.
- **Prohibido**: Client → Service / Entity.
- **Controllers**: sin lógica de negocio; delegar en `I*Service`.

## Constantes por capa

| Qué | Dónde |
|-----|--------|
| Rutas API (`/api/...`) | `Models.Common.AppConstants.ApiRoutes` — contrato host ↔ client |
| Roles, policies, claims JWT | `Models.Common.AppConstants` — alineado al dominio |
| Rutas Blazor (`/admin/sedes`, etc.) | `Client.Common.ClientAppConstants.BlazorRoutes` |

En Razor/C# del client:

- `AppConstants` → alias a `ClientAppConstants` (solo navegación UI).
- `Core` → alias a `Models.Common.AppConstants` (HTTP y auth compartido).

## Reglas por tipo de archivo

| Ubicación | Una responsabilidad |
|-----------|---------------------|
| `Controllers/*.cs` | Adaptador HTTP: validar modelo, llamar servicio, devolver status. |
| `*Service.cs` | Caso de uso + validación de aplicación. |
| `PostgreSql*Repository.cs` | Persistencia; traducir errores técnicos (FK) a excepciones de dominio. |
| `Views/**/*.razor` | UI y markup; orquestación en `Client/Services/**` (`ISedeApiClient`, `SedeListAdminService`, etc.). |
| `Client/Services/**` | HTTP al host (`*ApiClient`), estado de listado optimista, sin reglas de dominio. |
| `DbSeeder` / `CatalogSeeder` | Solo datos de arranque; sin reglas de negocio de pantalla. |

## Flujo típico (Sedes)

1. Usuario en `Index.razor` (Client).
2. `HttpClient` → `DELETE /api/admin/estructura/sedes/{id}/permanente`.
3. `SedesController` → `ISedeService.DeletePermanentlyAsync`.
4. `SedeService` → `ISedeCommandRepository.DeleteAsync`.
5. `PostgreSqlSedeRepository` → PostgreSQL.
