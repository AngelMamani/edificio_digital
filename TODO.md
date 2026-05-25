# Registro de cambios

## 2026-05-20 — Merge `frontend` → `main`

- Integración: UI (dashboard, layouts admin/solicitante, auth, CSS/JS, 3D) + backend completo de `main`.
- `AppConstants.BlazorRoutes` unificado (sin clase duplicada); rutas estructura en `/admin/sedes`, etc.
- Seeder: admin, solicitante de prueba y vínculo admin–dependencia; arranque con try/catch si falla PostgreSQL.

---

## Backend y dominio (`main`)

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
- [x] Controllers admin bajo `AppConstants.ApiRoutes.Estructura.*` (integrado en merge).

---

## UI / Frontend (rama `frontend`)

## 2026-05-20 — Sincronización a carpeta Git (`edificio_digital`)

- Copiado desde `edificio_digital-main` → `a:\PROYECTO DE PRACTICA\edificio_digital` (robocopy, sin `bin`/`obj`/.git).
- ~70 archivos actualizados; ~61 cambios visibles en `git status` (layouts admin/solicitante, auth, vistas, CSS/JS, `Program.cs`, etc.).
- **Compilación**: `dotnet build` OK tras limpiar artefactos WASM viejos en `Client\bin`.
- **Siguiente paso (manual)**: `git add`, commit y `git push` en la rama acordada con el compañero.

## 2026-05-20 — Dashboard solicitante (revisión requisitos)

- **Panel `/solicitante`**: bienvenida, botón «Nueva reserva», resumen (total/pendientes/aprobadas/rechazadas), chips de estado, accesos rápidos (solo reservas y consulta), últimas solicitudes.
- **Sin admin**: menú sin usuarios, sedes, edificios, pisos, dependencias, auditoría, roles ni panel administrador.
- **FIXME**: API de reservas del solicitante para datos reales.

## 2026-05-20 — Dashboard admin completo (estructura recomendada)

- **Panel `/admin`**: bienvenida, 6 tarjetas resumen (usuarios, sedes, edificios, pisos, ambientes, reservas), accesos rápidos a módulos, reservas recientes/pendientes, actividad/auditoría.
- **Datos**: placeholders demo; conteo de **usuarios** desde `api/admin/users/list` si la API responde.
- **Rutas**: todas con página placeholder (`usuarios-list`, sedes, edificios, pisos, dependencias, ambientes, reservas, auditoría).
- **FIXME**: endpoint dedicado de dashboard para métricas y listas en vivo.

## 2026-05-20 — Sesión dinámica + revisión seguridad solicitante

- **Usuario en UI**: `UserSessionDisplay` + `UserClaims` leen nombre/correo del JWT vía `AuthorizeView` (no texto fijo en layouts).
- **JWT**: claims `ClaimTypes.Name` / `ClaimTypes.Email` + mapeo `nombre_completo` y `email` al parsear token.
- **Logout**: borra `ed_access_token` (`TokenStorage.AccessTokenKey`) y redirige a `/login`.
- **Rutas**: sin token → `/login`; rol incorrecto → `/access-denied`; `RoleGuard` + `AuthorizeRouteView`.
- **Prueba manual**: login solicitante → F5 en `/solicitante` → logout (ver localStorage) → ir a `/solicitante` → intentar `/admin`.

## 2026-05-20 — Layout solicitante tipo dashboard

- **SolicitanteLayout**: sidebar (Principal, Reservas, Consulta, Cuenta), usuario/correo, cerrar sesión fijo, responsive.
- **Rutas**: `/solicitante`, `/solicitante/nueva-reserva`, `/mis-reservas`, `/ambientes`, `/disponibilidad`.
- **Vistas**: panel con accesos rápidos; esqueletos para mis reservas, ambientes y disponibilidad.
- **Estilos**: `wwwroot/css/solicitante-layout.css` (paleta UNAMAD).
- **Pendiente (futuro)**: Perfil, historial de solicitudes, notificaciones.

## 2026-05-20 — Mejoras panel admin (recomendaciones)

- **Dependencias** en menú Gestión (orden: Usuarios → Sedes → Edificios → Pisos → Dependencias → Ambientes); ruta `/admin/dependencias`.
- **Sidebar**: navegación con scroll interno; pie fijo con sesión y «Cerrar sesión» siempre visible.
- **Responsive**: menú lateral en móvil (hamburguesa, overlay, ancho 88vw, bloqueo scroll).
- **Dashboard**: nota sobre indicadores «—»; FIXME para conectar conteos reales vía API.
- **Pendiente (futuro)**: módulos Recursos / Equipos / Bloqueos de ambiente cuando exista API.

## 2026-05-20 — Pantalla en blanco al ejecutar (arranque WASM)

- **Causa**: `prerender: false` deja el HTML vacío hasta cargar WASM; caché antigua o PostgreSQL caían sin mensaje visible.
- **Cambios**: pantalla «Cargando…» (`app-loading.css`, `app-startup.js`), `CascadingAuthenticationState`, página 404, HTTPS solo fuera de Development, seeder con try/catch si falla PostgreSQL, `blazor.web.js` antes de scripts externos.

## 2026-05-19 — Layout administrador tipo dashboard

- **AdminLayout**: sidebar fijo (navegación completa), barra superior, usuario/correo en sesión, cerrar sesión, responsive con menú móvil.
- **Rutas** en `AppConstants.BlazorRoutes`: usuarios, sedes, edificios, pisos, ambientes, reservas, auditoría.
- **Vistas**: panel principal con tarjetas de módulos e indicadores; páginas esqueleto para módulos pendientes.
- **Estilos**: `wwwroot/css/admin-layout.css` (paleta UNAMAD / vidrio institucional).

