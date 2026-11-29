# PS-001 — Registro de decisiones

| Campo | Valor |
|---|---|
| Estado | Aprobado 1.5 (D-22 a D-33) |
| Fecha | 2026-11-28 |
| Responsable | Moisés Barraza (fundador) |
| Depende de | — |

**Propósito:** ser el único lugar donde viven las decisiones de ProServi. Cada una tiene un ID estable (`D-NN`), su contexto, las alternativas consideradas y su historial. Los demás documentos solo las citan.

**Reglas:**
- Una decisión no se borra. Si cambia, se marca como *Reemplazada por D-NN* y se crea una nueva.
- Las propuestas (`P-NN`) no son decisiones mientras no aparezcan aquí como *Aprobada*.

---

## 1. Resumen

| ID | Decisión | Fecha | Estado |
|---|---|---|---|
| D-01 | ProServi es independiente de FEM y de otros proyectos | Prompt maestro v1.0 | Vigente |
| D-02 | Eslogan: "ProServi, tu contacto profesional a un click de distancia" | Prompt maestro v1.0 | Vigente |
| D-03 | Mercado inicial: Culiacán, Sinaloa | Prompt maestro v1.0 | Vigente |
| D-04 | El usuario empieza por su problema, con opción "No sé" | Prompt maestro v1.0 | Vigente |
| D-05 | ProServi recomienda; el cliente decide | Prompt maestro v1.0 | Vigente |
| D-06 | Portafolio declarado ≠ historial verificado | Prompt maestro v1.0 | Vigente |
| D-07 | Identidad, credenciales, experiencia y reputación son conceptos separados | Prompt maestro v1.0 | Vigente |
| D-08 | Usuario inicial: problemas no urgentes | Prompt maestro v1.0 | Vigente |
| D-09 | No se prometen garantías inexistentes | Prompt maestro v1.0 | Vigente |
| D-10 | La publicidad compra exposición, nunca reputación | Prompt maestro v1.0 | Vigente |
| D-11 | Pilares de marca: cercanía, confianza, seguridad | Prompt maestro v1.0 | Vigente |
| D-12 | Dirección visual: base gris; azul y verde para acciones | Prompt maestro v1.0 | Vigente (preliminar) |
| D-13 | Evaluación bilateral cliente ↔ prestador | Prompt maestro v1.0 | Vigente |
| D-14 | Recursos del proyecto: fundador único, 10–20 h/semana, $500–2,000 MXN/mes | 2026-10-09 | Vigente |
| D-15 | Validar con piloto manual antes de construir; horizonte de unas 13 semanas | 2026-10-09 | Reemplazada por D-27 |
| D-16 | Especialidades: plomería, electricidad residencial y aire acondicionado; servicio en toda la ciudad | 2026-10-09 | Vigente |
| D-17 | Papel del familiar experto: asesor y prestador con reglas | 2026-10-09 | Vigente |
| D-18 | Sin comisión durante el piloto; se mide la disposición a pagar | 2026-10-09 | Vigente |
| D-19 | Verificación mínima del prestador: "identidad comprobada" | 2026-10-09 | Vigente |
| D-20 | Documentación en Markdown en `docs/` con convención `PS-NNN` | 2026-10-09 | Vigente |
| D-21 | El código existente es un prototipo congelado | 2026-10-09 | Vigente; el código salió del árbol por D-32 |
| D-22 | PS-001 sigue siendo el registro único; `decisiones.md` solo enlaza | 2026-11-28 | Vigente |
| D-23 | Se archiva el kit inicial (01–05) y `CLAUDE.md` pasa a ser la puerta de entrada | 2026-11-28 | Vigente |
| D-24 | Regla con pocos candidatos (aprueba P-12) | 2026-11-28 | Vigente |
| D-25 | Criterios de éxito del piloto y puerta de la semana 13 | 2026-11-28 | Vigente |
| D-26 | Recalibración del calendario: semana 1 = 2026-11-30 | 2026-11-28 | Reemplazada por D-27 |
| D-27 | Construir primero un MVP base y validar sobre él (reemplaza D-15 y D-26) | 2026-11-28 | Vigente |
| D-28 | Se aprueban P-04 a P-08 para el MVP base | 2026-11-28 | Vigente |
| D-29 | Alcance y reglas del MVP base (PS-020 1.0) | 2026-11-28 | Vigente |
| D-30 | Stack y arquitectura del MVP base (PS-050 1.0; aprueba P-09 y P-11) | 2026-11-28 | Vigente |
| D-31 | Calendario: construcción desde el 2026-12-07; periodo de prueba objetivo desde el 2027-03-15 | 2026-11-28 | Vigente |
| D-32 | Se elimina el prototipo del árbol de trabajo; queda en la etiqueta `prototipo-2026-03` | 2026-11-28 | Vigente |
| D-33 | El MVP base es una PWA instalable en el teléfono; app nativa solo después de la puerta | 2026-11-28 | Vigente |

