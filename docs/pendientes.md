# Pendientes y preguntas abiertas

Actualizado: 2026-11-28. Plan vigente en [PS-000 §4](PS-000-indice-y-convenciones.md) (D-27, D-31): construcción desde el 2026-12-07 hasta el 2027-03-14; periodo de prueba del 2027-03-15 al 2027-05-09.

## Siguiente sesión (propuesta): arranque de la fase B, a partir del 2026-12-07
1. **Base técnica (PS-050 ADR-03, 05 y 10):** crear la solución en `src/ProServi.Web` y `tests/ProServi.Tests` con .NET 10, Razor Pages, Identity y PostgreSQL local; primera migración; CI en GitHub Actions.
2. **Modelo de datos** inicial a partir de PS-020 §3, desde cero (D-21).
3. Primer despliegue a Azure, cuando la base local funcione. La cuenta se crea en ese momento (ver acciones del fundador).

## Antes o en paralelo (fase A residual y fase B)
- **PS-021 y PS-022, lo mínimo:** reglas que falten para construir y requisitos básicos de seguridad y privacidad (qué se cifra, cuánto tiempo se guarda, quién accede).
- Aviso de privacidad y términos mínimos, listos antes del 2027-03-15 (E-05, PS-060).
- Árbol de preguntas del formulario guiado con el asesor experto (D-17, R-09).
- PS-040 UX/UI, lo mínimo para el celular.
- PS-011 Plan de validación con el MVP, antes del 2027-03-15. Incluye los insumos del kit (PS-010 §8, D-23).

## Acciones del fundador
- [x] Instalar el SDK de .NET 10: 10.0.404, fijado en `global.json` (2026-11-28).
- [ ] Crear la base local: ejecutar el script de `psql` que crea `proservi` y `proservi_app` y cambia la contraseña de `postgres` (R-15). PostgreSQL 17 escucha en el puerto 5432 y su servicio arranca en modo manual.
- [ ] Crear la cuenta de Azure **justo antes del primer despliegue** (aprox. 2.ª–3.ª semana de diciembre), no antes: el crédito de 30 días y los servicios gratis de 12 meses cuentan desde el registro. Antes de registrarse, revisar en la página de servicios gratuitos si App Service y PostgreSQL Flexible B1ms están incluidos. Al crearla, configurar una alerta de presupuesto en *Cost Management* (p. ej., $500 MXN) y confirmar precios con la calculadora (ADR-09).
- [ ] Registrar el dominio **proservi.mx**, ya elegido (D-30). Antes, confirmar que esté disponible y cuánto cuesta.
- [ ] Cambiar la contraseña de PostgreSQL (R-15).
- [x] Subir la etiqueta del prototipo `prototipo-2026-03` a GitHub (D-32), hecho el 2026-11-28.
- [ ] Borrar los *user-secrets* del prototipo, que guardan la cadena de conexión y la clave JWT antiguas: carpeta `%APPDATA%\Microsoft\UserSecrets\eb7e22f6-0b32-4a8d-89bc-1cc2e39cf032` (D-32).
- [ ] Borrar `C:\dev\ProServi-respaldo-historial-2026-10-09.bundle` (contiene la contraseña antigua) cuando confirmes que GitHub tiene todo.
- [ ] Reclutar 2 plomeros y 1 electricista antes del 2027-03-15 (R-02, D-31).
- [ ] Agendar la sesión con el asesor experto para el árbol de preguntas (D-17).
- [ ] Reservar presupuesto para la asesoría legal (E-05, R-11).

## Preguntas abiertas
- Las de §6.4 del prompt maestro (cancelaciones, inasistencias, cambios de alcance, multiespecialidad): las que bloqueen el MVP base se resuelven en PS-021; el resto, con el periodo de prueba.
- Los 2 o 3 sectores de Culiacán para la difusión (pendiente de D-16).
- El *Prompt maestro de contexto v1.0* no está en el repositorio.

## Resueltas (antes listadas aquí)
- ~~PS-050 stack y arquitectura~~ → aprobado 1.0 (D-30): Azure
- ~~Calendario de las fases B a D~~ → D-31
- ~~PS-020 especificación funcional del MVP base~~ → aprobado 1.0 (D-28, D-29)
- ~~Orden de trabajo: piloto manual o MVP primero~~ → D-27
- ~~Pasar PS-010 a 1.0~~ → aprobado el 2026-11-28; 1.1 por D-27
- ~~Análisis de conciliación del kit inicial~~ → D-23
- ~~Zona piloto y categorías~~ → D-03, D-16
- ~~Modelo de ingresos~~ → D-18 durante la prueba; el definitivo se decide en PS-031
- ~~Equipo y presupuesto~~ → D-14
- ~~Web, app o WhatsApp primero~~ → web adaptable a celular (PS-010 §6.2)
