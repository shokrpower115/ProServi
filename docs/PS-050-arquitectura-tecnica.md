# PS-050 — Arquitectura técnica y stack del MVP base

| Campo | Valor |
|---|---|
| Estado | Aprobado 1.1 (D-30; ADR-11 por D-33) |
| Fecha | 2026-11-28 |
| Responsable | Moisés Barraza (fundador) |
| Depende de | PS-020 1.0, PS-001 (D-14, D-21, D-27 a D-29; P-09, P-11) |

**Propósito:** decidir con qué y cómo se construye y se despliega el MVP base de PS-020. Cada decisión técnica va como un ADR (registro de decisión de arquitectura): contexto, propuesta, alternativas y consecuencias. Los ADR-01 a ADR-10 están aprobados en D-30.

**Criterios para elegir, en orden de peso:**
1. Que lo pueda construir y operar **una persona** con 10–20 h por semana, que domina C#/.NET y SQL/PostgreSQL y no domina frontend ni despliegue (D-14).
2. Costo mensual dentro de **$500–2,000 MXN**, incluido todo.
3. Que funcione bien **en celular**, con redes móviles inestables.
4. Lo menos posible que operar a mano: respaldos, certificados, parches.

---

## 1. ADRs

### ADR-01 — Monolito modular (resuelve P-09)

- **Propuesta:** **una sola aplicación ASP.NET Core y una sola base de datos PostgreSQL**. Los módulos de PS-020 (Solicitudes, Candidatos, Prestadores, Evaluaciones, Administración, Notificaciones) son carpetas y espacios de nombres dentro del mismo proyecto. Cada módulo es dueño de sus tablas y expone servicios a los demás; no hay llamadas de red internas.
- **Alternativas descartadas:**
  - Capas separadas en varios proyectos, como el prototipo (Api, Application, Domain, Infrastructure): añade ceremonia sin beneficio para una persona (R-12).
  - API más frontend separado: dos aplicaciones que desplegar y mantener.
  - Microservicios: desproporcionado (R-12).
- **Consecuencias:** un solo despliegue y un solo proceso que vigilar. Si un módulo crece, se puede extraer después, porque las fronteras ya existen.

### ADR-02 — Interfaz con Razor Pages generadas en servidor (resuelve P-11)

- **Propuesta:** **Razor Pages** con HTML generado en el servidor, más **htmx** para las pocas partes interactivas (avanzar en el formulario guiado sin recargar, cambiar de estado una solicitud). Estilos con **Bootstrap** (viene en la plantilla), diseñado primero para celular.
- **Alternativas descartadas:**
  - **Angular** (el prototipo): implica aprender TypeScript, un framework SPA y una API aparte (D-14). Es el mayor costo de aprendizaje.
  - **Blazor Server:** mantiene una conexión abierta por usuario, que se cae con redes móviles inestables y consume memoria del servidor.
  - **Blazor WebAssembly:** descarga inicial pesada para celulares de gama baja y requiere una API aparte.
- **Consecuencias:** todo en C# y Razor, que es cercano a lo que ya dominas. Páginas ligeras que cargan rápido en celular. El prototipo en Angular queda definitivamente fuera (D-21).

### ADR-03 — .NET 10 (LTS)

- **Propuesta:** **.NET 10**, versión de soporte largo (hasta noviembre de 2028), con C# actual.
- **Motivo:** el prototipo usa .NET 9, versión de soporte corto que dejó de recibir parches en noviembre de 2026. Una plataforma sin parches de seguridad no debe recibir datos personales (R-05, R-11).
- **Consecuencias:** se actualiza a la siguiente LTS (.NET 12) dentro de su ventana, antes de noviembre de 2028.

### ADR-04 — Datos con PostgreSQL y EF Core

- **Propuesta:** PostgreSQL con **EF Core + Npgsql** y migraciones versionadas en el repositorio.
  - Las respuestas del formulario guiado se guardan como `jsonb`, junto con la **versión del árbol** con la que se respondieron.
  - Cada cambio de estado de una solicitud se guarda en una **tabla de historial** (quién, cuándo, de qué estado a cuál). De ahí salen las métricas de PS-010 §7.2.
  - Las reglas de transición (PS-020 §M4) viven en el código del dominio, con pruebas unitarias.
