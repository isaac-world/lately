# C4 context

People use Lately to put music, movies, TV series, games, and books on a profile. Followers can see that profile. Profiles are not visible to the whole world by default.

Sign-in methods are email, Google, and Apple ([ADR 0004](adr-0004-sign-in-methods.md)). The email method and the auth library are still open, so this diagram does not show a handshake or an email vendor.

```mermaid
C4Context
    title System context for Lately
    Person(member, "Member", "Adds items to a profile and follows other people.")
    System(lately, "Lately", "Follower-visible profiles of music, movies, TV series, games, and books.")
    System_Ext(google, "Google", "Sign-in provider.")
    System_Ext(apple, "Apple", "Sign-in provider.")
    System_Ext(email, "Email", "Email sign-in. Password or magic link is still open.")

    Rel(member, lately, "Uses")
    Rel(lately, google, "Signs in with")
    Rel(lately, apple, "Signs in with")
    Rel(lately, email, "Signs in with")
```

The catalog used to match a typed title is open ([#10](https://github.com/isaac-world/lately/issues/10)). It is not drawn here.
