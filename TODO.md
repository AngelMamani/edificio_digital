# Registro de cambios

## 2026-05-19 — Usuarios: protección admin del sistema y recuperación seed

- `UsuarioSistemaSeed`: reserva `admin@edificiodigital.com` / usuario `admin` en altas.
- `UsuarioService`: no quitar rol admin ni desactivar al último admin activo; mensaje claro en alta con datos reservados.
- `DbSeeder`: restaura rol admin **vigente** si se cerró; reset de contraseña/datos del seed solo en **Development**.
- `PostgreSqlUsuarioRepository`: `CountActiveUsersWithRoleAsync`; `ReplaceRolesAsync` falla si ningún rol existe en catálogo.
- Blazor `Crear.razor`: aviso para no confundir alta con editar la cuenta seed.

## 2026-05-19 — Presentation · CRUD Usuarios (Admin)

- API: `UsuariosController` (GET list/detail, POST, PUT) — ya existía.
- Blazor: `Index` (tabla), `Crear`, `Editar`, `UsuarioFormFields`.
- Rutas Blazor: listado `UsuariosList` (`/admin/usuarios-list`), `UsuariosNuevo`, `UsuariosEditar(id)`. API sigue en `/api/admin/usuarios`.
- Baja lógica: desactivar con checkbox **Activo** en edición (sin DELETE físico).

## 2026-05-19 — Infrastructure · DbSeeder solo Domain (sin Models.Common)

- `DbSeeder` usa `UsuarioRolesProyeccion` + `RolNombresSistema` (Domain).
- Nuevo `Domain/Seguridad/Roles/RolNombresSistema.cs`.
- `AppConstants.Roles` reexporta Domain (Presentation/Client sin duplicar códigos).

## 2026-05-19 — Infrastructure · DER completo (Recursos, Disponibilidad, Reservas, Auditoría)

**14 repos PostgreSQL** (1 clase por archivo) + 4 extensiones DI:

- `Entity/Recursos/` — Equipo, BloqueoAmbiente, HistorialTipoAmbiente, HistorialUsoEquipo.
- `Entity/Disponibilidad/` — FranjaHoraria, DisponibilidadAmbiente.
- `Entity/Reservas/` — PrioridadReserva, Reserva, ReservaCalendarioDia, HistorialUsoAmbiente.
- `Entity/Auditoria/` — BitacoraAuditoria, HistorialLogin, HistorialConfiguracion, HistorialMovimientoGlobal (append-only).

**`Program.cs`:** `Add*Repositories()` + `Add*ApplicationServices()` para los 6 módulos DER (Estructura → Auditoría).

**Capa Infrastructure del DER:** cerrada. Sin validaciones de negocio en repos.

## 2026-05-19 — Infrastructure · Seguridad (completo)

**`edificio_digital.Entity/Seguridad/`:**

- `PostgreSqlRolRepository`, `PostgreSqlPermisoRepository`, `PostgreSqlRolPermisoRepository`, `PostgreSqlUsuarioRolRepository`.
- `SeguridadInfrastructureExtensions.AddSeguridadRepositories()`.
- Cableado en `Program.cs` + `AddSeguridadApplicationServices()`.
- Guía: `Entity/Seguridad/README.md`.

## 2026-05-19 — Infrastructure · Estructura cableada en Presentation

**`edificio_digital` (Program.cs):**

- `AddEstructuraRepositories()` + `AddEstructuraApplicationServices()`.
- Repos ya existían en `Entity/Estructura/` (5 × `PostgreSql*Repository`).
- Guía: `Entity/Estructura/README.md`.

## 2026-05-19 — Application · Auditoría (completo) — capa Application cerrada

**Solo `edificio_digital.Service`:**

- `BitacoraAuditoriaService`, `HistorialLoginService`, `HistorialConfiguracionService`, `HistorialMovimientoGlobalService`.
- `AuditoriaServiceExtensions.AddAuditoriaApplicationServices()`.
- Domain: `HistorialConfiguracion.NormalizarAccion`.
- Guía: `Service/Auditoria/README.md`.
- **Todos los módulos DER tienen servicios Application.**

## 2026-05-19 — Application · Reservas (completo)

**Solo `edificio_digital.Service`:**