- **Alternativa descartada:** Dapper con SQL a mano. Es posible por tu dominio de SQL, pero con migraciones y relaciones EF Core ahorra tiempo. Se puede usar SQL directo para las consultas de métricas.

### ADR-05 — Cuentas con ASP.NET Core Identity

- **Propuesta:** **ASP.NET Core Identity con cookies**, roles Cliente, Prestador y Administrador, **correo y contraseña con confirmación por correo** y recuperación de contraseña. Resuelve el pendiente de PS-020 sobre el acceso del cliente.
- **Alternativas descartadas:**
  - JWT y BCrypt a mano (el prototipo): JWT sirve para una SPA; con páginas generadas en servidor las cookies de Identity son más simples y seguras.
  - Acceso solo por enlace al correo: menos fricción, pero requiere código propio. Puede añadirse después.
  - Acceso con código por SMS o WhatsApp: tiene costo por mensaje.
- **Consecuencias:** de D-21 se rescata la idea (.NET, PostgreSQL y contraseñas con hash), no el código.

### ADR-06 — Plazos automáticos con un servicio en segundo plano

- **Contexto:** PS-020 tiene plazos: 24 h de respuesta del prestador, 48 h de espera por un segundo candidato, 7 días para confirmar y 7 días para el doble ciego.
- **Propuesta:** un **BackgroundService** dentro de la misma aplicación revisa cada 10–15 minutos los plazos vencidos y aplica la transición. Es idempotente (aplicarlo dos veces no cambia nada) y deja registro en el historial.
- **Alternativa descartada:** Hangfire o Quartz. No hacen falta para unos pocos plazos.
- **Consecuencias:** el hosting debe mantener la aplicación **siempre encendida**, sin dormirla por inactividad (ver ADR-09).

### ADR-07 — Correo transaccional

- **Propuesta:** un proveedor con plan gratuito suficiente para el volumen del MVP base (decenas de correos al día), por ejemplo **Brevo** o **Resend**, detrás de una interfaz propia (`IEnviadorCorreo`) para poder cambiarlo.
- **Requisito:** un **dominio propio** con SPF, DKIM y DMARC configurados, para que los correos no lleguen a spam.

### ADR-08 — Fotos de portafolio

- **Propuesta:** guardar las fotos en un **almacenamiento de objetos** (Azure Blob Storage si se elige el ADR-09 A), con redimensionado al subirlas para que pesen poco en celular. La base de datos solo guarda la referencia.
- **Regla (D-19):** nunca se suben fotos de identificaciones. La foto actual del prestador sí se guarda.

### ADR-09 — Hosting

| Opción | Qué es | Costo mensual aprox. | Ventaja | Desventaja |
|---|---|---|---|---|
| **A. Azure** (recomendada) | App Service Linux B1 + PostgreSQL Flexible Server Burstable B1ms + Blob Storage, en la región Mexico Central | ~$30–35 USD (~$550–650 MXN) | El camino más directo para .NET: despliegue desde GitHub Actions o Visual Studio. Respaldos automáticos de la base de datos, HTTPS administrado, "Always On" para el ADR-06 | Es la opción más cara de las tres |
| B. Render o Railway | Servicio web con Docker + PostgreSQL administrado | ~$15–25 USD | Más barata, despliegue al hacer push | Requiere Dockerfile. Menos documentación específica de .NET |
| C. VPS (Hetzner, DigitalOcean) | Servidor Linux propio con Docker, Caddy y PostgreSQL | ~$5–10 USD | La más barata | **Tú operas todo:** respaldos, parches, seguridad. Es justo la experiencia que falta (D-14) y aumenta el riesgo con datos personales (R-05, R-11) |

- **Decisión (D-30):** **A (Azure)**, por el criterio 1 y el criterio 4. Cabe en la parte baja del presupuesto. **Los precios son aproximados: hay que confirmarlos con la calculadora de Azure antes de contratar.**
- **Entornos:** local (tu máquina, con PostgreSQL local o en Docker) y producción. No habrá entorno de pruebas aparte en la primera versión.

### ADR-10 — Repositorio, CI y despliegue

