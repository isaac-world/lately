# C4 containers

Lately v1 is a React web app and an ASP.NET Core API, with PostgreSQL behind the API ([ADR 0002](adr-0002-technical-stack.md)). Hangfire is the planned job runner for later work such as auto-expire. It is not wired, and this diagram does not decide whether that job runs inside the API process or beside it.

Google, Apple, and email are the sign-in providers ([ADR 0004](adr-0004-sign-in-methods.md)). The accounts epic ([#2](https://github.com/isaac-world/lately/issues/2)) still chooses the library, so the arrows do not specify which container starts the handshake.

```mermaid
C4Container
    title Containers for Lately
    Person(member, "Member", "Adds items and follows other people.")
    Container(web, "Web app", "React, TypeScript, Vite", "Lately v1 UI: Tailwind, Zustand, React Router v6, TanStack Query.")
    Container(api, "API", "ASP.NET Core, .NET 10", "REST JSON under /api/v1/.")
    ContainerDb(db, "Database", "PostgreSQL", "Profiles and items, once the model exists. No tables yet.")
    Container(jobs, "Job runner", "Hangfire, planned", "Later jobs, including auto-expire. Not wired.")
    System_Ext(google, "Google", "Sign-in provider.")
    System_Ext(apple, "Apple", "Sign-in provider.")
    System_Ext(email, "Email", "Email sign-in. Password or magic link is still open.")

    Rel(member, web, "Uses")
    Rel(web, api, "Calls", "JSON /api/v1")
    Rel(api, db, "Reads and writes")
    Rel(jobs, db, "Expires short-term items", "Planned")
    Rel(api, google, "Signs in with")
    Rel(api, apple, "Signs in with")
    Rel(api, email, "Signs in with")
```

`GET /health` and `GET /api/v1/health` are the only API routes today. Deployment of these containers is not decided. See [Deployment](../guides/deployment.md).
