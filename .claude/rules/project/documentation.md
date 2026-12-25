# Documentation kept with the code

Source: `docs/roadmap.md` section 3. The first three rules were decided
by the maintainer on 2026-11-30, the last on 2026-11-23.

- The `README` is kept current milestone by milestone. A milestone
  updates it, on its own branch, when it changes what a reader would do
  or see: a prerequisite, a command, a configuration value, or
  something a creator can now do. It describes only what is merged, and
  carries a status line naming the version the repository is at.
- The current state in `CLAUDE.md` is kept the same way. Each milestone
  sets it, on its own branch, to name that milestone as the last one
  merged and the version it sets, so the squash commit carries the
  update and nothing is committed to the default branch for it.
- Both updates are part of every milestone's scope without being listed
  in its "Delivers", and the reviewer checks them with the rest of the
  change.
- From `M16` on, a milestone that builds UI adds its design plan to
  `docs/design/0002-visual-direction.md` before building. `M14` and
  `M15` come before that document exists and are built unstyled.
