# ADR 0003: Solution file format

- Status: Accepted
- Date: 2026-11-11
- Issues: [#40](https://github.com/isaac-world/lately/pull/40)

## Context

The foundation scaffold needs a solution file so `dotnet restore`, `dotnet format`, `dotnet build`, and `dotnet test` share one entry point. The first commit on pull request [#40](https://github.com/isaac-world/lately/pull/40) used the classic `Lately.sln` format. On review, Samir asked why the repo did not use `.slnx`.

## Decision

The solution file is `Lately.slnx` at the repository root.

`.slnx` is the format `dotnet new sln` creates by default on .NET 10. CI, the README, and the local-development guide all pass `Lately.slnx` to `dotnet`.

The file lists the C# projects under `src/` and `tests/`. The React app stays in `src/lately-web` and is not a project in the solution.

## Alternatives considered

- Keep `Lately.sln`, the classic solution format used in the first scaffold commit. .NET 10 still opens it. It is not the default `dotnet new sln` creates, and the review asked for `.slnx`.

## Consequences

- Commands use `Lately.slnx`. There is no `Lately.sln` in the repo.
- Adding or removing a C# project updates `Lately.slnx` in the same pull request.
- The web app keeps its own `package.json` scripts. `dotnet test` does not build or lint it. Web checks are `npm run lint` and `npm run build` in `src/lately-web`.
