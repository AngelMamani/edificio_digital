# Documento de visión del proyecto

## Nombre del proyecto

**Sistema de Edificio Digital para la Gestión de Infraestructura, Ambientes y Disponibilidad**

---

## Descripción general del proyecto

El presente proyecto propone el análisis, diseño y futura implementación de un **Sistema de Edificio Digital**, orientado a gestionar de manera centralizada la información relacionada con la **infraestructura física** de una institución.

El sistema permitirá registrar y administrar información sobre **pisos, salones, oficinas, equipamiento, aforo, dependencias, asignación de ambientes, horarios, reservas, disponibilidad, seguimiento, roles de acceso y disponibilidad pública**, de acuerdo con los puntos identificados durante la reunión inicial del proyecto.

El **objetivo principal** es tener una herramienta digital que facilite la **organización, consulta, control y seguimiento** de los ambientes institucionales, permitiendo mejorar la **toma de decisiones**, el **uso de espacios** y la **disponibilidad de información**.

---

## Situación actual

En la actualidad, la gestión de ambientes físicos puede presentar limitaciones relacionadas con la organización de la información, la asignación de espacios, la consulta de disponibilidad y el seguimiento del uso de ambientes.

La información sobre pisos, salones, oficinas, equipamiento, aforo y reservas puede estar **dispersa**, registrada de forma **manual** o no estar disponible en **tiempo real** para los usuarios responsables. Esto puede traer dificultades para saber qué ambientes están disponibles, cuáles están asignados, qué equipamiento tienen y cuál es su historial de uso.

---

## Problema identificado

La institución **no cuenta** con una solución digital **centralizada** que permita gestionar adecuadamente la información de sus **ambientes físicos**, su **disponibilidad**, **asignación**, **equipamiento**, **aforo**, **historial** y **reservas**.

Esta situación dificulta el **control eficiente** de los espacios institucionales, limita la **consulta rápida** de información y puede afectar la **planificación del uso** de los ambientes.

---

## Justificación del proyecto

La gestión de la **infraestructura física** y de la **disponibilidad de ambientes** condiciona la planificación académica y administrativa de la institución. Cuando la información sobre pisos, salones, oficinas, equipamiento y aforo se encuentra **dispersa**, se actualiza de forma **manual** o no está disponible en **tiempo real**, resulta difícil saber con certeza qué espacios existen, en qué estado se encuentran, si están **libres, asignados o reservados** y qué **cambios u operaciones** ocurrieron a lo largo del tiempo. Esta limitación afecta la **eficiencia operativa**, la **coordinación entre dependencias** y la **calidad de las decisiones** sobre el uso del patrimonio físico.

La propuesta de un **Sistema de Edificio Digital** se justifica como respuesta a esa brecha: reunir en un entorno **web centralizado** los datos de infraestructura y ambientes, con **consulta de disponibilidad**, **gestión de horarios y reservas**, **asignación a dependencias** y **seguimiento**. Incorporar **roles de acceso** y **auditoría** permite delimitar responsabilidades y dejar **trazabilidad** de las acciones relevantes, reduciendo el riesgo de inconsistencias y fortaleciendo el control sobre el uso del espacio institucional frente a registros aislados o no estandarizados.

En su **primera etapa**, el proyecto se orienta al **análisis y diseño** y declara explícitamente un **alcance acotado** (sin sensores, aplicación móvil, integraciones externas ni despliegue productivo completo en esta propuesta inicial). Ese enfoque hace **viable y defendible** el esfuerzo: se prioriza una base clara de **requisitos**, **módulos**, **modelo de datos preliminar** y **arquitectura cliente-servidor sobre Linux**, dejando abierta la evaluación de ampliaciones futuras cuando la institución disponga de mayor madurez tecnológica y organizativa.

**Beneficios esperados:**

