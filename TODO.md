# Registro de cambios

## 2026-05-20 — Panel principal centrado en hub solicitante

- `MiCuenta.razor`: cabecera propia centrada (sin `PageHeader` con flex lateral).

## 2026-05-20 — Panel solicitante: pasos en fila y cabecera centrada

- `MiCuenta.razor`: intro centrada (título, chips y «Cómo reservar»).
- Pasos en **3 bloques horizontales** con conectores; paso principal en rojo sólido; «Ir →» en cada tarjeta.
- Responsive: columna en móvil.

## 2026-05-20 — Menú cuenta solicitante: rojo sólido (sin degradado)

- Panel, móvil, trigger y página Mi cuenta: `background: var(--ed-sol-red)` en lugar de gradientes.

## 2026-05-20 — Menú cuenta solicitante: fondo rojo sólido (sin transparencia)

- `--ed-sol-card` indefinida causaba panel transparente; variables rojas en `.ed-sol-account-menu`.
- Panel desktop y bloque móvil: gradiente rojo UNAMAD opaco; ítems con texto blanco.

## 2026-05-20 — Solicitante: «Mi cuenta» en menú + perfil con fondo rojo

- `SolicitanteAccountMenu.razor`: enlace **Mi cuenta** (desktop y móvil) hacia `/solicitante/mi-perfil`.
- Cabecera del menú con gradiente rojo UNAMAD (`--ed-sol-red` / `--ed-sol-red-dark`).
- Nueva vista `SolicitanteMiPerfil.razor`: nombre, correo, rol e identificador de usuario.
- Ruta `ClientAppConstants.BlazorRoutes.MiPerfil` y estilos en `solicitante-layout.css`.

## 2026-05-20 — Botones inicio y login: rojo fuerte UNAMAD

- `btn-ed-accent`, banner «Reservar ahora» y «Entrar al sistema»: sin gradiente rojo-naranja.
- `--ed-eddi-gradient-fire` ahora es rojo → rojo oscuro (`#c62828` → `#8e1c1c`).

## 2026-05-20 — Admin: módulo único Campus (sedes + edificios + pisos)

- Ruta `/admin/campus` con panel en 3 columnas en cascada.
- Menú lateral: un solo ítem «Campus y estructura».
- Rutas `/admin/sedes`, `/admin/edificios`, `/admin/pisos` redirigen al panel.

## 2026-05-27 — Home: dock de acciones del banner (presentable + interactivo)

- Panel glass con borde gradiente animado, badge con pulso «en vivo».
- CTA «Reservar ahora» con shimmer; chips Espacios/Horarios; «Cómo funciona» con chevron animado.
- Entrada slide-up al cargar (`ed-home-banner--ready`).

## 2026-05-27 — Home: banner a tamaño natural de imagen

- Quitado `100dvh` y `object-fit: cover`; imagen `width: 100%` + `height: auto` (proporción real).
- Desktop: `banner2.png` ancho completo. Móvil: `flyer.png` vía `<picture>`.
- Barra de CTAs debajo del banner (flujo normal, no superpuesta).

## 2026-05-27 — Home: banner pantalla completa + flyer móvil

- Banner ocupa `100dvh` edge-to-edge; imagen con `object-fit: cover` (desktop).
- Móvil (`≤768px`): `<picture>` cambia a `branding/flyer.png` con `object-fit: contain`.
- Barra de CTAs superpuesta en la parte inferior con degradado.

## 2026-05-27 — Home: primera sección = banner institucional interactivo

- Reemplazado `HomeHeroSection` por `HomeBannerSection` en `Home.razor`.
- Banner `branding/banner2.png` a ancho completo con efectos: ken burns, shine, parallax al cursor, partículas, barra de CTAs.
- Asset registrado en `BrandingAssets.BannerPrincipalPath`.
- JS: `initHomeBanner` en `public-home.js`.

## 2026-05-27 — Nav: menú limpio + botones con paleta EDDI

- Quitados Cómo funciona y Mis reservas del menú central.
- Botones pill restaurados; Iniciar sesión en teal/magenta.

## 2026-05-27 — Navbar rectangular full-width

- Barra pegada arriba, ancho completo, sin pill ni bordes redondeados.
- Logo | menú | acciones alineados en `ed-public-nav__inner`.
- Franja gradiente inferior; drawer móvil rectangular.

## 2026-05-27 — Nav: menú ampliado (Espacios, Horarios, Cómo funciona, Mis reservas)

- Ambientes + Disponibilidad renombrados a Espacios + Horarios (flujo separado, labels claros).
- Anclas: Cómo funciona, Contacto.

## 2026-05-27 — Hero/nav: efectos dinámicos + logo separado de botones

- Navbar: divisor vertical logo | botones, borde gradiente animado, sombra al scroll.
- Hero: spotlight al cursor, beams, shimmer en «precisión», badge flotante.

## 2026-05-27 — Nav: Contacto sin doble active + Mi cuenta con icono

- Contacto es ancla `#contacto` (no NavLink) para no marcar Inicio a la vez.
- Más separación entre botones del navbar.
- Botón `btn-ed-account` con icono de usuario.

## 2026-05-27 — Encabezado: estructura modular + responsive operativo

- **Componentes:** `PublicNavBar`, `PublicNavActions`, `HomeHeroActions`, `HomeHeroQuickLinks`, `HomeHeroShowcase`.
- **Móvil:** menú hamburguesa, drawer con enlaces y CTAs, botones hero full-width.
- **UI:** grid de CTAs, subrayado dentro del botón, toolbar ordenado.

## 2026-05-27 — Fix CSS calc partículas + tipografía bold encabezado

- Corregido `calc()` inválido en `.ed-hero-pro__particle` (línea 1141).
- Título hero 800/700, nav 600, botones hero 700.

## 2026-05-27 — Hero/nav: espaciado botones + logo interactivo