## 2026-05-19 — Copy institucional + login UNAMAD + marca sin versión

- **Textos**: «SSO institucional» → «Autenticación institucional»; «Última sync hace 12s» → «Información referencial del sistema»; pie sin «SSO».
- **Navbar**: eliminado «· v2.4» junto al logo; título de marca más legible.
- **Login**: botón y acentos en rojo UNAMAD (`btn-ed-accent`), tarjeta con barra superior institucional, logo sin versión.
- **Estilo**: mayor contraste en meta del hero, menú y formulario de acceso (`public-layout.css`).

## 2026-05-19 — Fix Blazor WASM 404 / SRI (_framework)

- **Problema**: `Failed to fetch` en `.wasm`/`.pdb` con integridad SHA-256 vacía (`47DEQpj8…` = respuesta 404); Blazor no arrancaba.
- **Causa**: Caché del navegador con hashes antiguos (`qc2obpmhgy`, `7zjpw4h48q`) tras recompilar; proceso en ejecución impedía sincronizar assets; PDB opcional fallaba igual que WASM.
- **Cambios**:
  - `Program.cs`: `UseWebAssemblyDebugging()` en Development; CSP `connect-src` incluye `https://cdn.jsdelivr.net` (source maps Bootstrap).
  - `edificio_digital.Client.csproj`: `WasmDebugLevel` = 0.
  - `edificio_digital.csproj`: `BuildProjectReferences` = true.
- **Acción usuario**: Detener `dotnet run`, `dotnet build`, recarga forzada (Ctrl+Shift+R) o borrar datos del sitio en `localhost:5049`.

## 2026-05-19 — Corrección sesión tras logout

- **Problema**: Tras cerrar sesión, navegar manualmente a `/admin` volvía a autenticar al usuario.
- **Causa**: La cookie de refresh seguía activa; el `AuthorizationMessageHandler` renovaba el access token ante cualquier 401, incluso sin token en `localStorage`. El endpoint `logout` exigía JWT y a veces no revocaba la cookie.
- **Cambios**:
  - `POST /api/auth/logout` ahora es `[AllowAnonymous]` y revoca la cookie de refresh.
  - `AuthorizationMessageHandler` solo hace refresh si la petición original llevaba access token; `logout` excluido del ciclo refresh.
  - `JwtAuthenticationStateProvider` elimina tokens expirados o inválidos de `localStorage`.
  - `RoleGuard` valida por estado de autenticación, no solo por presencia del token.
  - `AuthSession.SignOutAsync()` centraliza logout (limpia cliente → revoca servidor → redirige).
  - `[Authorize(Roles = ...)]` en `Views/Admin` y `Views/Solicitante` para bloquear rutas en el router.

## 2026-05-19 — Redirección automática por rol tras login

- **`RoleNavigation`**: resuelve `/admin` o `/solicitante` según rol (API, JWT o claims).
- **`AppConstants.BlazorRoutes`**: rutas WASM centralizadas.
- **`Login.razor`**: redirige al panel correcto tras login; si ya hay sesión, evita mostrar el formulario.
- **`Home.razor`**: usuarios autenticados en `/` van a su panel.
- **`PublicLayout`**: botón «Ir a mi panel» usa la misma lógica.
- **Seeder**: usuario de prueba `solicitante@edificiodigital.com` / `solicitante`.

## 2026-05-19 — Protección de rutas privadas (admin + solicitante)

- **Doble capa**: `[Authorize(Policy = ...)]` en `_Imports` + `RoleGuard` en layouts (bloquea UI hasta validar rol).
- **Solicitante**: mismo patrón que admin (`SolicitanteOnly` + `RoleGuard` con `ChildContent`).
- **Routes.razor**: plantilla `Authorizing` y redirecciones vía `AppConstants.BlazorRoutes`.
- **AccessDenied**: enlace a panel según rol o a login si no hay sesión.
- **Usuarios/_Imports**: política `AdminOnly` explícita en subcarpeta.

## 2026-05-19 — Layout público + edificio 3D en landing

- **PublicLayout**: navbar glass (logo, menú público, login/reservar), sin enlaces admin/solicitante, footer institucional.
- **Home**: hero dos columnas alineado a plantilla; secciones Ambientes y Disponibilidad.
- **EdificioModelo3d**: canvas Three.js procedural (rotación suave) + tarjetas flotantes de estado.
- **Assets**: `wwwroot/css/public-layout.css`, `wwwroot/js/edificio-3d.js`.

## 2026-05-19 — Landing UNAMAD (colores + edificio 3D realista)

- **3D**: fachada tipo Centro de Formación Académica — pilares rojos, curtain wall oscuro, rejilla de ventanas, letrero y acento verde.
- **Eliminado**: tarjetas flotantes de demo (ocupación falsa, próxima reserva); solo pie de caption institucional.
- **Paleta pública**: rojo `#c62828`, vidrio `#1a2744`, verde logo, combinado con lila del sistema.
- **UI**: botones `btn-ed-accent`, logo con pilares rojos, footer carbón + borde rojo, gradientes del hero.

## 2026-05-19 — Fix edificio 3D no visible en hero

- Three.js **v0.149** precargado en `App.razor` (global `THREE`).
- Init por **id de canvas** (`edificio-hero-canvas`) + espera de tamaño del contenedor.
- Canvas en capa `ed-hero-3d__stage` sobre el gradiente.
- Respaldo **CSS 3D** del edificio (pilares rojos + vidrio) si WebGL falla; se oculta al cargar Three.