- **Centralizar** la información de infraestructura y ambientes en una única fuente consultable.
- Mejorar la **visibilidad de la disponibilidad** y reducir conflictos o incertidumbre en la asignación de espacios.
- **Registrar reservas y uso** de manera ordenada, como insumo para planificación y seguimiento.
- Dotar al sistema de **historial y auditoría** para respaldar decisiones y responsabilidades.
- Sentar bases documentales y de diseño para una **posible implementación posterior**, sin comprometer en esta fase todas las funcionalidades avanzadas fuera de alcance.

---

## Objetivos

### Objetivo general

Proponer el **análisis y diseño** de un **Sistema de Edificio Digital** para gestionar la **infraestructura**, **ambientes**, **dependencias**, **disponibilidad**, **reservas**, **roles de acceso** y **seguimiento** de espacios institucionales.

### Objetivos específicos

1. Identificar los **requisitos funcionales y no funcionales** del sistema.
2. **Analizar** los procesos relacionados con la gestión de **pisos, ambientes, oficinas, equipamiento y aforo**.
3. Definir los **módulos principales** del Sistema de Edificio Digital.
4. Proponer una **arquitectura tecnológica** adecuada para el desarrollo y despliegue del sistema.
5. Diseñar una **estructura inicial de base de datos** que considere **auditoría, trazabilidad e historial de cambios**.
6. Establecer **criterios de seguridad** mediante roles de acceso.
7. Definir una **propuesta de planificación** para el desarrollo, pruebas y despliegue del sistema.

---

## Alcance del proyecto

### Funcionalidades consideradas dentro del alcance

El sistema permitirá gestionar:

| # | Funcionalidad |
|---|----------------|
| 1 | Registro de pisos |
| 2 | Registro de salones |
| 3 | Registro de oficinas |
| 4 | Registro de ambientes |
| 5 | Registro de equipamiento |
| 6 | Registro de aforo por ambiente |
| 7 | Asignación de ambientes a dependencias |
| 8 | Consulta de disponibilidad |
| 9 | Gestión de horarios |
| 10 | Gestión de uso de ambientes |
| 11 | Gestión de reservas |
| 12 | Seguimiento e historial |
| 13 | Roles de acceso |
| 14 | Disponibilidad pública de ambientes |
| 15 | Auditoría de acciones realizadas en el sistema |

### Funcionalidades fuera del alcance inicial

En esta primera propuesta **no** se considera:

- Integración con **sensores físicos**.
- **Control automático** de puertas.
- **Reconocimiento facial**.
- **Aplicación móvil**.
- Integración con **sistemas externos**.
- **Pagos, tasas** o trámites administrativos.
- **Implementación completa** del sistema en producción.

Estas funcionalidades podrían evaluarse en **futuras etapas** del proyecto.

---

## Usuarios involucrados

| Tipo de usuario | Descripción |
|-----------------|-------------|
| **Administrador del sistema** | Gestiona usuarios, roles, módulos y configuración general. |
| **Responsable de infraestructura** | Registra y actualiza pisos, ambientes, oficinas, equipamiento y aforo. |
| **Responsable de dependencia** | Consulta y gestiona ambientes asignados a su área. |
| **Usuario interno** | Consulta disponibilidad y puede solicitar o registrar reservas según permisos. |
| **Usuario público** | Consulta la disponibilidad pública de ambientes permitidos. |
| **Área de sistemas** | Brinda soporte técnico, mantenimiento y control del despliegue. |

---

## Necesidades principales

| Necesidad | Descripción |
|-----------|-------------|
| **Centralizar información** | Reunir en un solo sistema los datos de pisos, ambientes, oficinas y equipamiento. |
| **Controlar disponibilidad** | Permitir conocer si un ambiente está libre, ocupado, reservado o asignado. |
| **Gestionar reservas** | Registrar horarios, uso y reservas de ambientes. |
| **Controlar accesos** | Definir roles para que cada usuario acceda solo a lo que le corresponde. |
| **Registrar historial** | Mantener seguimiento de cambios, asignaciones y uso de ambientes. |
| **Aplicar auditoría** | Registrar acciones importantes realizadas desde la interfaz del sistema. |
| **Facilitar consultas públicas** | Mostrar información permitida sobre disponibilidad sin exponer datos sensibles. |

