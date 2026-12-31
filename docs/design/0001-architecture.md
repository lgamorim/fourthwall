# Fourthwall — Architecture

**Status:** Settled. The maintainer declared this document settled on 2026-12-09; development has not started · **Date:** 2026-11-20

*Fourthwall* is the invisible boundary between a story and its audience. This tool exists so creators can build worlds that readers step through, one choice at a time.

## 0. How to use this document

This document says how Fourthwall is built. The roadmap (`docs/roadmap.md`) says what is built and in what order, and is the one to read first.

- **This document is settled.** The maintainer declared it and the roadmap settled on 2026-12-09; until then both were living drafts. A later decision is still recorded here, with its date.
- **Section 3** lists decisions the maintainer has already made. They are settled: do not reopen them without the maintainer asking.
- **Section 6** is a *proposal* for the game rules. Nothing in it is approved until the maintainer approves it (see `O1`).
- **Open decisions** (`O1` onwards) are listed in roadmap section 5, each with a proposed default. Never settle one silently: ask the maintainer.
- **This document names no milestone and no phase.** Where timing matters it says which feature a thing arrives with; the roadmap says when.
- Anything neither document covers is not decided. Ask.
- Statements about how a library behaves (EF Core, Npgsql, ASP.NET Core Identity, Blazor, the graph library) are design intent, not verified fact. Verify each against the documentation of the version actually pinned before relying on it.

## 1. Vision

Build the story creation tool for a text-based RPG in the tradition of write-your-own-adventure gamebooks. Every choice branches, every branch has consequences, and the whole story is a directed graph of scenes. The tool is where that graph is made: a hosted, multi-creator web editor in which creators design scenes, wire choices between them, attach an image to each scene, define the game's rules and combat encounters, validate that the story works, and play it through before a player ever sees it.

The tool is delivered in three tiers: an MVP, then v1, then whatever is taken up after v1. The roadmap (`docs/roadmap.md`) says what each holds.

Outcomes for the MVP:

- One creator, on localhost, designs a complete branching story on an interactive canvas, with scenes as nodes and choices as links, without touching a text file or a database.
- The story is divided into chapters that the reader sees, and the canvas shows one chapter at a time, so a long story stays readable.
- The story is validated on demand: one entry point, no unreachable scenes, no dead ends that are not deliberate endings, at least one path to an ending, and every image reference resolved.
- The creator can read the story as a reader would (preview), inside the editor.

Outcomes for `v1.0.0`, on top of the MVP:

- Every story is validated continuously as it is edited, and every rule reference is resolved.
- A story carries game rules: stats, inventory, flags, conditional choices, dice checks, and card- and dice-based combat encounters, all authored in the tool.
- A creator can play a story with the full rules applied (playtest), inside the editor.
- Several creators share a story with roles, on a hosted server. Each sees the others' saved changes as they happen, and conflicting edits to the same scene are detected, never silently overwritten.
- A finished story exports as a self-contained package that a future player-facing game can load, and imports back.

## 2. Landscape and positioning

| Tool | Approach | Gap Fourthwall fills |
|---|---|---|
| Twine | Visual passage graph, HTML export | No typed model, no structural validation, no rules engine |
| Ink / Inky | Script-first language with a runtime | Branching structure is implicit in a script, not a graph you edit |
| Yarn Spinner | Script-first dialogue trees for game engines | Same as Ink; aimed at dialogue inside another game |
| Articy:Draft | Commercial narrative design suite | Heavyweight, proprietary format |

Where Fourthwall differs:

1. **Graph-first.** The graph is the primary artifact: authored visually, stored relationally, and validated with real graph algorithms rather than lint rules over text.
2. **.NET end to end.** Domain, persistence, validation, rules engine and UI are all C#. There is no custom scripting language and no JavaScript framework.
3. **Rules are data, not script.** Conditions, effects, dice checks and encounters are structured values the tool can validate and simulate, not code a creator writes.
4. **Built for one game.** This is not general narrative middleware. The model matches what the Fourthwall RPG needs and nothing more.

## 3. Decisions already made

The maintainer made these on 2026-11-20, unless a row gives a later date. They are the fixed inputs to everything below.

| # | Decision | Choice |
|---|---|---|
| `D1` | Rule set | claude-rules, application archetype, solo workflow |
| `D2` | Agent review | `workflow-agent-review-solo`: a separate reviewer agent reads each feature branch before the maintainer approves the squash-merge |
| `D3` | Architecture overlay | `architecture-clean`, one area named `Fourthwall`. `architecture-areas` was added on 2026-12-09, so that the architecture and design overlays bind that area and not the host (section 4.1) |
| `D4` | Design overlays | `design-domain-model` and `design-cqrs` |
| `D5` | Database | PostgreSQL, one server database for all stories |
| `D6` | Data access | EF Core (`persistence-efcore`) |
| `D7` | Graph engine | A graph library, behind an Application-layer interface; no hand-written graph algorithms. Which library is not decided here: the maintainer chooses it when the analyzer interface is designed, before the adapter is built (`O27`; that timing was decided on 2026-12-09). Changed on 2026-11-30; it named a library |
| `D8` | UI | Blazor (`frontend-blazor`); the editor, library and playtest pages use Interactive Server; account pages and the administration area stay static SSR |
| `D9` | Target framework | `net10.0` only |
| `D10` | Deployment | One hosted multi-user server. A solo creator runs the same app on localhost and signs in like anyone else. There is no separate offline mode |
| `D11` | Sign-in | ASP.NET Core Identity local accounts (email and password) |
| `D12` | Registration | By invitation only. The first account on an empty server registers freely and becomes the administrator. Every later account needs an invitation the administrator issues: a single-use link with an expiry, tied to an email address. No email is sent in v1, so the administrator passes the link on, and there is no email confirmation and no password reset by email. Changed on 2026-11-24; it was open self-registration |
| `D13` | Accounts code | The Identity user type, its own `DbContext`, and the account pages live in the host project. The Domain knows a creator only as a `Guid` |
| `D14` | Multi-creator model | Shared stories with roles. Other creators' saved changes appear live. Two conflicting edits to the same scene are detected and the later one is asked to reload. No live cursors, no simultaneous merging |
| `D15` | Roles | Owner, Editor, Viewer |
| `D16` | Aggregates | `Scene` is its own aggregate. `Story` is a small root holding title, start scene, chapters (`D23`) and members |
| `D17` | Image storage | Files in a configured server folder, named by content hash, behind an Application-layer interface. The database stores only references |
| `D18` | Story package | Export and import as a zip holding a versioned JSON manifest plus the image files |
| `D19` | Play scope | In-editor preview and playtest only. A player-facing game is not part of v1 |
| `D20` | Game rules | This document proposes a concrete rule set (section 6); the maintainer approves it before its phase starts |
| `D23` | Chapters | A story is divided into ordered chapters that the reader sees, each with a number and an optional title. Every scene belongs to exactly one chapter, and a new story starts with one. A chapter is an entity inside the `Story` aggregate. The canvas shows one chapter at a time. Decided on 2026-11-24. A chapter's number is its place in the order: it is never typed and never stored, so moving a chapter renumbers the rest, and it is shown wherever the chapter is named. The title is optional: a chapter with one is shown as "Chapter 3: The Crossing" and one without as "Chapter 7", and a title that is given is non-blank and bounded in length. Decided on 2026-11-30. A level above chapters, parts that group consecutive chapters and are numbered and titled as chapters are, was considered on 2026-11-30 and left as a post-v1 candidate; it can be added by a migration that groups the existing chapters, and the package format can gain it (section 5.10) |

