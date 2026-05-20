# Domain · Reservas

Módulo de **reservas, prioridades, calendario y uso de ambientes** (RF10, RF11, RF12).

## Árbol

```text
Domain/Reservas/
├── README.md
├── PrioridadesReserva/     ← BD: seguridad.prioridades_reserva
├── Reservas/               ← BD: reservas.reservas
├── ReservasCalendarioDia/  ← BD: reservas.reservas_calendario_dia
└── HistorialUsoAmbiente/   ← BD: reservas.historial_uso_ambiente

Reservas/                   ← DTOs (misma estructura)
```

## Progreso Domain — esquema reservas + prioridad

| Carpeta | Tabla BD | RF | Estado |
|---------|----------|-----|--------|
| `PrioridadesReserva/` | `seguridad.prioridades_reserva` | RF11 | Listo |
| `Reservas/` | `reservas.reservas` | RF11 | Listo |
| `ReservasCalendarioDia/` | `reservas.reservas_calendario_dia` | RF11 | Listo |
| `HistorialUsoAmbiente/` | `reservas.historial_uso_ambiente` | RF10/RF12 | Listo |

Referencias a otros módulos solo por **Guid**.

## Constantes de negocio

- `ReservaTipos`: PUNTUAL, RANGO_DIAS, RECURRENTE
- `ReservaTiposFranja`: HORARIO_ESPECIFICO, TODO_EL_DIA
- `ReservaEstados`: PENDIENTE, APROBADA, RECHAZADA, CANCELADA, EN_USO, FINALIZADA
- `HistorialUsoAmbienteTipos`: RESERVA, USO_LIBRE, MANTENIMIENTO, OTRO

Rutas: `AppConstants.ApiRoutes.Reservas.*`
