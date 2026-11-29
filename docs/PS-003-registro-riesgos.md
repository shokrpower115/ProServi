# PS-003 — Registro de riesgos

| Campo | Valor |
|---|---|
| Estado | Aprobado 1.1 (R-04 por D-27) |
| Fecha | 2026-11-28 |
| Responsable | Moisés Barraza (fundador) |
| Depende de | — |

**Propósito:** llevar el registro de los riesgos del proyecto, su probabilidad, su impacto, las medidas para controlarlos y su estado.

**Cómo leerlo:** las probabilidades son estimaciones preliminares sin evidencia local. La columna "Incertidumbre" indica qué tan confiable es la estimación. Este registro se revisa al cierre de cada etapa y cuando ocurre un incidente.

---

## 1. Resumen

| ID | Riesgo | Tipo | Prob. | Impacto | Incert. | Estado |
|---|---|---|---|---|---|---|
| R-01 | Clientes y prestadores contratan fuera de la plataforma después del primer contacto | Comercial | Alta | Crítico | Media | Abierto |
| R-02 | Oferta insuficiente por especialidad y zona al abrir | Comercial | Alta | Crítico | Media | Abierto, con brecha conocida |
| R-03 | Nadie paga la comisión, o el cobro expulsa a una de las partes | Comercial | Media-alta | Alto | Alta | Mitigado en el piloto (D-18) |
| R-04 | El fundador invierte meses en documentación y código antes de validar | Operativo | **Alta** (D-27) | Alto | Baja | Abierto: aceptado por D-27 |
| R-05 | Exposición de domicilios o datos personales del cliente | Seguridad / legal | Media | Crítico | Baja | Abierto |
| R-06 | Incidente de seguridad física en un servicio (cliente o prestador) | Reputación / seguridad | Baja-media | Crítico | Alta | Abierto |
| R-07 | Reseñas falsas o contrataciones simuladas | Reputación | Media (crece con el tamaño) | Alto | Media | Abierto |
| R-08 | Represalias o extorsión mediante evaluaciones | Reputación | Media | Medio | Media | Abierto |
| R-09 | El formulario guiado no clasifica bien o se abandona | Producto | Media | Alto | Media | Abierto |
| R-10 | El costo operativo de soporte y disputas supera el ingreso por contratación | Financiero | Media | Alto | Alta | Abierto |
| R-11 | Incumplimiento de obligaciones de datos personales, consumo o régimen fiscal de plataformas digitales | Legal | Media | Alto | Alta | Abierto |
| R-12 | Arquitectura sobredimensionada o elegida por moda | Técnico | Media | Medio | Baja | Abierto (ya ocurrió en el prototipo; congelado por D-21) |
| R-13 | Dependencia de una sola persona (el fundador) para operación y desarrollo | Operativo | **Alta** (confirmada por D-14) | Alto | Media | Abierto |
| R-14 | Conflicto de interés: un familiar del fundador es prestador del piloto | Reputación / validación | Media | Alto | Media | Mitigado (D-17) |
| R-15 | Credenciales expuestas en el historial de Git | Seguridad | Ocurrido | Medio | Baja | Historial limpio; **falta cambiar la contraseña** |

---

## 2. Medidas por riesgo

### R-01 — Desintermediación
- Dar valor continuo dentro de la plataforma: historial, acuerdos registrados y una reputación que solo crece dentro de ProServi.
- Medir la recontratación en el piloto (H-08).

### R-02 — Liquidez inicial
- Pocas categorías y difusión concentrada (D-16).
- Reclutar antes de abrir. **Brecha al 2026-10-09: 2 plomeros y 1 electricista.**
- Definir una regla honesta para cuando haya 0, 1 o 2 candidatos (inconsistencia 5 del análisis). **PENDIENTE** para PS-011.

### R-03 — Monetización
- No cobrar durante la validación (D-18).
- Probar la disposición a pagar (H-05).
- Considerar alternativas: suscripción del prestador o cuota por solicitud aceptada.

