# Corte de sesión — 2026-10-09

**Propósito:** dejar el contexto exacto al que llegamos para retomar sin repetir trabajo. Esta bitácora resume; lo vigente está en los documentos `PS-NNN` (las decisiones, solo en PS-001).

---

## 1. Dónde estamos

ProServi está en la **etapa 0: validación manual**. Ya no estamos en etapa de concepto, pero tampoco de programación.

Se aprobó un plan de unas 13 semanas, hasta enero de 2027 aproximadamente:

| Semanas | Actividad |
|---|---|
| 1–2 | Documentos base |
| 2–4 | Aviso de privacidad, entrevistas y reclutamiento |
| 5–12 | Piloto manual por WhatsApp |
| 13 | Decidir si seguir, ajustar o pivotar, y especificar el MVP |

**Sin código de producción antes de la semana 13** (D-15).

**Avance:** estamos al final de la semana 1. Ya están E-01 (las 6 decisiones de la sección 8), E-02 (registros vivos) y el borrador de E-03 (PS-010).

## 2. Qué se hizo en esta sesión

1. **Revisión del código existente contra el análisis de continuidad.** Conclusión: el código no se apega. Se construyó en torno a búsqueda por catálogo, un solo booleano `IsVerified`, reseñas en un solo sentido, pagos, escrow y tarjetas guardadas, y solo funcionan el login y el registro. Ahora es un **prototipo congelado** (D-21).
2. **Higiene del repositorio** (commit `2889772`):
   - `.gitignore` en la raíz;
   - `bin/` y `obj/` ya no se versionan;
   - los secretos se movieron a `dotnet user-secrets`;
   - se generó una clave JWT nueva.
3. **Decisiones de la sección 8 respondidas** (D-14 a D-20) y P-10 aprobada (D-21).
4. **Documentación base** (commit `7168b2a`):
   - PS-000 a PS-003 en versión 1.0;
   - `Documentacion/` archivada en `docs/archivo/2026-03-prototipo/`;
   - el PDF del análisis guardado en `docs/fuentes/`.
5. **PS-010 Definición de producto** en borrador 0.9 y nueva propuesta **P-12**, sobre qué hacer con 0, 1 o 2 candidatos. Incluido en el commit de corte (ver §5).

## 3. Decisiones clave, en una línea cada una

Detalle completo en [PS-001](../PS-001-registro-decisiones.md).

- **D-14 — Recursos:** fundador único, 10–20 h por semana, $500–2,000 MXN al mes. Domina C#/.NET y SQL/PostgreSQL; no domina Angular ni despliegue.
- **D-15 — Validar antes de construir:** piloto manual, con la planeación en paralelo alimentada por casos reales.
- **D-16 — Especialidades y zona:** plomería, electricidad residencial y aire acondicionado completo. Servicio en toda Culiacán, con la difusión concentrada en 2 o 3 sectores.
- **D-17 — Papá del fundador** (experto en los 3 oficios): es asesor (árbol de preguntas del formulario guiado, cómo se cotiza, evaluación de prestadores) y también prestador con tres reglas: la relación se informa, nunca es el primer candidato y sus trabajos se miden aparte.
- **D-18 — Cobro:** sin comisión en el piloto. Se mide la disposición a pagar.
- **D-19 — Verificación:** INE revisada sin guardar copia, foto, teléfono confirmado y una referencia. Se muestra solo como "identidad comprobada".
- **D-20 — Documentación:** Markdown en `docs/` con la convención `PS-NNN`.
- **D-21 — Código existente:** prototipo congelado. El modelo de dominio del MVP se diseña desde cero.

## 4. Pendientes abiertos

### Para aprobar PS-010 (pasarlo a 1.0)

- [ ] Revisar los umbrales de §7.2. Los más importantes: al menos **20 contrataciones sin el familiar experto** y al menos **30% de clientes con intención de volver** (de los cuales al menos 10% con una solicitud real).
- [ ] Revisar la regla de la puerta de §7.3: hay que cumplir al menos 4 de los 6 criterios críticos, incluidos H-04 y H-07.
- [ ] Aprobar o ajustar **P-12**: con pocos candidatos se presentan 2–3, con 1 se ofrece esperar hasta 48 h y con 0 se informa con honestidad, sin rellenar.
- [ ] Definir los **2 o 3 sectores de Culiacán** para la difusión (pendiente de D-16).

### Acciones del fundador

- [ ] **Cambiar la contraseña de PostgreSQL**: estuvo publicada en el repo anterior, que ya se eliminó (R-15). Después, actualizarla con `dotnet user-secrets set "ConnectionStrings:DefaultConnection" "...Password=NUEVA;" --project backend/ProServi.Api`.
- [ ] Reclutar **2 plomeros y 1 electricista**. Hoy se conocen 1 plomero, 2 electricistas y 3 técnicos de aire acondicionado, sin contar al familiar experto (R-02).
- [ ] Agendar una sesión con el asesor experto para el primer árbol de preguntas del formulario guiado.
- [ ] Ahorrar o reservar presupuesto para la asesoría legal: aviso de privacidad y términos mínimos (E-05, R-11).

### Siguiente entregable

**PS-011 — Plan de validación (E-04).** Debe contener:
- guías de entrevista para clientes (10–15) y prestadores (8–10);
- el diseño del piloto manual: formulario guiado, plantilla de ficha de candidato y hoja de registro de contrataciones;
- el embudo de métricas con los umbrales definitivos;
- cómo se registra el portafolio declarado;
- el primer árbol de preguntas por especialidad.

## 5. Estado del repositorio al corte

- Remoto: `https://github.com/shokrpower115/ProServi.git` (privado). El repo anterior, `MilyDab`, se eliminó.
- El historial se **reescribió antes del primer push**: se quitaron la contraseña y la clave JWT antiguas de los `appsettings.json` del primer commit. Los identificadores actuales son:
  - `e440a7d`: login básico (antes `f1c0175`)
  - `2889772`: higiene (antes `c716df1`)
  - `7168b2a`: documentación base (antes `bfbc87e`)
  - `1b096ba`: corte (antes `039ebd7`)
- Hay un respaldo local del historial original, que **contiene la contraseña**, en `C:\dev\ProServi-respaldo-historial-2026-10-09.bundle`. Se puede borrar cuando se confirme que todo está bien.
- Ramas subidas: `main` y `CreacionProyecto`.
- Commit de corte: PS-010 (borrador 0.9), P-12, la actualización del índice y esta bitácora. No queda nada pendiente de commit.
- Los secretos de desarrollo están en `dotnet user-secrets` del proyecto `backend/ProServi.Api`. PostgreSQL no estaba corriendo en esta máquina al momento de la verificación.
