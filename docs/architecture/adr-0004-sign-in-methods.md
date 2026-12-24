# ADR 0004: Sign-in methods

- Status: Accepted
- Date: 2026-11-21
- Updated: 2026-12-20
- Issues: [#9](https://github.com/isaac-world/lately/issues/9), [#2](https://github.com/isaac-world/lately/issues/2), [#17](https://github.com/isaac-world/lately/issues/17)

## Context

People need an account before they can have a profile. Issue [#9](https://github.com/isaac-world/lately/issues/9) asked how they create that account and sign in, and it blocked the accounts epic. On 2026-11-21 Samir chose the methods. On 2026-12-20 he chose the email method and the library for epic [#2](https://github.com/isaac-world/lately/issues/2).

## Decision

For now, sign-in methods are email, Google, and Apple only.

Phone numbers and SMS are not sign-in methods.

Email sign-in uses a password.

The library is ASP.NET Core Identity. Google and Apple come later as external logins on that same library. Keep operational cost low, and do not add a paid vendor.

Issue [#17](https://github.com/isaac-world/lately/issues/17) stores the User and Profile model on Identity and EF Core. Email-and-password sign-up and sign-in are on `/create-account` and `/sign-in`. Profile setup and edit is on `/profile` ([#16](https://github.com/isaac-world/lately/issues/16)). Google and Apple sign-in are not built yet.

## Alternatives considered

- Phone or SMS sign-in. Samir decided against it on 2026-11-21.
- Magic link or a one-time emailed code. Samir chose a password on 2026-12-20.
- A different auth library. Samir chose ASP.NET Core Identity on 2026-12-20.

## Consequences

- Sign-in screens, when they are built, offer email and password, Google, and Apple.
- No phone number field and no SMS provider are part of v1 sign-in.
- The API stores users with ASP.NET Core Identity on PostgreSQL. Password hashes stay in Identity. Google and Apple logins will use Identity's external login tables.
- The [C4 diagrams](c4-context.md) show Google, Apple, and email as sign-in providers. They do not specify the handshake. That belongs with the sign-in stories.
