# Local backlog

> **Frozen on 2026-11-28.** Items 001–004 are kept as history and are not edited any more. New work items are GitHub issues; their numbering starts again at #1.

Used while GitHub is not available. One file per work item: `NNN-short-slug.md` (e.g. `001-play-a-round.md`), using the same fields as the GitHub issue template:

```markdown
# NNN: <title>

- **Mode:** human | pair | ai
- **Size:** S (≤ 2h) | M (≤ 4h) | L (≤ 6h, consider splitting)
- **Rules:** R1, R2...

## Context
<!-- What problem does this solve? Link the business rules and ADRs. -->

## Acceptance criteria
- [ ] **Given** ... **When** ... **Then** ...
```

Branch name: `feature/NNN-short-slug`. When GitHub is back, open the matching issues and reference them in the PRs.
