# ProServi — Instrucciones para Claude

Este archivo lo lee Claude Code automáticamente al abrir esta carpeta. Es la puerta de entrada al proyecto (D-23); el contenido vigente vive en los documentos `docs/PS-NNN`.

## Qué es ProServi
Plataforma que ayuda a hogares de **Culiacán, Sinaloa** (D-03) a resolver un problema **no urgente** (D-08) de **plomería, electricidad residencial o aire acondicionado** (D-16) con un prestador confiable.
- El cliente empieza por su problema, con opción "No sé" (D-04).
- ProServi presenta pocos candidatos y **el cliente decide** (D-05).
- La confianza se muestra por separado y con honestidad: identidad comprobada, credenciales, experiencia declarada e historial verificado (D-06, D-07, D-19).
- No se prometen garantías (D-09).

## Estado actual
- **Fase actual: B (construcción), iniciada el 2026-11-28.** La base técnica está lista: solución, PostgreSQL, Identity con roles y CI. Detalle en la bitácora del 2026-11-28.
- **Plan (D-27, D-31):** construir primero un MVP base funcional pero no perfecto, luego hacer un periodo de prueba con usuarios reales sobre él, y después la puerta de seguir, ajustar o pivotar (D-25). Fases en PS-000 §4:
  - B. Construcción: 2026-12-07 a 2027-03-14.
  - C. Periodo de prueba: 2027-03-15 a 2027-05-09.
  - D. Puerta: semana del 2027-05-10.
- Aprobados: PS-010 1.1 (producto), PS-020 1.0 (especificación funcional) y PS-050 1.0 (stack).
- **Stack (D-30):** monolito modular ASP.NET Core en .NET 10, Razor Pages + htmx + Bootstrap, PostgreSQL con EF Core, ASP.NET Core Identity y despliegue en Azure con GitHub Actions. El código nuevo va en `src/` y `tests/`. El SDK está fijado en `global.json` (.NET 10).
- **Entrega en el teléfono (D-33):** la web es una PWA instalable, con notificaciones push para el prestador. Google Play (TWA) después de la puerta. No hay app nativa por ahora.
- **Dominio:** proservi.mx (por registrar).
- El prototipo anterior (.NET 9 + Angular) se eliminó del árbol y queda en la etiqueta Git `prototipo-2026-03` (D-21, D-32). No se reutiliza: el MVP se diseña desde cero.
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
- Etiqueta Git `prototipo-2026-03` — prototipo de código anterior (D-32).
