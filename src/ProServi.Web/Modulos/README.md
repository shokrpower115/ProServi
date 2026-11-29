# Módulos del MVP base

Monolito modular (ADR-01): cada carpeta es un módulo de PS-020, dueño de sus tablas, y expone servicios a los demás sin llamadas de red internas.

M9 (PWA, D-33) no es un módulo de dominio: vive en `wwwroot/` (manifiesto y service worker).
