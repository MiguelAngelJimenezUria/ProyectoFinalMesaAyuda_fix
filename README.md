API REST para la gestión de un sistema de **Mesa de Ayuda / Help Desk**, donde clientes pueden crear tickets de soporte, técnicos les dan seguimiento y administradores gestionan usuarios y el sistema en general.

Construida con **ASP.NET Core 8**, siguiendo una **arquitectura hexagonal (Ports & Adapters)**, con **MediatR** para el patrón CQRS, autenticación **JWT** y generación de reportes en **PDF**.

Características

- **Autenticación con JWT** y contraseñas hasheadas con **BCrypt**.
- **Autorización basada en roles**: `Administrador`, `Tecnico` y `Cliente`.
- **Gestión de Usuarios**: alta, baja (con borrado lógico si tiene referencias), modificación y consulta.
- **Gestión de Tickets**: creación, asignación a técnicos, cambio de estado/prioridad y consulta filtrada por rol (`mis-tickets`).
- **Seguimientos**: historial de comentarios/avances sobre cada ticket.
- **Reportes en PDF** del detalle de un ticket y su historial de seguimientos (QuestPDF).
- **Documentación interactiva** con Swagger / OpenAPI.

