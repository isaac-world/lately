# AGENTS.md

Instructions for people and coding assistants working on Lately. Follow this file. Do not add product scope that is not written here.

## Project overview

Lately is a social app where friends share what they are watching, reading, playing, and listening to.

People already exchange recommendations in WhatsApp and similar chats by sending a title, a Wikipedia or IMDb link, or a poster. Lately turns that into a profile friends can check without asking. A user can put several items on their profile at once.

Followers can see that profile. Profiles are not visible to the whole world by default. A follower can see:

- what someone was recently impressed by
- what they are into now
- what they plan to start

The name Lately was chosen because the app answers "what have you been into lately?"

Supported media types are music, movies, TV series, games, and books. This is broader than Letterboxd, which is mainly movies and some TV. Do not shrink Lately to a movie-only app.

## Domain language

Use these terms consistently.

| Term | Meaning |
|---|---|
| Item | One thing a user adds to their profile (a movie, song, book, game, or TV series) |
| MediaType | One of: `music`, `movie`, `tv_series`, `game`, `book` |
| ItemState | One of: `Impressed`, `CurrentlyInto`, `Planning` |
| Profile | A user's public-to-followers page of items |
| Follow | The relationship that lets one user see another's profile |
| Follower | A user who follows someone |
| CatalogMatch | One suggested title (with metadata such as a link or poster) returned for a search |
| ShortTermItem | A movie or music item that auto-expires after a couple of days |
| LongTermItem | A book, TV series, or game item that can stay for months |

## Functional requirements (MVP)

Build only this:

- Accounts and profiles
- Follow and unfollow
- Add an item with a type, a title, and an optional link or poster
- Mark an item as `Impressed`, `CurrentlyInto`, or `Planning`
- A profile that followers can see, not public to the whole world by default
- Auto-expire short-term items (movies and music after a couple of days)
- Manual typed search, built first, that works well on its own

### Manual search first

Finding the exact title by search is the main obstacle. This flow is a core focus of the UI.

Manual search must exist before voice search, and it must be usable by itself:

1. The user types a title.
2. The app shows the best matches (`CatalogMatch` results).
3. The user taps the right match to add it.

### Voice search later

Voice search comes after manual search works. It uses the same match-and-add flow:

1. The user says the title.
2. The app shows the same kind of best-match list.
3. The user taps one match to add it.

Do not build voice search until manual search works on its own.

## Time on the profile

- Books, TV series, and games are long-term (`LongTermItem`). They can stay on the profile for months.
- Movies and music are short-term (`ShortTermItem`). They disappear automatically after a couple of days.

Keep this behavior unless Samir changes it. Do not pick a different expiry rule. The exact number of days is an open question below.

## Out of scope

Do not build these unless Samir asks later:

- Ratings
- Reviews
- Lists
- Discovery algorithms
- Payments

## Technical stack

Lately v1 uses the same technologies as Sendify v1.

- API: C# / ASP.NET Core on the latest .NET LTS (.NET 10), Clean Architecture (Domain → Application → Infrastructure → API)
- API style: RESTful JSON, versioned under `/api/v1/`
- Web: React + TypeScript, Tailwind CSS, Zustand, React Router v6, TanStack Query, Vite. This web app is Lately v1. Do not add native mobile projects (Android, iOS, MAUI, Expo, or other mobile apps).
- Database: PostgreSQL, EF Core with code-first migrations
- Local dev: Docker Compose for PostgreSQL
- CI: GitHub Actions
- Planned job runner: Hangfire. It is not wired yet. Later auto-expire work should use it. Do not pick the expire window until that open question is decided.

Sendify v1 is C# / ASP.NET Core + React. Sendify does not use MAUI. Sendify later plans two native apps (Kotlin + Jetpack Compose, and Swift + SwiftUI). Do not copy those native apps into Lately.

Do not invent a different stack. Prefer low operational cost. Do not lock a paid cloud vendor unless Samir chooses one.

