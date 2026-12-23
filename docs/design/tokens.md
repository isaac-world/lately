# Design tokens

Lately's Dusk palette, type, spacing, radii, and Fresh arc logo. Tokens live once in [`src/lately-web/src/index.css`](../../src/lately-web/src/index.css). Components use the Tailwind names below. Do not put raw hex values in components.

Samir approved this brand slice for issue [#42](https://github.com/isaac-world/lately/issues/42): palette **Dusk**, headlines **Bricolage Grotesque**, body **Figtree**, logo mark **Fresh arc**.

Light is the default. Dark values apply under `prefers-color-scheme: dark`, which is the same condition as Tailwind's existing `dark:` variant. There is no theme toggle.

## Color

| Token | Tailwind | Light | Dark | Use |
| --- | --- | --- | --- | --- |
| `bg` | `bg-bg` | `#FAF9F7` | `#111113` | Page background |
| `surface` | `bg-surface` | `#FFFFFF` | `#1B1B1F` | Top bar, cards, sheets |
| `text` | `text-text` | `#1D1B20` | `#F3F1F6` | Primary text and the logo ring |
| `muted` | `text-muted` | `#5E5A66` | `#A9A5B3` | Secondary text |
| `accent` | `bg-accent`, `text-accent` | `#5445D8` | `#A79BFF` | Primary actions, links, logo dot and wordmark period |
| `accent-contrast` | `text-accent-contrast` | `#FFFFFF` | `#15112E` | Label on an accent fill |
| `border` | `border-border` | `#E3E0E8` | `#2D2C33` | Hairline dividers |
| `border-strong` | `border-border-strong` | `#8A8693` | `#7C7885` | Control outlines that need 3:1 contrast |
| `success` | `text-success` | `#17724A` | `#5FD39A` | Success text |
| `warning` | `text-warning` | `#8A5A00` | `#F0BC4E` | Warning text |
| `error` | `text-error` | `#B3261E` | `#FF8A80` | Error text |
| `status-impressed` | `text-status-impressed` | `#8F5F00` | `#F0BC4E` | Impressed state |
| `status-into-now` | `text-status-into-now` | `#0B63B8` | `#6DB8FF` | Currently into state |
| `status-planning` | `text-status-planning` | `#5E6476` | `#A9B0C2` | Planning state |

Status is never shown by color alone. Pair each status color with the state name.

## Contrast

Ratios below are WCAG 2 contrast against `bg` and `surface`. AA for normal text is 4.5:1. AA for large text and UI graphics is 3:1.

| Pair | Light on bg | Light on surface | Dark on bg | Dark on surface |
| --- | --- | --- | --- | --- |
| `text` | 16.23 | 17.07 | 16.82 | 15.31 |
| `muted` | 6.38 | 6.71 | 7.83 | 7.13 |
| `accent` | 6.20 | 6.52 | 7.88 | 7.17 |
| `accent-contrast` on `accent` | 6.52 | — | 7.62 | — |
| `success` | 5.63 | 5.93 | 10.12 | 9.21 |
| `warning` | 5.63 | 5.93 | 10.79 | 9.82 |
| `error` | 6.21 | 6.54 | 8.26 | 7.52 |
| `status-impressed` | 5.25 | 5.52 | 10.79 | 9.82 |
| `status-into-now` | 5.72 | 6.02 | 8.94 | 8.14 |
| `status-planning` | 5.61 | 5.90 | 8.69 | 7.91 |
| `border-strong` | 3.38 | 3.55 | 4.38 | 3.99 |
| `border` | 1.24 | 1.30 | 1.36 | 1.24 |

Every text and status color meets AA on both `bg` and `surface`. `accent-contrast` meets AA on `accent`. `border-strong` meets 3:1 for control outlines. `border` is a hairline divider and is not used as the only cue for a control.

## Type

| Role | Tailwind | Family | Size | Weight |
| --- | --- | --- | --- | --- |
| Title | `text-title`, `font-display` | Bricolage Grotesque | 28px | 600 |
| Body | `text-body`, `font-sans` | Figtree | 16px | 400 |
| Label | `text-label` | Figtree | 14px | 600 |
| Wordmark | Top bar | Bricolage Grotesque | Top bar | 600 |

Body text and text fields use 16px so mobile browsers do not zoom on focus. Both families are self-hosted with `@fontsource` packages under the SIL Open Font License. The app does not load fonts from an external CDN.

## Spacing

The spacing scale is 4px. Tailwind's default `--spacing` is `0.25rem`, so `p-1` is 4px, `p-2` is 8px, and so on.

| Token | Tailwind | Value | Use |
| --- | --- | --- | --- |
| `touch` | `min-h-touch`, `min-w-touch` | 48px | Minimum touch target |

## Radius

| Token | Tailwind | Value | Use |
| --- | --- | --- | --- |
| `field` | `rounded-field` | 12px | Text fields, menus, sheets |
| `button` | `rounded-button` | 20px | Buttons |

## Logo

The mark is **Fresh arc**: an open ring in `text` with an `accent` dot.

- Icon viewBox is `0 0 48 48`.
- Ring: `<circle cx="24" cy="24" r="15" fill="none" stroke="TEXT" stroke-width="6" stroke-linecap="round" stroke-dasharray="66 28.2" transform="rotate(-81 24 24)"/>`
- Dot: `<circle cx="13.4" cy="13.4" r="5" fill="ACCENT"/>`
- Wordmark: `lately` in Bricolage Grotesque semi-bold, with an accent-colored period.

Files in `src/lately-web/public`:

| File | Theme |
| --- | --- |
| `logo-icon-light.svg` | Light icon |
| `logo-icon-dark.svg` | Dark icon |
| `logo-wordmark-light.svg` | Light wordmark |
| `logo-wordmark-dark.svg` | Dark wordmark |
| `favicon.svg` | Icon; switches with `prefers-color-scheme` |

The top-bar logo uses the light and dark files with `dark:`. The wordmark images have `alt="Lately"`.

## App shell

The signed-in layout is one compact top bar row: logo on the leading side, account menu on the trailing side. On narrow screens, primary navigation collapses into a Menu button so the bar stays one row. Sign-in and create-account use a reduced shell with the logo only.

Shared list states live in `LoadingState`, `EmptyState`, and `ErrorState`. Layout uses CSS logical properties (`ms-`, `me-`, `ps-`, `pe-`, `start`, `end`).
