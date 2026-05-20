# Registro de cambios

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
