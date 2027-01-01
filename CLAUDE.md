# Fourthwall

Fourthwall is the story creation tool for a text-based RPG in the
tradition of write-your-own-adventure gamebooks: a web editor in which
creators build a story as a directed graph of scenes, wire choices
between them, validate that the story works and play it through. It is
.NET end to end: a domain model, EF Core on PostgreSQL, and Blazor.

## Where things are decided

- `docs/roadmap.md` says what is built and in what order: scope, the
  milestones `M1` to `M72`, the workflow and the open decisions. Read it
  first.
- `docs/design/0001-architecture.md` says how it is built, and lists the
  decisions the maintainer has already made.
- Both are settled. Never reopen a settled decision, and never settle an
  open one silently: ask the maintainer. Anything neither document
  covers is not decided. Ask.

## Current state

- `M5` (rules across aggregates) is the last milestone merged. It set
  the version to `0.1.0-preview.5`.
- `Fourthwall.Domain` holds the `Scene` and `Story` aggregates and the
  domain services for the rules across them. The Application and
  Infrastructure projects are empty, and the host is a minimal app
  that only builds and starts.
- There is one test project, `Fourthwall.Domain.UnitTests`.

## Commands

```
dotnet build                          # zero warnings
dotnet test                           # after every change; integration tests need Docker
dotnet format --verify-no-changes     # enforced in CI
```

## Rule set

The modules below are copied from the maintainer's claude-rules
repository by `tools/sync.ps1`, which stamps its source commit and the
composition into `.claude/rules/.sync-source`. Never edit one here.

@.claude/rules/core/coding-standards.md
@.claude/rules/core/design-principles.md
@.claude/rules/core/architecture.md
@.claude/rules/core/testing-philosophy.md
@.claude/rules/core/workflow-core.md
@.claude/rules/overlays/workflow-solo.md
@.claude/rules/archetype/application.md
@.claude/rules/overlays/workflow-agent-review-solo.md
@.claude/rules/overlays/architecture-clean.md
@.claude/rules/overlays/architecture-areas.md
@.claude/rules/overlays/design-domain-model.md
@.claude/rules/overlays/design-cqrs.md
@.claude/rules/overlays/persistence-efcore.md
@.claude/rules/overlays/frontend-blazor.md

## Architecture areas

| Area | Paths | Overlays |
|---|---|---|
| Fourthwall | `src/Fourthwall.Domain/**`, `src/Fourthwall.Application/**`, `src/Fourthwall.Infrastructure/**`, `test/Fourthwall.Domain.*/**`, `test/Fourthwall.Application.*/**`, `test/Fourthwall.Infrastructure.*/**` | `architecture-clean.md`, `design-domain-model.md`, `design-cqrs.md` |

The host, `src/Fourthwall.Web`, and its test projects are in no area
(architecture section 4.1).

## Project rules

The project's own conventions and its deliberate deviations from the
modules are rule files in `.claude/rules/project/`. Claude Code loads
them without an import, and a deviation or a reading recorded there
prevails over the module rule it names.

- `workflow.md`: milestones, the plan step, the handoff summary.
- `versioning.md`: `Version`, phase close and tags.
- `documentation.md`: the `README`, this file's current state, design
  plans.
- `rule-set.md`: precedence, deviations, the audit and re-sync of the
  synced modules.
- `domain.md`: readings of the modules for the Domain layer and its
  tests.
- `testing.md`: the test framework, and no assertion or mocking
  library.

## Constraints an agent would not guess

- Strict TDD: a failing test before any production code, and
  `dotnet test` after every change.
- Never commit to the default branch, `master`. All work happens on the
  milestone's `feature/` branch.
- A milestone's plan needs the maintainer's approval before its branch
  exists or any file is written.
- Under `src/`, only the host, `Fourthwall.Web`, references
  `Fourthwall.Infrastructure`.
- Integration tests need a running Docker engine.