- Más separación entre CTAs, chips y botones del navbar.
- Logo EDDI con tilt 3D al mover el cursor (navbar + panel hero).

## 2026-05-27 — Hero/nav: subrayado animado al hover

- Línea gradiente bajo botones del navbar, CTAs del hero y chips de acceso rápido.

## 2026-05-27 — Hero pro: sin edificio 3D, panel visual EDDI

- **Quitado:** `EdificioModelo3d` del encabezado principal.
- **Nuevo panel:** logo EDDI, órbitas animadas, vista previa del portal (flujo + ambientes).
- **Mantiene:** parallax, HUD flotantes, anillo gradiente, tilt al mouse.

## 2026-05-27 — Hero pro: encabezado dinámico e interactivo

- **Componente:** `HomeHeroSection` — grid animado, partículas, HUD flotante, anillo gradiente 3D.
- **JS:** parallax al mouse, entrada escalonada, contadores en hero.
- **UX:** chips de acceso rápido, botón shine, scroll hint.

## 2026-05-27 — Paleta visual logo EDDI (portal público)

- **Tokens:** `--ed-eddi-*` (rojo-naranja, teal-cyan, magenta-rosa, azul, dorado, crema).
- **UI pública:** botones, hero, stats, pasos, footer y secciones alineados al logo.
- **Admin:** sin cambios (mantiene tokens lila propios).

## 2026-05-27 — Logo EDDI en encabezado público

- **Asset:** `wwwroot/branding/logo-eddi-unamad.png` (host).
- **Presentation:** `BrandingAssets` + `PublicBrandMark` (nav y login).

## 2026-05-27 — Landing pública inspirada en portal CEPRE UNAMAD

- **Hero:** malla aurora animada, reveal al scroll, botones pill.
- **Marquee:** franja institucional desplazable (pausa al hover).
- **Stats:** contadores animados al entrar en viewport.
- **Pasos PASO 1–3:** tarjetas estilo portal institucional.
- **Carrusel:** features con scroll-snap horizontal.
- **JS:** `public-home.js` (IntersectionObserver, sin librerías extra).

## 2026-05-27 — Accesos rápidos solicitante (funcionales)

- **Mi cuenta:** flujo en 3 pasos (Ambientes → Horario → Reservar) + accesos de gestión con contadores.
- **Ambientes:** catálogo con búsqueda, filtro por tipo y acciones Ver horario / Reservar.
- **Enlaces:** query `?ambiente=` preselecciona ambiente en disponibilidad y reserva.
- **Mis reservas:** filtros Todas / Pendientes / Aprobadas / Rechazadas.

## 2026-05-27 — Mi cuenta (hub solicitante en portal público)

- **Ruta:** `/mi-cuenta` — perfil, accesos rápidos, resumen de reservas y cierre de sesión.
- **Login:** solicitante redirige a `/mi-cuenta` tras autenticarse (sin panel `/solicitante`).
- **Legacy:** `/solicitante` abre Mi cuenta (requiere login).

## 2026-05-27 — Portal público unificado (elimina panel `/solicitante`)

- **Presentation:** reservas en `PublicLayout` — `/reservar`, `/mis-reservas`, `/disponibilidad`, `/ambientes`.
- **Auth:** login con `returnUrl`; solicitante permanece en `/`; admin redirige a `/admin`.
- **Legacy:** `/solicitante` → `/`; rutas `/solicitante/*` redirigen a las nuevas vistas.
- **Eliminado:** `SolicitanteLayout`, carpeta `Views/Solicitante`, `SolicitanteSectionPlaceholder`.
- **Sin cambios:** API `/api/solicitante/*`, rol `solicitante`, servicios de aplicación.

## 2026-05-27 — Solicitante: anticipación y «todo el día» con horas

- **Plazo:** reservas hasta 30 días de anticipación (`ReservaPlazos`); validación en API y UI.
- **Todo el día:** muestra horas equivalentes del horario configurado; un día se guarda con rango completo visible en listados.

## 2026-05-27 — Fix: horario admin no visible en solicitante (viernes, etc.)

- **Causa:** el catálogo `franjas_horarias` no estaba vinculado al ambiente en `disponibilidades_ambiente`.
- **Consulta:** fallback al catálogo global cuando el ambiente no tiene vínculo para ese día.
- **Alta:** al crear horario de reserva se vincula automáticamente a ambientes publicables activos.

## 2026-05-27 — Sincronización horario de reservas (admin → solicitante)

- **Application:** `HorarioReservaConsultaService` — consulta ventanas por ambiente/fecha y valida reservas contra horario configurado.
- **API:** `GET /api/solicitante/ambientes/{id}/horario-reserva?fecha=` y `GET /api/admin/disponibilidad/horario-reserva`.
- **Reservas:** `ReservaService` rechaza solicitudes fuera del horario (misma regla para admin y solicitante).
- **Client:** `NuevaReserva` y `/solicitante/disponibilidad` consultan horario en tiempo real.
- **TODO:** UI admin para vincular ambientes ↔ horarios (`DisponibilidadAmbiente`).

## 2026-05-27 — UI: «Franjas horarias» → «Horario de reservas»

- **Presentation:** `HorarioReservasUiLabels` (textos admin); rutas/API/dominio `FranjaHoraria` sin cambios.
- **Application:** mensajes de éxito/error alineados al nuevo nombre.

## 2026-05-27 — Franjas horarias: eliminar + UI limpia

- **API:** `DELETE /api/admin/disponibilidad/franjas-horarias/{id}`; bloqueo si tiene disponibilidades vinculadas.
- **Client:** botón Eliminar (optimista); listado sin textos largos ni columna duración.

## 2026-05-27 — Fix franjas: día siempre lunes + texto de ayuda

- **Bug:** el `<select>` de día no propagaba `DiaSemana` al padre → todo se guardaba como lunes.
- **UI:** bloque explicativo (una franja = un día; crear varias para lun–vie) y resumen antes de guardar.