### R-04 — Construir demasiado pronto
- ~~Piloto manual primero y sin código de producción antes de la semana 13 (D-15).~~ Reemplazado por D-27: se construye primero un MVP base.
- Mantener el MVP acotado a PS-010 §6.2 y a lo que fije PS-020. Ninguna función nueva antes de la puerta (D-25).
- Fecha objetivo para el periodo de prueba: 2027-03-15 (D-31). Si la construcción se atrasa, primero se recorta (PS-020 §4) y solo después se mueve la fecha.
- Reclutar prestadores en paralelo a la construcción, para no terminar el MVP sin oferta (R-02).
- Documentación mínima suficiente por fase.

### R-05 — Exposición de datos del cliente
- La dirección exacta se revela solo después de la aceptación; antes, solo la zona aproximada.
- Aviso de privacidad antes de recolectar datos reales (E-05).
- En la hoja de cálculo del piloto, separar los datos de contacto de los datos del trabajo y limitar quién tiene acceso.

### R-06 — Seguridad física
- Verificación mínima de identidad (D-19).
- Registro de quién atiende cada trabajo.
- Canal de reporte.
- Revisar el contexto de seguridad local durante la investigación. Si aparecen señales, reconsiderar la constancia de no antecedentes penales (D-19, alternativa descartada).

### R-07 — Reseñas falsas
- Reseñas solo de trabajos registrados.
- Una cuenta por identidad.
- Revisión manual de patrones al inicio.

### R-08 — Represalias por evaluaciones
- Evaluación de doble ciego (P-05).
- Derecho de respuesta y moderación.

### R-09 — Formulario guiado
- Probar el árbol de preguntas en papel o en un formulario sencillo.
- Opción "No sé" con revisión humana.
- Diseñar el árbol con el asesor experto (D-17).

### R-10 — Costo operativo
- Registrar en el piloto el tiempo dedicado a cada contratación.

### R-11 — Legal
- Revisión con un abogado en México antes del MVP de producción. Como mínimo deben revisarse tres áreas:
  - Protección de datos personales en posesión de particulares. La ley federal se reemplazó en 2025 y cambió la autoridad de supervisión, así que hay que confirmar las obligaciones vigentes.
  - Protección al consumidor en la intermediación de servicios.
  - Régimen fiscal de plataformas digitales, si ProServi cobra o recibe pagos.
- No guardar copias de identificaciones en el piloto (D-19).
- *Esta nota no es asesoría jurídica.*

### R-12 — Arquitectura sobredimensionada
- Decisiones en formato ADR basadas en requisitos y recursos reales (PS-050).
- Antecedente: el prototipo usaba 4 proyectos .NET para un solo login. Quedó congelado (D-21) y se eliminó del árbol (D-32). El MVP usa un monolito modular (D-30).

### R-13 — Dependencia de una persona
- Dimensionar el piloto para 10–20 h/semana. Orientativo: 3–8 contrataciones intermediadas por semana como máximo.
- Automatizar solo lo que el piloto demuestre necesario.
- El asesor experto (D-17) reduce la dependencia en el conocimiento técnico de los oficios.

### R-14 — Conflicto de interés del familiar experto
- La relación se informa al cliente.
- Nunca es el primer candidato por defecto.
- Sus trabajos se miden aparte (D-17).

### R-15 — Credenciales en el historial de Git
- **Qué ocurrió:** la contraseña de PostgreSQL y una clave JWT quedaron en `appsettings.json` en el primer commit de código. Ese commit se publicó en el repositorio privado anterior (`MilyDab`).
- **Hecho:**
  - Los secretos se movieron a `dotnet user-secrets` y se generó una clave JWT nueva (commit `2889772`).
  - El 2026-10-09 se eliminó el repositorio anterior.
  - Antes del primer push al repositorio nuevo (`ProServi`, privado), se reescribió el historial para quitar ambos secretos.
  - Queda un respaldo local del historial original, que contiene la contraseña: `C:\dev\ProServi-respaldo-historial-2026-10-09.bundle`. Se borra cuando se confirme que todo está bien.
- **Pendiente:** cambiar la contraseña de PostgreSQL, porque estuvo publicada, y actualizarla con `dotnet user-secrets`.