`D21` and `D22`, which set the release tiers and the MVP line, were made later and are in the roadmap.

## 4. Rule set composition

The new repository takes its conventions from the maintainer's claude-rules repository. Read every imported module before writing code; they bind all work and this document only summarizes how they shape the design.

### 4.1 Modules

| Kind | Module | Why |
|---|---|---|
| core | all five | Always |
| archetype | `application` | Single deployable |
| workflow | `workflow-solo` | One contributor, no pull requests |
| workflow | `workflow-agent-review-solo` | `D2` |
| architecture | `architecture-clean` | `D3` |
| architecture | `architecture-areas` | The host is outside the area (below) |
| design | `design-domain-model` | `D4` |
| design | `design-cqrs` | `D4` |
| persistence | `persistence-efcore` | `D6` |
| frontend | `frontend-blazor` | `D8` |

`architecture-areas` is imported because the overlays whose names start with `architecture-` or `design-` apply to part of the repository and not to all of it. The three layer projects and their test projects are the one area, `Fourthwall`. The host, `Fourthwall.Web`, and its test projects are in no area. Most of the accounts code the host holds (the Identity pages, invitations, the accounts lookup service) has no handlers and makes no call into Application, and without this overlay `design-cqrs` and `design-domain-model` would bind it. Those overlays still bind the host in its dealings with the area: the one call into Application, the query after a command, the `catch` that translates a domain exception. That includes the administration pages where they call the administration use cases (section 5.5). `CLAUDE.md` carries the table the overlay requires:

```markdown
## Architecture areas

| Area | Paths | Overlays |
|---|---|---|
| Fourthwall | `src/Fourthwall.Domain/**`, `src/Fourthwall.Application/**`, `src/Fourthwall.Infrastructure/**`, `test/Fourthwall.Domain.*/**`, `test/Fourthwall.Application.*/**`, `test/Fourthwall.Infrastructure.*/**` | `architecture-clean.md`, `design-domain-model.md`, `design-cqrs.md` |
```

The paths name each project, because a glob such as `src/Fourthwall.*/**` would take in the host. Decided on 2026-12-09; before that, this document listed the overlay as not needed.

Not imported, and why:

- `architecture-vertical-slice`: the alternative to `architecture-clean`, which the maintainer declined (`D3`).
- `architecture-modular-monolith`: an overlay added on top of either, for business modules that each own their tables. Declined: encounters and playtests read scenes directly, so the parts do not separate into such modules.
- `architecture-microservices`: not applicable. The application is one deployable, built from one repository.
- `design-event-driven`: nothing in v1 reacts to another part's committed state through integration events. Live updates between creators are a UI concern handled in the host (section 5.7). Because neither this overlay nor `design-event-sourcing` is imported, `design-domain-model` says the area has **no domain event types**.
- `design-event-sourcing`: declined (`D4`).
- `persistence-dapper`, `frontend-mvc`, `benchmarks`, `workflow-team`, `workflow-agent-review-team`, the Unity modules: not applicable.

### 4.2 Syncing

From the claude-rules checkout:

```powershell
./tools/sync.ps1 -Target <path-to-new-repo> -Profile application-solo -Add workflow-agent-review-solo,architecture-clean,architecture-areas,design-domain-model,design-cqrs,persistence-efcore,frontend-blazor
```

`-Add` makes the result a composition, so the script copies no profile manifest and prints the `@import` lines to paste into the new repo's `CLAUDE.md`. Commit the copied modules together with `.claude/rules/.sync-source`. Audit later with `-Target <path> -Check`.

The reviewer agent is `.claude/agents/code-reviewer.md`, adapted from claude-rules' `.claude/rules/templates/reviewer-subagent.md`. Adding it is a change of its own, never part of another change, and the maintainer pins its model and effort (`O15`).

### 4.3 What the modules require of this design

These are the rules that most constrain the architecture. The modules themselves are authoritative.

- **Layers are projects** (`architecture-clean`): `Fourthwall.Domain` references nothing and has no package references; `Fourthwall.Application` references Domain and no I/O package; `Fourthwall.Infrastructure` references Application; among the projects under `src/`, only the host references Infrastructure. Every hand-written Infrastructure type is `internal` except the one registration class.
- **Domain is pure**: no I/O, no clock, no `async`, no `Task`. Time arrives as a `DateTimeOffset` argument that a use case read from `TimeProvider`.
- **One call per UI event**: host code makes one call into Application and translates the result. Under `design-cqrs` with Blazor, a component that ran a command then runs the query for the state it changed.
- **Commands and queries** (`design-cqrs`): every use case is one or the other. Types are `<UseCase>Command`, `<UseCase>Query`, `<UseCase>Response`, `<UseCase>Handler` with one `HandleAsync`. No mediator, no bus; handlers are called directly and never call each other. An Application I/O interface is a write interface or a read interface, never both. A use case that is a single call to such an interface has no handler.
- **Queries load no entity**: a query reads through the `DbContext` and projects into its response with `Select`, inside the read-interface implementation.
- **Aggregates** (`design-domain-model`): changed only through their root, loaded and saved whole, referring to each other by id. No bulk or in-place update writes an aggregate's rows.
- **Value objects** are `sealed record` classes with get-only properties and one constructor that enforces their invariants. **Entities** are classes with no equality members and private setters.
- **Domain exceptions**: one `sealed class <Rule>Exception` per invariant, derived directly from `Exception`. Only a component or endpoint translates one, in a `catch` naming that type.
- **EF Core** (`persistence-efcore`, with the Blazor overlay): mapping lives in the `DbContext` or in `IEntityTypeConfiguration<T>` types, never in attributes on domain types; contexts are short-lived and come from `IDbContextFactory<T>`; migrations are generated output in a folder `.editorconfig` marks `generated_code = true`; anything asserting provider behavior is tested against real PostgreSQL in Testcontainers.
- **Blazor** (`frontend-blazor`): render mode is chosen per page, with the reason stated in the commit; scoped services are per circuit; JS interop only from `OnAfterRenderAsync` or event handlers; `EditForm` with a dedicated model for forms; component styles in `<Name>.razor.css`.
- **Application archetype**: no `dotnet pack`; XML docs only where intent is not obvious; configuration from `appsettings*.json`, environment and user-secrets.