---

## 2. Decisiones del prompt maestro (D-01 a D-13)

Se tomaron en el *Prompt maestro de contexto v1.0* y se migraron desde el análisis de continuidad (`docs/fuentes/`).

| ID | Implicación |
|---|---|
| D-01 | Ninguna arquitectura, modelo o convención se hereda sin evaluarla explícitamente. |
| D-02 | Cambiarlo requiere una propuesta fundamentada. |
| D-03 | La investigación y el reclutamiento se concentran ahí. Que sea el mejor mercado sigue siendo hipótesis (H-07). |
| D-04 | El formulario guiado es el núcleo del MVP, no un extra. |
| D-05 | No hay asignación automática. Se necesita oferta suficiente para dar opciones (R-02). |
| D-06 | Dos modelos de datos y dos presentaciones visuales distintas. |
| D-07 | No existe un sello único de "verificado". |
| D-08 | Se excluyen las emergencias, lo que simplifica los tiempos de respuesta. |
| D-09 | Afecta marketing, términos y UX desde el primer día. |
| D-10 | Los patrocinios van etiquetados y separados del orden orgánico. |
| D-11 | Guían el tono y el diseño. Falta separarlos de los valores (H-09; inconsistencia 2 del análisis). |
| D-12 | Preliminar; todavía no hay sistema de diseño. |
| D-13 | Requiere reglas contra represalias (P-05, R-08). |

---

## 3. Decisiones de la sección 8 del análisis (D-14 a D-20)

### D-14 — Recursos del proyecto

- **Fecha:** 2026-10-09
- **Decisión:**
  - Fundador único, sin equipo por ahora.
  - De 10 a 20 horas por semana, sostenidas.
  - Presupuesto de $500 a $2,000 MXN al mes.
  - Experiencia técnica: C#/.NET y SQL/PostgreSQL. Sin experiencia en Angular/TypeScript ni en despliegue.
- **Implicaciones:**
  - Cada plan se dimensiona para una persona de medio tiempo.
  - R-13 (dependencia de una persona) sube a probabilidad alta.
  - La asesoría legal (E-05) probablemente requiera juntar presupuesto de 1 o 2 meses.
  - Para el MVP, el frontend y el despliegue son las áreas de mayor costo de aprendizaje (ver P-11).

### D-15 — Validar antes de construir (aprueba P-01)

> **Reemplazada por D-27** (2026-11-28).

- **Fecha:** 2026-10-09
- **Decisión:**
  - Piloto manual de intermediación (WhatsApp Business, formularios en línea, hoja de cálculo), con la planeación del producto **en paralelo, alimentada por casos reales**.
  - Horizonte de unas 13 semanas (hasta enero de 2027, aproximadamente).
  - **Sin código de producción antes de la semana 13.**
- **Alternativas descartadas:**
  - Planear primero 4–6 semanas y luego hacer el piloto: el piloto queda más corto y los escenarios se planean imaginados en vez de observados.
  - Programar el MVP directamente: más lento y más caro si las hipótesis fallan (R-04).
- **Nota (2026-11-28):** las fechas se recalibraron en D-26; la decisión y la duración no cambian.
- **Implicaciones:** el plan semanal está en PS-000 §4. Las preguntas abiertas de §6.4 (cotización, cancelaciones, inasistencias…) se responden con evidencia del piloto.

### D-16 — Especialidades y zona iniciales (resuelve E11; ajusta P-02)

- **Fecha:** 2026-10-09
- **Decisión:**
  - Tres especialidades:
    - **Plomería**
    - **Electricidad residencial**
    - **Aire acondicionado** con alcance completo: instalación, mantenimiento, limpieza y reparaciones
  - **Servicio en toda la ciudad de Culiacán**, porque todos los prestadores tienen cómo moverse. La **difusión** se concentra en 2 o 3 sectores para controlar la demanda y poder medir por zona.
