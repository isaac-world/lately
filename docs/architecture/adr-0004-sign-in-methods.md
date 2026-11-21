# ADR 0004: Sign-in methods

- Status: Accepted
- Date: 2026-11-21
- Issues: [#9](https://github.com/isaac-world/lately/issues/9), [#2](https://github.com/isaac-world/lately/issues/2)

## Context

People need an account before they can have a profile. Issue [#9](https://github.com/isaac-world/lately/issues/9) asked how they create that account and sign in, and it blocked the accounts epic. On 2026-11-21 Samir chose the methods. The accounts epic ([#2](https://github.com/isaac-world/lately/issues/2)) still has to design the email flow and pick a library before any sign-in code is written.

## Decision

For now, sign-in methods are email, Google, and Apple only.

Phone numbers and SMS are not sign-in methods.

Two parts of email sign-in are still open, and they stay in epic [#2](https://github.com/isaac-world/lately/issues/2):

- The email method: a password, or a magic link / one-time emailed code.
- The library. One example is ASP.NET Core Identity with external Google and Apple logins. Another option is allowed. Keep operational cost low, and do not add a paid vendor unless Samir chooses one.

Do not implement authentication until that design is done.

## Alternatives considered

- Phone or SMS sign-in. Samir decided against it on 2026-11-21.

Password versus magic link, and the choice of library, were not decided. They are not rejected alternatives.

## Consequences

- Sign-in screens, when they are built, offer email, Google, and Apple.
- No phone number field and no SMS provider are part of v1 sign-in.
- The API and web app do not depend on an auth library yet. Adding one is part of epic [#2](https://github.com/isaac-world/lately/issues/2), in the pull request that designs it.
- The [C4 diagrams](c4-context.md) show Google, Apple, and email as sign-in providers. They do not specify the handshake. That waits on the library choice.
