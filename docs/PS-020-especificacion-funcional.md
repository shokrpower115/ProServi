# PS-020 — Especificación funcional del MVP base

| Campo | Valor |
|---|---|
| Estado | Aprobado 1.1 (M8 y M9 por D-33) |
| Fecha | 2026-11-28 |
| Responsable | Moisés Barraza (fundador) |
| Depende de | PS-010 (§5 flujo, §6.2 alcance), PS-001 (D-04 a D-09, D-13, D-16 a D-19, D-24, D-25, D-27, D-28, D-29) |

**Propósito:** definir qué hace el MVP base, para quién y con qué reglas, con el detalle suficiente para decidir el stack (PS-050) y empezar a construir. No describe tecnología ni diseño visual (PS-040).

**Principio de alcance (D-27):** funcional pero no perfecto. Cada pieza debe permitir recorrer el flujo de PS-010 §5 de punta a punta y producir los datos de las métricas de PS-010 §7.2. Lo que no cumpla una de esas dos cosas queda fuera de la primera versión.

---

## 1. Actores

| Actor | Qué hace en el MVP base |
|---|---|
| **Cliente** | Describe su problema, elige un candidato, confirma que el trabajo terminó y evalúa al prestador |
| **Prestador** | Mantiene su perfil, acepta o rechaza solicitudes, registra el acuerdo, marca el trabajo como terminado y evalúa al cliente |
| **Administrador** (el fundador) | Verifica prestadores, resuelve los casos "No sé", atiende incidencias y extrae métricas |

Fuera del MVP base: visitantes que navegan perfiles (no hay catálogo, D-04), empresas y condominios.

## 2. Módulos

M1 a M8 son funcionales; M9 es la forma de entrega en el teléfono (D-33).

### M1 — Formulario guiado del problema (D-04, H-02, R-09)

- El cliente responde preguntas encadenadas, por ejemplo "¿Dónde está el problema? → ¿Qué ves? → ¿Desde cuándo?". En cada paso puede elegir **"No sé"**.
- El árbol de preguntas se diseña con el asesor experto (D-17). **DECISIÓN (D-29):** se guarda como configuración (archivo o tabla) para cambiarlo sin reprogramar el flujo.
- Al final, el árbol asigna una **especialidad** (plomería, electricidad residencial o aire acondicionado) o marca el caso como **"No sé"**.
- Se piden **zona aproximada** (colonia) y una descripción libre. **Nunca** la dirección exacta en este paso (R-05).
- Se registran los formularios iniciados y los completados (H-02, D-25).

### M2 — Cuenta del cliente (P-07)

- **DECISIÓN (D-28, P-07):** el cliente llena el formulario y ve cuántos candidatos hay sin cuenta. La cuenta se pide al **enviar** la solicitud.
- Datos mínimos: nombre, correo, teléfono con WhatsApp y contraseña o acceso por enlace (se decide en PS-050).
- Se acepta el aviso de privacidad al crear la cuenta (E-05).
- Un cliente puede tener **una solicitud abierta por especialidad** a la vez (D-29).

### M3 — Presentación de candidatos y elección (D-05, D-24, P-08)

- **Casos claros** (el árbol asignó especialidad): se presentan de inmediato los candidatos.
- **Casos "No sé"**: pasan a la cola del administrador (M7). Cuando el administrador asigna la especialidad, se presentan los candidatos y se avisa al cliente.
- **Quién es candidato:** prestador verificado (D-19), activo y con disponibilidad marcada en esa especialidad. Atiende toda la ciudad (D-16).
- **Cuántos:** 2–3 (D-24). Con 1, se ofrece esperar hasta 48 h a un segundo candidato. Con 0, se informa con honestidad y se ofrece avisar. Nunca se rellena.
- **Orden (D-28, P-08):** por rotación, para que el que tiene menos solicitudes recibidas recientemente vaya primero. El familiar experto **nunca** va primero por defecto y su ficha indica la relación (D-17).
- Cada candidato se muestra con la **ficha** de PS-010 §5.1.
- El cliente elige a uno. Se registra qué candidato eligió y en qué posición estaba (H-03).

### M4 — Ciclo de la solicitud

Estados de una solicitud:

| Estado | Cómo se llega | Siguiente |
|---|---|---|
| **En revisión** | Caso "No sé" enviado | Con candidatos · Sin candidatos |
| **Con candidatos** | Hay 1–3 candidatos | Esperando prestador · Cancelada |
| **Sin candidatos** | Hay 0 (D-24) | Con candidatos (cuando aparece uno) · Cancelada |
| **Esperando prestador** | El cliente eligió | Aceptada · Con candidatos (si rechaza o no responde a tiempo) |
| **Aceptada** | El prestador aceptó | Acordada · Cancelada |
| **Acordada** | Se registró el precio acordado o una visita de diagnóstico (P-04) | Terminada · Cancelada |
| **Terminada** | El prestador marcó el trabajo como terminado | Confirmada · Cerrada sin confirmar · Con incidencia |
| **Confirmada** | El cliente confirmó en 7 días o menos (P-06) | (final) |
| **Cerrada sin confirmar** | Pasaron 7 días sin respuesta del cliente (P-06) | (final) |
| **Cancelada** | Cliente o prestador cancelan, con motivo | (final) |

Reglas:
- **Plazo de respuesta del prestador (D-29):** 24 h (alineado con H-04). Si rechaza o vence el plazo, el cliente vuelve a ver sus candidatos para elegir otro.
- **Al aceptar**, y solo entonces, el prestador ve la dirección exacta y el contacto del cliente, y ambos reciben un botón para escribirse por WhatsApp (R-05). No hay chat interno.
- **Acuerdo:** el prestador registra si hubo **precio acordado** (monto) o **visita de diagnóstico** (con su costo, si lo tiene). Puede registrar cambios de alcance o de precio después (E5).
- Solo los trabajos **confirmados** suman al historial verificado. Los "cerrados sin confirmar" se ven en el perfil, pero no suman (H-06).
- Ninguna transición mueve dinero. El pago va directo del cliente al prestador (D-18).

### M5 — Evaluación bilateral (D-13, P-05)

- Se habilita cuando la solicitud queda **Confirmada** o **Cerrada sin confirmar**.
- **Cliente → prestador:** calificación del 1 al 5 en puntualidad, calidad, trato y respeto del precio acordado, más un comentario opcional.
- **Prestador → cliente:** calificación del 1 al 5 en claridad del problema, trato y pago puntual, más un comentario opcional.
- **Doble ciego (D-28, P-05):** ninguna evaluación se ve hasta que ambos califican o hasta que pasan 7 días.
- **Quién ve qué (D-29):** la evaluación del cliente al prestador aparece en el historial del prestador. La del prestador al cliente la ven solo el administrador y los prestadores que reciben una solicitud de ese cliente; no es pública.
- Al cierre se hacen las preguntas de **disposición a pagar** a ambas partes (D-18, H-05).

### M6 — Perfil del prestador (D-06, D-07, D-19)

Cuatro bloques separados, que nunca se combinan en un solo sello:

1. **Identidad comprobada**, con la fecha de revisión. La llena solo el administrador.
2. **Credenciales presentadas**, cada una con su estado ("presentado, no verificado con el emisor" o "verificado").
3. **Experiencia declarada:** años y fotos de trabajos anteriores, con la etiqueta "declarado por el prestador". Fotos de antes y después (D-23, D-29).
4. **Historial en ProServi:** trabajos confirmados, trabajos cerrados sin confirmar y evaluaciones publicadas. "Nuevo en ProServi" cuando está en cero.

Además: especialidades y disponibilidad (activo o pausado). El prestador edita los bloques 2 y 3. Los bloques 1 y 4 los genera el sistema o el administrador.

**DECISIÓN (D-29):** el perfil se ve solo como parte de la presentación de candidatos, sin página pública indexable.

### M7 — Administración (PS-010 §6.2)

- **Prestadores:** alta **solo por invitación** del administrador (D-29), lista de verificación de D-19 (INE revisada sin guardar copia, foto, teléfono, referencia), marcar como verificado, pausar o dar de baja.
- **Cola "No sé":** ver la descripción y las respuestas, asignar especialidad o pedir más información al cliente.
- **Solicitudes:** ver todas con su estado y su historial de cambios.
- **Incidencias:** registrar cancelaciones, inasistencias y quejas, con una nota que sirve como escenario para PS-021.
- **Métricas:** exportar a CSV los datos de PS-010 §7.2, con y sin los trabajos del familiar experto (D-17).
- **Tiempo operativo:** registro opcional de minutos dedicados a cada solicitud (R-10).