- **Situación de la oferta al decidir** (sin contar al familiar experto, D-17):

  | Especialidad | Prestadores conocidos | Mínimo antes de abrir | Brecha |
  |---|---|---|---|
  | Aire acondicionado | 3 | 3 | — |
  | Electricidad residencial | 2 | 3 | Reclutar 1 |
  | Plomería | 1 | 3 | Reclutar 2 |

- **Alternativa descartada:**
  - Dos especialidades (la recomendación original para un fundador solo).
  - Aire acondicionado solo con mantenimiento. Se descartó porque ya hay oferta conocida y se espera demanda de instalación por el Buen Fin (H-10).
- **Implicaciones:**
  - El piloto cae en temporada baja de aire acondicionado (noviembre a enero), así que una demanda baja en esa especialidad no cuenta como señal negativa.
  - Plomería se abre en cuanto haya al menos 3 prestadores, aunque eso ocurra después que las otras dos.
  - La dirección exacta se comparte solo cuando el prestador acepta el trabajo (R-05).
- **PENDIENTE:** elegir los 2 o 3 sectores en los que se concentrará la difusión.

### D-17 — Papel del familiar experto

- **Fecha:** 2026-10-09
- **Contexto:** el padre del fundador es experto en las tres especialidades. Como prestador sin reglas, contaminaría la validación (H-03, H-04, H-08) y la confianza (D-05, D-09). Ver R-14.
- **Decisión:**
  - **Asesor experto:**
    - Diseña con el fundador el árbol de preguntas del formulario guiado (D-04, R-09).
    - Aporta cómo cotizan realmente los prestadores (E12, P-04).
    - Ayuda a evaluar a los prestadores reclutados.
  - **Prestador, con tres reglas:**
    1. La relación familiar **se informa** al cliente.
    2. **Nunca es el primer candidato por defecto.** Aparece como uno más.
    3. **Sus trabajos se miden aparte** en las métricas del piloto.
- **Alternativas descartadas:**
  - Solo asesor: hay menos oferta, sobre todo en plomería.
  - Prestador sin restricciones: compromete la validación y D-09.

### D-18 — Cobro durante el piloto (aprueba P-03; resuelve E8 para el piloto)

- **Fecha:** 2026-10-09
- **Decisión:**
  - **ProServi no cobra comisión durante el piloto.** El cliente paga directamente al prestador.
  - Al cierre de cada trabajo se pregunta a ambas partes **cuánto pagarían y con qué esquema**.
  - A mitad del piloto se prueba **al menos una oferta concreta** con prestadores.
- **Alternativas descartadas:**
  - Una comisión simbólica al prestador desde el inicio.
  - Una comisión a ambas partes (H-05).
  - En los dos casos, sin control del pago todo depende de la honestidad de las partes y se contamina el experimento.
- **Implicaciones:** el MVP posterior a la semana 13 no necesita pagos en plataforma mientras no exista evidencia que lo justifique.

### D-19 — Verificación mínima del prestador (resuelve E1 para el piloto)

- **Fecha:** 2026-10-09
- **Decisión:** antes de entrar al piloto, a **todo** prestador (incluido el familiar experto) se le pide:
  - **INE revisada** en persona o por videollamada, **sin guardar copia**. Solo se registra "identidad revisada el [fecha] por [quién]".
  - **Foto actual.**
  - **Teléfono confirmado.**
  - **Una referencia** de un cliente anterior.

  Se muestra como **"identidad comprobada"**, y nada más. Las certificaciones se muestran aparte y solo si el prestador las presenta (D-07).
- **Alternativas descartadas:**
  - Agregar la constancia de no antecedentes penales: añade fricción al reclutamiento. Puede reconsiderarse según R-06.
  - Una verificación ligera (solo teléfono y referencia): no permite decir "identidad comprobada".
- **Implicaciones:**
  - No guardar copias de identificaciones reduce el riesgo legal (R-11).
  - El aviso de privacidad (E-05) sigue siendo necesario para los demás datos.

### D-20 — Convención y ubicación de la documentación

- **Fecha:** 2026-10-09
- **Decisión:**
  - Markdown en `docs/` de este repositorio, con la convención `PS-NNN` descrita en PS-000.
  - La documentación de la visión anterior se archiva en `docs/archivo/2026-03-prototipo/` como histórico no vigente.
  - El análisis de continuidad se guarda en `docs/fuentes/`.
  - Se confirma el borrado de los 6 `.md` heredados de la raíz.

