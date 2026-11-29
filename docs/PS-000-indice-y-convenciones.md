# PS-000 — Índice maestro y convenciones

| Campo | Valor |
|---|---|
| Estado | Aprobado 1.1 (plan por D-27) |
| Fecha | 2026-11-28 |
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
| PS-001 | [Registro de decisiones](PS-001-registro-decisiones.md) | Aprobado 1.5 | — |
| PS-002 | [Registro de hipótesis y experimentos](PS-002-registro-hipotesis.md) | Aprobado 1.1 | — |
| PS-003 | [Registro de riesgos](PS-003-registro-riesgos.md) | Aprobado 1.1 | — |
| PS-010 | [Definición de producto](PS-010-definicion-producto.md) | Aprobado 1.2 | PS-001, PS-002 |
| PS-020 | [Especificación funcional del MVP base](PS-020-especificacion-funcional.md) | Aprobado 1.1 | PS-010 |
| PS-050 | [Arquitectura técnica y stack (ADR; P-09, P-11)](PS-050-arquitectura-tecnica.md) | Aprobado 1.1 | PS-020 |
| PS-021 | Reglas de negocio | Pendiente (fase A, lo mínimo) | PS-020 |
| PS-022 | Requisitos no funcionales, seguridad y privacidad | Pendiente (fase A, lo mínimo) | PS-020, PS-060 |
| PS-040 | UX/UI y sistema de diseño | Pendiente (fase B) | PS-020 |
| PS-060 | Lista de verificación legal (aviso de privacidad, términos) | Pendiente (antes de recibir datos reales) | PS-010 |
| PS-011 | Plan de validación con el MVP (periodo de prueba, medición, embudo) | Pendiente (antes del periodo de prueba) | PS-010, PS-020 |
| PS-030 | Modelo operativo | Pendiente | PS-011 |
| PS-012 | Investigación de mercado local | Pendiente (durante el periodo de prueba) | PS-011 |
| PS-031 | Modelo de negocio y financiero | Pendiente (requiere datos del periodo de prueba) | PS-012 |

## 3. Fuentes y material heredado

| Ubicación | Qué es | Vigencia |
|---|---|---|
| `docs/fuentes/ProServi-Análisis de continuidad del proyecto.pdf` | Análisis de continuidad (2026-10-09), basado en el *Prompt maestro de contexto v1.0* | Documento base. Sus PROPUESTAS solo valen si se aprobaron en PS-001 |
| `docs/bitacora/` | Cortes de sesión: el contexto para retomar el trabajo | Resumen; lo vigente está en los PS-NNN |
| `docs/archivo/2026-03-prototipo/` | 16 documentos de la visión anterior (catálogo, escrow, disputas) | **No vigente.** Solo insumo histórico |
| `docs/archivo/2026-11-kit-inicial/` | 5 documentos del kit inicial (`01-vision` a `05-confianza`); el zip original está en `_archivo/` | **No vigente** (D-23). Lo útil se trasladó a PS-010 §6.2 y §8 |
| `CLAUDE.md`, `docs/decisiones.md`, `docs/pendientes.md` | Puerta de entrada para Claude Code, índice de decisiones con enlaces y pendientes de la siguiente sesión | Vigentes (D-22, D-23). No sustituyen a PS-001 ni a PS-000 |
| Etiqueta Git `prototipo-2026-03` | Prototipo de código: login y registro (.NET 9 + Angular 21 + PostgreSQL), antes en `backend/`, `frontend/` y `database/` | **No vigente** (D-21, D-32). Fuera del árbol; se recupera con `git checkout prototipo-2026-03` |

## 4. Plan vigente (D-27)

Primero se construye un MVP base, funcional pero no perfecto. Sobre él se hace el periodo de prueba con usuarios reales y la puerta de seguir, ajustar o pivotar (D-25). Fechas en D-31. El plan anterior (D-15, D-26) queda reemplazado.

| Fase | Actividad | Documentos |
|---|---|---|
| A. Definición (hasta 2026-12-06) | Alcance del MVP base (recortando PS-010 §6.2 si hace falta), reglas mínimas, stack y arquitectura, estimación de calendario | PS-020, PS-021, PS-022, PS-050 |
| B. Construcción (2026-12-07 a 2027-03-14) | MVP base. **En paralelo:** aviso de privacidad y términos, reclutamiento de prestadores, árbol de preguntas con el asesor experto | PS-040, PS-060 |
| C. Periodo de prueba (2027-03-15 a 2027-05-09) | El flujo de PS-010 §5 con clientes y prestadores reales, sin comisión (D-18). Cada incidencia se registra como escenario | PS-011 |
| D. Puerta (2027-05-10 a 2027-05-16) | Revisión de las 6 métricas críticas: seguir, ajustar o pivotar (PS-010 §7.3) | PS-001 |

Condiciones para abrir la fase C: aviso de privacidad vigente (E-05) y al menos 3 prestadores verificados por especialidad abierta (D-16, D-19).

## 5. Próximos pasos

- [x] E-01: decisiones 1 a 6 de la sección 8 respondidas (D-14 a D-20)
- [x] E-02: PS-000 a PS-003 aprobados (1.0)
- [x] E-03: PS-010 Definición de producto aprobada (1.0 el 2026-11-28; 1.1 por D-27)
- [x] PS-020: especificación funcional del MVP base (1.0, D-28, D-29)
- [x] PS-050: stack y arquitectura (1.0, D-30)
- [x] Calendario de las fases B a D (D-31)
- [ ] E-04: PS-011 Plan de validación con el MVP (antes del periodo de prueba)
- [ ] Cambiar la contraseña de PostgreSQL expuesta en el historial de Git (R-15)
- [ ] Reclutar 2 plomeros y 1 electricista (R-02)
- [ ] Sesión con el asesor experto para el primer árbol de preguntas del formulario guiado (D-17, R-09)

## 6. Preguntas pendientes

- PENDIENTE: las 13 preguntas abiertas de §6.4 del prompt maestro (precios, cotizaciones, cancelaciones, inasistencias, alcance, multiespecialidad, etc.). Las que bloqueen el MVP base se resuelven en PS-021; el resto, con evidencia del periodo de prueba. Todas se registran en PS-001.
- PENDIENTE: el *Prompt maestro de contexto v1.0* no está en el repositorio. Si existe como archivo, conviene guardarlo en `docs/fuentes/`.