Two deliberate deviations from the imported rules are planned: the play surface calls the Domain playthrough engine directly (section 5.9), and the editor session runs a command and then its queries on behalf of the components, as well as the several queries one event needs (section 5.7). If another becomes necessary, propose it to the maintainer and record it, with its reason, as a rule of the project's own (below).

The project's own rules live in `.claude/rules/project/`, where `core/workflow-core.md` has a project record a convention it establishes. They are Markdown rule files by subject: one with no `paths:` frontmatter holds for the whole repository, and one that governs only some of the files names them in a `paths:` list. The folder holds the project's conventions and its deliberate deviations, so that the reviewer can cite the first and judges the second as choices. The conventions this document states with no module behind them are each recorded there by the change that first applies them; the roadmap lists which they are. A deviation or a reading recorded there prevails over the module rule it names: no module says which of the two the reviewer follows, so that is the maintainer's decision for this project, and each handoff summary restates the deviations its change relies on (decided on 2026-12-09). Until 2026-12-09 this document had `CLAUDE.md` record them. Claude Code loads the files without an import, `workflow-agent-review-solo` puts them within the reviewer's authority, and a sync neither writes nor audits them. What a module has the project state in `CLAUDE.md`, such as the areas table of section 4.1, stays in `CLAUDE.md`. Decided on 2026-12-09.

## 5. Architecture

### 5.1 Solution layout

```
fourthwall/
├─ Fourthwall.slnx
├─ Directory.Build.props            # net10.0, Nullable, TreatWarningsAsErrors, style enforcement, Version, IsPackable=false
├─ Directory.Packages.props         # central package versions
├─ global.json
├─ .editorconfig
├─ CLAUDE.md
├─ compose.yaml                     # PostgreSQL for local development
├─ .claude/
│  ├─ rules/                        # synced from claude-rules (section 4.2)
│  │  └─ project/                   # the project's own rules (section 4.3)
│  └─ agents/code-reviewer.md
├─ docs/roadmap.md                  # scope, milestones, workflow, open decisions
├─ docs/design/
│  ├─ 0001-architecture.md               # this document
│  ├─ 0002-visual-direction.md           # written with the visual direction
│  ├─ 0003-game-rules.md                 # the approved rules, written before they are built
│  └─ 0004-story-package-format.md       # written with package export
├─ src/
│  ├─ Fourthwall.Domain/
│  ├─ Fourthwall.Application/
│  ├─ Fourthwall.Infrastructure/
│  └─ Fourthwall.Web/               # the host: Blazor UI, accounts, composition root
└─ test/
   ├─ Fourthwall.Domain.UnitTests/
   ├─ Fourthwall.Application.UnitTests/
   ├─ Fourthwall.Infrastructure.UnitTests/        # the graph adapter, which needs no database
   ├─ Fourthwall.Infrastructure.IntegrationTests/ # PostgreSQL in Testcontainers; image store on a temp folder
   ├─ Fourthwall.Web.UnitTests/                   # bUnit and the canvas state classes
   └─ Fourthwall.Web.IntegrationTests/            # the host over real PostgreSQL
```

Add each test project in the change that puts the first test in it, not before. The host project is the exception among the `src` projects to starting empty: it exists from the scaffolding on as a minimal app that only builds and starts, so that `dotnet ef` has a host to use as its startup project from the first migration (section 5.6), as `persistence-efcore` requires. The web shell later turns it into the Blazor Web App. Decided on 2026-11-30.

### 5.2 Layers

```
┌────────────────────────────────────────────────────────────────┐
│ Fourthwall.Web (host)      Blazor pages and components, canvas, │
│                            accounts (Identity), image endpoint, │
│                            live-update broadcaster, DI root     │
├────────────────────────────────────────────────────────────────┤
│ Fourthwall.Infrastructure  EF Core DbContext and mappings,      │
│                            migrations, read and write           │
│                            implementations, graph adapter,      │
│                            file-system image store, package I/O │
├────────────────────────────────────────────────────────────────┤
│ Fourthwall.Application     command and query handlers, read and │
│                            write interfaces, response records,  │
│                            validation, statistics               │
├────────────────────────────────────────────────────────────────┤
│ Fourthwall.Domain          Story, Scene, Rulebook, Playthrough, │
│                            value objects, domain services,      │
│                            domain exceptions — no dependencies  │
└────────────────────────────────────────────────────────────────┘
```

Application exposes `AddFourthwallApplication` and Infrastructure exposes `AddFourthwallInfrastructure`. The host calls both and registers no type of the area itself.

### 5.3 Domain model

The guiding principle: **incomplete is not corrupt.** A story under construction is legitimately unfinished, so the model refuses only states that can never be valid (an ending with a way out, a choice with a blank label) and leaves completeness (a choice scene with one choice, no start scene yet) to validation.

**Aggregates**

| Root | Holds | Notes |
|---|---|---|
| `Story` | title, start scene id, chapters, members | Small on purpose (`D16`). `StoryMember` (creator id, role) is an entity inside it: only the story adds, changes and removes members. Exactly one Owner at all times. `Chapter` (id, optional title, place in the reader-facing order, which gives its number) is an entity inside it too (`D23`): only the story adds, renames, reorders and removes chapters, and it always has at least one |
| `Scene` | story id, chapter id, kind, title, narrative text, image reference (and, with image alt text, its alternative text), outcome, its outgoing transitions | One per scene. Has its own version, so creators editing different scenes never conflict. The narrative text is plain text in paragraphs, with no formatting marks (`O19`). `Choice` is an entity inside it, with an id, a label, a target scene id and its place in the reader-facing order |
| `ScenePlacement` | scene id, x, y | Where a scene sits on the canvas. Kept apart from `Scene` so dragging a node never conflicts with editing its text. One layout for every creator of the story, last writer wins (`O2`, settled on 2026-12-09) |
| `StoryImage` (indicative) | story id, image reference, size in bytes | Which story holds which image (section 5.6). Whether it is an aggregate of its own is open (`O30`) |
| `Rulebook` | the story's stat, item, flag and card definitions and starting values | One per story. Added with the game rules; shape depends on `O1`, and when one comes to exist for a story is `O34` |
| `Playthrough` | current scene, stat values, inventory, flags, deck, history | The playthrough engine. It is not an aggregate: it is never stored in v1 and lives for one preview or playtest, so nothing loads or saves it. It is listed here because it is the other Domain type with state of its own; which of the kinds of domain type `design-domain-model` lists it is, is open (`O36`). Introduced with preview, given its rules with playtest (section 5.9) |

Ids are `Guid` unless a rule constrains one (`O10`). A creator is a `Guid` and nothing else (`D13`).

