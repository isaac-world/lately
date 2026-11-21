# Entity-relationship diagram

**Planned.** This is a sketch of the agreed v1 scope. It is not a schema.

`LatelyDbContext` has no entities and no migrations. Issue [#17](https://github.com/isaac-world/lately/issues/17) is where the User and Profile model will be defined. The first data-model pull request replaces this diagram with the real one.

What the product has agreed, from `AGENTS.md`:

- A user has an account and a profile. The profile is the follower-visible page of that user's items. This sketch does not add a Profile table.
- A follow lets one user see another user's profile.
- An item has a media type (`music`, `movie`, `tv_series`, `game`, `book`), a title, an optional link, an optional poster, and a state (`Impressed`, `CurrentlyInto`, `Planning`).
- An item records when it was created and when it expires. Movies and music are short-term and expire after a couple of days. Books, TV series, and games are long-term and can stay for months. The exact short-term window is open ([#11](https://github.com/isaac-world/lately/issues/11)).

Keys, column types, nullability, and delete behavior are not decided here. `CatalogMatch` is a search result, not a stored row. The catalog source is open ([#10](https://github.com/isaac-world/lately/issues/10)).

```mermaid
erDiagram
    User ||--o{ Item : "adds"
    User ||--o{ Follow : "follower"
    User ||--o{ Follow : "followed user"

    Item {
        string mediaType "music movie tv_series game book"
        string title
        string link "optional"
        string poster "optional"
        string state "Impressed CurrentlyInto Planning"
        datetime createdAt
        datetime expiresAt "short-term window is open"
    }

    Follow {
        string follower
        string followedUser
    }
```