---

## Módulos propuestos

| Módulo | Descripción |
|--------|-------------|
| **Infraestructura** | Permite registrar pisos, salones, oficinas, ambientes, equipamiento y aforo. |
| **Dependencias** | Permite registrar oficinas, áreas responsables y asignación de ambientes. |
| **Disponibilidad** | Permite consultar horarios, uso y estado de los ambientes. |
| **Reservas** | Permite registrar y administrar reservas de ambientes. |
| **Seguimiento** | Permite visualizar historial de uso, modificaciones y cambios relevantes. |
| **Roles de acceso** | Permite administrar permisos según el tipo de usuario. |
| **Disponibilidad pública** | Permite mostrar información pública de ambientes disponibles. |
| **Auditoría** | Permite registrar acciones realizadas en tablas importantes del sistema. |

---

## Requisitos generales iniciales

### Requisitos funcionales

| Código | Requisito funcional |
|--------|---------------------|
| **RF01** | El sistema debe permitir registrar **pisos** del edificio. |
| **RF02** | El sistema debe permitir registrar **ambientes, salones y oficinas**. |
| **RF03** | El sistema debe permitir registrar el **equipamiento** de cada ambiente. |
| **RF04** | El sistema debe permitir registrar el **aforo** de cada ambiente. |
| **RF05** | El sistema debe permitir **asignar ambientes a dependencias**. |
| **RF06** | El sistema debe permitir **consultar la disponibilidad** de ambientes. |
| **RF07** | El sistema debe permitir registrar **horarios de uso**. |
| **RF08** | El sistema debe permitir **gestionar reservas**. |
| **RF09** | El sistema debe permitir registrar **historial de cambios**. |
| **RF10** | El sistema debe permitir **administrar roles de acceso**. |
| **RF11** | El sistema debe permitir mostrar **disponibilidad pública**. |
| **RF12** | El sistema debe registrar acciones importantes mediante **auditoría**. |

### Requisitos no funcionales

| Código | Requisito no funcional |
|--------|-------------------------|
| **RNF01** | El sistema debe contar con **control de acceso** mediante usuarios y roles. |
| **RNF02** | El sistema debe ser **funcional y de fácil uso** para los usuarios responsables. |
| **RNF03** | El sistema debe permitir **auditoría** de los registros creados o modificados desde formularios. |
| **RNF04** | El sistema debe considerar una **base de datos relacional**. |
| **RNF05** | El sistema debe estar preparado para ejecutarse en un **servidor Linux**. |
| **RNF06** | El sistema debe permitir **pruebas de operatividad** antes de su despliegue. |
| **RNF07** | El sistema debe considerar criterios de **disponibilidad y confiabilidad**. |
| **RNF08** | El sistema debe permitir **crecimiento futuro** mediante nuevos módulos. |

---

## Arquitectura preliminar propuesta

La arquitectura preliminar del sistema estará basada en un modelo **cliente-servidor**, donde los usuarios accederán al sistema mediante una **interfaz web**.

| Componente | Descripción |
|------------|-------------|
| **Interfaz web** | Permite la interacción del usuario con el sistema. |
| **Backend** | Contiene la lógica de negocio, validaciones, reservas, roles y procesos internos. |
| **Base de datos** | Almacena información de ambientes, usuarios, reservas, dependencias y auditoría. |
| **Servidor Linux** | Infraestructura donde se desplegará el sistema. |
| **Módulo de auditoría** | Registra acciones importantes realizadas en el sistema. |
| **Seguridad** | Gestiona autenticación, roles y permisos. |

---

## Consideraciones técnicas iniciales

De acuerdo con los apuntes de la reunión, se deberán evaluar los siguientes aspectos técnicos:

- Uso de **Linux** como servidor.
- **Versión de Ubuntu** adecuada para el despliegue.
- Tipo de **almacenamiento** disponible.
- **Base de datos** a utilizar.
- **Auditoría** de registros.
- **Columnas auditables**.
- **Tabla de auditoría**.
- **Balanceo de carga**, si el proyecto lo requiere.
- **Pruebas de operatividad**.
- **Arquitectura del sistema**.
- **Tecnología de backend**.
- **Tecnología de base de datos**.
- **Metodología de trabajo**.
- **Diagrama de relación** de base de datos.
- Uso de **seeder** para inserción inicial de datos.

---

## Restricciones iniciales

Las principales restricciones identificadas son:

| Restricción | Descripción |
|-------------|-------------|
| **Tiempo de planificación** | Se requiere organizar adecuadamente la propuesta antes de iniciar el desarrollo. |
| **Selección tecnológica** | No todas las tecnologías se adecuan a todos los proyectos; deben evaluarse antes de elegirlas. |
| **Infraestructura** | Se debe considerar el servidor, almacenamiento y entorno de despliegue disponible. |
| **Seguridad** | El sistema debe controlar accesos y evitar exposición de información sensible. |
| **Auditoría** | Las acciones realizadas desde formularios deben ser registradas correctamente. |

---

## Riesgos iniciales del proyecto

Los **riesgos** son eventos o condiciones inciertas que, si ocurren, pueden afectar el **cronograma**, el **alcance**, la **calidad** del diseño o la **aceptación** del sistema. En esta fase conviene registrar riesgos de forma explícita, estimar **probabilidad** e **impacto** de manera cualitativa y proponer **mitigaciones** tempranas (evitar, reducir, transferir o aceptar).

En el contexto del Sistema de Edificio Digital, los riesgos suelen estar ligados al **levantamiento de información real del edificio**, a la **complejidad de reglas de disponibilidad y reservas**, a la **definición tecnológica** y al **acompañamiento institucional**.

| ID | Riesgo | Descripción | Impacto probable | Prob.¹ | Mitigación sugerida |
|----|--------|--------------|-------------------|--------|----------------------|
| R1 | **Crecimiento del alcance** (“scope creep”) | Solicitudes de nuevas funciones durante análisis o diseño sin revisar alcance/fechas. | Retrasos; diseños incompletos o inconsistentes. | M | Mantener lista **dentro/fuera de alcance**; cambios solo con **registro formal** y priorización con responsables. |
| R2 | **Poca disponibilidad de actores clave** | Responsables de infraestructura o dependencias no acuden a validaciones o entregan información incompleta. | Requisitos incorrectos o modelo que no refleja la operación real. | M | Calendarizar reuniones cortas con **agenda**; definir **un responsable por área**; usar checklists de datos por ambiente. |
| R3 | **Calidad y dispersión de datos base** | Listados de pisos/ambientes equipamiento en Excel, papel o ficheros sin estándar; duplicados o nombres ambiguos. | Errores en disponibilidad, reservas o reportes públicos. | M–A | **Normalizar nomenclatura** desde el diseño; plan de **carga inicial** y validación por muestreo; campo de **historial/corrección** en lugar de silenciar errores. |
| R4 | **Reglas de negocio poco definidas** | Solapes de horarios, prioridad entre reserva vs asignación fija, políticas ante cancelaciones sin acuerdo. | Conflictos funcionales entre módulos (Disponibilidad vs Reservas). | M | **Casos de uso** y prototipos de calendario; **matriz de reglas** acordada con Responsable de infraestructura y dependencias. |
| R5 | **Exposición en consulta pública** | Que la vista pública muestre datos sensibles o permita inferencias no deseadas. | Incidentes de seguridad o imagen institucional. | M | **Campos públicos vs internos** en diseño; revisión con **Administrador** y **Área de sistemas**; pruebas con datos anonimizados. |
| R6 | **Retrasos en infraestructura** | Servidor Linux, versiones de SO o almacenamiento no definidos a tiempo para pruebas. | Diseño válido pero sin validación operativa sobre el objetivo real. | M | Adelantar decisión sobre **Ubuntu/BD** cuando sea posible; ambiente de **prueba mínimo** documentado desde el plan. |
| R7 | **Curva tecnológica del equipo** | Stack de backend/front o herramientas de modelado menos dominadas por el equipo. | Menos productividad o mayor deuda técnica accidental. | M | Capacitación focalizada; **prototipo pequeño**; revisiones entre pares según **metodología** elegida. |
| R8 | **Dependencia de una sola persona** | Conocimiento del edificio concentrado en un único funcionario no sustituible puntualmente. | Interrupción del avance ante ausencias o rotación. | B–M | **Documentación** de reuniones; respaldo nominal de segundo contacto por área. |
| R9 | **Subestimar auditoría** | Diseño de BD o UI sin tiempo para implementar bien trazas y consistencia auditoría–transacciones. | RNF03 no satisfecho o auditoría incompleta. | M | Incluir **tabla/registro de auditoría** desde el modelo inicial; definir **qué eventos se auditan** en el diseño (no solo al final). |
| R10 | **Desalineación con expectativas** | Se interpreta mal que la fase es análisis/diseño y se espera “sistema terminado”. | Malestar institucional o presión sobre entregables. | M | Reforzar en **documento de visión** y **presentaciones** los **entregables** de la etapa actual. |