**Scene kinds**

- **Choice** offers the reader two or more choices, each leading to another scene.
- **Linear** flows into exactly one follow-up scene.
- **Ending** stops the story and carries an outcome: Death, Victory, or Other with a label.
- **Encounter** (proposed, section 6.5) is a combat with a victory target, a defeat target and optionally an escape target.

A scene enforces its shape: only a Choice scene holds choices, only a Linear scene has a follow-up, an Ending always has an outcome and never a way out. Changing a scene's kind discards the transitions the new kind cannot carry. A new scene is a Choice scene with no choices (`O41`, settled on 2026-12-30).

**Value objects** (indicative): `StoryTitle`, `ChapterTitle`, `ChoiceLabel`, `EndingOutcome`, `ImageReference`, `PlayableStory` (section 5.9), and, with the game rules, the rule values `Condition`, `Effect`, `DiceExpression`.

**Rules that span aggregates.** Because scenes are separate aggregates, five rules cannot live inside one root. Per `design-domain-model`, each is a domain service: a static class named for the operation, taking the aggregates as arguments.

- A choice or follow-up may only target a scene of the same story.
- A story's start scene must be a scene of that story.
- A scene's chapter must be a chapter of its story.
- Removing a chapter depends on the scenes that belong to it (`O26`).
- Deleting a scene removes every transition that targets it, and clears the story's start scene if it was the start. The handler loads each affected scene, changes it through its root, and saves them all in one transaction.

Foreign keys back these up in the database, so a race between two creators (one deletes a scene while another links to it) fails the second save instead of leaving a dangling link. What that failed save becomes for the creator is open (`O29`).

**Deleting a story** removes many aggregates at once. The handler opens one transaction and asks each write interface in turn to delete everything of that story: its placements, its scenes, its image records and the story itself. The order follows the foreign keys and is settled in the plan, which also says how the one loop is broken: the story points at its start scene while every scene points at its story. Apart from the `Story` itself, which the handler loads to ask whether the creator may delete it (section 5.5), nothing is loaded; each aggregate is deleted whole, by the interface that owns its kind. The maintainer reads `design-domain-model` as forbidding bulk updates of an aggregate's rows, not the deletion of many whole aggregates in one statement (decided on 2026-11-27); a rule file in `.claude/rules/project/` records the reading (section 4.3). Foreign keys between aggregates do not cascade, so per-story data that a later change adds and `DeleteStory` forgets makes the delete fail instead of leaving rows behind. Cascades stay inside an aggregate: a scene's transitions, a story's chapters and members.

**The trash** changes what deleting means once it arrives. Deleting a scene or a story then moves it to the trash, where it takes no part in anything that reads the story (the map, the lists, search, statistics, the exports, validation, preview), except as `O22` decides for the image a trashed scene held, and only deleting it for good removes its rows, by the paths described above. What the trash keeps of a scene is `O22`.

### 5.4 The story graph and validation

Scenes are nodes; choices, follow-ups and encounter outcomes are directed edges. The graph is a general directed graph, not a DAG: gamebooks legitimately loop, so cycles are legal and analyzed. Chapters do not divide it: every rule below is judged over the whole story, whichever chapters its scenes are in.

Structural validity:

| # | Rule | Severity |
|---|---|---|
| 1 | The story has a start scene | Error |
| 2 | Every scene is reachable from the start scene | Error |
| 3 | Every scene's outgoing transitions match its kind: Choice at least two, Linear exactly one, Ending none, Encounter a victory and a defeat target. With the game rules, a check choice has a success and a failure target, and a table choice has a target for every result range, the ranges covering every total exactly once | Error |
| 4 | At least one ending is reachable from the start | Error |
| 5 | Every scene can still reach some ending; a loop with no exit is flagged | Warning |
| 6 | Every scene image reference resolves to a stored image, and every stored image of the story is used. What "stored" means is open (`O31`) | Error for a missing image; Warning for an unused one, which arrives with the image library |
| 7 | Every condition, effect, check and encounter refers to a stat, item, flag or card the rulebook defines, and every visited-scene condition to a scene that exists (with the game rules) | Error |
| 8 | The rulebook is consistent: starting values within their bounds, a health stat designated when the story has an encounter or a death effect, a non-empty starting deck when the story has an encounter (with combat) | Error |
| 9 | No chapter is empty | Warning |
| 10 | Every scene image has alternative text (with image alt text) | Warning |

Rules 2, 4 and 5 are reachability questions: forward from the start, and backward from the set of endings. Structural validation treats every transition as traversable whatever its condition. Whether a story is completable *under its rules* is what playtest is for; v1 does not analyze it statically (`O7`).

A validation result is a typed report: rule, severity, message, and the ids of the scenes, choices and chapters at fault, so the UI can mark them and navigate to them. A rule that cannot be meaningfully evaluated (reachability without a start scene) is skipped, since another rule already reports the cause.

How it fits the layers:

- Validation is a **query**. It loads no entity; it reads a structural snapshot of the story (chapters, scene ids, kinds, transitions, image references) through a read interface.
- Graph questions go through one Application interface (indicative name `IStoryGraphAnalyzer`) implemented by an `internal sealed` adapter over the graph library in Infrastructure (`D7`). No type of that library appears in Application or the host. The single-implementation interface is justified as layer isolation of a third-party library; say so in the handoff summary of the change that introduces it.
- The rule logic itself is plain Application code over the snapshot and the analyzer, unit-tested with no database. In those tests the analyzer is a double that gives the answers each test states: no graph algorithm is written for tests either (`D7`). That the answers themselves are right is proved by the story corpus, run through the real adapter and the real rules (section 7).