- `PrioridadReservaService`, `ReservaService`, `ReservaCalendarioDiaService`, `HistorialUsoAmbienteService`.
- `ReservasServiceExtensions.AddReservasApplicationServices()`.
- Domain: normalizadores en `Reserva`, `ReservaCalendarioDia`, `HistorialUsoAmbiente`.
- Guía: `Service/Reservas/README.md`.

## 2026-05-19 — Application · Disponibilidad (completo)

**Solo `edificio_digital.Service`:**

- `FranjaHorariaService`, `DisponibilidadAmbienteService`.
- `DisponibilidadServiceExtensions.AddDisponibilidadApplicationServices()`.
- Guía: `Service/Disponibilidad/README.md`.
- `dotnet build edificio_digital.Service` — OK.

## 2026-05-19 — Application · alineación global con Domain (antes de Disponibilidad)

**Domain:** `Ambiente`, `Dependencia`, `Piso`, `Usuario` + catálogos (`*Tipos.EsValido`, `UsuarioRolesProyeccion`).

**Application refactorizado:** `AmbienteService`, `DependenciaService`, `PisoService`, `UsuarioService` (+ Recursos ya alineado).

- Sin `ValidarTipo`/`ValidarEstado`/`HashSet` duplicados en servicios.
- Application: padres activos, unicidad, orquestación, mapeo DTO.

## 2026-05-19 — Application · Recursos · alineación con Domain

- Reglas de catálogo (`EquipoTipos`, `AmbienteTipos`) y `ValidarDatosBasicos` en entidades Domain.
- `EquipoService` / `HistorialTipoAmbienteService`: sin `ValidarTipo`/`ValidarEstado` duplicados en Application.
- Application conserva solo: referencias activas, unicidad, coherencia entre agregados.

## 2026-05-19 — Application · Recursos (completo, build OK)

**Solo `edificio_digital.Service`:**

- `EquipoService`, `HistorialTipoAmbienteService`, `BloqueoAmbienteService`, `HistorialUsoEquipoService`.
- `RecursosServiceExtensions.AddRecursosApplicationServices()`.
- Guía: `Service/Recursos/README.md`.
- **Fix CS0118:** alias `HistorialTipoAmbienteRegistro` / `HistorialUsoEquipoRegistro` en servicios cuyo namespace coincide con el tipo Domain.
- `dotnet build edificio_digital.Service` — 0 errores.

## 2026-05-19 — Application · Estructura (cerrado) + Seguridad (nuevo)

**Solo `edificio_digital.Service`:**

- `EstructuraServiceExtensions.AddEstructuraApplicationServices()` — 5 servicios ya implementados.
- `Seguridad/`: `RolService`, `PermisoService`, `RolPermisoService`, `UsuarioRolService` + extensiones DI.
- Eliminado archivo basura `Nuevo archivo`.
- Guías: `Service/Estructura/README.md`, `Service/Seguridad/README.md`.

## 2026-05-19 — Domain · Auditoría (completo) — DER cerrado en Models

**Solo `edificio_digital.Models`:**

- `AuditoriaAcciones` + 4 submódulos append-only (bitácora, login, configuración, movimiento global).
- DTOs consulta/registro, puertos List/Get/Add.
- `AppConstants.ApiRoutes.Auditoria.*` y rutas Blazor admin.
- Guía: `Domain/Auditoria/README.md`.

**Núcleo Domain:** todas las tablas del DER de negocio modeladas (Estructura, Recursos, Disponibilidad, Reservas, Seguridad, Usuarios, Auditoría + Auth).

## 2026-05-19 — Domain · Seguridad (completo)

**Solo `edificio_digital.Models`:**

- `Roles/`, `Permisos/` (+ `PermisoAcciones`), `RolesPermisos/`, `UsuariosRoles/`.
- DTOs, puertos, `AppConstants.ApiRoutes.Seguridad.*`.
- Guía: `Domain/Seguridad/README.md`.

## 2026-05-19 — Domain · Reservas (completo)

**Solo `edificio_digital.Models`:**

- `PrioridadesReserva/`, `Reservas/` (+ tipos/estados/franja), `ReservasCalendarioDia/`, `HistorialUsoAmbiente/`.
- DTOs, puertos y `AppConstants.ApiRoutes.Reservas.*`.
- Guía: `Domain/Reservas/README.md`.

## 2026-05-19 — Domain · Disponibilidad (completo)

**Solo `edificio_digital.Models`:**

