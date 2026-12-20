# Entity-relationship diagram

User and Profile are stored. Follow and Item are still planned. Issue [#17](https://github.com/isaac-world/lately/issues/17) added the first EF Core migration, `AddUserAndProfile`.

A user is an ASP.NET Core Identity account ([ADR 0004](adr-0004-sign-in-methods.md)). Email is unique. The password hash lives on the Identity user row. Google and Apple will attach later through `user_logins`. Phone number columns exist because Identity includes them; they are not a sign-in method.

A user has one profile. The profile is the follower-visible page of that user's items. Profiles are not visible to the whole world by default. Handle is unique. Display name is required. Bio is optional.

`CatalogMatch` is a search result, not a stored row. The catalog source is open ([#10](https://github.com/isaac-world/lately/issues/10)).

What the product has agreed for later tables, from `AGENTS.md`:

- A follow lets one user see another user's profile.
- An item has a media type (`music`, `movie`, `tv_series`, `game`, `book`), a title, an optional link, an optional poster, and a state (`Impressed`, `CurrentlyInto`, `Planning`).
- An item records when it was created and when it expires. Movies and music are short-term and expire after a couple of days. Books, TV series, and games are long-term and can stay for months. The exact short-term window is open ([#11](https://github.com/isaac-world/lately/issues/11)).

```mermaid
erDiagram
    users ||--|| profiles : "has"
    users ||--o{ user_logins : "external login"
    users ||--o{ user_claims : "claim"
    users ||--o{ user_tokens : "token"
    users ||--o{ user_roles : "role"
    roles ||--o{ user_roles : "assigned"
    roles ||--o{ role_claims : "claim"
    users ||--o{ Item : "adds"
    users ||--o{ Follow : "follower"
    users ||--o{ Follow : "followed user"

    users {
        uuid Id PK
        string Email UK
        string NormalizedEmail UK
        string UserName
        string NormalizedUserName UK
        string PasswordHash "nullable until a password is set"
        datetime CreatedAt
    }

    profiles {
        uuid Id PK
        uuid UserId FK,UK
        string DisplayName
        string Handle UK
        string Bio "optional"
        datetime CreatedAt
        datetime UpdatedAt
    }

    user_logins {
        string LoginProvider PK
        string ProviderKey PK
        uuid UserId FK
    }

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

Deleting a user deletes that user's profile, logins, claims, tokens, and role assignments.
