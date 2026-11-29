# Corte de sesión — 2026-11-28

**Propósito:** dejar el contexto exacto para retomar sin repetir trabajo. Esta bitácora resume; lo vigente está en los documentos `PS-NNN` (las decisiones, solo en PS-001).

---

## 1. Dónde estamos

**Fase B: construcción del MVP base**, iniciada el 2026-11-28, 9 días antes de lo previsto (D-31). La base técnica está terminada y en GitHub.

| Fase | Fechas (D-31) |
|---|---|
| B. Construcción | 2026-12-07 a 2027-03-14 (empezó antes) |
| C. Periodo de prueba | 2027-03-15 a 2027-05-09 |
| D. Puerta | Semana del 2027-05-10 |

## 2. Decisiones de la sesión (D-22 a D-33)

Detalle en [PS-001](../PS-001-registro-decisiones.md).

- **D-22, D-23:** se integró el kit `proservi.zip`; los documentos 01–05 se archivaron; `CLAUDE.md` es la puerta de entrada; las decisiones viven solo en PS-001 y `decisiones.md` enlaza.
- **D-24 a D-26:** PS-010 aprobado; regla de 2–3 candidatos (P-12); 6 métricas críticas para la puerta. D-26 fue reemplazada el mismo día.
- **D-27:** se construye **primero un MVP base** y se valida sobre él. Reemplaza el piloto manual (D-15). R-04 vuelve a probabilidad alta, aceptado.
- **D-28, D-29:** PS-020 aprobado: 8 módulos, P-04 a P-08 aprobadas, recorte de la primera versión, 24 h de respuesta, alta de prestadores por invitación.
- **D-30, D-31:** PS-050 aprobado: monolito modular, .NET 10, Razor Pages + htmx + Bootstrap, PostgreSQL + EF Core, Identity, Azure. Calendario fijado.
- **D-32:** el prototipo se eliminó del árbol y queda en la etiqueta `prototipo-2026-03`.
- **D-33:** el MVP es una **PWA instalable**, con push para el prestador; Google Play (TWA) después de la puerta; sin app nativa por ahora.

## 3. Qué se construyó

- `ProServi.slnx` con `src/ProServi.Web` (Razor Pages, .NET 10) y `tests/ProServi.Tests` (xUnit). `global.json` fija el SDK 10.0.404.
- Carpetas de módulos M1–M8 en `src/ProServi.Web/Modulos/`, cada una con su README.
- EF Core 10 + Npgsql con convención snake_case. Las tablas de Identity se renombraron (`usuarios`, `roles`, `usuario_roles`…).
- Identity con cookies, correo único y confirmado, roles Cliente, Prestador y Administrador creados al arrancar.
- Migración `Inicial` aplicada a la base local `proservi`.
- CI en `.github/workflows/ci.yml`.

## 4. Datos técnicos para retomar

- **PostgreSQL 17** local en el puerto 5432, con arranque **manual**: hay que iniciar `postgresql-x64-17` tras reiniciar el equipo. Base `proservi`, usuario `proservi_app`.
- La cadena de conexión está en los *user-secrets* de `ProServi.Web` (`ConnectionStrings:ProServi`). Nunca en el repositorio.
- **Paquetes NuGet:** ya salió .NET 11 y los paquetes 11.0 no son compatibles con net10.0. Siempre fijar la última 10.x (`--version`).
- Migraciones: `dotnet tool run dotnet-ef migrations add <Nombre> --project src/ProServi.Web --output-dir Infraestructura/Datos/Migraciones`.
- Ejecutar: `dotnet run --project src/ProServi.Web --launch-profile https`. Sin envío de correos, Identity muestra el enlace de confirmación en pantalla.
- Las páginas de Identity están en inglés (interfaz predeterminada): se adaptan en M2.
- `gh` no tiene sesión iniciada: no se puede revisar el CI desde la terminal.

## 5. Siguiente sesión

1. **Modelo de datos** de los módulos (PS-020 §3).
2. **M1:** formato del árbol de preguntas y primer árbol de prueba.
3. **M2:** páginas de cuenta en español, con nombre y teléfono con WhatsApp.

Pendientes del fundador: ver [pendientes.md](../pendientes.md) (dominio proservi.mx, user-secrets del prototipo, respaldo `.bundle`, reclutamiento, asesor experto, asesoría legal, revisar el resultado del CI).

## 6. Estado del repositorio al corte

- Rama `CreacionProyecto`, sincronizada con `origin` (`https://github.com/shokrpower115/ProServi.git`). Etiqueta `prototipo-2026-03` subida.
- `main` no tiene los cambios de esta sesión: falta abrir un pull request cuando el fundador lo decida.