## 2026-05-27 — Fix franjas horarias: 400, binding y UX instantánea

- **API:** DTOs usan `string` HH:mm (evita fallo JSON `TimeOnly` desde WASM).
- **Form:** `@bind` correcto en inputs `type="time"`; validación con `FranjaHorariaHoras`.
- **UX:** listado con caché + filtro local instantáneo; crear/editar optimista (navegación inmediata).

## 2026-05-27 — UI: botón Regresar rojo (pill institucional)

- **Componente:** `AdminBackLink` — pill rojo UNAMAD, icono chevron, hover con gradiente y sombra.
- **CSS:** `.ed-admin-back-link` en `admin-layout.css` (usa `--ed-admin-red` del tema).

## 2026-05-27 — UI: botón Regresar en módulos de configuración

- **Componente:** `AdminBackLink` reutilizable en subpáginas admin.
- **Páginas:** Apariencia, Franjas horarias (listado/crear/editar), Prioridades reserva.

## 2026-05-27 — Franjas horarias: vertical slice (arquitectura limpia)

- **Presentation:** `FranjasHorariasController` → `/api/admin/disponibilidad/franjas-horarias` (solo super admin).
- **Application / Infrastructure:** reutiliza `IFranjaHorariaService` + `PostgreSqlFranjaHorariaRepository` existentes.
- **Client:** `IFranjaHorariaApiClient`, listado con filtro por día, crear y editar en `/admin/configuracion/franjas-horarias`.
- **Domain:** `FranjaHorariaDiasSemana.Nombre` y `Opciones()` para etiquetas de día.

## 2026-05-27 — Apariencia: persistencia en PostgreSQL

- **BD:** tabla `sistema.configuracion_apariencia` (fila única institucional); migración `AddConfiguracionApariencia`.
- **API:** `GET /api/publico/configuracion/apariencia` (login sin auth); `PUT` y `POST .../restablecer` (solo super admin).
- **Client:** `ConfiguracionAparienciaApiClient` + `ThemeService` carga/guarda vía API; `localStorage` solo como caché local.

## 2026-06-11 — Configuración: apariencia interactiva + hub simplificado

- **Hub** `/admin/configuracion`: solo Apariencia, Franjas horarias y Prioridades (sin módulos planificados ni tablas de arquitectura).
- **Login:** modo oscuro en `/login` (navbar, card glass, inputs, títulos) vía `html[data-ed-theme="dark"]`.
- **Client:** `UiThemeSettings`, `ThemeService`, `theme-interop.js`; variables CSS `--ed-theme-*` en `admin-layout.css`.

## 2026-06-11 — Fix WASM 404 / SRI en desarrollo (refuerzo)

- **Program.cs:** fallback dev `UseStaticFiles` apuntando al `_framework` del Client bin (evita 404 si MapStaticAssets queda desincronizado).
- **scripts/dev-run.ps1:** mata puerto 5049, rebuild y `dotnet run`.
- **app-startup.js:** limpia `caches` del navegador en reintento automático.
- **appsettings.Development.json:** logging `Information` (menos ruido `dbug` en consola CMD).

## 2026-06-11 — Fix WASM 404 / SRI en desarrollo

- **Program.cs:** `MapStaticAssets().ShortCircuit()` para servir `/_framework/*` sin interferencias del pipeline.
- **appsettings.Development.json:** `EnableStaticAssetsDevelopmentCaching: false` (evita caché agresiva de assets en dev).
- **App.razor:** meta `no-cache` en Development.
- **app-startup.js:** reintento automático una vez si falla descarga WASM/SRI (caché desincronizada tras rebuild).


- **Client:** `/admin/configuracion` (solo super admin) — hub con módulos, tabla de capas y qué NO es configuración.
- **Sub-rutas:** franjas horarias y prioridades reserva (placeholders; backend Domain/Service ya existe).
- **Menú:** sección Sistema en sidebar + tarjeta en panel principal.

## 2026-06-11 — Auditoría catálogo: Created/Updated By/At (RNF03, arquitectura limpia)

- **Domain:** `IRegistroAuditable`, `RegistroAuditableAplicar`, columnas en 7 entidades estructura.
- **Migración:** `AddAuditoriaTrazabilidadCatalogo` (`creado_en`, `creado_por_usuario_id`, `modificado_en`, `modificado_por_usuario_id`).
- **Application:** servicios estructura marcan trazabilidad en Create/Update/SetActivo; `Trazabilidad` en DetailDto.
- **Presentation:** controllers pasan `AuditoriaRegistroContexto` desde JWT; UI auditoría pestaña **Catálogo institucional**.
- **API:** `GET /api/admin/auditoria/catalogo` — cambios recientes del catálogo por alcance dependencia.

## 2026-05-27 — Fix bitácora: registro silencioso y filtro dependencia

- `ReservaService`: log si falla bitácora; `registro_id` en minúsculas para coincidir con PostgreSQL.
- Repo: `PerteneceADependenciaAsync` eficiente; filtro por dependencia con join GUID (no subquery `Contains` frágil).
- UI: aviso de alcance (solo reservas por ahora), botón Actualizar, filtro sin tablas aún no auditadas.

## 2026-05-27 — Módulo Auditoría Admin (RF12, RNF03)

- **API:** `BitacoraAuditoriaController` y `HistorialLoginController` con `AdminScope` (super admin ve todo; admin dependencia filtrado).
- **Entity:** filtro por dependencia en repos PostgreSQL (reservas/ambientes/actores; emails de usuarios en login).
- **Service:** enriquecimiento `ActorNombre` en bitácora; registro automático en reservas (alta, cambio estado, cancelación) y en login (`AuthController`).
- **Client:** `IAuditoriaApiClient`, `AuditoriaListAdminService`, `/admin/auditoria` con pestañas Bitácora y Accesos.
- **TODO:** auditar CRUD estructura y usuarios (sedes, ambientes, etc.) en siguientes iteraciones.