The same analyzer serves auto-layout (depth from a chapter's entry scenes), statistics, and the DOT and Mermaid exports. Where auto-layout runs, and whether its depth counts paths that leave the chapter, is open (`O32`).

### 5.5 Application

Every use case is a command or a query. The catalogue below is indicative; names and exact boundaries are settled in each milestone's plan.

| Area | Commands | Queries |
|---|---|---|
| Library | `CreateStory`, `RenameStory`, `DeleteStory`, `DuplicateStory` | `ListStories` |
| Scenes | `AddScene`, `SetSceneTitle`, `EditSceneText`, `ChangeSceneKind`, `DeleteScene`, `SetStartScene` | `GetStoryMap`, `GetSceneDetail`, `SearchScenes` |
| Chapters | `AddChapter`, `RenameChapter`, `MoveChapter`, `RemoveChapter`, `MoveSceneToChapter` | (chapters arrive with `GetStoryMap` and the scene list) |
| Transitions | `AddChoice`, `RelabelChoice`, `RetargetChoice`, `MoveChoice`, `RemoveChoice`, `SetFollowUp`, `ClearFollowUp` | — |
| Images | `AttachSceneImage`, `ClearSceneImage`, `RemoveStoryImage` | `OpenSceneImage`, `ListStoryImages` |
| Canvas | `PlaceScene`, `AddSceneAt`, `RelayoutChapter` | (positions arrive with `GetStoryMap`) |
| Trash | `RestoreScene`, `RestoreStory`, `DeleteSceneForGood`, `DeleteStoryForGood` | `ListTrash` |
| Checking | — | `ValidateStory`, `GetStoryStatistics`, `ExportStoryGraph` |
| Members | `AddStoryMember`, `ChangeMemberRole`, `RemoveStoryMember`, `TransferOwnership` | `ListStoryMembers` |
| Administration | `RemoveCreator` | `ListStorageByOwner` |
| Rules | rulebook and encounter editing commands | `GetRulebook` |
| Play | — | `GetPlayableStory` |
| Package | `ImportStoryPackage` | `ExportStoryPackage` |

Cross-cutting rules for every use case:

- **Authorization is enforced below the host, never only in components.** Every command and query takes the acting creator's id. A command's handler loads the `Story` and asks it whether this creator may do this, from the first command written: a Viewer is refused by every command long before the product can create one. The refusal is a domain exception: membership and roles are the `Story`'s own state, and the `Story` is the type that refuses. That is the maintainer's reading of `design-domain-model`, and a rule file in `.claude/rules/project/` records it (decided on 2026-12-09). A command that acts on no existing story (creating one, importing a package) has no such check and needs only a signed-in creator (for importing, settled on 2026-12-09 under `O16`). A query filters by membership and returns nothing for a non-member: every read-interface method that reads a story's data from the database takes the creator's id as a required parameter, its contract in Application says so, and the filter is one predicate of the query itself, in the implementation. A query that only some roles may run (package export, which a Viewer never has and an Editor has if `O16` says so, and whatever `O4` withholds from a Viewer) names those roles in the same predicate and returns nothing to a member without one; the host does not offer its control to that role. The image-store read interface is the exception to the parameter: it opens a file by its reference and knows no creator, so the handler that uses it first checks membership through a method that does. That holds for a query that is a single call and so has no handler (`design-cqrs`), which is why the rule cannot be "in Application" alone. Page-level `[Authorize]` is a convenience on top. Decided on 2026-11-27.
- **The administration use cases are the one exception.** A small, named group serves the server administrator: `RemoveCreator`, which does to a creator's stories and memberships what `O24` decides, and `ListStorageByOwner`. They take no acting creator and check no membership, because the administrator is a member of none of those stories and the area does not know what an administrator is (`D13`). Their contract in Application says the caller must be the server administrator. The host establishes that, as it establishes the creator's id for every other use case, and only the administration pages call them. Decided on 2026-11-30.
- **Conflict detection.** Each aggregate root carries a version, except `ScenePlacement` (the end of this item). A command that edits a scene carries the version the creator's edit was based on; which other commands carry one is open (`O33`). If the stored version differs, the command fails with a conflict the component translates into a "this scene was changed, reload" prompt. The database concurrency check closes the remaining race (`O11`). Both failures are one exception type declared in Application: a `sealed class` deriving directly from `Exception`, one type for every aggregate, carrying which aggregate was stale. A handler throws it when the versions differ, and the write-interface implementation throws it when the database check fires, in place of EF Core's own error. Only a component translates it, in a `catch` naming the type, as with a domain exception. No rule module supplies this convention, so a rule file in `.claude/rules/project/` records it (section 4.3). Decided on 2026-11-27. Canvas placement is the exception: last writer wins (`O2`).
- **Other failures are not yet defined.** What a command does when the story or scene it names no longer exists, what a foreign-key violation at save becomes, and how a refusal that is not a domain invariant is reported (an upload the image store refuses, the storage quota, an image still in use, a malformed package) are open (`O29`). Until they are settled, only a domain exception and the conflict above have a defined type.
- **A command returns nothing, or the id of what it created.** The editor session, or the component on a page that has none, then runs the query for what changed.
- **`CancellationToken` on every handler**, threaded through to EF Core.

### 5.6 Infrastructure

- **PostgreSQL through EF Core.** One `internal` `DbContext` for the area, obtained from `IDbContextFactory<T>`, one short-lived instance per use case. Write-interface implementations load a root whole, and save it whole. Read-interface implementations project straight into response records.
- **Schema.** Indicative tables: `stories`, `chapters`, `story_members`, `scenes`, `transitions` (choices and follow-ups as rows of a child table, which avoids a self-referencing column on `scenes` and the insert-order problems cycles would cause), `scene_placements`, `story_images`, then the rulebook and encounter tables. Repeat the Domain's shape invariants as check constraints, where a constraint on one row can express them, so a row written outside the app cannot be malformed. A PostgreSQL check constraint cannot read another table, so an invariant that spans `scenes` and `transitions` stays with the Domain unless a composite key can carry it. `stories.start_scene_id` and `scenes.story_id` reference each other, so import writes them in two steps.
- **Migrations.** EF migrations in one folder marked `generated_code = true`. Run `dotnet ef` with `--project src/Fourthwall.Infrastructure --startup-project src/Fourthwall.Web` and always `--context`, because the host has a second context (section 5.8). How migrations are applied at deploy time is `O5`.
- **Image store.** Two Application interfaces, one that commands write through and one that queries read through, as `design-cqrs` requires, with one file-system class implementing both (`D17`). An upload is streamed through SHA-256 into a temporary file and then moved to `<hash>.<ext>`, so identical images collapse to one file, a changed image never reuses a name, and a half-written file is never visible. Every lookup resolves strictly inside the configured root. The root folder, size limit and accepted formats come from configuration (`O9`). A `story_images` row records which story holds which image and its size in bytes, which the storage quota sums; its shape as a domain type is open (`O30`). A story keeps every image uploaded to it until a creator removes it in the story's image library, which is allowed only when no scene uses it. No command deletes a file: one file can be held by several stories, and deleting at once could remove a file that another story is uploading. A cleanup step the operator runs removes the files no story holds. Decided on 2026-11-27. A thumbnail is the stored image itself, drawn small by the browser: nothing is generated and no second file is stored. The image endpoint tells the browser it may keep its own copy, which is safe as long as an image's address changes whenever the image does; the address and the caching headers are settled in the plan of that endpoint. The address names the story and the image, not the scene, so that the image library can show an image no scene uses. How the canvas avoids loading images that are out of view is settled in the plan of the static canvas, after checking what the browser offers for an image inside SVG. See the image risk in section 8. Decided on 2026-11-30.
- **Graph adapter.** Builds a directed graph from the structural snapshot and answers reachability, reverse reachability, depth, and the DOT and Mermaid serializations. Which library it wraps is open (`O27`). What it needs from one: a directed graph that allows cycles, self-loops and parallel edges (two choices of one scene may lead to the same scene); the vertices reachable from a vertex; the vertices that can reach any of a set; the distance in edges from one or several vertices; and, for the exports, DOT and Mermaid text with labels on vertices and edges. If the chosen library writes neither format, how the exports are produced is decided with `O27`. Verify the library's API at the pinned version before designing the interface.
- **Package reader and writer.** Section 5.10.

### 5.7 Web (the host)

Three primary surfaces, wrapped by a story library:

- **Canvas**: the map of one chapter at a time (`D23`). Its scenes are nodes styled by kind with an image thumbnail, which is the scene's image drawn small (section 5.6); transitions are labeled links. A transition to or from a scene in another chapter is drawn as a stub that names the chapter and scene at its far end, and following the stub opens that chapter.
- **Dock**: the detail panel beside the canvas. It holds the chapter list, the current chapter's scene list, the selected scene's text, kind, image and transitions, the story's image library, the validation report, and, with the game rules, the rulebook.
- **Play surface**: preview and playtest.

**Render modes.** Account pages are static SSR, because Identity's sign-in writes a cookie on a normal HTTP response. The administration area is static SSR too: it works by forms and needs nothing live. The library, editor and play pages declare `@rendermode InteractiveServer`: their components call Application directly, and another creator's change can be pushed over the connection that is already open. State the reason in the commit that adds each interactive page. Whether the interactive pages prerender, and how load-once data and the editor session cross that handoff, is open (`O37`).

**Canvas.** Hand-built SVG rendered by Blazor components; no JavaScript graph framework. A small JS module covers what Blazor cannot reach (pointer capture, a non-passive wheel listener, resize observation) and one thing Blazor could do but too slowly over a network: while the creator pans or zooms, the module applies the viewport transform to the map in the browser, and reports the resulting viewport to the server when the gesture ends. The server's viewport class remains the authority: it sets the transform whenever it changes the view itself (fit, centre on a scene, the toolbar controls) and adopts the value the module reports. Apart from that one transform, the module forwards events and decides nothing. Hit-testing, the gesture state machine and the viewport arithmetic are plain C# classes, unit-tested without a browser; the module keeps its pan and zoom arithmetic in pure functions, which repeat the viewport class's and have JavaScript unit tests of their own, written first. One file of cases (a viewport, a gesture, the expected viewport) feeds both the C# tests and the JavaScript tests, which proves the two agree; the C# test project embeds it at build time, so its unit tests read no file when they run (section 7). The test runner is chosen in the plan (`O28`); it adds a JavaScript runtime to CI and to the developer's prerequisites. The browser-level tests then cover only what needs a real browser. Decided on 2026-11-30. Node drag still crosses the network frame by frame, so the module coalesces drag events to one call per animation frame with latest-wins backpressure, and a drag is saved on release, not per frame. Whether drag also needs a browser-side preview is decided by trying it under a simulated network delay. Running the editor on WebAssembly was considered on 2026-11-24 and dropped; `D8` stands. See the first risk in section 8.

**Autosave.** Every committed edit is a command, saved at once. A circuit that drops loses only what was typed and not yet committed. Playtest state lives in circuit memory and is deliberately disposable: a dropped connection ends the playtest.

**Live updates.** After a command succeeds, the host tells an in-process broadcaster which story and scene changed. Every other circuit showing that story re-runs its queries. This is UI synchronization between circuits of one server, so it is host code: the area does not know about it, and it is not an integration event. One host helper runs a command and then tells the broadcaster, and every host call site that runs a command goes through it: the editor session (below), the library page and the administration area. No command is run any other way, so no call site can forget to. Decided on 2026-12-09; before that, the editor session alone told the broadcaster, which left out the commands run outside the editor. What the broadcaster is told when a change concerns creators and not one open story (a creator added to a story, a story deleted) is open (`O38`). If a creator has an uncommitted draft in a scene that someone else just changed, the dock shows the reload prompt instead of overwriting the draft.

**Editor session.** One object per circuit is the only code that runs a command for the editor's components. It calls the command, then runs the queries for the state the command changed, and hands the fresh state to the dock, the canvas and the validation panel, which all show the same story. It exists from the first editor page; with live updates it runs its commands through the helper that tells the broadcaster, and listens to it. It is host code and cannot be a use case, because `design-cqrs` forbids a command from running a query. It relies on the exception `frontend-blazor` gives a component under `design-cqrs` (a command, then the query for what it changed), applied here to a class the components share. That is a deliberate deviation, and a rule file in `.claude/rules/project/` records it (section 4.3). Decided on 2026-11-27. The session also runs the several queries one event needs when no command ran: opening the editor, changing chapter, and refreshing after another creator's change. That widens the same deviation and is recorded with it. The alternative, one query for each view that returns everything the view shows, was declined because it multiplies query types. Two commands for one event are not covered: an event that changes two aggregates gets one command of its own, as adding a scene at a point on the canvas does (`AddSceneAt`, which adds the scene and places it in one transaction). Decided on 2026-12-09.

**Domain exceptions and conflicts** are translated only in components, each in a `catch` naming the exception type, each with a test asserting what the creator sees.

### 5.8 Accounts and membership

- **Accounts live in the host** (`D13`): the Identity user type (`Guid` key), a small accounts `DbContext` in its own schema with its own migrations history and its own migrations folder in the host, marked as generated code, and the register, sign-in, sign-out and change-password pages. Use Identity's lockout to slow password guessing.
- **Registration is by invitation** (`D12`). While the server has no account, registration is open, and the account it creates is the administrator. After that, the register page accepts only a valid invitation and only the email address the invitation names. An invitation is a single-use link with an expiry that the administrator issues, can revoke, and passes on by their own means. Invitations are an accounts matter: they live in the host, in the accounts schema, and the area does not know about them. Their rules (single use, expiry, revocation, the address match) are plain classes in the host, unit-tested without Identity, as the canvas state classes are. Sending the same link by email later changes nothing in this shape.
- **Membership lives in the area**: `StoryMember` rows hold a creator id and a role. There is no foreign key from them to the accounts schema, since the two belong to different owners.
- **Translating between the two is host code.** To add a member, the host looks the creator up by email through Identity and passes the id to `AddStoryMember`. When no account uses the address, the Owner is told so plainly and pointed to the administrator's invitations: the members list would reveal it anyway, and only invited people have accounts. To show members, the host maps the ids `ListStoryMembers` returns to display names.
- **Interactive components reach account data only through a host lookup service** with two read methods: an account id by email, and display names for a set of ids. Each call uses a short-lived context. No interactive component injects Identity's user manager, its sign-in manager or the accounts `DbContext`: in an interactive component a scoped service lives as long as the circuit, and `frontend-blazor` forbids a context that does. Those Identity services stay on static pages, where a scope lasts one request. Decided on 2026-11-27. Two readings follow and are recorded as project rules (section 4.3): the ban of `frontend-blazor` on an injected scoped `DbContext` does not reach Identity's stores on those static pages, and the one migrations folder of `persistence-efcore` is one for each context.
- **The administrator acts on the area through the administration use cases** (section 5.5). Removing an account calls `RemoveCreator` first and deletes the Identity account second, so a failure in between leaves an account with no stories, which the administrator removes again. The storage quota is not one of those use cases: the handler that accepts an upload sums the images held by the stories of the story's Owner and refuses an upload over the limit, which comes from configuration and is one value for every account. Every image record of a story counts toward its Owner, so duplicating a story and importing a package are checked as an upload is. Decided on 2026-12-09. Whether a trashed story counts, and whether a transfer of ownership is checked against the new Owner's quota, is open (`O42`). Nothing about another story is returned to the creator.

| Role | Can |
|---|---|
| Owner | Everything an Editor can, plus manage members, transfer ownership, delete the story and, with the trash, restore it or delete it for good |
| Editor | Everything a Viewer can, plus change everything inside the story: its title, start scene, chapters, scenes, transitions, images, layout, rulebook and encounters; restore a trashed scene or delete it for good; and, as `O16` proposes, duplicate the story and export its package |
| Viewer | Read everything inside the story and change nothing: the map and dock, search, statistics, the graph exports, the image library and the trashed scenes; and, as `O4` proposes, validate, preview and playtest |

An Editor changes everything inside the story, and the Owner alone decides who has access and whether the story exists. A trashed story is listed only in its Owner's trash. For authorization, duplicating a story counts as exporting it, so it follows what `O16` decides for export; it is built as a copy of the story, and no package is involved. Decided on 2026-11-30. What the table marks as proposed is not decided until `O4` and `O16` are (clarified on 2026-12-09). After a transfer of ownership the former Owner stays a member, as an Editor (decided on 2026-12-09). A Viewer never exports a package or duplicates a story (decided on 2026-12-09); what `O16` leaves open is whether an Editor may.

A creator cannot delete their own account in v1 (`O6`). The administrator can remove one (`O24`). There is exactly one administrator, the first account, and the administrator's own account cannot be removed, so a server never returns to open registration (`O25`; decided on 2026-12-09).

### 5.9 Preview and playtest

Both run one engine, the `Playthrough` type in Domain, over an immutable copy of the story.

- **What the engine reads** is a Domain value object, `PlayableStory` (indicative name): built once, never changed, holding everything the engine needs. The response of `GetPlayableStory` carries it. `design-cqrs` forbids a response from holding an entity, not a value object.
- **Who calls the engine** is the play-surface component, which holds it for the life of the preview or playtest, makes one call to it per click and renders from its state. This is a deliberate deviation from the rule of `architecture-clean` that a UI event makes its one call into Application, and a rule file in `.claude/rules/project/` records it (section 4.3). The reasons: advancing a playthrough touches no stored state, so by the definitions of `design-cqrs` it is neither a command nor a query; and an Application type in between would only forward the call, which `architecture-clean` says not to write. Decided on 2026-11-27. Being neither a command nor a query, the call is also outside the rule of `design-cqrs` that every use case is one or the other, and the same rule file says so (noted on 2026-12-09).

- **Preview** is the reader's-eye check: read scene by scene, click choices, see images, and see each chapter's number, and its title if it has one, on entering it. Rules are off: every choice is available and encounters are skipped by picking an outcome.
- **Playtest** applies the full rules: starting state from the rulebook, conditions gating choices, effects, dice checks, and combat. A state panel shows stats, inventory, flags and deck as they change, with a log of every roll and effect.

The engine is pure and deterministic. It performs no I/O and creates no randomness: dice results reach it from a seeded source the caller supplies, so a playtest can be replayed from its seed and every rule is unit-testable. The exact shape of that source is settled in the plan of the milestone that builds the rules-on engine.

### 5.10 Story package

A zip (`D18`):

```
story.json          # formatVersion, title, start scene, chapters, scenes, transitions, rulebook, encounters, editor section
assets/<hash>.<ext> # the images the story references
```

- `story.json` carries a `formatVersion`. The format is a contract with a future player game, so it is specified in `docs/design/0004-story-package-format.md` and changes only by adding.
- Canvas positions sit under a separate `editor` section that a player game ignores.
- Import always creates a new story owned by the importing creator, with fresh ids, so importing the same package twice never collides.
- Import validates the manifest and every image before writing anything, and writes in one transaction.

## 6. Game rules — PROPOSAL, not approved

Everything in this section is a starting proposal for the maintainer to accept, change or replace (`O1`). The approved version is written to `docs/design/0003-game-rules.md`, and no milestone that builds game rules, combat or playtest starts before the maintainer approves it. All numbers are placeholders.

On 2026-11-23 the maintainer took seven additions into v1's scope: once-only effects and choices with visited-scene conditions; richer conditions; hidden choices; dice in effects; roll-under checks and random tables; a stat added to a card's roll; and escape from an encounter. They are written into the subsections below. Their place in v1 is settled; their wording is approved with the rest of this section.

### 6.1 State

A playthrough tracks five things. The first four are defined per story in the rulebook:

- **Stats**: named integers with a starting value, a minimum and a maximum (for example Health 10, Skill 6, Luck 6). One stat is designated the *health stat*.
- **Items**: named things with a count in the reader's inventory.
- **Flags**: named booleans, all false at the start.
- **Deck**: the cards the reader starts with (section 6.5).
- **History**: which scenes the reader has visited, and which once-only choices and effects have been used.

### 6.2 Conditions

A choice may carry a condition. A condition is a single predicate, or a group of conditions joined by ALL or ANY. Groups may nest.

The predicates:

- a stat compared with a number or with another stat (`>=`, `<=`, `>`, `<`, `==`, `!=`),
- has at least N of an item, or has fewer than N,
- a flag is set, or is not set,
- a scene has been visited, or has not.

A choice whose condition fails is shown locked. A choice may instead be marked *hidden when unavailable*, and then it is not shown at all.

A choice may be marked *once-only*: after the reader has taken it, it is not offered again in that playthrough.

### 6.3 Effects

A scene may carry effects applied on entering it, and a choice may carry effects applied on taking it. Effects run in order:

- change a stat by an amount, clamped to its bounds, or set it to a value,
- give or take N of an item,
- set or clear a flag,
- add a card to the deck or remove one.

An amount, or N, is a fixed number or a dice roll (for example "lose 1d6 health").

An effect may be marked *once-only*: it applies the first time and never again in that playthrough, however often the scene is entered or the choice taken. Without the mark an effect applies every time, which matters because a story may loop.

If an effect drops the health stat to its minimum outside an encounter, the story moves to the scene the rulebook names as the default death ending.

Not yet defined: what deleting the scene named as the default death ending does to the rulebook, and whether rule 8 requires that scene once an effect can lower the health stat. Both are decided with the rest of this section (`O1`).

### 6.4 Dice checks and random tables

A choice may be a **check** instead of a plain link. It rolls dice and has two targets, one for success and one for failure. A check takes one of two forms:

- *roll-over*: the dice plus a stat must reach a difficulty, `N d S + stat >= difficulty`;
- *roll-under*: the dice must not exceed a stat, `N d S <= stat`.

A choice may instead be a **random table**: it rolls dice and has a list of result ranges, each with its own target. The ranges must cover every total the dice can produce, exactly once.

Dice are 1 to 10 dice of 4, 6, 8, 10, 12 or 20 sides.

### 6.5 Combat encounters

An **Encounter** is a fourth scene kind with two outgoing transitions, victory and defeat, and optionally a third, escape. It defines one enemy: name, image, health, attack dice and armor.

Cards are defined in the rulebook. Each has a name and one effect: **Attack** (deal a dice roll of damage, reduced by enemy armor), **Defend** (block an amount of incoming damage this round), or **Heal** (restore health). A card that rolls dice may add one of the reader's stats to the roll.

A round:

1. The reader draws up to a hand of three cards from their shuffled deck.
2. The reader plays one card, passes, or, when the encounter has an escape target, escapes. A played card resolves and goes to the discard pile.
3. The enemy attacks: its dice are rolled, the block is subtracted, and the rest comes off the reader's health stat.
4. When the deck is empty, the discard pile is shuffled into a new deck.

The encounter ends when the enemy's health reaches zero (victory target), when the reader's health stat reaches its minimum (defeat target), or when the reader escapes (escape target).

Not yet defined: what happens when the reader enters an encounter with no cards, which effects that remove cards make possible. It is decided with the rest of this section (`O1`).

## 7. Testing strategy

- **Domain** (`Fourthwall.Domain.UnitTests`): no test doubles. For each invariant, one test for state it allows and one asserting the domain exception by type. Domain services tested with real aggregates. The playthrough engine from preview on, with fixed dice once the rules are on.
- **Application** (`Fourthwall.Application.UnitTests`): the failing test that motivates each handler is written here, with a test double for every interface. The graph analyzer's double gives stated answers and computes nothing. Never references Infrastructure. Covers authorization (a non-member and a Viewer refused) for every command on a story, and the conflict outcome for every command that carries a version (`O33`), except the administration use cases, whose caller the host checks.
- **Hand-built story corpus**: valid stories, one per broken rule, and pathological cycles, with reports reasoned by hand. Its form and the project it lives in are open (`O35`). Run through validation and the graph adapter; they are the regression anchor for graph semantics.
- **Infrastructure** (`.IntegrationTests`): real PostgreSQL in Testcontainers. Migrations apply; every aggregate round-trips; the concurrency check fires; every read projection returns what was written, and returns nothing to a creator who is not a member; constraints reject malformed rows; the image store on a temporary folder.
- **Web** (`Fourthwall.Web.UnitTests`): bUnit for dock, validation panel and play surfaces; canvas viewport and gesture classes as plain unit tests; the JS module's pan and zoom functions as JavaScript unit tests that share their cases with the viewport class's tests (`O28`); one test per `catch` that translates a domain exception or a conflict.
- **Host** (`Fourthwall.Web.IntegrationTests`): the app over real PostgreSQL: registration and sign-in, authorization of pages and the image endpoint, each administration page and form post refusing a creator who is not the administrator, two sessions seeing each other's change.
- **Beyond bUnit**: prerender handoff, JS interop and render-mode wiring. Cover with a few browser tests or accept them as a boundary and say so (`O3`).
- Unit tests touch no I/O, no clock and no delay. Time comes from `TimeProvider`.

## 8. Risks

These are the technical risks. The roadmap lists the risks to delivery.

| Risk | Likelihood | Mitigation |
|---|---|---|
| Node drag feels laggy over a real network, since Interactive Server sends every drag frame to the server | Medium | Pan and zoom are previewed in the browser by the JS module, so they never wait for the server. Drag events are coalesced, and the first interactive canvas milestone tries drag under a simulated network delay, long before it is measured on a hosted server. If drag is still unacceptable, propose to the maintainer previewing it in the JS module as well, with C# remaining the authority on release |
| Scenes as separate aggregates make cross-scene integrity harder | Medium | Domain services plus foreign keys (section 5.3); integration tests for the delete-while-linking race |
| Mapping self-validating domain types with EF Core fights the ORM | Low–Medium | Follow the mapping rules `persistence-efcore` gives for the domain model; settle the pattern on the first aggregate before mapping the rest |
| Two `DbContext`s (area and accounts) in one database confuse migrations | Low–Medium | Separate schemas and history tables; always pass `--context` |
| The chosen graph library's API does not fit the analyzer interface, or the library is not ready when the adapter is due (`O27`) | Medium | The adapter owns all translation, so one library can replace another behind it, and the story corpus proves the replacement. Read the library's documentation before the analyzer interface is designed |
| A chapter with many large images makes the canvas slow to load, since a thumbnail is the full image drawn small (section 5.6) | Low–Medium | The upload size limit bounds each image (`O9`); the map shows one chapter at a time (`D23`); the browser keeps its own copy of an image it has fetched. Judged on the real story that closes the MVP and measured on a deployed server during hardening. If it is too slow, propose generated thumbnails to the maintainer as a milestone of their own, which would need an image-processing library and a second file per image |
| Whoever reaches a newly deployed server first registers as its administrator (section 5.8), and two first registrations made at once race | Low | The operator registers the first account before the server's address is shared, and the operator notes say so. The plan that builds registration decides what keeps two simultaneous first registrations from both succeeding |
| The operator's cleanup step has the race that keeps a command from deleting a file (section 5.6): it can remove a file an upload has just written, before the row that holds it is committed | Low | The step leaves alone any file younger than a margin, chosen when the step is planned, and the operator notes say when it is safe to run |
| The database and the image folder are two stores, so a restore can leave them out of step: a row whose file is missing, or a file no row holds | Low–Medium | A file is never changed, and only the cleanup step removes one. A backup that copies the database first and the image folder second, with no cleanup in between, therefore has a file for every row; the operator notes describe that procedure. A file no row holds is what the cleanup step removes |
| An uploaded image is stored and served unchanged (section 5.6), so metadata inside it, such as the place a photograph was taken, reaches every member of the story and everyone who receives an exported package | Low–Medium | A known limit, which the `README` states from the change that adds image upload. Removing metadata means changing the file, which needs an image-processing library, as generated thumbnails would; propose it to the maintainer if it is wanted |
| Live updates only work on one server instance | Low | Stated non-goal; revisit only if scale-out is ever wanted |
| Integration tests slow CI | Low | One shared PostgreSQL container per test assembly |