¹ **Prob.:** probabilidad cualitativa en esta primera versión (**B** baja, **M** media, **M–A** media a alta, **B–M** baja a media).


---

## Criterios de éxito del proyecto

Los criterios de éxito para esta etapa de **análisis y diseño** se evaluarán mediante evidencia documental, validación con actores clave y consistencia técnica de la propuesta.

| Código | Criterio de éxito | Indicador verificable | Meta |
|--------|-------------------|-----------------------|------|
| **CE01** | Aprobación del documento de visión | Acta o conformidad del asesor/área usuaria sobre el documento de visión. | **Aprobado** |
| **CE02** | Alcance funcional claramente definido | Lista formal de funcionalidades dentro/fuera de alcance validada. | **100% definido y validado** |
| **CE03** | Requisitos funcionales y no funcionales completos | Catálogo RF/RNF documentado y sin contradicciones internas. | **Cobertura total del alcance** |
| **CE04** | Trazabilidad de requisitos | Matriz RF -> módulo -> actor (y/o caso de uso) disponible. | **100% RF trazables** |
| **CE05** | Diseño de datos preliminar consistente | Modelo entidad-relación con entidades clave (ambientes, reservas, dependencias, usuarios, auditoría) revisado. | **Modelo validado** |
| **CE06** | Propuesta de seguridad y roles definida | Matriz de roles/permisos (administrador, infraestructura, dependencia, interno, público) documentada. | **Roles críticos cubiertos** |
| **CE07** | Estrategia de auditoría definida | Eventos auditables, campos mínimos y estructura de auditoría documentados. | **Definición aprobada** |
| **CE08** | Arquitectura preliminar viable | Documento de arquitectura cliente-servidor con componentes y responsabilidades. | **Viabilidad técnica sustentada** |
| **CE09** | Validación con usuarios clave | Revisión de al menos representantes de infraestructura, dependencia y sistemas. | **Mínimo 1 validación por actor clave** |
| **CE10** | Plan de trabajo de siguiente etapa | Cronograma inicial con entregables, riesgos y mitigaciones priorizadas. | **Plan publicado y socializado** |

**Nota:** En esta fase, el éxito se mide por la **calidad y validación del análisis/diseño**, no por el despliegue productivo completo del sistema.
---

## Entregables iniciales

Los entregables iniciales corresponden a la etapa de **análisis y diseño** y constituyen la base para una implementación posterior del sistema.