### D-21 — El código existente es un prototipo congelado (aprueba P-10)

> **Complementada por D-32** (2026-11-28): el código ya no está en el árbol de trabajo; se recupera con la etiqueta `prototipo-2026-03`.

- **Fecha:** 2026-10-09
- **Decisión:**
  - `backend/`, `frontend/` y `database/` se conservan como **prototipo congelado**: no se les agregan funciones.
  - El modelo de dominio del MVP se diseña desde cero a partir de PS-020 y PS-021, alrededor del flujo *solicitud (problema) → candidatos → elección → acuerdo/diagnóstico → finalización → confirmación → evaluación bilateral*.
- **Qué sí se permite:** mantener el prototipo compilando y aplicar correcciones de seguridad.
- **Qué se puede rescatar más adelante:** la configuración de .NET + PostgreSQL + JWT/BCrypt, si el stack se confirma en PS-050 (P-09, P-11).
- **Contexto:** ver la sección "Contexto de P-10".

### D-22 — Registro de decisiones tras el kit `proservi.zip` (complementa D-20)

- **Fecha:** 2026-11-28
- **Contexto:** se extrajo un kit inicial (`_archivo/proservi.zip`) con `CLAUDE.md`, `README.md` y `docs/01-vision.md` a `05-confianza.md`, `decisiones.md` y `pendientes.md`. Su `CLAUDE.md` pedía registrar las decisiones en `docs/decisiones.md`, lo que chocaba con D-20.
- **Decisión:**
  - Las decisiones se siguen registrando completas **solo en PS-001**.
  - `docs/decisiones.md` lleva una línea por decisión con enlace a su entrada en PS-001, sin repetir el contenido.
- **Alternativa descartada:** usar `decisiones.md` como registro principal, que duplicaría o fragmentaría el historial D-01 a D-21.
- ~~**PENDIENTE:** un análisis posterior para conciliar los documentos `01`–`05` del kit con la estructura `PS-NNN`.~~ Resuelto por D-23.

### D-23 — Archivo del kit inicial y `CLAUDE.md` como puerta de entrada (resuelve el pendiente de D-22)

- **Fecha:** 2026-11-28
- **Contexto:** el análisis de conciliación encontró que `01-vision.md` a `05-confianza.md` estaban casi vacíos, ya cubiertos por PS-010 y los registros vivos, y que contradecían tres decisiones vigentes:
  - "búsqueda por categoría" (contra D-04);
  - "pagos dentro de la plataforma" como siguiente paso (contra D-18 y PS-010 §6.2);
  - "mecanismo de garantía" (contra D-09).

  Además, `CLAUDE.md` describía una fase que ya no es la actual ("definición inicial").
- **Decisión:**
  - Los cinco documentos se mueven a `docs/archivo/2026-11-kit-inicial/` como **histórico no vigente**, igual que el prototipo (D-20).
  - Lo que aportaban de nuevo se traslada a su lugar:
    - preguntas de perfil del cliente (edad, tipo de hogar, uso de tecnología) y del prestador (cómo consigue clientes hoy y qué le duele de eso) → insumo de las guías de entrevista de PS-011;
    - fotos de antes y después como forma de registrar el portafolio → insumo de PS-011 (pendiente de PS-010 §8);
    - agenda y disponibilidad → candidata posterior al MVP (PS-010 §6.2);
    - insignias derivadas de datos separados (años de experiencia, trabajos confirmados), nunca un sello único (D-07) → insumo de PS-040.
  - `CLAUDE.md` se reescribe como puerta de entrada: estado real del proyecto, orden de lectura (PS-000 y la última bitácora) y reglas de trabajo (D-20, D-22).
  - `decisiones.md` y `pendientes.md` se conservan.
- **Alternativas descartadas:**
  - Convertirlos en resúmenes con enlaces a los PS: cinco archivos más que mantener sincronizados con 10–20 h por semana (D-14).
  - Dejarlos con un aviso de "no vigente": las contradicciones seguirían a la vista de cada sesión nueva.

### D-24 — Regla con pocos candidatos (aprueba P-12)

- **Fecha:** 2026-11-28
- **Decisión:**
  - Con **2** candidatos se presentan los 2, diciendo que son los disponibles.
  - Con **1** se presenta y se ofrece esperar hasta **48 h** a un segundo candidato.
  - Con **0** se informa con honestidad y se ofrece avisar cuando haya uno.
  - **Nunca** se rellena con prestadores no verificados ni de otra especialidad.
  - Durante el piloto se presentan **2–3 candidatos**, no 3–5, por la oferta disponible.
