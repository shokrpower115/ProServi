# PS-010 — Definición de producto

| Campo | Valor |
|---|---|
| Estado | Aprobado 1.2 (orden por D-27; PWA por D-33) |
| Fecha | 2026-11-28 |
| Responsable | Moisés Barraza (fundador) |
| Depende de | PS-001 (D-01 a D-27), PS-002 (H-01 a H-10) |

**Propósito:** definir qué es ProServi, para quién es, qué incluye el piloto manual y qué incluirá el MVP. También deja explícito lo que **no** se hace y cómo sabremos si el piloto funcionó.

**Cambio de orden (D-27):** primero se construye el MVP base (§6.2) y después se hace el **periodo de prueba con usuarios reales** sobre él, que sustituye al piloto manual. El flujo de §5 y los criterios de §7 siguen vigentes y se aplican a ese periodo de prueba. Donde el texto dice "piloto", léase "periodo de prueba con el MVP". La §6.1 queda como referencia, ya no vigente.

**Nota:** los umbrales y la puerta de la sección 7 están aprobados (D-25). PS-011 puede afinar los métodos de medición; cambiar un umbral requiere una nueva decisión.

---

## 1. Visión

Ayudar a cualquier hogar de Culiacán a resolver un problema de la casa con un prestador confiable, **aunque no tenga a quién pedirle una recomendación**.

**Eslogan (D-02):** "ProServi, tu contacto profesional a un click de distancia".

## 2. Problema

| Para… | El problema es… | Hoy lo resuelven con… |
|---|---|---|
| **Clientes** | No saben a quién llamar ni cómo distinguir a un prestador confiable. A menudo tampoco saben qué especialidad necesitan ("se me moja la pared") | Recomendaciones de conocidos, grupos de Facebook, directorios, anuncios en postes. HIPÓTESIS H-01 |
| **Prestadores** | Dependen del boca a boca. Su buen trabajo no queda registrado en ningún lado que un desconocido pueda consultar | Recomendaciones, redes sociales personales, tarjetas. HIPÓTESIS H-04 |

## 3. Segmentos iniciales

**Clientes**
- Hogares de Culiacán (D-03) con un problema **no urgente** (D-08) de plomería, electricidad residencial o aire acondicionado (D-16).
- Prioridad: personas **sin una recomendación personal a mano**, como recién llegados a la ciudad, quienes rentan o quienes ya tuvieron una mala experiencia. Este último subsegmento es HIPÓTESIS y se afinará con las entrevistas.

**Prestadores**
- Técnicos independientes o micronegocios de esas tres especialidades, con transporte propio y dispuestos a pasar la verificación de identidad (D-19).

**Fuera del segmento inicial:** emergencias, empresas y condominios ("ProServi Empresas"), obras mayores o remodelaciones completas.

## 4. Propuesta de valor y diferenciadores

| Diferenciador | Cómo se ve en el producto | Decisión |
|---|---|---|
| **Entrada por problema** | El cliente describe lo que le pasa, guiado por preguntas y con opción "No sé". ProServi identifica la especialidad | D-04 |
| **Pocas opciones relevantes** | Se presentan pocos candidatos pertinentes y el cliente elige. No hay asignación automática ni listas de cientos de perfiles | D-05, H-03 |
| **Confianza separada y honesta** | Cada candidato muestra por separado: identidad comprobada, credenciales presentadas, experiencia declarada (portafolio) e historial verificado en ProServi. Si algo no se comprobó, se ve | D-06, D-07, D-19 |
| **Reputación ganada** | El historial verificado solo crece con trabajos registrados y confirmados. Las evaluaciones son bilaterales | D-13, H-06 |
| **Sin promesas falsas** | No se prometen garantías. La publicidad nunca compra reputación | D-09, D-10 |

## 5. Flujo principal

El mismo flujo aplica al piloto (manual) y al MVP (en software). Cada paso dice qué hipótesis o propuesta pone a prueba.

| # | Paso | En el piloto manual | Prueba |
|---|---|---|---|
| 1 | **El cliente describe su problema** | Formulario en línea con preguntas guiadas y opción "No sé", enlazado desde WhatsApp Business. Solo se pide **zona aproximada**, nunca la dirección exacta | H-02, R-09 |
| 2 | **ProServi identifica la especialidad** | El fundador revisa y clasifica; los casos "No sé" se resuelven con el asesor experto si hace falta (D-17) | H-02 |
| 3 | **ProServi presenta candidatos** | Mensaje de WhatsApp con 2–3 fichas de candidatos (formato en §5.1). Si hay menos de 3, se dice con honestidad (D-24) | H-03, D-05 |
| 4 | **El cliente elige** | El cliente responde con su elección. Se registra qué factores mencionó | H-03, E2 |
| 5 | **El prestador acepta** | El fundador contacta al prestador. Si acepta, **hasta entonces** se le comparte la dirección exacta y el contacto (R-05) | H-04 |
| 6 | **Acuerdo o diagnóstico** | Las partes acuerdan precio y fecha, o una visita de diagnóstico. Se registra cuál de las dos ocurrió y el precio acordado | E12, P-04 |
| 7 | **Se realiza el trabajo** | Seguimiento por WhatsApp. Se registran cambios de alcance o de precio | E5 |
| 8 | **Finalización y confirmación** | El prestador reporta que terminó y el cliente confirma. Si el cliente no responde en 7 días, el trabajo queda como **"cerrado sin confirmar"**: visible, pero sin sumar al historial verificado | H-06, P-06 |
| 9 | **Evaluación bilateral** | Formulario corto para cada parte. Las evaluaciones se publican cuando ambos califican o cuando vence el plazo de 7 días (doble ciego) | D-13, P-05, R-08 |
| 10 | **Cierre** | Preguntas de disposición a pagar a ambas partes (D-18). Se anota el tiempo operativo dedicado a esa contratación (R-10) | H-05, R-10 |

