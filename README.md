# Lately

Lately is a social app where friends share what they are watching, reading, playing, and listening to.

Media types: music, movies, TV series, games, and books.

This repository is the v1 scaffold: an ASP.NET Core API, a React web app, and local PostgreSQL. The User, Profile, and Follow model is stored. Email-and-password registration and sign-in are available, a signed-in user can set up and edit their profile, and a signed-in user can follow and unfollow another user. Profile visibility is checked from that follow relationship. Google and Apple sign-up and sign-in, search, auto-expire, and the follow UI are not implemented yet.

Project instructions are in [AGENTS.md](AGENTS.md).

## Docs

- [Architecture](docs/architecture/README.md) — ADRs, C4 diagrams, the data model, and the guide index
- [Local development](docs/guides/local-development.md)
- [Onboarding](docs/guides/onboarding.md)
- [Deployment](docs/guides/deployment.md)

## Stack

- API: C# / ASP.NET Core on .NET 10 (LTS), Clean Architecture
- Web: React, TypeScript, Vite, Tailwind CSS, Zustand, React Router v6, TanStack Query
- Database: PostgreSQL with EF Core. Migrations store User, Profile, and Follow.
- Local database: Docker Compose
- CI: GitHub Actions on pull requests
- Planned job runner: Hangfire, not wired yet

## Prerequisites

- .NET SDK 10, matching [global.json](global.json)
- Node.js 22
- Docker, for local PostgreSQL

## Local PostgreSQL

From the repository root:

```bash
docker compose up -d
```

The local connection string is in [.env.example](.env.example) and [src/Lately.Api/appsettings.Development.json](src/Lately.Api/appsettings.Development.json). That password is only for the local Docker database. Do not commit a real `.env` file.

`dotnet run` reads the Development connection string. Set `ConnectionStrings__DefaultConnection` to override it.

## API

```bash
dotnet run --project src/Lately.Api
```

The API listens on http://localhost:5080.

- `GET /health`
- `GET /api/v1/health`
- `POST /api/v1/accounts`
- `POST /api/v1/session`
- `GET /api/v1/session`
- `DELETE /api/v1/session`
- `GET /api/v1/profile`
- `PUT /api/v1/profile`
- `GET /api/v1/profiles/{handle}`
- `PUT /api/v1/follows/{handle}`
- `DELETE /api/v1/follows/{handle}`
- `GET /api/v1/follows`

## Web

```bash
cd src/lately-web
npm install
npm run dev
```

Vite prints the local URL. The page uses the app shell: Fresh arc logo, account menu, and Dusk colors in light or dark appearance. Create an account at `/create-account` and sign in at `/sign-in`. After sign-in, set up or edit the profile at `/profile`. The Vite dev server proxies `/api` to the API on port 5080.

## Checks

```bash
dotnet format Lately.slnx --verify-no-changes
dotnet test
cd src/lately-web
npm run lint
npm run build
```

## Layout

```
src/Lately.Domain
src/Lately.Application
src/Lately.Infrastructure
src/Lately.Api
src/lately-web
tests/Lately.Domain.Tests
tests/Lately.Application.Tests
tests/Lately.Api.Tests
```

https://github.com/isaac-world/lately
