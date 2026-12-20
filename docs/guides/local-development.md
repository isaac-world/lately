# Local development

Commands for the scaffold. Run them from the repository root unless a step says otherwise. The same short list is in the [README](../../README.md).

## Prerequisites

- .NET SDK 10, matching [global.json](../../global.json) (SDK 10.0.404, rolling forward to the latest 10.0 feature band)
- Node.js 22
- Docker, for local PostgreSQL

## PostgreSQL

```bash
docker compose up -d
```

Compose starts `postgres:18-alpine`, publishes port 5432, and stores data in the `lately_postgres` volume at `/var/lib/postgresql`. The database name, user, and password are `lately`. That password is only for this local database.

The connection string is in [.env.example](../../.env.example) and [src/Lately.Api/appsettings.Development.json](../../src/Lately.Api/appsettings.Development.json):

```text
Host=localhost;Port=5432;Database=lately;Username=lately;Password=lately
```

`dotnet run` reads the Development connection string. Set `ConnectionStrings__DefaultConnection` to override it. Do not commit a real `.env` file.

`LatelyDbContext` connects with that string. Apply the User and Profile migration before working with accounts:

```bash
dotnet ef database update --project src/Lately.Infrastructure --startup-project src/Lately.Api
```

The design-time factory uses `ConnectionStrings__DefaultConnection` when it is set, otherwise the local connection string above.

## API

The solution file is [Lately.slnx](../../Lately.slnx). See [ADR 0003](../architecture/adr-0003-solution-file-format.md).

```bash
dotnet run --project src/Lately.Api
```

The API listens on http://localhost:5080.

- `GET /health`
- `GET /api/v1/health` returns a JSON body whose status is `ok`

## Web

```bash
cd src/lately-web
npm install
npm run dev
```

Vite prints the local URL. The page uses the app shell: Fresh arc logo on the leading side of the top bar, account menu on the trailing side, and a reduced logo-only shell on `/sign-in`. Colors follow the Dusk tokens in light or dark appearance. Sign-in itself is not implemented.

| Script | What it does |
| --- | --- |
| `npm run dev` | Vite dev server |
| `npm run lint` | oxlint |
| `npm run build` | `tsc -b` and `vite build` |
| `npm run preview` | Serves the production build |

The web app is not a project inside `Lately.slnx`. Pull-request CI ([`.github/workflows/pr.yml`](../../.github/workflows/pr.yml)) runs `npm ci`, then `npm run lint` and `npm run build`, from `src/lately-web`.

## Checks

```bash
dotnet format Lately.slnx --verify-no-changes
dotnet test
cd src/lately-web
npm run lint
npm run build
```