- **Motivo:** honestidad (D-09), oferta limitada (R-02) y problemas no urgentes (D-08), que permiten esperar 48 h.
- **Implicaciones:** resuelve la inconsistencia 5 del análisis. H-03 se reformula en PS-002 para lo que el piloto sí puede probar (ver D-25).

### D-25 — Criterios de éxito del piloto y puerta de la semana 13

- **Fecha:** 2026-11-28
- **Decisión:** se aprueban los umbrales de PS-010 §7.2 y la puerta de §7.3, con cuatro ajustes:
  1. **H-06 pasa a ser crítica** (≥ 70% de trabajos confirmados por el cliente en 7 días o menos). Con ella son 6 críticas y la regla "4 de 6, incluidas H-04 y H-07" queda consistente (antes la tabla tenía solo 5).
  2. **H-08 con cifras absolutas:** ≥ 30% de clientes declaran que volverían a usar ProServi **y** al menos **2 clientes** hacen una segunda solicitud real. Sustituye la redacción ambigua "de los cuales ≥ 10%".
  3. **H-02 se mide sobre personas que piden el enlace** del formulario por WhatsApp (≥ 60% lo envían completo), porque las herramientas de formulario gratuitas no registran inicios abandonados.
  4. **H-03 se reformula** como "presentar 2–3 candidatos lleva al cliente a elegir". La comparación contra una sola recomendación o una lista larga queda para el MVP.
- **Motivo:** con 20–40 contrataciones, los umbrales deben ser medibles a mano y no ambiguos. El historial verificado (H-06) es el diferenciador central.
- **Implicaciones:** PS-011 puede afinar los métodos de medición; cambiar un umbral o la regla de la puerta requiere una nueva decisión.

### D-26 — Recalibración del calendario del plan (ajusta fechas de D-15)

> **Reemplazada por D-27** (2026-11-28), el mismo día.

- **Fecha:** 2026-11-28
- **Contexto:** el plan de D-15 contaba desde el 2026-10-09; al 2026-11-28 el calendario marcaba la semana 8, pero el trabajo iba en la semana 1–2.
- **Decisión:** se conservan los bloques y la duración de D-15, con **semana 1 = lunes 2026-11-30**:

  | Semanas | Fechas | Actividad |
  |---|---|---|
  | 1–2 | 2026-11-30 a 2026-12-13 | PS-010 1.0 y PS-011 (plan de validación) |
  | 2–4 | 2026-12-07 a 2026-12-27 | Aviso de privacidad y términos; entrevistas; reclutamiento |
  | 5–12 | 2026-12-28 a 2027-02-21 | Piloto manual |
  | 13 | 2027-02-22 a 2027-02-28 | Puerta: seguir, ajustar o pivotar |

  Las horas disponibles siguen siendo las de D-14 (10–20 h por semana).
- **Implicaciones:**
  - **H-10 (Buen Fin) queda sin evidencia, fuera de ventana:** el Buen Fin 2026 ocurrió antes del piloto.
  - El piloto sigue en temporada baja de aire acondicionado (diciembre a febrero); la nota de D-16 sigue vigente.
  - **PENDIENTE:** las semanas 4 y 5 coinciden con Navidad y Año Nuevo. Valorar en PS-011 si las entrevistas se adelantan y si el piloto arranca de forma suave en la semana 6 (2027-01-04).

### D-27 — Construir primero un MVP base y validar sobre él (reemplaza D-15 y D-26)

- **Fecha:** 2026-11-28
- **Contexto:** con el calendario de D-26, las entrevistas, el reclutamiento y el arranque del piloto caían en diciembre y en Navidad y Año Nuevo, cuando es más difícil conseguir gente.
- **Decisión:**
  - Primero se construye un **MVP base, funcional pero no perfecto**, con el alcance de PS-010 §6.2, que se puede recortar en PS-020.
  - Sobre ese MVP se hace el **periodo de prueba con usuarios reales**, que sustituye al piloto manual. Se aplican el mismo flujo (PS-010 §5), los mismos criterios y la misma puerta de seguir, ajustar o pivotar (D-25).
  - Se eliminan la regla "sin código de producción antes de la semana 13" y el calendario de D-26.
