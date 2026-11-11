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

The technical stack is **not decided**.

Do not invent a stack, framework, language, libraries, cloud vendor, CI, Docker setup, or a folder layout for application code. Do not copy Sendify's stack (C#, ASP.NET, React, MAUI, or anything else from that product).

Samir will decide the stack. When that choice is made, prefer low operational cost. Until then, track the stack as an open question.

## Repository

- Product: Lately
- GitHub: https://github.com/isaac-world/lately
- Organization: `isaac-world`
- Visibility: private

Lately is a new application. It is not part of Sendify.

Sendify is a separate product in the same organization: https://github.com/isaac-world/sendify. Do not put Lately code or docs into the Sendify repository. Do not change Sendify while working on Lately.

## Git and branching

Use GitHub Flow.

- Do the work in a pull request.
- Do not merge a pull request unless Samir merges it himself or clearly asks for it to be merged.
- Recommend [Conventional Commits](https://www.conventionalcommits.org/) (`feat:`, `fix:`, `docs:`, and similar).
- This repository is private: https://github.com/isaac-world/lately
- The commit that put these instructions on `main` is the only direct push allowed. It existed only so `main` could be created. Do not push later product work straight to `main`.

## Cost philosophy

Prefer low operational cost when planning later work and when the stack is chosen. Do not add vendors, hosting, or other services before Samir has chosen them. Do not choose a stack in this repository's docs.

## Open questions

Track these as GitHub issues. Do not close them by guessing:

- Authentication method
- Which catalog or search source(s) to use for title matches, links, and posters
- Exact auto-expire window for movies and music ("a couple of days")
- Technical stack

## Definition of done

A change is done when:

- The MVP requirements it touches are met
- Nothing from "Out of scope" was added
- Tests pass if tests exist for that change
- Docs are updated when behavior described in this file changes
- The change is in a pull request, and Samir has reviewed it before it is merged

Do not merge unless Samir merges it himself or clearly asks for the merge.