- `FranjasHorarias/`: entidad, `FranjaHorariaDiasSemana`, puertos CRUD catálogo, unicidad día+horario.
- `DisponibilidadesAmbiente/`: vigencias, `EstaVigenteEn`, `SetDisponibleAsync`, DTOs crear/actualizar.
- `AppConstants`: rutas API/Blazor admin disponibilidad.
- Guía: `Domain/Disponibilidad/README.md`.

## 2026-05-19 — Domain · Recursos (esquema completo)

**Solo `edificio_digital.Models`:**

- `HistorialTipoAmbiente/`: entidad append-only, puertos List/Get/Add, DTOs registrar cambio.
- `BloqueosAmbiente/`: entidad bloqueo/desbloqueo, `ValidarRegistroBloqueo` / `ValidarDesbloqueo`, puertos + `ExisteBloqueoVigenteEnAmbienteAsync`.
- `HistorialUsoEquipo/`: inicio/cierre de uso, `ExisteUsoAbiertoPorEquipoAsync`, DTOs inicio y cerrar.
- `AppConstants`: rutas API/Blazor para los tres submódulos.
- `Domain/Recursos/README.md` actualizado (4/4 tablas DER recursos).

## 2026-05-19 — Domain · Recursos · Equipo (RF03)

**Solo `edificio_digital.Models`:**

- `Domain/Recursos/Equipos/`: entidad, `EquipoTipos`, `EquipoEstados`, puertos Repository/Query/Command.
- `Recursos/Equipos/`: DTOs de listado, detalle, crear, actualizar, resultado.
- `AppConstants`: rutas API y Blazor admin equipos.
- Guía: `Domain/Recursos/README.md`.

## 2026-05-19 — Domain · Usuarios (núcleo listo para Application)

**Solo capa Domain (`edificio_digital.Models`):**

- Entidad `Usuario` + `UsuarioTipos` + `ValidarDatosBasicos`.
- Puertos: `IUsuarioRepository` (listado), `IUsuarioQueryRepository`, `IUsuarioCommandRepository`.
- DTOs: listado, detalle, crear, actualizar, roles, resultado de operación.
- `AppConstants.ApiRoutes.Usuarios` y `AppConstants.BlazorRoutes.Admin`.
- Guía: `Domain/Usuarios/README.md`.

## 2026-05-19 — Domain · Estructura · Sede (RF01)

**Solo `edificio_digital.Models`:**

- Entidad `Sede` + puertos `ISedeRepository`, `ISedeQueryRepository`, `ISedeCommandRepository`.
- DTOs en `Estructura/` (listado, detalle, crear, actualizar, resultado).
- `AppConstants.ApiRoutes.Estructura.Sedes` y `BlazorRoutes.Admin.Sedes`.
- Guía: `Domain/Estructura/README.md`.

## 2026-05-19 — Domain · Estructura · Edificio (RF01)

**Solo `edificio_digital.Models`:**

- Entidad `Edificio` + puertos `IEdificioRepository`, `IEdificioQueryRepository`, `IEdificioCommandRepository`.
- DTOs Edificio en `Estructura/`.
- `AppConstants.ApiRoutes.Estructura.Edificios` y `BlazorRoutes.Admin.Edificios`.

## 2026-05-19 — Reorganización Domain · Estructura

Carpetas por entidad: `Domain/Estructura/{Sedes,Edificios,Pisos}/` y `Estructura/{Sedes,Edificios,Pisos}/` (namespaces actualizados).

## 2026-05-19 — Domain · Estructura · Piso (RF01)

**Solo `edificio_digital.Models`:** entidad, puertos `IPiso*`, DTOs, rutas en `AppConstants`.

## 2026-05-19 — Domain · Estructura · Dependencia (RF05)

**Solo `edificio_digital.Models`:** carpeta `Dependencias/`, entidad, tipos, puertos, DTOs, rutas.

## 2026-05-19 — Domain · Estructura · Ambiente (RF02, RF04, RF06, RF11)

**Solo `edificio_digital.Models`:** carpeta `Ambientes/`, tipos, estados, puertos, DTOs, rutas admin + público (futuro).

### TODO · Domain — Estructura cerrada

Módulo **Estructura** completo en Domain (5 entidades). Siguiente módulo DER sugerido: **Reservas** o **Application de Usuarios**.

### TODO · Capa Application

- [x] **Usuarios** — `List`, `GetById`, `Create`, `Update` (+ Entity repos Query/Command).
- [x] **Sedes** — `ISedeService` / `SedeService` (solo Application).
- [ ] **Edificios** — `IEdificioService` / `EdificioService` (solo Application).
- [ ] Edificios → Pisos → Dependencias → Ambientes.