- **Lo que no cambia:**
  - las decisiones de producto: D-01 a D-13, D-16, D-17, D-19 y D-24;
  - sin comisión durante el periodo de prueba (D-18);
  - el prototipo existente sigue congelado y el MVP se diseña desde cero (D-21);
  - recursos de D-14 (10–20 h por semana).
- **Alternativas descartadas:**
  - Validar con piloto manual antes de construir (D-15): las fechas complican conseguir participantes.
  - Herramienta pequeña para operar el piloto, con la comunicación por WhatsApp: el fundador prefiere una estructura de producto completa sobre la cual probar.
- **Implicaciones:**
  - **R-04 vuelve a probabilidad alta** (PS-003). Se mitiga manteniendo el MVP acotado a PS-010 §6.2 y sin añadir funciones antes de la puerta.
  - Las decisiones de **stack y arquitectura** (P-09, P-11) pasan a ser lo siguiente, en PS-050, junto con la especificación ligera del MVP (PS-020).
  - El aviso de privacidad y los términos mínimos (E-05) deben estar listos **antes** de que el MVP reciba datos reales.
  - El reclutamiento de prestadores (R-02) sigue siendo necesario antes del periodo de prueba y puede hacerse en paralelo a la construcción.
  - Con software propio, H-02 puede volver a medirse como formularios iniciados frente a completados. Se precisa en PS-011.
- **PENDIENTE:** el calendario estimado de construcción y la fecha del periodo de prueba se definen cuando estén el alcance (PS-020) y el stack (PS-050).

### D-28 — Se aprueban P-04 a P-08 para el MVP base

- **Fecha:** 2026-11-28
- **Contexto:** el MVP base (PS-020) implementa en software estas propuestas, así que construirlas equivale a aprobarlas.
- **Decisión:**
  - **P-04:** la visita de diagnóstico es un **tipo de acuerdo** (precio acordado o visita de diagnóstico), sin flujo aparte.
  - **P-05:** evaluación bilateral de **doble ciego**. Ninguna evaluación se ve hasta que ambos califican o pasan 7 días.
  - **P-06:** el cliente confirma en **7 días**; si no, la solicitud queda "cerrada sin confirmar", visible pero sin sumar al historial verificado.
  - **P-07:** el cliente llena el formulario y ve cuántos candidatos hay **antes** de crear cuenta; la cuenta se pide al enviar la solicitud.
  - **P-08:** el orden de los candidatos sigue una **rotación simple** (primero el que tiene menos solicitudes recibidas recientemente). El familiar experto nunca va primero por defecto (D-17). La cuota de exposición para prestadores nuevos se revisa con datos del periodo de prueba.
- **Motivo:** P-06 sostiene la métrica crítica H-06 (D-25), P-05 protege contra represalias (R-08) y el resto mantiene el flujo de PS-010 §5 con el menor costo de construcción.

### D-29 — Alcance y reglas del MVP base (PS-020 1.0)

- **Fecha:** 2026-11-28
- **Decisión:**
  - Se aprueba el **recorte de PS-020 §4** para la primera versión, incluidas las alternativas de recorte si el calendario lo exige.
  - **Plazo de respuesta del prestador:** 24 h. Si rechaza o no responde, el cliente vuelve a ver sus candidatos.
  - **Evaluación del prestador sobre el cliente:** la ven el administrador y los prestadores que reciben una solicitud de ese cliente. No es pública.
  - **Alta de prestadores:** solo por invitación del administrador, porque la verificación de D-19 es en persona o por videollamada.
  - **Solicitudes abiertas:** el cliente puede tener **una por especialidad** a la vez.
  - Además, como quedó en PS-020: árbol de preguntas como configuración editable, perfil del prestador visible solo dentro de la presentación de candidatos y notificaciones solo por correo, con el contacto directo por WhatsApp mediante enlace `wa.me`.
- **Implicaciones:** PS-050 diseña el stack y el modelo de datos sobre esta especificación. Las reglas de cancelación e inasistencia se definen en PS-021; en el MVP base solo se registran.

### D-30 — Stack y arquitectura del MVP base (aprueba P-09 y P-11)

