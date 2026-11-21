# ADR 0001: Record architecture decisions

- Status: Accepted
- Date: 2026-11-21

## Context

Lately's decisions already live in `AGENTS.md`, the README, and GitHub issues. That is enough while the project is small, and it is easy to lose the reason for a choice once an issue is closed. People and coding assistants need one place that lists what was decided, what was set aside, and what is still open.

## Decision

Record each architecture decision that Samir has made as an ADR in `docs/architecture/`.

- File name: `adr-NNNN-title.md`, numbered in order.
- Each ADR has Status, Date, Context, Decision, Alternatives considered, and Consequences.
- Status is Accepted when Samir has made the decision. A later ADR can set an older one to Superseded and link to the replacement.
- The same pull request that changes a decision, a setup step, or the data model updates the matching ADR or guide.
- `docs/architecture/README.md` stays a complete index, with one line for every ADR, diagram, and guide.
- An open question stays an issue. It is listed in the index and does not get an ADR until it is decided.

`AGENTS.md` remains the working rules. ADRs record why those rules were chosen. They do not replace `AGENTS.md`.

## Alternatives considered

- Leave decisions only in `AGENTS.md` and GitHub issues. The rules stay findable, and the history of why a choice won does not.
- Use a wiki outside the repository. The docs would drift from the pull request that changed the code.

## Consequences

- A pull request that changes the stack, sign-in, the UI approach, local setup, deployment, or the data model includes the doc update.
- Closed issues [#12](https://github.com/isaac-world/lately/issues/12) and [#9](https://github.com/isaac-world/lately/issues/9) keep their discussion. The ADR is the short record.
- Open questions [#10](https://github.com/isaac-world/lately/issues/10) and [#11](https://github.com/isaac-world/lately/issues/11) stay open. This ADR does not answer them.