### TODO · Capa Application (siguiente)

- [ ] `IUsuarioService`: List, GetById, Create, Update, SetActivo, ReplaceRoles.
- [ ] Orquestar unicidad email/usuario vía `IUsuarioQueryRepository`.
- [ ] Hash de contraseña en Create con `IPasswordHasher` (no exponer en DTOs de salida).

### TODO · Capa Infrastructure (después de Application)

- [ ] Implementar `IUsuarioQueryRepository` e `IUsuarioCommandRepository` en Entity.
- [ ] Registrar puertos en `Program.cs`.

### TODO · Presentation (al final)

- [ ] Endpoints REST según `AppConstants.ApiRoutes.Usuarios`.
- [ ] Formularios Blazor (RF10).
- [ ] Auditoría altas/cambios (RNF03).

## 2026-05-19 — Application · Comentarios `//` en Service

**Solo `edificio_digital.Service`:**

- Comentarios de línea `//` en español (sin XML `summary`) en clases y métodos.
- Archivos: `Auth/*`, `Usuarios/*`, `Estructura/Sedes/*`.

## 2026-05-19 — Application · Estructura · Edificio (RF01)

**Solo `edificio_digital.Service`:**

- `Estructura/Edificios/IEdificioService.cs`, `EdificioService.cs`.
- List, Get, Create, Update, SetActivo; unicidad código por sede; sede debe existir y estar activa.
## 2026-05-19 — Application · Estructura · Piso (RF01)

**Solo `edificio_digital.Service`:**

- `Estructura/Pisos/IPisoService.cs`, `PisoService.cs`.
- List, Get, Create, Update, SetActivo; número único por edificio; edificio debe existir y estar activo.

## 2026-05-19 — Application · Estructura · Dependencia (RF05)

**Solo `edificio_digital.Service`:**

- `Estructura/Dependencias/IDependenciaService.cs`, `DependenciaService.cs`.
- Tipos FACULTAD / AREA_ADMINISTRATIVA; código único por sede; sede activa.

## 2026-05-19 — Application · Estructura · Ambiente (RF02, RF04, RF06)

**Solo `edificio_digital.Service`:**

- `Estructura/Ambientes/IAmbienteService.cs`, `AmbienteService.cs`.
- Piso y dependencia activos; tipos y estados de catálogo; SetEstado; código único por piso.

### TODO · Application Estructura — completado

- [x] Sedes, Edificios, Pisos, Dependencias, Ambientes.
- [ ] Siguiente fase: Infrastructure (repositorios Entity + DI).

## 2026-05-19 — Infrastructure · CatalogSeeder alineado al dominio

**Solo `edificio_digital.Entity/Data/CatalogSeeder.cs`:**

- Dependencia demo: `AREA_ADMINISTRATIVA` (antes `Académica`).
- Ambiente demo: tipo `AULA`, estado `ACTIVO` (antes `Aula` / `Operativo`).
- Equipo demo: estado `ACTIVO`, tipo `PROYECCION`.
- Al reiniciar la app, corrige registros demo existentes con valores legacy.

## 2026-05-19 — Infrastructure · Estructura (repositorios + DI)

**`edificio_digital.Entity/Estructura/`:**

- `PostgreSqlSedeRepository`, `PostgreSqlEdificioRepository`, `PostgreSqlPisoRepository`,
  `PostgreSqlDependenciaRepository`, `PostgreSqlAmbienteRepository`.
- Cada uno implementa Repository + Query + Command del dominio; mapeo EF ↔ Domain.

**`Estructura/EstructuraInfrastructureExtensions.cs`:**

- `AddEstructuraRepositories()` — solo puertos/repositorios (sin `I*Service`).

**No tocar en esta fase:** `Program.cs`, controllers, Blazor (Presentation).

## 2026-05-19 — Infrastructure · Comentarios `//` en repositorios

**Solo `edificio_digital.Entity`:**

- Comentarios de línea en Auth, Usuarios y Estructura (repos + `EstructuraInfrastructureExtensions`).

### TODO · Presentation (después de Infrastructure)

- [ ] `Program.cs`: `AddEstructuraRepositories()` + registrar `I*Service` de Application.
- [ ] Controllers admin bajo `AppConstants.ApiRoutes.Estructura.*`.