### M8 — Notificaciones

- **DECISIÓN (D-29):** solo por correo en el MVP base, para eventos de cambio de estado: nueva solicitud para el prestador, aceptación, terminado, recordatorio de confirmación y evaluación pendiente.
- **Notificaciones push web (D-33)** para el prestador que instaló la PWA: nueva solicitud y plazo de 24 h por vencer. El prestador las activa desde su perfil; si no las activa, recibe solo correo.
- El contacto directo va por WhatsApp con un enlace `wa.me`, sin API de pago.
- Las notificaciones por WhatsApp o SMS quedan para después.

### M9 — Aplicación instalable (PWA, D-33)

- La aplicación se puede **instalar** desde el navegador del teléfono ("Agregar a pantalla de inicio"), con ícono, nombre y pantalla completa.
- Se invita a instalarla al **prestador** al aceptar su invitación. Al cliente no se le pide: puede usarla como web desde el enlace de WhatsApp.
- Sin funcionamiento sin conexión en la primera versión: si no hay red, se muestra un aviso claro.

## 3. Datos principales (conceptual)

Cliente · Prestador · Especialidad · Árbol de preguntas · Solicitud (respuestas, zona, descripción, especialidad, estado, historial de estados) · Candidatura (solicitud, prestador, posición, elegido) · Acuerdo (tipo, monto, cambios) · Evaluación (de quién, a quién, criterios, publicada) · Verificación (fecha, quién revisó, elementos) · Credencial · Foto de portafolio · Incidencia · Respuesta de disposición a pagar.

El modelo de datos detallado se diseña en PS-050, desde cero (D-21).

## 4. Recorte propuesto para la primera versión

**Aprobado (D-29)**, incluidas las alternativas de recorte si el calendario lo exige.

| Pieza | Primera versión | Si hay que recortar |
|---|---|---|
| M1 formulario guiado con "No sé" | ✅ | — (núcleo, D-04) |
| M1 árbol editable sin reprogramar | ✅ como archivo de configuración | Árbol fijo en el código |
| M2 ver candidatos antes de crear cuenta (P-07) | ✅ | Pedir la cuenta al inicio |
| M3 candidatos, ficha y elección | ✅ | — (núcleo, D-05) |
| M3 rotación (P-08) | Orden simple por menos solicitudes recientes | — |
| M4 ciclo completo con plazos | ✅ | — (genera H-04 y H-06) |
| M5 evaluación bilateral | ✅ | Sin doble ciego: publicar al calificar |
| M6 perfil con 4 bloques | ✅ | Sin fotos de portafolio (solo texto) |
| M7 administración | ✅ | Métricas por consulta directa a la base de datos en lugar de exportación |
| M8 notificaciones por correo | ✅ | Sin recordatorios automáticos: el administrador avisa a mano |
| M8 notificaciones push para el prestador (D-33) | ✅ | **Primer recorte:** solo correo |
| M9 PWA instalable (D-33) | ✅ | — (bajo costo) |
| Publicación en Google Play (TWA) | ❌ después de la puerta (D-33) | — |
| Fotos del problema en la solicitud | ❌ después | — |
| Página pública del prestador | ❌ (D-04) | — |
| Pagos, chat, app nativa, IA | ❌ (PS-010 §6.2) | — |

## 5. Propuestas implementadas

El MVP base implementa propuestas que se aprobaron en D-28:

| ID | Propuesta | Cómo queda |
|---|---|---|
| P-04 | Visita de diagnóstico | **Tipo de acuerdo** (precio o diagnóstico), sin flujo aparte |
| P-05 | Evaluación bilateral de doble ciego | Ninguna evaluación se ve hasta que ambos califican o pasan 7 días |
| P-06 | Confirmación con plazo | 7 días; si no, "cerrada sin confirmar" |
| P-07 | Ver candidatos antes de registrarse | La cuenta se pide al enviar la solicitud |
| P-08 | Reglas explicables | Rotación simple; la cuota de exposición se revisa con datos |

## 6. Preguntas pendientes

- PENDIENTE (PS-021): reglas de cancelación e inasistencia más allá de registrarlas (§6.4 del prompt maestro). En el MVP base solo se registran, sin penalizaciones.
- PENDIENTE (PS-050): acceso del cliente con contraseña o por enlace al correo (M2).
