# Testing — the project's tools

Source: the plan of `M3`, which the maintainer approved on 2026-12-30.

- Test projects use `xunit.v3`, run on Microsoft.Testing.Platform,
  which `global.json` selects.
- A test asserts with xUnit's own `Assert`. No test project references
  an assertion library or a mocking library, so a test double is
  written by hand.