- **Propuesta:**
  - Una solución nueva en `src/ProServi.Web` y `tests/ProServi.Tests`, en este mismo repositorio. El prototipo se eliminó del árbol y queda en la etiqueta `prototipo-2026-03` (D-21, D-32).
  - **GitHub Actions:** compila y corre las pruebas en cada push; despliega a producción al hacer merge a `main`.
  - Secretos: `dotnet user-secrets` en local y la configuración de App Service en producción. Nunca en el repositorio (R-15).
  - Registro de errores con el logging de .NET, visible en Azure. Application Insights en su plan gratuito si hace falta.

### ADR-11 — PWA instalable y ruta a Google Play (D-33)

- **Decisión:** la aplicación Razor Pages es una **PWA**:
  - **Manifiesto web** (`manifest.webmanifest`) con nombre, íconos y colores (D-12), y modo `standalone`.
  - **Service worker** mínimo: guarda en caché los archivos estáticos y muestra una página de "sin conexión". No hay funcionamiento sin conexión.
  - **Push web con VAPID** desde el servidor (por ejemplo, con la librería `WebPush` para .NET), sin servicios de terceros de pago. Las suscripciones se guardan por prestador. Android y escritorio las reciben; iPhone solo si la PWA está instalada (iOS 16.4 o posterior).
  - Requiere **HTTPS**, que ya da App Service (ADR-09).
- **Después de la puerta:** empaquetado como **TWA** (con Bubblewrap o PWABuilder) para Google Play, con verificación del dominio mediante `assetlinks.json` en `proservi.mx`.
- **Alternativas descartadas:** las de D-33 (MAUI, Flutter, React Native, App Store).
- **Consecuencias:** cada página debe verse bien en pantalla completa en el celular, sin depender de los botones del navegador. Se cuida desde PS-040.

## 2. Costo mensual estimado (opción A)

| Concepto | Aprox. USD/mes | Aprox. MXN/mes |
|---|---|---|
| App Service B1 (Linux) | ~$13 | ~$240 |
| PostgreSQL Flexible B1ms + 32 GB | ~$16–20 | ~$300–370 |
| Blob Storage (pocos GB) | < $1 | < $20 |
| Correo transaccional (plan gratuito) | $0 | $0 |
| Dominio (`.com`; `.mx` cuesta más) | ~$1–3 prorrateado | ~$20–60 |
| GitHub (repositorio privado y Actions gratis) | $0 | $0 |
| **Total** | **~$31–37** | **~$580–690** |

Tipo de cambio supuesto: ~$18.5 MXN por dólar. Confirmar antes de contratar. Queda margen para la asesoría legal (E-05).

## 3. Estimación de esfuerzo (fase B)

Estimación gruesa, en horas de trabajo efectivo, para quien domina .NET y aprende Razor Pages, htmx y Azure sobre la marcha:

| Bloque | Horas |
|---|---|
| Base: solución, Identity, roles, despliegue a Azure, CI | 20–30 |
| M1 Formulario guiado y árbol configurable | 15–25 |
| M2 Cuenta del cliente y P-07 | 8–12 |
| M3 Candidatos, ficha, rotación y elección | 10–15 |
| M4 Ciclo de la solicitud, plazos e historial | 25–35 |
| M5 Evaluación bilateral y disposición a pagar | 8–12 |
| M6 Perfil del prestador y fotos | 12–18 |
| M7 Administración, incidencias y exportación de métricas | 20–30 |
| M8 Notificaciones por correo | 6–10 |
| M9 PWA: manifiesto, service worker y push web (D-33) | 14–22 |
| Ajustes en celular, pruebas y correcciones | 20–30 |
| **Total** | **~160–235 h** |

A 10–20 h por semana son **de 8 a 24 semanas**. Con un ritmo realista de ~15 h por semana, unas **11 a 16 semanas**. El extremo alto excede las 14 semanas de D-31. Si el calendario aprieta, se aplican los recortes de PS-020 §4, empezando por las notificaciones push (D-33).

## 4. Preguntas pendientes

- Dominio elegido: **proservi.mx** (D-30). PENDIENTE: confirmar disponibilidad y costo al registrarlo.
- Calendario resultante: D-31.
- PENDIENTE (PS-022): requisitos mínimos de seguridad y privacidad: qué datos se cifran, cuánto tiempo se guardan, quién accede a qué.
