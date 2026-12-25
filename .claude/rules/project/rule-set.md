# The rule set and the project's own rules

Source: `docs/roadmap.md` section 3 and
`docs/design/0001-architecture.md` section 4.3, decided by the
maintainer on 2026-12-09. The audit and re-sync rules settle `O40`,
decided on 2026-12-24.

Precedence
- A deviation or a reading recorded in `.claude/rules/project/` prevails
  over the module rule it names. No module says which of the two the
  reviewer follows, so this is the maintainer's decision for the
  project: the reviewer judges a change that relies on a recorded
  deviation or reading as a choice, against the record.
- A record of a deviation or a reading names the module rule it departs
  from or reads, and gives its reason.
- A deviation that is not recorded yet is proposed to the maintainer
  before any code relies on it, and is recorded, with its reason, in
  the change that first relies on it.

Synced modules
- The modules under `.claude/rules/core/`, `archetype/` and `overlays/`,
  and the `.sync-source` stamp, are what `tools/sync.ps1` of the
  claude-rules repository wrote. `core/workflow-core.md` forbids editing
  a module here; only a re-sync changes these files.
- Audit: at the handoff of each milestone that closes a phase, the
  implementer runs `tools/sync.ps1 -Target <this repository> -Check`
  from the claude-rules checkout and puts its output in the handoff
  summary. The audit writes nothing.
- A re-sync is a change of its own, which the maintainer approves, and
  never part of a milestone. It is made only between milestones, on a
  branch named `feature/rules-sync-<short-sha>`, the sha being the
  claude-rules commit it syncs from. It holds only what the script
  writes, and the `@import` lines of `CLAUDE.md` when the set changed.
  It is reviewed as any change is, and does not advance `Version`.
