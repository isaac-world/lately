# ADR 0002: Technical stack

- Status: Accepted
- Date: 2026-11-11
- Issues: [#12](https://github.com/isaac-world/lately/issues/12), [#13](https://github.com/isaac-world/lately/issues/13)

## Context

Lately needed a stack before the foundation scaffold and pull-request CI. The product is a follower-visible profile of music, movies, TV series, games, and books. Cost should stay low, and a paid cloud vendor was not chosen. Samir decided on 2026-11-11 to use the same technologies as Sendify v1. Lately stays a separate product. Its code and docs stay in this repository.

## Decision

Lately v1 uses this stack:

- API: C# / ASP.NET Core on the latest .NET LTS (.NET 10). Clean Architecture, in dependency order: Domain, Application, Infrastructure, Api. The projects are `Lately.Domain`, `Lately.Application`, `Lately.Infrastructure`, and `Lately.Api`.
- API style: RESTful JSON under `/api/v1/`.
- Web: React + TypeScript, built with Vite. Tailwind CSS, Zustand, React Router v6, and TanStack Query. This web app is Lately v1.
- Database: PostgreSQL with EF Core and code-first migrations. The first migration waits for a real model. `LatelyDbContext` has no entities yet.
- Local development: Docker Compose for PostgreSQL.
- CI: GitHub Actions on pull requests (issue [#13](https://github.com/isaac-world/lately/issues/13)).
- Job runner: Hangfire is planned for later jobs, including auto-expire. It is not wired, and it is not a package in the repo. The expire window stays open ([#11](https://github.com/isaac-world/lately/issues/11)).

Native mobile is not part of v1. Do not add Android, iOS, MAUI, Expo, or another mobile app.

The scaffold that landed this stack is pull request [#40](https://github.com/isaac-world/lately/pull/40).

## Alternatives considered

These were considered and not chosen:

- A TypeScript web stack of Next.js, Neon, Prisma, and Vercel.
- Expo (React Native) with Hono, Neon, Prisma, and Fly.io.
- Two native apps.

No paid host was selected with any of these. Deployment is still undecided. See [Deployment](../guides/deployment.md).

## Consequences

- New server code goes in the matching Clean Architecture project. Domain does not reference Infrastructure or the API.
- The web client calls `/api/v1/`. `GET /health` and `GET /api/v1/health` are the scaffold health endpoints.
- Local Postgres comes from Docker Compose. Production hosting is not chosen, and this ADR does not name a vendor.
- Hangfire is the job runner to use when auto-expire is built. Do not add a different runner, and do not pick the expire window while [#11](https://github.com/isaac-world/lately/issues/11) is open.
- The catalog source for search ([#10](https://github.com/isaac-world/lately/issues/10)) is a separate open question. This stack decision does not choose it.
- Authentication was still open on 2026-11-11. The later sign-in decision is [ADR 0004](adr-0004-sign-in-methods.md).
