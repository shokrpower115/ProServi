# ProServi — Instrucciones para Claude

Este archivo lo lee Claude Code automáticamente al abrir esta carpeta. Es la puerta de entrada al proyecto (D-23); el contenido vigente vive en los documentos `docs/PS-NNN`.

## Qué es ProServi
Plataforma que ayuda a hogares de **Culiacán, Sinaloa** (D-03) a resolver un problema **no urgente** (D-08) de **plomería, electricidad residencial o aire acondicionado** (D-16) con un prestador confiable.
- El cliente empieza por su problema, con opción "No sé" (D-04).
- ProServi presenta pocos candidatos y **el cliente decide** (D-05).
- La confianza se muestra por separado y con honestidad: identidad comprobada, credenciales, experiencia declarada e historial verificado (D-06, D-07, D-19).
- No se prometen garantías (D-09).

## Estado actual
- **Fase A: definición del MVP base** (D-27). Plan: construir primero un MVP base funcional pero no perfecto, luego hacer un periodo de prueba con usuarios reales sobre él, y después la puerta de seguir, ajustar o pivotar (D-25). Fases en PS-000 §4. Las fechas se fijan al terminar la fase A.
- PS-010 (definición de producto) está aprobado 1.1 y PS-020 (especificación funcional del MVP base) está aprobado 1.0. Lo siguiente es PS-050 (stack y arquitectura).
- `backend/`, `frontend/` y `database/` son un **prototipo congelado** (D-21): no se les agregan funciones. El MVP se diseña desde cero.
- Recursos: fundador único, 10–20 h por semana, $500–2,000 MXN al mes. Domina C#/.NET y SQL/PostgreSQL; no domina Angular ni despliegue (D-14). Dimensionar todo para eso.

## Al empezar una sesión, leer en este orden
1. `docs/pendientes.md` — qué sigue.
2. La bitácora más reciente en `docs/bitacora/`.
3. `docs/PS-000-indice-y-convenciones.md` — inventario, convenciones y plan semanal.
4. Lo que el tema requiera: `PS-001` (decisiones), `PS-002` (hipótesis), `PS-003` (riesgos), `PS-010` (definición de producto).

## Cómo trabajamos
- Idioma: español.
- Avanzamos poco a poco: cada sesión concreta una parte y la deja documentada.
- Documentos en Markdown con la convención `PS-NNN` de PS-000 (D-20). Etiquetas: DECISIÓN, HIPÓTESIS, PROPUESTA, PENDIENTE.
- **Decisiones:** se registran completas solo en `docs/PS-001-registro-decisiones.md` y se agrega una línea con enlace en `docs/decisiones.md` (D-22). Una propuesta (`P-NN`) no es decisión hasta que el fundador la aprueba.
- **Al cerrar cada sesión:** actualizar `docs/pendientes.md`, los documentos afectados y este archivo si cambió el contexto general. Para cortes largos, escribir una bitácora en `docs/bitacora/`.
- Mantener el MVP base acotado a PS-010 §6.2 y PS-020. No proponer funciones fuera de ese alcance antes de la puerta (PS-010 §7.3; riesgo R-04).

## Material no vigente
- `docs/archivo/` — visión anterior (2026-03) y kit inicial (2026-11). Solo como referencia histórica.
- `_archivo/proservi.zip` — kit inicial original.
