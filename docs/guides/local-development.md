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

`LatelyDbContext` connects with that string. Apply the User, Profile, and Follow migrations before working with accounts:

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
- `POST /api/v1/accounts` creates an email-and-password account and a matching profile. The JSON body is `email`, `password`, `displayName`, and `handle`. A successful create and a duplicate email both return `202` with the same message, so the response does not say whether the email already exists. A taken handle returns `409`. Invalid fields return `400`.
- `POST /api/v1/session` signs in with `email` and `password`. Success sets an HTTP-only `Lately.Auth` cookie with `SameSite=Lax` and returns the signed-in `userId`, `displayName`, and `handle`. Unknown email and wrong password both return `401` with the same message.
- `GET /api/v1/session` returns the current session, or `401` when signed out.
- `DELETE /api/v1/session` signs out and clears the cookie.
- `GET /api/v1/profile` returns the signed-in user's `displayName`, `handle`, `bio`, `createdAt`, and `updatedAt`. Signed-out requests return `401`. A signed-in user with no profile row yet gets `404`.
- `PUT /api/v1/profile` saves `displayName`, `handle`, and optional `bio` for the signed-in user. It updates the existing profile, or creates one if none exists. Invalid fields return `400`. A handle taken by another user returns `409`. Keeping your own handle succeeds. Signed-out requests return `401`.
- `PUT /api/v1/follows/{handle}` follows that profile immediately. Success and a duplicate follow both return `204`. Signed-out requests return `401`. An unknown handle returns `404`. Following yourself returns `400`.
- `DELETE /api/v1/follows/{handle}` unfollows that profile. Success and a duplicate unfollow both return `204`. Signed-out requests return `401`. An unknown handle returns `404`.
- `GET /api/v1/follows` returns the signed-in user's following list as `handle` and `displayName`. Signed-out requests return `401`.
- `GET /api/v1/profiles/{handle}` returns that profile when the viewer is the owner or a follower. Signed-out requests return `401`. An unknown handle returns `404`. A signed-in non-follower gets `403`.

In Development, the API allows the Vite origins `http://localhost:5173` and `http://127.0.0.1:5173`, including credentialed requests. The auth cookie is not marked `Secure` on plain HTTP in Development. Outside Development the cookie is `Secure`.

## Web

```bash
cd src/lately-web
npm install
npm run dev
```

Vite prints the local URL. The page uses the app shell: Fresh arc logo on the leading side of the top bar, account menu on the trailing side, and a reduced logo-only shell on `/sign-in` and `/create-account`. Colors follow the Dusk tokens in light or dark appearance. The Vite dev server proxies `/api` to http://localhost:5080, so start the API before creating an account or signing in from the web app. Email registration is on `/create-account`. Email-and-password sign-in is on `/sign-in`. After sign-in, the account menu shows the display name and handle, Profile, and Sign out. Profile setup and edit is on `/profile`.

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