- **Fecha:** 2026-11-28
- **Decisión:** se aprueban los ADR-01 a ADR-10 de [PS-050](PS-050-arquitectura-tecnica.md):
  - **ADR-01:** monolito modular, con una aplicación ASP.NET Core y una base PostgreSQL (P-09).
  - **ADR-02:** Razor Pages generadas en servidor, con htmx y Bootstrap, en lugar de Angular (P-11).
  - **ADR-03:** .NET 10 LTS.
  - **ADR-04:** EF Core + Npgsql, respuestas en `jsonb` con la versión del árbol y tabla de historial de estados.
  - **ADR-05:** ASP.NET Core Identity con cookies; correo y contraseña con confirmación.
  - **ADR-06:** servicio en segundo plano para los plazos.
  - **ADR-07:** correo transaccional (Brevo o Resend) con dominio propio.
  - **ADR-08:** fotos en almacenamiento de objetos; nunca identificaciones.
  - **ADR-09:** **Azure** (App Service B1, PostgreSQL Flexible B1ms y Blob Storage, región Mexico Central), unos $580–690 MXN al mes, por confirmar antes de contratar.
  - **ADR-10:** solución nueva en `src/` y `tests/`; CI y despliegue con GitHub Actions; el prototipo no se toca (D-21).
- **Alternativas descartadas:** las de cada ADR en PS-050. En hosting: Render o Railway (más barato, menos directo para .NET) y VPS (el fundador tendría que operar respaldos, parches y seguridad, D-14).
- ~~**PENDIENTE:** nombre de dominio.~~ Elegido **proservi.mx** (2026-11-28), sujeto a que esté disponible al registrarlo.

### D-31 — Calendario de construcción y periodo de prueba (resuelve el pendiente de D-27)

- **Fecha:** 2026-11-28
- **Decisión:**

  | Fase | Fechas | Notas |
  |---|---|---|
  | B. Construcción | 2026-12-07 a 2027-03-14 (14 semanas) | Extremo alto de la estimación de PS-050 §3 (11–14 semanas), por las fiestas de diciembre |
  | C. Periodo de prueba | 2027-03-15 a 2027-05-09 (8 semanas) | Duración provisional; se confirma en PS-011 |
  | D. Puerta | 2027-05-10 a 2027-05-16 | PS-010 §7.3 |

- **Condiciones para abrir la fase C el 2027-03-15:** aviso de privacidad y términos vigentes (E-05) y al menos 3 prestadores verificados por especialidad abierta (D-16, D-19).
- **Si la construcción se atrasa:** primero se aplican los recortes de PS-020 §4; solo después se mueve la fecha, y el cambio se registra aquí.
- **Implicaciones:** el periodo de prueba cae al inicio de la temporada de calor en Culiacán, así que se espera más demanda de aire acondicionado que en el calendario anterior.

### D-32 — Se elimina el prototipo del árbol de trabajo (complementa D-21)

- **Fecha:** 2026-11-28
- **Contexto:** con D-30 el MVP se construye desde cero en `src/` y `tests/`, con Razor Pages en lugar de Angular. El prototipo (`backend/`, `frontend/`, `database/`) no se iba a reutilizar. Mantenerlo dejaba dos soluciones en el repositorio, una de ellas en .NET 9 (sin soporte) y con dependencias de Angular sin mantener.
- **Decisión:**
  - Se crea la etiqueta anotada **`prototipo-2026-03`** sobre el último commit que contiene el prototipo.
  - Se eliminan `backend/`, `frontend/` y `database/` del árbol de trabajo y del disco. Lo que no estaba en Git eran solo salidas de compilación (`bin/`, `obj/`, `.angular/`, `node_modules/`).
  - **No se reescribe el historial:** el código sigue en Git y se recupera con `git checkout prototipo-2026-03`.
- **Alternativas descartadas:**
  - Dejarlo en su lugar: dos soluciones y riesgo de confusión.
  - Moverlo a `_archivo/`: seguiría en el árbol y podría colarse en el CI.
- **Implicaciones:**
  - La etiqueta se sube a GitHub con `git push origin prototipo-2026-03`, además del push normal.
  - Siguen pendientes, aparte de esta decisión: cambiar la contraseña de PostgreSQL (R-15), borrar los *user-secrets* del prototipo y borrar el respaldo `.bundle` con el historial original.

### D-33 — El MVP base es una PWA instalable (ajusta PS-010 §6.2, PS-020 y PS-050)