Además, durante todo el piloto se registra:
- si el cliente vuelve a pedir otro servicio por ProServi o directamente al prestador (H-08, R-01);
- cualquier incidencia (cancelación, inasistencia, queja), que se documenta como **escenario** para PS-020/PS-021 (D-15).

### 5.1 Ficha de candidato

Así se aplican D-06 y D-07 en el piloto:

```
👤 Juan Pérez — Plomería
✅ Identidad comprobada (revisada el 12/11/2026)
📄 Credenciales presentadas: ninguna  ·  o: "Certificado X (presentado, no verificado con el emisor)"
🛠️ Experiencia declarada: 8 años · fotos de trabajos anteriores (declarado por el prestador)
⭐ Historial en ProServi: nuevo — 0 trabajos confirmados
```

Reglas de la ficha:
- **"Nuevo en ProServi"** se muestra con honestidad. No se rellena con reseñas externas.
- Si el candidato es el familiar experto, la ficha lo indica (D-17).
- El orden de los candidatos sigue reglas explicables (especialidad, disponibilidad, zona). El familiar experto **nunca** va primero por defecto (D-17, P-08).

## 6. Alcance

### 6.1 Piloto manual (no vigente: reemplazado por D-27)

> Se conserva como referencia. Sus exclusiones siguen aplicando al periodo de prueba, salvo "software propio", que D-27 elimina.

**Incluye:**
- El flujo completo de la §5 con herramientas existentes: WhatsApp Business, formulario en línea y hoja de cálculo.
- 3 especialidades: plomería, electricidad residencial y aire acondicionado completo (D-16). Plomería abre cuando haya al menos 3 prestadores.
- Servicio en toda la ciudad, con difusión concentrada en 2 o 3 sectores (D-16).
- Verificación de identidad básica de todos los prestadores (D-19).
- Árbol de preguntas del formulario guiado, diseñado con el asesor experto (D-17).
- Registro de cada contratación de punta a punta, con tiempo operativo (criterio de E-07).
- Aviso de privacidad y términos mínimos vigentes **antes** de recolectar datos reales (E-05).
- Volumen orientativo: 20–40 contrataciones, con capacidad máxima de 3–8 por semana (R-13).

**Excluido del piloto:**
- ❌ Cobro de comisión o cualquier pago a través de ProServi (D-18)
- ❌ Software propio: ni web ni app. Sin código de producción hasta la semana 13 (D-15, D-21)
- ❌ Emergencias o servicios urgentes (D-08)
- ❌ Garantías de cualquier tipo (D-09)
- ❌ Especialidades distintas de las tres de D-16
- ❌ Publicidad o patrocinios de prestadores (D-10)
- ❌ Asignación automática o algoritmos de recomendación (D-05, P-08)
- ❌ Guardar copias de identificaciones (D-19)
- ❌ Constancia de no antecedentes penales (D-19; se reconsidera según R-06)
- ❌ Clientes empresariales, condominios o "ProServi Empresas"

### 6.2 MVP base (se construye primero, D-27)

El MVP base se construye **antes** del periodo de prueba (D-27). Es funcional pero no perfecto. Su alcance definitivo se escribe en PS-020, que puede recortar esta lista. Se espera que incluya:

- Formulario guiado por problema, con "No sé" y revisión humana (D-04).
- Describir el problema y ver candidatos **antes** de crear cuenta; la cuenta se pide al enviar la solicitud (P-07).
- Presentación de candidatos con la ficha de §5.1 y reglas explicables (D-05, D-07, P-08).
- Registro de solicitudes, aceptación, acuerdo, finalización y confirmación con plazo (P-06).
- Evaluación bilateral de doble ciego (D-13, P-05).
- Perfil del prestador con identidad, credenciales, portafolio declarado e historial verificado por separado (D-06, D-07).
- Herramientas internas mínimas para que el fundador opere: verificar prestadores, revisar casos "No sé", atender incidencias.

