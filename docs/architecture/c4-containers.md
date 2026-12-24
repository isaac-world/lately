# C4 containers

Lately v1 is a React web app and an ASP.NET Core API, with PostgreSQL behind the API ([ADR 0002](adr-0002-technical-stack.md)). Hangfire is the planned job runner for later work such as auto-expire. It is not wired, and this diagram does not decide whether that job runs inside the API process or beside it.

Google, Apple, and email with a password are the sign-in providers, stored with ASP.NET Core Identity ([ADR 0004](adr-0004-sign-in-methods.md)). The arrows do not specify which container starts the handshake. Email-and-password registration and sign-in are built. Google and Apple sign-up and sign-in are not built yet.

```mermaid
C4Container
    title Containers for Lately
    Person(member, "Member", "Adds items and follows other people.")
    Container(web, "Web app", "React, TypeScript, Vite", "Lately v1 UI: Tailwind, Zustand, React Router v6, TanStack Query.")
    Container(api, "API", "ASP.NET Core, .NET 10", "REST JSON under /api/v1/.")
    ContainerDb(db, "Database", "PostgreSQL", "Users, profiles, and follows. Items come later.")
    Container(jobs, "Job runner", "Hangfire, planned", "Later jobs, including auto-expire. Not wired.")
    System_Ext(google, "Google", "Sign-in provider.")
    System_Ext(apple, "Apple", "Sign-in provider.")
    System_Ext(email, "Email", "Email and password sign-in.")

    Rel(member, web, "Uses")
    Rel(web, api, "Calls", "JSON /api/v1")
    Rel(api, db, "Reads and writes")
    Rel(jobs, db, "Expires short-term items", "Planned")
    Rel(api, google, "Signs in with")
    Rel(api, apple, "Signs in with")
    Rel(api, email, "Signs in with")
```

API routes today are `GET /health`, `GET /api/v1/health`, `POST /api/v1/accounts`, `POST /api/v1/session`, `GET /api/v1/session`, `DELETE /api/v1/session`, `GET /api/v1/profile`, `PUT /api/v1/profile`, `GET /api/v1/profiles/{handle}`, `PUT /api/v1/follows/{handle}`, `DELETE /api/v1/follows/{handle}`, and `GET /api/v1/follows`. Deployment of these containers is not decided. See [Deployment](../guides/deployment.md).
