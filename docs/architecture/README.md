# Architecture

Decisions and diagrams for Lately. An ADR records a decision that was actually made. Open questions stay in GitHub issues until Samir decides them.

Diagrams use Mermaid in Markdown. A new decision goes in `adr-NNNN-title.md` and gets a line in this index in the same pull request.

## ADRs

| Doc | What it decides |
| --- | --- |
| [ADR 0001 — Record architecture decisions](adr-0001-record-architecture-decisions.md) | Keep decisions in ADRs in this folder |
| [ADR 0002 — Technical stack](adr-0002-technical-stack.md) | .NET 10 API, React web app, PostgreSQL, GitHub Actions, Hangfire later |
| [ADR 0003 — Solution file format](adr-0003-solution-file-format.md) | `Lately.slnx`, the .NET 10 default |
| [ADR 0004 — Sign-in methods](adr-0004-sign-in-methods.md) | Email and password, Google, and Apple; ASP.NET Core Identity |
| [ADR 0005 — UI language](adr-0005-ui-language.md) | English only for v1 |
| [ADR 0006 — UI approach](adr-0006-ui-approach.md) | Tailwind, Dusk tokens, self-hosted fonts, Fresh arc logo, and the app shell |

## Diagrams

| Doc | What it shows |
| --- | --- |
| [C4 context](c4-context.md) | Members, Lately, and the sign-in providers |
| [C4 containers](c4-containers.md) | Web app, API, PostgreSQL, and the future job runner |
| [Entity-relationship diagram](erd.md) | Stored User, Profile, and Follow schema, plus planned Item |

## Design

| Doc | What it covers |
| --- | --- |
| [Design tokens](../design/tokens.md) | Dusk colors, type, spacing, radii, Fresh arc logo, contrast notes, and the app shell |

## Guides

| Doc | What it covers |
| --- | --- |
| [Local development](../guides/local-development.md) | Docker Compose Postgres, migrations, `Lately.slnx`, the web app, account, profile, and follow routes, and health endpoints |
| [Onboarding](../guides/onboarding.md) | Repository layout, GitHub Flow, commits, and who merges |
| [Deployment](../guides/deployment.md) | Deployment is not decided. Pull-request CI is `.github/workflows/pr.yml`. No host is named |

## Open questions

These do not have ADRs. Do not close them by guessing.

| Question | Issue |
| --- | --- |
| Which catalog or search source to use for title matches, links, and posters | [#10](https://github.com/isaac-world/lately/issues/10) |
| Exact auto-expire window for movies and music ("a couple of days") | [#11](https://github.com/isaac-world/lately/issues/11) |

The catalog source and the short-term expire window stay open. Email sign-in uses a password, and the library is ASP.NET Core Identity ([ADR 0004](adr-0004-sign-in-methods.md)).