## 2026-05-27 — Módulo Reservas (RF08) — vertical slice operativo

- **Service:** conflicto de horarios (`ReservaSolapamiento`), transiciones de estado, listado enriquecido, filtro por dependencia del ambiente.
- **API:** `Admin/ReservasController` (listar, aprobar/rechazar); `Solicitante/ReservasController` (crear, listar, cancelar); `Solicitante/AmbientesController` (publicables).
- **Client:** `IReservaApiClient`, listados admin y solicitante, formulario nueva reserva, panel solicitante con datos reales.

## 2026-05-27 — Alcance admin de dependencia vs super admin

- Badge **Sistema**: solo cuenta reservada `amamanim@unamad.edu.pe` (no todos los super admin).
- Menú y dashboard: admin de dependencia ve **Ambientes**, **Reservas** y **Auditoría** (no estructura ni usuarios).
- JWT incluye `dependencia_id`; API filtra ambientes y bloquea escritura de catálogos institucionales al super admin.

## 2026-05-27 — Tres roles de acceso y login solo por correo

- **Super Administrador** (`super_admin`): control total; único que gestiona usuarios.
- **Administrador** (`admin`): administra ambientes de su dependencia (asignada por el super admin).
- **Solicitante** (`solicitante`): docentes u otros que solicitan ambientes.
- Eliminado campo «Nombre de usuario» del formulario; se deriva del correo al guardar.
- Seed: `amamanim@unamad.edu.pe` con rol `super_admin`; políticas JWT y menú Usuarios solo para super admin.

## 2026-06-09 — Usuarios: fix radios perfil de acceso

- Reemplazado `InputRadioGroup` por radios HTML nativos + `@bind-PerfilSeleccionado`.
- Eliminado aviso de cuenta admin en formulario crear.

## 2026-06-09 — Usuarios: eliminar, admin UNAMAD, un solo perfil

- Admin del sistema: `amamanim@unamad.edu.pe` / usuario `amamanim` (`UsuarioSistemaSeed`).
- Listado: botón **Eliminar** (borrado permanente) en lugar de Desactivar; `DELETE …/permanente`.
- Perfil de acceso: radio — solo **Administrador** o **Solicitante** (no ambos); validación en dominio.

## 2026-06-09 — Usuarios crear: formulario bloqueado en silencio

- Causa: `Roles` vacío en el modelo al validar (`DataAnnotations` antes de leer checkboxes); `OnValidSubmit` nunca corría.
- Fix: `OnSubmit` sincroniza perfiles → valida → envía; `ValidationSummary` + mensaje bajo checkboxes.

## 2026-06-09 — Fix WASM 404/SRI (manifest desincronizado)

- Detener `edificio_digital` en ejecución → `dotnet clean` → `dotnet build` del host.
- Causa: host sirviendo manifest viejo o DLLs bloqueadas; integridad `47DEQpj8…` = respuesta vacía (404).
- Tras rebuild: hard refresh (Ctrl+Shift+R) o borrar datos del sitio en `localhost:5049`.

## 2026-05-27 — Usuarios: un solo concepto de acceso (roles)

- Eliminado campo **Tipo** del formulario y DTOs de entrada; el servicio deriva `UsuarioTipos` desde roles (`admin` → Administrador).
- UI: solo **Perfil de acceso** (Administrador / Solicitante). Columna del listado renombrada.
- Client WASM: logs `HttpClient` en Warning para no llenar la consola en Development.

## 2026-05-27 — Usuarios: vertical slice Client (arquitectura limpia)

- **Client:** `IUsuarioApiClient`, `UsuarioListAdminService`, `UsuarioListRefreshNotifier`, `UsuarioListItemMapper`, `UsuarioRoleLabels`.
- UI alineada a Sedes: `AdminModuleHero`, tabla `ed-admin-table`, filtro solo activos, activar/desactivar optimista, alta/edición con toast + navegación inmediata.
- Protección cuenta sistema (`admin` / `admin@edificiodigital.com`) en listado y edición.
- Dashboard admin: conteo de usuarios vía `IUsuarioApiClient` (sin `HttpClient` directo).

## 2026-05-27 — Pisos: vista más limpia

- Eliminados badge y texto explicativo sobre configurar total en Edificios.

## 2026-05-27 — Ambientes: filtros por sede → edificio → piso

- Búsqueda en cascada en listado admin; tabla ordenada por sede, edificio, piso y nombre; columna Sede añadida.

## 2026-05-27 — Admin estructura: solo nombres legibles (todas las páginas)

- `EstructuraDisplayLabels`: Sede, Edificio, Dependencia, Ambiente, TipoCatalogo.
- Selects de sede/edificio/dependencia sin `(CODIGO)`; listados y badges unificados; confirmaciones de borrado con nombre.

## 2026-05-27 — Ambientes en UI: solo nombres legibles

- Listado: columna única **Ambiente** (nombre); dependencia y edificio sin código.
- Selects de dependencia, badge de edición, confirmación de borrado y equipamiento sin `CODIGO · nombre`.

## 2026-05-27 — Pisos / edificio en UI: solo nombre legible

- `EstructuraDisplayLabels.Edificio`: en pantalla muestra el **nombre** (ej. Pabellón A), no `CODIGO · nombre`.
- Aplicado en listado Pisos, selects de edificio, filtro de ambientes y API de ubicación.

## 2026-05-27 — Formulario ambiente: equipamiento en dos pasos

- Checkbox **«Este ambiente tendrá equipamiento»**; el catálogo de tipos y cantidades solo se muestra si está marcado.
- Al desmarcar, se limpia `Equipamiento` antes de guardar. En edición, si ya hay ítems, la opción aparece marcada.

## 2026-05-27 — Tipos de equipo + inventario por ambiente (arquitectura limpia)

