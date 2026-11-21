# Onboarding

Lately is a social app where friends share what they are watching, reading, playing, and listening to. The working rules are in [AGENTS.md](../../AGENTS.md). Architecture decisions are indexed in [docs/architecture/README.md](../architecture/README.md).

The repository is private: https://github.com/isaac-world/lately. Organization: `isaac-world`.

## Layout

```text
src/Lately.Domain
src/Lately.Application
src/Lately.Infrastructure
src/Lately.Api
src/lately-web
tests/Lately.Domain.Tests
tests/Lately.Application.Tests
tests/Lately.Api.Tests
```

`Lately.slnx` lists the C# projects. The web app lives in `src/lately-web`. Local setup is in [Local development](local-development.md).

Domain words (Item, MediaType, ItemState, Profile, Follow, and the rest) are defined in `AGENTS.md`. Use those names in code and docs.

## Workflow

Use GitHub Flow.

- Do the work on a branch and open a pull request. Do not push product work straight to `main`.
- Use [Conventional Commits](https://www.conventionalcommits.org/): `feat:`, `fix:`, `docs:`, and similar.
- A pull request that changes a decision, a setup step, or the data model also updates the matching ADR or guide, and keeps [the architecture index](../architecture/README.md) complete.
- Samir merges pull requests. Do not merge one unless he merges it himself or clearly asks for the merge.

Out of scope until Samir asks: ratings, reviews, lists, discovery algorithms, and payments. Voice search waits until manual search works on its own.