**Excluido del MVP salvo que el piloto aporte evidencia en contra:**
- ❌ Pagos en plataforma, escrow o tarjetas guardadas (D-18)
- ❌ Garantías (D-09)
- ❌ Planes VIP, ProServi Empresas, publicidad o patrocinios
- ❌ Recomendación con IA o algoritmo avanzado (P-08)
- ❌ App móvil nativa. En su lugar, la web se construye como **PWA instalable** en el teléfono; Google Play (TWA) después de la puerta (D-33)
- ❌ Chat interno (la comunicación sigue por WhatsApp o teléfono)
- ❌ Emergencias (D-08)
- ❌ Ciudades distintas de Culiacán (D-03)

**Candidatas posteriores al MVP** (sin compromiso; se evalúan con evidencia del piloto):
- Agenda y disponibilidad del prestador (D-23).

La arquitectura y el stack del MVP se deciden en PS-050 (P-09, P-11). El prototipo existente no es la base del MVP (D-21).

## 7. Criterios de éxito del piloto

### 7.1 Reglas de medición

- Toda métrica se calcula **con y sin** los trabajos del familiar experto (D-17). La que cuenta para la puerta es **sin** ellos.
- Las métricas se evalúan **por especialidad** cuando aplica. Si el periodo de prueba cae en temporada baja de aire acondicionado (aprox. noviembre a febrero), una demanda baja en esa especialidad no cuenta como señal negativa (D-16, D-27).
- Unas decenas de contrataciones no prueban el modelo financiero: H-05 se evalúa como señal, no como prueba.

### 7.2 Umbrales propuestos

Umbrales aprobados en D-25. Hay **6 métricas críticas** para la puerta.

| Hipótesis | Métrica | Umbral propuesto | Crítica para la puerta |
|---|---|---|---|
| H-01 | % de clientes entrevistados que reportan dificultad real para encontrar un prestador confiable | ≥ 60% | Sí |
| H-02 | % de personas que piden el enlace del formulario y lo envían completo | ≥ 60% | Sí |
| H-02 | % de solicitudes clasificadas correctamente en la primera revisión | ≥ 80% | No |
| H-03 | % de solicitudes con candidatos en las que el cliente elige a uno | ≥ 60% | No |
| H-04 | % de prestadores invitados que aceptan entrar y pasan la verificación | ≥ 60% | Sí |
| H-04 | Mediana del tiempo de respuesta del prestador a una solicitud | ≤ 24 h | No |
| H-06 | % de trabajos terminados que el cliente confirma en 7 días o menos | ≥ 70% | Sí |
| H-07 | Contrataciones completadas en el piloto (sin el familiar experto) | ≥ 20 | Sí |
| H-07 | Prestadores activos por especialidad al abrir | ≥ 3 | No |
| H-08 | % de clientes que declaran que volverían a usar ProServi, **y** clientes con una segunda solicitud real | ≥ 30% **y** ≥ 2 clientes | Sí |
| H-05 | Prestadores que aceptan la oferta concreta de cobro o declaran un esquema aceptable | ≥ 30% | No (señal) |
| R-10 | Mediana del tiempo operativo del fundador por contratación | Registrar; meta orientativa ≤ 60 min | No |

### 7.3 Puerta al cierre del periodo de prueba (E-09)

Se aplica al terminar el periodo de prueba con el MVP base (D-27): semana del 2027-05-10 al 2027-05-16 (D-31). Las 6 críticas son H-01, H-02, H-04, H-06, H-07 y H-08 (D-25). La decisión se registra en PS-001 con su justificación.

| Resultado | Condición propuesta | Qué sigue |
|---|---|---|
| **Seguir** | Se cumplen al menos 4 de las 6 críticas, incluidas H-04 y H-07 | Especificar el MVP (E-10) |
| **Ajustar** | Se cumplen 2 o 3 críticas, o fallan H-04 o H-07 pero hay una causa identificable (zona, especialidad, difusión) | Corregir la causa y extender el piloto de 4 a 6 semanas antes de construir |
| **Pivotar** | Se refuta H-01, o se cumplen 1 o 0 críticas | Replantear la propuesta de valor con la evidencia obtenida |

## 8. Preguntas pendientes

- PENDIENTE (D-16): los 2 o 3 sectores de Culiacán en los que se concentra la difusión. Se resuelve en PS-011.
- PENDIENTE (D-31): el periodo de prueba es provisionalmente del 2027-03-15 al 2027-05-09 (8 semanas). La duración y el volumen esperado (antes, 20–40 contrataciones) se confirman en PS-011.
- PENDIENTE: cómo se registrará el portafolio declarado en el piloto (fotos por WhatsApp, carpeta compartida…). Opción a evaluar: fotos de antes y después de cada trabajo (D-23). Se define en PS-011.
- PENDIENTE (insumo de PS-011, D-23): agregar a las guías de entrevista el perfil del cliente (edad, tipo de hogar, uso de tecnología) y, para prestadores, cómo consiguen clientes hoy y qué les duele de eso.
- PENDIENTE (insumo de PS-040, D-23): insignias derivadas de datos separados (años de experiencia, trabajos confirmados), nunca como sello único (D-07).
- PENDIENTE: las preguntas abiertas de §6.4 del prompt maestro (cancelaciones, inasistencias, cambios de alcance, multiespecialidad). Se responden con escenarios del piloto.