- **Domain:** `TipoEquipo`, `AmbienteEquipamientoLinea`, puertos `ITipoEquipo*` / `IAmbienteEquipamientoRepository`, seed `TipoEquipoCatalogoSeed` (PROYECTOR, COMPUTADORA, SILLA, MESA, AIRE_ACONDICIONADO, PIZARRA).
- **Entity:** tablas `estructura.tipos_equipo` y `estructura.ambiente_equipamiento` (único ambiente+tipo, cantidad 1–10000); repos PostgreSQL; seed en `CatalogSeeder`.
- **Service:** `TipoEquipoService`; `AmbienteService` valida catálogo, persiste inventario en crear/editar y devuelve detalle con equipamiento.
- **API:** `TiposEquipoController` (`/api/admin/estructura/tipos-equipo`).
- **Client:** CRUD `/admin/tipos-equipo`; formulario ambiente con checkbox + cantidad por tipo (`AmbienteEquipamientoFields`).
- **Migración:** `20260604152242_AddTiposEquipoYAmbienteEquipamiento` (EF Designer; aplicada con `dotnet ef database update`). La migración manual anterior no era detectada por EF → 500 en GET tipos-equipo.

## 2026-05-27 — Tipos de ambiente: código y nombre únicos

- No se puede crear/editar con **código** ni **nombre** duplicado (validación en servicio + índice único en BD).

## 2026-05-27 — Tipos de ambiente: solo código y nombre

- Eliminados campos **Orden** y **Activo** del catálogo (dominio, API, UI, BD).
- Formulario y listado: únicamente **Código** y **Nombre**.

## 2026-05-27 — Tipos de ambiente: Aula, Laboratorio, Auditorio

- Seed y catálogo base: **AULA**, **LABORATORIO**, **AUDITORIO** (sin Salón/Oficina en seed).
- Admin: `/admin/tipos-ambiente` para agregar más tipos sin tocar código.
- `HistorialTipoAmbienteService` valida tipo nuevo contra catálogo activo.

## 2026-05-27 — Catálogo Tipos de ambiente (arquitectura limpia)

- **Domain:** `TipoAmbiente`, puertos `ITipoAmbiente*`, `TipoAmbienteCatalogoSeed` (AULA, LABORATORIO, AUDITORIO).
- **Entity:** tabla `estructura.tipos_ambiente`, `PostgreSqlTipoAmbienteRepository`, seed en `CatalogSeeder`.
- **Service:** `TipoAmbienteService`; `AmbienteService` valida que el código exista en catálogo (`ExistsByCodigoAsync`).
- **API:** `TiposAmbienteController` (`/api/admin/estructura/tipos-ambiente`).
- **Client:** CRUD admin `/admin/tipos-ambiente`; formularios de ambiente cargan tipos desde catálogo.
- **Migración:** `AddTiposAmbienteCatalogo` (aplicar con arranque o `dotnet ef database update`).

## 2026-06-01 — Eliminar edificio con pisos automáticos

- Al eliminar edificio: borra pisos 1..N en cascada si **no** hay ambientes.
- UI Edificios: botón Eliminar si no `TieneAmbientes` (ya no bloquea por tener pisos).
- Confirmación menciona pisos automáticos que se eliminarán.

## 2026-06-01 — Pisos: solo consulta (configuración en Edificios)

- `Views/Admin/Pisos/Index`: lectura sola — edificio + rango «Pisos 1 – N»; sin botones ni formularios.
- Total y sincronización solo en **Edificios** (`TotalPisos` + `EnsurePisos` al guardar).
- `Crear` / `Editar` piso redirigen al listado.

## 2026-06-01 — Ambientes: selector de piso por edificio (fix)

- `AmbienteFormFields`: al elegir edificio, carga pisos por API; si faltan, `Sincronizar` según `Edificio.TotalPisos`.
- Ya no fuerza el primer piso; el usuario elige **Piso 1, 2, 3…** explícitamente.
- Quitado bloqueo en Crear cuando no hay pisos globales.

## 2026-05-27 18:30 -05:00 — Pisos automáticos por total del edificio

- `Edificio.TotalPisos` (1–100): migración `AddEdificioTotalPisos`.
- Al crear/editar edificio o **Generar pisos** (`POST …/pisos/sincronizar`): se crean pisos **1, 2, 3… N** en BD.
- Formulario edificio y pantalla **Pisos → Generar pisos** con campo «Total de pisos».
- En **Ambientes**, al elegir edificio, el desplegable Piso muestra esos números (Piso 1 … Piso N).

## 2026-05-27 18:00 -05:00 — Ambientes: formulario edificio → piso

- `AmbienteFormFields`: selector **Edificio** y luego **Piso** (solo pisos del edificio elegido; etiqueta «Piso N»).
- Dependencias filtradas por sede del edificio.
- `AmbienteSelectOptionsBuilder`: `EdificiosActivos`, `PisosDeEdificio`, `DependenciasDeSede`.
- `Crear.razor` / `Editar.razor` alineados con catálogos y `EdificioInicialId` en edición.

## 2026-05-27 17:15 -05:00 — Ambientes: ubicación (edificio + piso) visible

- `AmbienteListItemDto` / detalle: `PisoNumero`, `EdificioEtiqueta` desde API.
- Tabla: columnas **Edificio** y **Piso** (número).
- Formulario: texto «Ubicación» al elegir piso; badge en edición.

## 2026-05-27 17:00 -05:00 — Módulo Ambientes (vertical slice completo)

- API: `AmbientesController` (GET list/detail, POST, PUT, DELETE `/permanente`).
- Domain/Service/Entity: `TieneReservas`, `AmbienteConReferenciasException`, `DeletePermanentlyAsync`.
- Client: `IAmbienteApiClient`, `AmbienteListAdminService`, `AmbienteListRefreshNotifier`, mapper, `AmbienteTipoLabels`.
- UI: `Views/Admin/Ambientes` — filtro por piso, formulario piso+dependencia+código+nombre+tipo+aforo+publicable.
- **Eliminar directo**; bloqueo si `TieneReservas`.
- Al crear: `MarcarPisoConAmbientes` + `MarcarDependenciaConAmbientes`.
- `PisoListRefreshNotifier` / `DependenciaListRefreshNotifier`: revisión de flags al eliminar ambiente.

