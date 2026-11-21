# ADR 0005: UI language

- Status: Accepted
- Date: 2026-11-21
- Issues: [#43](https://github.com/isaac-world/lately/issues/43), [#41](https://github.com/isaac-world/lately/issues/41)

## Context

Issue [#43](https://github.com/isaac-world/lately/issues/43) asked which languages the Lately web app supports in v1, and how a language is chosen. The first feature screens were waiting on that answer. On 2026-11-21 Samir decided.

## Decision

The Lately v1 UI is English only.

There is no language menu, no translation setup, and no language detection. User-facing text stays simple and literal so a later decision can translate it.

The language-menu rules described on issue [#43](https://github.com/isaac-world/lately/issues/43) and issue [#42](https://github.com/isaac-world/lately/issues/42) do not apply while this decision stands.

## Alternatives considered

- Follow the Sendify approach from 19 Nov 2026: on the first visit, use the first supported language from the browser's language list, fall back to English, and remember a language the user picks. That option included a compact language menu and native-speaker review for non-English text. It was not chosen for Lately v1.

## Consequences

- Do not add a language switcher, locale files, or a translation library unless Samir changes this decision.
- Sign-in and other shells do not reserve a language control.
- A future translation effort can start from the English strings. This ADR does not set up that structure in code.