Lately is a separate product from Sendify. Do not put Lately code or docs into the Sendify repository. Do not change Sendify while working on Lately. Do not copy Sendify source into this repository.

## UI and UX

- Keep Tailwind CSS with a small set of design tokens defined once in `src/lately-web/src/index.css` and listed in `docs/design/tokens.md`. Do not add a large component library (MUI, Fluent UI React, Material Web).
- Lately has its own colors. Do not copy Sendify's brand colors or token values.
- The UI is English only for v1. Do not add a language switcher or translations unless Samir asks.
- One compact top bar row: logo on the leading side, account menu on the trailing side. On narrow screens, navigation collapses into a menu.
- One clear primary action per screen, shown as a filled button.
- Minimum touch target 48px. Text fields use 16px text.
- Mobile web first: check every screen at about 390px and 1280px wide, and attach screenshots to UI pull requests.
- Every list has loading, empty, and error states.
- Menus, lists, and forms work with a keyboard and a screen reader, with visible labels and focus rings.
- Use CSS logical properties instead of hard-coded left/right.
- Follow Material 3, Apple HIG, and Fluent conventions where they agree.

## Sign-in

Samir decided the sign-in methods on 2026-11-21 (issue #9).

- For now, sign-in methods are email, Google, and Apple only.
- No phone or SMS sign-in.
- Email sign-in uses a password. The library is ASP.NET Core Identity. Google and Apple come later as external logins on that library.
- Sign-up, sign-in, and profile screens stay in issues #14, #15, and #16. Do not add those flows in a model-only change.

## Repository

- Product: Lately
- GitHub: https://github.com/isaac-world/lately
- Organization: `isaac-world`
- Visibility: private

Lately is a new application. It is not part of Sendify.

Sendify is a separate product in the same organization: https://github.com/isaac-world/sendify. Do not put Lately code or docs into the Sendify repository. Do not change Sendify while working on Lately.

## Git and branching

Use GitHub Flow.

- Do the work in a pull request. Fill in [.github/pull_request_template.md](.github/pull_request_template.md).
- Do not merge a pull request unless Samir merges it himself or clearly asks for it to be merged.
- Recommend [Conventional Commits](https://www.conventionalcommits.org/) (`feat:`, `fix:`, `docs:`, and similar).
- This repository is private: https://github.com/isaac-world/lately
- The commit that put these instructions on `main` is the only direct push allowed. It existed only so `main` could be created. Do not push later product work straight to `main`.

## Cost philosophy

Prefer low operational cost. Do not add vendors, hosting, or other paid services before Samir has chosen them. Do not lock a paid cloud vendor in the docs or in code.

## Open questions

Track these as GitHub issues. Do not close them by guessing:

- Which catalog or search source(s) to use for title matches, links, and posters
- Exact auto-expire window for movies and music ("a couple of days")

## Documentation

Architecture decisions, diagrams, and guides live in `docs/`. The index is [docs/architecture/README.md](docs/architecture/README.md). It lists every ADR, diagram, and guide, with one line each.

- A pull request that changes a decision, a setup step, or the data model adds or updates the matching ADR or guide in the same pull request.
- [docs/architecture/README.md](docs/architecture/README.md) stays a complete index. Add or rename an entry in that index in the same pull request.
- Record only decisions that were made. Leave open questions as GitHub issues, and list them in the index until Samir decides them.

Setup steps are in [docs/guides/local-development.md](docs/guides/local-development.md). Workflow is in [docs/guides/onboarding.md](docs/guides/onboarding.md). Deployment status is in [docs/guides/deployment.md](docs/guides/deployment.md).

## Definition of done

A change is done when:

- The MVP requirements it touches are met
- Nothing from "Out of scope" was added
- Tests pass if tests exist for that change
- Docs are updated when behavior described in this file changes, and when a decision, setup step, or data model changes (see Documentation)
- The change is in a pull request, and Samir has reviewed it before it is merged

Do not merge unless Samir merges it himself or clearly asks for the merge.