## 2026-05-27 16:30 -05:00 — Módulo Dependencias (vertical slice completo)

- API: `DependenciasController` (GET list/detail, POST, PUT, DELETE `/permanente`).
- Domain/Service/Entity: `TieneAmbientes`, `DependenciaConReferenciasException`, `DeletePermanentlyAsync`.
- Client: `IDependenciaApiClient`, `DependenciaListAdminService`, `DependenciaListRefreshNotifier`, mapper, `DependenciaTipoLabels`.
- UI: `Views/Admin/Dependencias` (`Index`, `Crear`, `Editar`, `DependenciaFormFields`) — filtro por sede, **Eliminar directo** (patrón Pisos).
- Rutas: `DependenciasNuevo`, `DependenciasEditar(id)`; DI en `Program.cs`.
- Regla: no eliminar dependencia con ambientes registrados.

## 2026-05-27 16:00 -05:00 — Pisos: UI directa (sin nombre ni desactivar)

- Formulario y tabla solo **edificio + número** (sin campo nombre).
- Listado: **Editar** + **Eliminar** en la misma fila (sin Desactivar/Activar ni columna estado).
- Sin switch «solo activos» ni «piso activo» en formularios.

## 2026-05-27 15:30 -05:00 — Módulo Pisos (vertical slice completo)

- API: `PisosController` (list/detail, POST, PUT, DELETE desactivar, DELETE `/permanente`).
- Domain/Service/Entity: `TieneAmbientes`, `PisoConReferenciasException`, borrado permanente con validación.
- Client: `IPisoApiClient`, `PisoListAdminService`, `PisoListRefreshNotifier`, `PisoListItemMapper`.
- UI: `Views/Admin/Pisos` (`Index`, `Crear`, `Editar`, `PisoFormFields`) — filtro por edificio, UX optimista.
- Rutas: `PisosNuevo`, `PisosEditar(id)` en `ClientAppConstants`; DI en `Program.cs`.
- Integración: al crear piso → `EdificioListRefreshNotifier.MarcarEdificioConPisos`; al eliminar piso → revisar `TienePisos` del edificio.
- Regla: no eliminar piso con ambientes; no eliminar edificio con pisos (ya en Edificios).

## 2026-05-27 14:00 -05:00 — Edificios: botón Eliminar (borrado permanente)

- Mismo patrón que Sedes: `DELETE /permanente`, validación si tiene pisos, UI en filas inactivas.
- `EdificioListItemDto.TienePisos`; al eliminar edificio se revisa si la sede puede borrarse otra vez.

## 2026-05-27 13:45 -05:00 — Sedes: no eliminar si tiene edificios

- `SedeListItemDto.TieneEdificios` calculado en `SedeService.ListAsync`.
- `IEdificioQueryRepository`: `TieneEdificiosEnSedeAsync`, `GetSedeIdsConEdificiosAsync`.
- `DeletePermanentlyAsync`: validación explícita antes del DELETE (mensaje claro).
- UI Sedes: oculta botón **Eliminar** si `TieneEdificios`; muestra «Con edificios».
- Al crear edificio: `SedeListRefreshNotifier.MarcarSedeConEdificios` actualiza caché del listado de sedes.

## 2026-05-27 13:15 -05:00 — Fix WASM 404/SRI: rebuild con host detenido

- Error `edificio_digital.Models.*.wasm 404` + integridad `47DEQpj8...` = respuesta vacía (manifest desincronizado).
- Causa: `edificio_digital.exe` en ejecución bloqueaba copia de DLLs/assets al compilar el host.
- Solución: detener la app → `dotnet clean` → `dotnet build` → hard refresh (Ctrl+Shift+R) en el navegador.
- `Tracking Prevention blocked storage`: aviso del navegador (Edge/Safari), no bloquea Blazor si los `.wasm` cargan bien.

## 2026-05-27 13:00 -05:00 — Módulo Edificios (vertical slice completo)

- `EdificiosController`: GET list/detail, POST, PUT, DELETE (baja lógica) → `IEdificioService`.
- Client: `IEdificioApiClient`, `EdificioListAdminService`, `EdificioListRefreshNotifier`, mapper.
- UI: `Index`, `Crear`, `Editar`, `EdificioFormFields` (filtro por sede, solo activos, UX optimista).
- Rutas: `EdificiosNuevo`, `EdificiosEditar(id)` en `ClientAppConstants`.
- Sin borrado permanente (solo desactivar/activar; coherente con `IEdificioService`).

## 2026-05-27 12:30 -05:00 — Auditoría arquitectura limpia (pre-Edificios)

- **Cumple:** dirección de dependencias (Client→Models←Service←Entity), puertos en Domain, Sedes end-to-end como referencia.
- **Parcial:** Client Usuarios/Login con `HttpClient` directo; controllers comparan `result.Message` para NotFound; muchos `I*Service` sin controller HTTP.
- **Edificios:** `EdificioService` + repo listos; falta `EdificiosController` + `IEdificioApiClient` + UI (placeholder).
- Ver informe en conversación / criterios en `ARCHITECTURE-LAYERS.md`.

## 2026-05-27 12:00 -05:00 — Fase 3: Sedes Client — capa de servicios de presentación

- `ISedeApiClient` / `SedeApiClient`: listado, detalle, crear, actualizar, desactivar, activar, eliminar permanente.
- `SedeListAdminService`: caché optimista, fusionado con API, activar/desactivar/eliminar en segundo plano.
- `SedeListItemMapper`: DTOs optimistas desde formularios/detalle.
- `Index.razor` ~120 líneas (solo UI); `Crear.razor` / `Editar.razor` usan `ISedeApiClient`.
- DI en `Program.cs`: `ISedeApiClient`, `SedeListAdminService`.

