# ADR 0006: UI approach

- Status: Accepted
- Date: 2026-11-21
- Issues: [#41](https://github.com/isaac-world/lately/issues/41), [#42](https://github.com/isaac-world/lately/issues/42)

## Context

Every Lately screen (sign-in, profile, follow, and add-item search) should share one layout, one spacing scale, and the same accessibility basics. Epic [#41](https://github.com/isaac-world/lately/issues/41) sets those rules. The approach follows the same kind of review that shaped another product's web app, and it does not copy that product's code or brand. The rules are in `AGENTS.md` under "UI and UX". Issue [#42](https://github.com/isaac-world/lately/issues/42) is the task that still has to put the tokens and the app shell in place.

## Decision

The web UI uses Tailwind CSS and a small set of design tokens.

- Tokens are defined once in `src/lately-web/src/index.css` and listed in `docs/design/tokens.md`.
- Lately has its own colors.
- One compact top bar row: logo on the leading side, account menu on the trailing side. On narrow screens, navigation collapses into a menu.
- One clear primary action per screen, shown as a filled button.
- Minimum touch target 48px. Text fields use 16px text.
- Mobile web first: check every screen at about 390px and 1280px wide, and attach screenshots to UI pull requests.
- Every list has loading, empty, and error states.
- Menus, lists, and forms work with a keyboard and a screen reader, with visible labels and focus rings.
- Use CSS logical properties instead of hard-coded left/right.
- Follow Material 3, Apple HIG, and Fluent conventions where they agree.

The UI language is [ADR 0005](adr-0005-ui-language.md).

## Alternatives considered

- A large component library, such as MUI, Fluent UI React, or Material Web.
- Copying Sendify's brand colors or token values.

## Consequences

- Feature screens use the tokens and the shell from issue [#42](https://github.com/isaac-world/lately/issues/42). That issue is still open. `src/lately-web/src/index.css` currently only imports Tailwind, and `docs/design/tokens.md` is not in the repo yet.
- UI pull requests include screenshots at about 390px and 1280px wide.
- Do not add a component library to speed up a screen. Extend the tokens instead.
- Sendify code, brand colors, and token values stay out of this repository.
