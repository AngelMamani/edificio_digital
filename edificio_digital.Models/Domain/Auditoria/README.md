# Domain · Auditoría

Módulo de **trazabilidad y bitácoras** (RF15). Esquema BD `auditoria`. Todas las entidades son **append-only** (solo consulta y alta).

## Árbol

```text
Domain/Auditoria/
├── README.md
├── AuditoriaAcciones.cs
├── BitacoraAuditoria/
├── HistorialLogin/
├── HistorialConfiguracion/
└── HistorialMovimientoGlobal/

Auditoria/              ← DTOs
```

## Progreso — DER auditoría completo

| Carpeta | Tabla BD | Estado |
|---------|----------|--------|
| `BitacoraAuditoria/` | `bitacora_auditoria` | Listo |
| `HistorialLogin/` | `historial_login` | Listo |
| `HistorialConfiguracion/` | `historial_configuracion` | Listo |
| `HistorialMovimientoGlobal/` | `historial_movimiento_global` | Listo |

## Núcleo Domain (DER)

Con este módulo queda modelado en Domain todo el DER de negocio (más Auth técnico en `Domain/Auth/`).

Rutas: `AppConstants.ApiRoutes.Auditoria.*`