## 2026-05-27 11:15 -05:00 — Arquitectura limpia: constantes por capa (Fase 2.1)

- `Models/AppConstants`: solo API, auth host, roles, policies, claims (sin `BlazorRoutes`, `Layouts`, `Pages`).
- `Client/ClientAppConstants`: solo `BlazorRoutes` (Presentation).
- Client: `AppConstants` = UI, `Core` = contratos compartidos (`Models`).
- Documento `ARCHITECTURE-LAYERS.md` en raíz del repo.

## 2026-05-27 11:08 -05:00 — Fase 2: rutas de UI desacopladas de Models

- Nuevo `edificio_digital.Client/Common/ClientAppConstants.cs` con `BlazorRoutes` en capa Client.
- `_Imports.razor` del Client usa alias `AppConstants = ...ClientAppConstants`.
- Archivos de Client (`Program`, `Auth/*`, `Layouts`, `Routes`, `Views/Admin/Index`, `RoleGuard`, etc.) ya consumen el alias local.
- Objetivo: cambios de navegación/UI ya no dependen de `edificio_digital.Models/Common/AppConstants.cs`.

## 2026-05-27 11:05 -05:00 — Sedes: contrato tipado para borrado seguro

- Se agrega `SedeConReferenciasException` en dominio para evitar lógica por texto de excepción.
- `PostgreSqlSedeRepository.DeleteAsync` traduce violación FK a excepción tipada.
- `SedeService.DeletePermanentlyAsync` captura excepción tipada (más robusto ante cambios futuros).
- Se elimina `TieneReferenciasAsync` del puerto `ISedeQueryRepository` para simplificar contrato.

## 2026-05-27 09:57 -05:00 — Seeder sin `SEDE-PRINCIPAL` por defecto

- `CatalogSeeder`: ya no crea una sede automática (`SEDE-PRINCIPAL`).
- Se desactiva también la creación automática de demo dependiente (edificio/dependencia/piso/ambiente/equipo) sobre sedes existentes.
- `SedeService.DeletePermanentlyAsync`: se eliminó el bloqueo por código protegido; ahora solo bloquea por referencias reales.
- Borrado permanente de sede ahora se valida por violación FK real al eliminar (sin falso positivo por pre-check).

## 2026-05-27 09:47 -05:00 — Refresh sin 401 en rutas privadas WASM

- Se retiró `@attribute [Authorize(...)]` de `Views/Admin/_Imports.razor`, `Views/Admin/Usuarios/_Imports.razor` y `Views/Solicitante/_Imports.razor`.
- El control de acceso queda en `RoleGuard` de `AdminLayout` y `SolicitanteLayout` (cliente), y en `[Authorize]` de controllers API (servidor).
- Esto evita `401 Unauthorized` al refrescar (`F5`) en rutas como `/admin/sedes` y mantiene seguridad real en endpoints.

## 2026-05-27 09:32 -05:00 — Estabilidad y rapidez init 3D

- `EdificioModelo3d.razor`: se evita inicialización JS si el componente ya fue desmontado.
- Se reemplaza `Task.Delay(80)` por `Task.Yield()` para reducir latencia de arranque del canvas.
- Se reduce el warning `[Edificio3d] No se encontró #edificio-hero-canvas` en cambios rápidos de vista.

## 2026-05-26 — Sedes: activar/editar instantáneo en listado

- `SedeListRefreshNotifier`: caché del listado + `QueuePendingUpdate` (sin recarga completa).
- `Index.razor`: botón **Activar**; desactivar actualiza badge (o quita fila si «Solo activas»); edición/activación reflejada al volver sin skeleton.
- `Editar.razor`: aplica cambios optimistas al listado; rollback si falla el PUT.

## 2026-05-26 — Sedes: UX más rápida + etiqueta «Eliminar»

- Botón y confirmación SweetAlert: texto **Eliminar** (sin «Eliminar BD» / «borrar de la BD»).
- Crear: listado muestra fila optimista al instante; `GET` completa el resto en segundo plano; `CommitCreatedId` evita recargar todo tras el POST.
- Desactivar/eliminar: quitan fila al confirmar (sin animación de espera); API en segundo plano.
- Editar/Crear: sin `busy` que bloquee el botón; navegación y toast inmediatos.

## 2026-05-26 — Sedes: endpoint borrado físico

- `DELETE /api/admin/estructura/sedes/{id}` → desactivar (baja lógica).
- `DELETE /api/admin/estructura/sedes/{id}/permanente` → borrado en PostgreSQL (valida edificios/dependencias y protege SEDE-PRINCIPAL).
- UI: **Desactivar** (activas) y **Eliminar** (inactivas).

## 2026-05-26 — CSP SweetAlert2 + alta optimista visible en listado

- `Program.cs`: `style-src` incluye `https://cdn.jsdelivr.net` (CSS SweetAlert2).
- `SedeListRefreshNotifier`: `QueuePendingAdd` / `TakePendingAdd` para mostrar la sede nueva al volver al listado antes del POST.
- `Crear.razor`: encola fila optimista; rollback por código si falla el POST.

## 2026-05-26 — Client · Sedes UX optimista + diseño módulo ESTRUCTURA

- UI optimista: eliminar quita fila al instante; crear/editar toast + navegación inmediata; API en segundo plano (`SedeListRefreshNotifier`).
- `AdminModuleHero`: título centrado, badge esquema **ESTRUCTURA** (no INFRAESTRUCTURA).
- Sedes: sin subtítulo largo; toolbar con stats; empty state; skeleton carga; formulario centrado.

## 2026-05-26 — Client · Tabla admin + SweetAlert2 + eliminar sede

