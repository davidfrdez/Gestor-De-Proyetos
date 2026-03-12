# Desarrollo Colombia

Sistema de gestion de proyectos y tareas tipo Jira usando Clean Architecture.

## Stack

- Backend: .NET 8 Web API
- Frontend: React + Vite (TypeScript)
- Base de datos: SQLite con EF Core Code First

## Estructura

- `src/DesarrolloColombia.Domain`: entidades y enums del dominio
- `src/DesarrolloColombia.Application`: casos de uso, DTOs, servicios e interfaces
- `src/DesarrolloColombia.Infrastructure`: EF Core, DbContext, repositorio generico, UnitOfWork
- `src/DesarrolloColombia.Api`: controladores REST, DI y configuracion
- `src/DesarrolloColombia.Web`: UI React estilo Jira

## Ejecutar backend

```bash
dotnet run --project src/DesarrolloColombia.Api
```

## Crear y aplicar migraciones

```bash
dotnet ef migrations add InitialCreate --project src/DesarrolloColombia.Infrastructure --startup-project src/DesarrolloColombia.Api
dotnet ef database update --project src/DesarrolloColombia.Infrastructure --startup-project src/DesarrolloColombia.Api
```

## Ejecutar frontend

```bash
npm install --prefix src/DesarrolloColombia.Web
npm run dev --prefix src/DesarrolloColombia.Web
```

## Auditoria de paquetes

```bash
dotnet list src/DesarrolloColombia.Infrastructure/DesarrolloColombia.Infrastructure.csproj package --vulnerable --include-transitive
npm audit --prefix src/DesarrolloColombia.Web --audit-level=high
```