- **Fecha:** 2026-11-28
- **Contexto:** el fundador planteó ofrecer ProServi como app de teléfono, para que el usuario la descargue y tenga todo desde el celular.
- **Decisión:**
  - La aplicación web del MVP base (Razor Pages, D-30) se construye como **PWA**: se instala desde el navegador en la pantalla de inicio, con ícono propio y en pantalla completa.
  - **Notificaciones push web** para el prestador (nueva solicitud, plazo de 24 h por vencer), además del correo. Son el **primer recorte** si el calendario aprieta (PS-020 §4).
  - **Ruta a tienda:** si la puerta (D-25) aprueba seguir, la misma PWA se publica en **Google Play** como TWA (*Trusted Web Activity*), con un pago único de ~$25 USD, sin reescribir. En iPhone se instala desde el navegador.
  - **App nativa** (por ejemplo, .NET MAUI): solo después de la puerta y si los datos la justifican. El monolito puede exponer una API para ella sin desechar lo construido.
- **Motivo:**
  - Para el **cliente**, con un problema ocasional y no urgente, abrir un enlace de WhatsApp tiene menos fricción que descargar una app (P-07).
  - Para el **prestador**, usuario frecuente que debe responder en 24 h (H-04), la app instalada con notificaciones sí aporta.
  - Cuesta ~15–20 h más, frente a 80–150 h de una app nativa con su API.
- **Alternativas descartadas:**
  - App nativa con .NET MAUI desde el inicio: duplica el trabajo, iOS requiere una Mac y $99 USD al año, y cada actualización pasa por revisión de la tienda. No cabe en D-31.
  - Flutter o React Native: lenguaje y ecosistema nuevos (D-14).
  - Publicar en la App Store envolviendo la web: Apple suele rechazar estas apps por funcionalidad mínima.
- **Implicaciones:** PS-010 §6.2, PS-020 (M8 y §4) y PS-050 (ADR-11 y estimación) se actualizan. La estimación sube a ~160–235 h: en el extremo alto excede las 14 semanas de D-31, y la regla de D-31 aplica (recortar antes de mover la fecha).

---

## 4. Propuestas

| ID | Propuesta | Estado |
|---|---|---|
| P-01 | Validar con intermediación manual antes de programar | **Aprobada** → D-15 |
| P-02 | Lanzar con 2 o 3 especialidades y una zona acotada | **Aprobada con ajuste** → D-16 (3 especialidades; servicio en toda la ciudad con difusión acotada) |
| P-03 | No cobrar comisión durante la validación; medir disposición a pagar | **Aprobada** → D-18 |
| P-04 | La "visita de diagnóstico" como paso formal del flujo | **Aprobada** → D-28 (como tipo de acuerdo) |
| P-05 | Evaluaciones bilaterales de doble ciego | **Aprobada** → D-28 |
| P-06 | Confirmación con plazo; estado "cerrado sin confirmar" | **Aprobada** → D-28 |
| P-07 | Describir el problema y ver candidatos antes de registrarse | **Aprobada** → D-28 |
| P-08 | Recomendación inicial por reglas explicables, con cuota de exposición para prestadores nuevos | **Aprobada** → D-28 (rotación simple; la cuota de exposición se revisa con datos) |
| P-09 | Evaluar un monolito modular como arquitectura inicial | **Aprobada** → D-30 (ADR-01) |
| P-10 | Tratar el código existente (`backend/`, `frontend/`, `database/`) como prototipo congelado: no se le agregan funciones y el modelo de dominio del MVP se rediseña desde PS-020/PS-021 | **Aprobada** → D-21 |
| P-11 | Para el MVP, evaluar .NET con páginas generadas en servidor (Razor Pages o Blazor) en lugar de Angular, por D-14 | **Aprobada** → D-30 (ADR-02: Razor Pages) |
| P-12 | Regla con pocos candidatos: si hay 2 se presentan los 2, diciendo que son los disponibles; si hay 1 se presenta y se ofrece esperar a un segundo candidato hasta 48 h; si hay 0 se informa con honestidad, se ofrece avisar cuando haya uno y nunca se rellena con prestadores no verificados ni de otra especialidad. Durante el piloto se presentan 2–3 candidatos, no 3–5, por la oferta disponible | **Aprobada** → D-24 |

### Contexto de P-10

La revisión del 2026-10-09 encontró que el prototipo:

- implementa búsqueda por catálogo (contra D-04),
- tiene un solo booleano `IsVerified` (contra D-07),
- registra reseñas solo de cliente a prestador (contra D-13),
- y ya incluye pagos, escrow y tarjetas guardadas (contra D-18).

Lo que sí funciona es solo el login y el registro. Se puede rescatar la configuración de .NET + PostgreSQL + JWT/BCrypt si el stack se confirma en PS-050.
