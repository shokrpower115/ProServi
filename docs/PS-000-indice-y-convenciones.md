# PS-000 — Índice maestro y convenciones

| Campo | Valor |
|---|---|
| Estado | Aprobado 1.0 |
| Fecha | 2026-10-09 |
| Responsable | Moisés Barraza (fundador) |
| Depende de | — |

**Propósito:** saber qué documentos existen, en qué estado están y cómo se escriben. Es el punto de entrada a la documentación de ProServi.

---

## 1. Convenciones

- **Identificador `PS-NNN`.** Una vez aprobado, no se reutiliza ni se renumera. Los documentos se agrupan por decenas según su dominio:
  - `00x` registros vivos
  - `01x` producto y validación
  - `02x` especificación
  - `03x` operación y negocio
  - `04x` UX/UI
  - `05x` arquitectura
  - `06x` legal
- **Versión:** `0.x` = borrador; `1.0` = aprobado por el fundador. Cada cambio aprobado posterior sube la versión (`1.1`, `2.0`…).
- **Encabezado obligatorio:** estado, fecha, responsable, dependencias y propósito. Las preguntas pendientes van al final.
- **Las decisiones viven en un solo lugar:** [PS-001](PS-001-registro-decisiones.md). Los demás documentos las citan por su ID (`D-15`, `P-05`, `H-03`, `R-02`…) en vez de repetirlas.
- **Etiquetas:**
  - **DECISIÓN:** acuerdo explícito del fundador.
  - **HIPÓTESIS:** se considera probable, pero falta evidencia.
  - **PROPUESTA:** recomendación todavía no aprobada.
  - **PENDIENTE:** falta información o una decisión.
- **Formato:** Markdown en este repositorio (D-20). Nombre de archivo: `PS-NNN-titulo-en-minusculas.md`.

## 2. Inventario

| ID | Documento | Estado | Depende de |
|---|---|---|---|
| PS-000 | [Índice maestro y convenciones](PS-000-indice-y-convenciones.md) | Aprobado 1.0 | — |
| PS-001 | [Registro de decisiones](PS-001-registro-decisiones.md) | Aprobado 1.1 | — |
| PS-002 | [Registro de hipótesis y experimentos](PS-002-registro-hipotesis.md) | Aprobado 1.1 | — |
| PS-003 | [Registro de riesgos](PS-003-registro-riesgos.md) | Aprobado 1.0 | — |
| PS-010 | [Definición de producto](PS-010-definicion-producto.md) | Aprobado 1.0 | PS-001, PS-002 |
| PS-011 | Plan de validación (entrevistas, piloto manual, embudo) | Pendiente | PS-010 |
| PS-012 | Investigación de mercado local | Pendiente (requiere entrevistas) | PS-011 |
| PS-020 | Especificación funcional | Pendiente (después del piloto) | PS-010, PS-012 |
| PS-021 | Reglas de negocio | Pendiente | PS-020, PS-030 |
| PS-022 | Requisitos no funcionales, seguridad y privacidad | Pendiente | PS-020, PS-060 |
| PS-030 | Modelo operativo | Pendiente | PS-011 |
| PS-031 | Modelo de negocio y financiero | Pendiente (requiere datos del piloto) | PS-012 |
| PS-040 | UX/UI y sistema de diseño | Pendiente | PS-020 |
| PS-050 | Arquitectura técnica (ADR) | Pendiente (después del piloto) | PS-020, PS-021, PS-022 |
| PS-060 | Lista de verificación legal | Pendiente | PS-010, PS-030 |

## 3. Fuentes y material heredado

| Ubicación | Qué es | Vigencia |
|---|---|---|
| `docs/fuentes/ProServi-Análisis de continuidad del proyecto.pdf` | Análisis de continuidad (2026-10-09), basado en el *Prompt maestro de contexto v1.0* | Documento base. Sus PROPUESTAS solo valen si se aprobaron en PS-001 |
| `docs/bitacora/` | Cortes de sesión: el contexto para retomar el trabajo | Resumen; lo vigente está en los PS-NNN |
| `docs/archivo/2026-03-prototipo/` | 16 documentos de la visión anterior (catálogo, escrow, disputas) | **No vigente.** Solo insumo histórico |
| `docs/archivo/2026-11-kit-inicial/` | 5 documentos del kit inicial (`01-vision` a `05-confianza`); el zip original está en `_archivo/` | **No vigente** (D-23). Lo útil se trasladó a PS-010 §6.2 y §8 |
| `CLAUDE.md`, `docs/decisiones.md`, `docs/pendientes.md` | Puerta de entrada para Claude Code, índice de decisiones con enlaces y pendientes de la siguiente sesión | Vigentes (D-22, D-23). No sustituyen a PS-001 ni a PS-000 |
| `backend/`, `frontend/`, `database/` | Prototipo de código: login y registro (.NET 9 + Angular 21 + PostgreSQL) | **Congelado** (D-21). No se le agregan funciones |

## 4. Plan vigente (D-15, fechas de D-26)

Horizonte: 13 semanas, del 2026-11-30 al 2027-02-28. Sin código de producción antes de la semana 13.

| Semanas | Fechas | Actividad | Entregables del análisis |
|---|---|---|---|
| 1–2 | 2026-11-30 a 2026-12-13 | Decisiones, registros vivos, definición de producto y plan de validación | E-01 a E-04 |
| 2–4 | 2026-12-07 a 2026-12-27 | Aviso de privacidad y términos mínimos; entrevistas (10–15 clientes, 8–10 prestadores); reclutamiento | E-05, E-06 |
| 5–12 | 2026-12-28 a 2027-02-21 | Piloto manual (WhatsApp, formularios, hoja de cálculo). Cada caso real se registra como escenario | E-07 |
| 13 | 2027-02-22 a 2027-02-28 | Revisión de hipótesis, decisión de seguir, ajustar o pivotar, y especificación del MVP | E-08 a E-10 |

Las semanas 4 y 5 coinciden con Navidad y Año Nuevo (PENDIENTE de D-26, se resuelve en PS-011).

## 5. Próximos pasos

- [x] E-01: decisiones 1 a 6 de la sección 8 respondidas (D-14 a D-20)
- [x] E-02: PS-000 a PS-003 aprobados (1.0)
- [x] E-03: PS-010 Definición de producto aprobada 1.0 (2026-11-28; D-24, D-25, D-26)
- [ ] E-04: PS-011 Plan de validación
- [ ] Cambiar la contraseña de PostgreSQL expuesta en el historial de Git (R-15)
- [ ] Reclutar 2 plomeros y 1 electricista (R-02)
- [ ] Sesión con el asesor experto para el primer árbol de preguntas del formulario guiado (D-17, R-09)

## 6. Preguntas pendientes

- PENDIENTE: las 13 preguntas abiertas de §6.4 del prompt maestro (precios, cotizaciones, cancelaciones, inasistencias, alcance, multiespecialidad, etc.). Se resolverán con evidencia del piloto y se registrarán en PS-001.
- PENDIENTE: el *Prompt maestro de contexto v1.0* no está en el repositorio. Si existe como archivo, conviene guardarlo en `docs/fuentes/`.
