# ADR 0006: UI approach

- Status: Accepted
- Date: 2026-11-21
- Updated: 2026-12-20
- Issues: [#41](https://github.com/isaac-world/lately/issues/41), [#42](https://github.com/isaac-world/lately/issues/42)

## Context

Every Lately screen (sign-in, profile, follow, and add-item search) should share one layout, one spacing scale, and the same accessibility basics. Epic [#41](https://github.com/isaac-world/lately/issues/41) sets those rules. The approach follows the same kind of review that shaped another product's web app, and it does not copy that product's code or brand. The rules are in `AGENTS.md` under "UI and UX". Issue [#42](https://github.com/isaac-world/lately/issues/42) is the task that puts the tokens and the app shell in place.

On 2026-12-20 Samir approved the brand slice of that issue: the Dusk palette, Bricolage Grotesque for headlines, Figtree for body text, and the Fresh arc logo.

## Decision

The web UI uses Tailwind CSS and a small set of design tokens.

- Tokens are defined once in `src/lately-web/src/index.css` and listed in `docs/design/tokens.md`.
- Lately has its own colors. The approved palette is Dusk, with light and dark values.
- Headlines use Bricolage Grotesque. Body text uses Figtree at 16px. Both fonts are self-hosted from `@fontsource` packages (SIL Open Font License).
- Type uses a 3-step scale: title, body (16px), and label. Spacing uses a 4px scale. Fields use a 12px radius. Buttons use a 20px radius. Touch targets are at least 48px.
- The logo mark is Fresh arc. Icon and wordmark SVGs live in `src/lately-web/public`, with light and dark variants. The icon is the favicon.
- Dark colors follow `prefers-color-scheme: dark`, the same condition as the existing Tailwind `dark:` variant. There is no theme toggle.
- One compact top bar row: logo on the leading side, account menu on the trailing side. Signed-in identity and Sign out sit inside the account menu. On narrow screens, navigation collapses into a menu.
- Sign-in screens use a reduced shell with the logo only.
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
- Loading Bricolage Grotesque or Figtree from an external font CDN.

## Consequences

- Feature screens use the tokens in `src/lately-web/src/index.css` and the list in `docs/design/tokens.md`.
- Feature screens use the app shell from issue [#42](https://github.com/isaac-world/lately/issues/42): the top bar, account menu, routing layout, reduced sign-in shell, and shared loading, empty, and error states.
- Email-and-password registration is on `/create-account`, and email-and-password sign-in is on `/sign-in`. Both use the reduced logo-only shell. After sign-in, the account menu shows the display name and handle, Profile, and Sign out. When signed out, the menu offers Sign in and Create account.
- Profile setup and edit is on `/profile` inside the app shell. A signed-in user can set a display name, handle, and optional bio. A signed-out visitor sees a prompt to sign in.
- UI pull requests include screenshots at about 390px and 1280px wide.
- Do not add a component library to speed up a screen. Extend the tokens instead.
- Sendify code, brand colors, and token values stay out of this repository.
