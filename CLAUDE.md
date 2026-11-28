# ProServi — Instrucciones para Claude

Este archivo lo lee Claude Code automáticamente al abrir esta carpeta. Es la "memoria" del proyecto: aquí vive el contexto que Claude debe conocer en cada sesión.

## Qué es ProServi
Plataforma que conecta a personas que necesitan resolver un problema con prestadores de servicios pertinentes y confiables. Ayuda a elegir con mayor seguridad mediante perfiles, experiencia e historial de trabajos reales.

## Cómo trabajamos
- Idioma: español.
- Avanzamos poco a poco: cada sesión concreta una parte y la deja documentada.
- Toda decisión se registra completa en `docs/PS-001-registro-decisiones.md` (registro único, D-20/D-22) y se agrega una línea con enlace en `docs/decisiones.md`.
- Las preguntas abiertas y próximos pasos viven en `docs/pendientes.md`.
- Al terminar una sesión, Claude actualiza los documentos afectados y este archivo si cambió algo del contexto general.

## Estructura
- `docs/01-vision.md` — problema, propuesta de valor, usuarios.
- `docs/02-usuarios.md` — perfiles de cliente y prestador.
- `docs/03-funcionalidades.md` — alcance del MVP y después.
- `docs/04-modelo-negocio.md` — cómo gana dinero la plataforma.
- `docs/05-confianza.md` — verificación, reseñas, historial (el diferenciador).
- `docs/decisiones.md` — registro de decisiones.
- `docs/pendientes.md` — preguntas abiertas y siguientes pasos.

## Estado actual
Fase: definición inicial. Solo está escrita la descripción general; el resto de documentos tienen la estructura y preguntas guía por responder.
