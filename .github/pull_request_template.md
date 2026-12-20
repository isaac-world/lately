## Summary

## Docs

- [ ] If this changes a decision, a setup step, or the data model, the matching ADR or guide is updated in this pull request and [docs/architecture/README.md](docs/architecture/README.md) stays a complete index

## UI checklist

- [ ] Screen has one clear primary action, shown as a filled button
- [ ] Only design tokens from `src/lately-web/src/index.css` (no raw hex in components)
- [ ] Looks right in light and dark
- [ ] Contrast AA checked; status not shown by color alone
- [ ] Works at 200% font size (no clipping, layout reflows)
- [ ] Touch targets are at least 48px; text fields use 16px text; icon buttons have labels
- [ ] Lists have loading, empty, and error states; the empty state is specific and offers one action; the error says what to do
- [ ] Offline / slow network tested
- [ ] Animations are at most 500 ms (except a rare hero), eased, and disabled with reduce motion
- [ ] Checked at about 390px and 1280px wide; on narrow screens navigation collapses into a menu
- [ ] Copy is short, plain, and honest; UI copy is English only
- [ ] For a UI change, screenshots (about 390px and 1280px) are inline in this description
- [ ] No code or assets copied from GPL or unlicensed sources

Screenshots go inline in the pull request description via GitHub's image upload. Do not commit screenshot files.