| Código | Entregable | Descripción | Formato esperado | Criterio de aceptación |
|--------|------------|-------------|------------------|------------------------|
| **E01** | Documento de visión del proyecto | Consolida problema, objetivos, alcance, usuarios, módulos, riesgos y criterios de éxito. | `.md` / PDF | Revisado y aprobado por asesor y contraparte institucional. |
| **E02** | Especificación inicial de requisitos | Catálogo estructurado de RF/RNF, reglas de negocio y supuestos del proyecto. | `.md` / hoja de cálculo | Requisitos completos, consistentes y trazables al alcance. |
| **E03** | Matriz de trazabilidad | Relación RF -> módulo -> actor (y/o caso de uso). | Tabla en `.md` / hoja de cálculo | 100% de RF con trazabilidad explícita. |
| **E04** | Modelo de datos preliminar | Diagrama entidad-relación inicial con entidades clave: ambientes, reservas, dependencias, usuarios y auditoría. | Diagrama + `.md` | Modelo validado técnicamente y alineado a RF principales. |
| **E05** | Diccionario de datos inicial | Definición de campos críticos, tipos de dato, restricciones y relaciones de tablas base. | `.md` / hoja de cálculo | Campos obligatorios y reglas mínimas definidas para entidades núcleo. |
| **E06** | Propuesta de arquitectura preliminar | Vista cliente-servidor, capas lógicas y responsabilidades de componentes principales. | `.md` + diagrama | Coherente con alcance, seguridad y restricciones de infraestructura. |
| **E07** | Paquete de diagramas técnicos iniciales | Diagramas de contexto, componentes, despliegue y flujo principal de reservas/disponibilidad. | Imágenes (`.png/.svg`) + explicación `.md` | Diagramas legibles, versionados y consistentes entre sí. |
| **E08** | Matriz de roles y permisos | Definición de accesos por tipo de usuario (administrador, infraestructura, dependencia, interno, público). | Tabla en `.md` | Cobertura de todos los actores definidos en el proyecto. |
| **E09** | Lineamientos de auditoría inicial | Eventos auditables, campos mínimos, responsables y criterios de trazabilidad. | `.md` | Cumple con RNF de auditoría y control de cambios. |
| **E10** | Propuesta tecnológica base | Selección preliminar de stack: backend `.NET`, interfaz web, base de datos relacional, Linux/Ubuntu y herramientas de trabajo. | `.md` | Tecnologías justificadas y compatibles con restricciones del proyecto. |
| **E11** | Prototipo técnico mínimo (opcional de validación) | Estructura base del proyecto con módulos iniciales, autenticación por roles y navegación principal de prueba. | Repositorio + guía breve | Demuestra viabilidad técnica sin exigir despliegue productivo completo. |
| **E12** | Plan de trabajo de la siguiente etapa | Cronograma con actividades, hitos, responsables, riesgos y mitigaciones priorizadas. | `.md` / Gantt | Plan publicado, revisado y socializado con el equipo. |

**Nota:** Estos entregables no implican la implementación total en producción; formalizan la base funcional, técnica y metodológica para su desarrollo progresivo.


---

## Conclusión

El **Sistema de Edificio Digital** representa una respuesta pertinente a la necesidad institucional de **ordenar, centralizar y controlar** la información de infraestructura, ambientes, disponibilidad, reservas y trazabilidad de uso. A partir del análisis realizado, se confirma que existe una brecha real entre la gestión actual y el nivel de información que se requiere para una planificación eficiente y oportuna de los espacios.

En esta etapa, el proyecto se orienta de forma realista al **análisis y diseño**, delimitando su alcance, definiendo requisitos, riesgos, criterios de éxito y entregables concretos. Este enfoque permite reducir incertidumbre técnica y organizacional, sostener decisiones con evidencia y preparar una base sólida para la implementación progresiva, sin comprometer en la fase inicial funcionalidades avanzadas fuera de alcance.

Como siguiente paso, corresponde validar los entregables con los actores clave, cerrar los artefactos técnicos prioritarios (requisitos, modelo de datos, arquitectura, seguridad y auditoría) y ejecutar el plan de la siguiente etapa. Con ello, la institución contará con una propuesta técnicamente viable, funcionalmente coherente y alineada con sus necesidades operativas para evolucionar hacia un sistema digital de gestión de ambientes.
