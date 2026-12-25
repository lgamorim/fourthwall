# Versioning

Source: `docs/roadmap.md` section 3. Settled by the maintainer on
2026-11-23 (`O13`).

- Each phase is one minor version. During a phase, `Version` in
  `Directory.Build.props` is `X.Y.0-preview.N`: `X.Y` is the version
  line the phase's heading gives in roadmap section 2, and `N` starts
  at 1 in each phase and advances once per merged milestone. A
  milestone sets its value on its own branch; `M1` sets
  `0.1.0-preview.1`.
- The milestone that closes a phase drops the suffix, so `Version` is
  `X.Y.0`, and its commit on the default branch gets an annotated tag,
  `vX.Y.0`.
- Phase 12 runs as `1.0.0-preview.N` and closes as `1.0.0`, tagged
  `v1.0.0`.
- There are no patch versions before `1.0.0`. The `x` in a phase
  heading (`0.1.x`) names the version line and nothing more.
- The tag that closes Phase 5, `v0.5.0`, is the MVP.