- `wwwroot/js/sweetalert-interop.js` + CDN en `App.razor` (capa host, script de UI).
- `Client/Ui/UiAlertService.cs`: fachada Presentation para confirmar, error y toast (sin lógica de negocio).
- `admin-layout.css`: `.ed-admin-table` (encabezado oscuro, filas intercaladas, hover).
- Sedes: botón **Eliminar** → `DELETE` API → `SetActivo(false)`; toasts en crear/editar/eliminar.

## 2026-05-26 — Presentation · Sedes (vertical slice)

- **Host** `Controllers/Admin/SedesController.cs`: adaptador REST (GET list/detail, POST, PUT) → `ISedeService`.
- **Client** `Views/Admin/Sedes/`: `Index` (filtro solo activas), `Crear`, `Editar`, `SedeFormFields`, `_Imports`.
- **Models** `AppConstants.BlazorRoutes.Admin`: `SedesNuevo`, `SedesEditar(id)`.
- API: `AppConstants.ApiRoutes.Estructura.Sedes` (ya existía).

## 2026-05-26 — Client · Dashboard Admin más dinámico

- `Views/Admin/Index.razor`: acciones rápidas (nuevo usuario, reservas, auditoría), filtro de módulos (Todos/Gestión/Operación) y timestamp de actualización con refresh manual.
- `Views/Admin/Index.razor`: metadata visual por tarjeta de módulo (categoría) y actualización periódica del reloj del panel.
- `wwwroot/css/admin-layout.css`: microinteracciones (hover cards/chips), indicador live con pulso y estilos de toolbar/filtros para mayor dinamismo visual.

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
- [x] Auditoría reservas y login (RNF03 parcial — bitácora + historial login).
- [ ] Auditoría CRUD estructura y usuarios (sedes, ambientes, usuarios).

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

## 2026-06-19 — Fix reservas: horario lun–vie + seed + formulario

- **Causa**: solo existía franja horaria del **lunes**; otros días (p. ej. viernes) quedaban sin horario y la reserva fallaba.
- **`CatalogSeeder`**: franjas **lunes–viernes 08:00–19:00**; vinculación automática a ambientes publicables; seed idempotente sin duplicados.
- **`Reservar.razor`**: horas por defecto **10:00–12:00**; normalización de hora al cambiar campos.
- **`ReservaService`**: validación de plazo con fecha local (`DateTime.Today`).
- **Probado**: reserva API AMB-101 / Aula sala 101, hoy 10:00–12:00 → OK.

## 2026-05-20 — Panel solicitante: cuadrícula más suave + horario 08:00–19:00

- **Fondo cuadrícula**: líneas y margen más transparentes (~50% menos opacidad); base ligeramente crema.
- **Horario de reserva por defecto**: fin cambiado de 18:00 a **19:00** en DTOs, formularios admin y seed demo (`CatalogSeeder`).

## 2026-05-20 — Panel solicitante: fondo cuadrícula

- **`solicitante-layout.css`**: fondo tipo cuaderno (cuadrícula azul suave + margen rosa) en `.layout-public__main:has(.ed-mi-cuenta)` — aplica a panel principal, reservas, ambientes y disponibilidad.

## 2026-05-20 — Panel solicitante: menú de cuenta en navbar

- **`SolicitanteAccountMenu.razor`**: icono ⚙ en esquina superior derecha (navbar) con panel desplegable: nombre, correo, rol, enlace «Panel principal» y botón **«Salir de cuenta»**.
- **`PublicNavActions`**: reemplazado botón «Mi cuenta» por el menú de cuenta para solicitantes.
- **`MiCuenta.razor`**: eliminada tarjeta grande «Sesión activa»; título cambiado a «Panel principal»; contenido centrado en reservas y accesos rápidos.
- **Estilos** en `solicitante-layout.css` (`.ed-sol-account-menu*`).

## 2026-05-20 — Panel solicitante: botón regreso visible

- **`SolicitanteBackLink.razor`**: pill rojo con flecha y texto «Regresar al panel principal» (reutilizable, inspirado en `AdminBackLink`).
- **Estilos** en `solicitante-layout.css` (`.ed-sol-back-link`, hover rojo UNAMAD).
- **Vistas actualizadas**: Mis reservas, Ambientes, Disponibilidad y Nueva reserva — enlace pequeño «← Mi cuenta» reemplazado; botón arriba del título de página.


- **Dominio**: 7 entidades de `Estructura` implementan `IRegistroAuditable` (`CreadoEn`, `CreadoPorUsuarioId`, `ModificadoEn`, `ModificadoPorUsuarioId`).
- **EF**: modelos en `model/estructura/` con `[Column]` snake_case; `AppDbContext` mapea columnas y FK opcional a `Usuario` (`OnDelete SetNull`).
- **Repositorios**: `MapToDomain`, `MapToEntity` y `UpdateAsync` actualizados en los 7 `PostgreSql*Repository` de `Entity/Estructura`.
- **Migración**: `AddAuditoriaTrazabilidadCatalogo` (columnas nullable en tablas `estructura.*`).

## 2026-06-11 — Application + Presentation: trazabilidad estructura

- **DTOs**: `Trazabilidad` (`AuditoriaTrazabilidadDto`) en los 7 `*DetailDto` de estructura (Sedes, Edificios, Pisos, Dependencias, TiposAmbiente, TiposEquipo, Ambientes).
- **Interfaces** (`Service/Estructura/`): parámetro opcional `AuditoriaRegistroContexto? auditoria` en `CreateAsync`, `UpdateAsync` y `SetActivoAsync` (Ambientes: `SetEstadoAsync`).
- **Servicios**: `RegistroAuditableAplicar` en alta/actualización; `SetActivo`/`SetEstado` usan `UpdateAsync` con `PreservarCreacion` + `MarcarModificacion`; `GetByIdAsync` mapea con `AuditoriaTrazabilidadMapper` + `IUsuarioQueryRepository`.
- **Controllers Admin** (7): `HttpContext.CrearContextoAuditoria(User)` en Create/Update/Desactivar (SetActivo). Sin cambios en Usuarios ni Reservas.
