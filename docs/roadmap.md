# Fourthwall — Roadmap

**Status:** Settled. The maintainer declared this document settled on 2026-12-09; development has not started · **Date:** 2026-11-20

## 0. How to use this document

This is the entry point for a new working session: read it first, then the architecture (`docs/design/0001-architecture.md`), then every rule module the architecture lists. Besides the maintainer's claude-rules repository, a session needs nothing else.

- **This document is settled.** The maintainer declared it and the architecture settled on 2026-12-09; until then both were living drafts. The milestone numbers are fixed (section 2), work starts with `M1`, and a change of scope still needs the maintainer and is recorded here with its date.
- **Section 1** says what the MVP, v1 and post-v1 hold.
- **Section 2** defines every milestone, `M1` to `M72`: what it delivers, what it depends on, and when it is done. Work on one milestone per branch, take them in numeric order, and never change a milestone's scope without the maintainer.
- **Section 5** lists decisions that are deliberately still open. Each carries a proposed default and the milestone whose plan must settle it. Never settle one silently: ask the maintainer, as `core/workflow-core.md` requires when unsure between two designs.
- **Settled decisions** are `D1` to `D20` and `D23` in architecture section 3, and `D21` and `D22` in section 1 here. Do not reopen them without the maintainer asking.
- **References run one way.** This document cites the architecture. The architecture names no milestone and no phase, so a change to the milestones here never touches it.
- Anything neither document covers is not decided. Ask.

## 1. Scope

The maintainer made two decisions on 2026-11-23 that this section follows. They continue the numbering of the settled decisions in architecture section 3.

| # | Decision | Choice |
|---|---|---|
| `D21` | Release tiers | Three: an MVP, then v1, then post-v1 |
| `D22` | MVP line | One creator on localhost, with the canvas, without game rules and without the story package, which arrives in v1 |

### 1.1 In scope for the MVP

- **Accounts:** the first account registers and becomes the administrator, after which registration is closed; sign in, sign out, change password. A forgotten password cannot be recovered in the MVP; recovery arrives in v1 with the administrator's reset (`O6`).
- **Stories:** a library of the creator's own stories, with the recently opened ones. Each story has one owner and is not shared. The model already holds members with the three roles, and every command checks them, so that v1 adds sharing without reworking authorization (`O18`).
- **Chapters:** ordered chapters that the reader sees, each shown with a number taken from its place in the order and with its title if it has one; every scene belongs to exactly one, and a new story starts with one (`D23`).
- **Scenes and choices:** the kinds Choice, Linear and Ending; a scene title; narrative text, as plain text in paragraphs (`O19`); one image per scene; ordered, labeled choices and follow-ups. An image that no scene uses any more stays stored, unseen, until v1 brings the image library.
- **Validation:** rules 1 to 6 and 9, without rule 6's warning for an unused image, run on demand, shown in a panel and as marks on the canvas.
- **Canvas:** the map of one chapter at a time, with links to other chapters drawn as stubs; auto-layout, pan, zoom, drag, saved positions, adding scenes and links.
- **Reading:** preview.
- **Stale edits:** an edit based on an outdated version of a scene is refused, since two tabs of one creator can already conflict.
- **Operations:** runs on localhost.

Not in the MVP: game rules, sharing, the story package, deployment.

### 1.2 Added in v1

- **Accounts:** a display name; invitations, which the administrator issues and without which nobody else can register; an administrator who can remove accounts and reset a password; a storage quota, which is one limit for every account, set in configuration (decided on 2026-12-09).
- **Stories:** duplicate a story; a trash for deleted scenes and stories.
- **Scenes and choices:** image alt text; an image library per story; search and filter in the scene list.
- **Validation:** live validation; rule 6's warning for an unused image; rules 7, 8 and 10.
- **Canvas:** re-layout on demand; keyboard access; browser-level tests (`O3`).
- **Reading:** playtest with the full rules; starting a playtest from any scene with a chosen state.
- **Game rules:** stats, inventory and flags; conditions, including visited scenes; once-only and hidden choices; effects, once-only or with rolled amounts; dice checks and random tables; cards; combat encounters with escape.
- **Sharing:** members, roles, live updates, the conflict experience.
- **Portability:** story package export and import; DOT and Mermaid exports; statistics.
- **Operations:** hosted deployment, security pass, hardening on a real story, release.

### 1.3 Post-v1 candidates

None of these is planned. They are listed so that the MVP and v1 do not block them, most of all in the story package format (architecture section 5.10), which changes only by adding.

- **Accounts:** email (invitations sent by the server, confirmation, password reset); account deletion by the creator; plans that give accounts different sets of features.
- **Stories:** history with named snapshots and restore; story metadata (description, cover image, credits); parts, each an ordered group of consecutive chapters with a number taken from its place in the order and an optional title, as a chapter has, shown as headings in the dock's chapter list and to the reader on entering one. The concept is named Part. The maintainer considered parts on 2026-11-30 and left them for after v1: the canvas shows one chapter at a time, so a part would change the dock and not the map.
- **Scenes and choices:** notes and tags; audio per scene; localization of story text.
- **Validation:** rule-aware analysis and batch playthroughs (`O7`).
- **Canvas:** full undo; duplicating a scene; an overview map of the whole story by chapter.
- **Reading:** stat values shown inside narrative text.
- **Game rules:** conditional effects; conditional text inside a scene; item detail (description, image, carry limit); items usable at any time and in combat; equipment that modifies stats; several enemies and enemy behaviour patterns; deck-builder mechanics (energy, draw, status effects, one-use cards); encounter win-rate estimates from simulated fights, which is part of `O7`.
- **Sharing:** showing who else has the story open (`O12`).
- **Portability:** a printable gamebook with numbered paragraphs.
- **Operations:** scale-out beyond one server instance.

### 1.4 Non-goals

These hold for the MVP and for v1. Some of them return as post-v1 candidates in section 1.3.

- **A player-facing game.** No publishing, no reader accounts, no saved games. The package format (`D18`) is the hand-off point to that future project.
- **Real-time co-editing.** No live cursors, no presence list, no character-level merging.
- **An offline or no-login mode.**
- **Email.** No confirmation, no password reset by email, no notifications.
- **Scale-out.** v1 runs as one server instance. Live updates between creators are in-process (architecture section 5.7).
- **Image editing.** The tool ingests and displays images; it never modifies them. A thumbnail is the stored image drawn small by the browser, and none is generated (architecture section 5.6; decided on 2026-11-30).
- **A scripting language.** Rules are structured data (architecture section 6).

## 2. Milestones

A **phase** is a versioned slice of this roadmap. A **milestone** is one independent unit of work: it is delivered on one `feature/M<number>-<description>` branch, reviewed once, and squash-merged as one commit that leaves the build clean, every test passing and, from `M14` on, the app running.

Every milestone is defined below. The rules for using them:

- **Numbers give the order.** `M1` to `M72` are assigned here and are globally sequential. Milestones are worked in numeric order only: a milestone starts when the one before it is merged. While this document was a living draft, milestones were renumbered whenever one was added, removed or moved, so that the numbers always matched the working order. The maintainer declared the document settled on 2026-12-09, and the numbers `M1` to `M72` are fixed from that date. From now on, a milestone added between two others takes the number of the one before it and a letter (`M27a` comes after `M27` and before `M28`, and `M27b` after `M27a`), and one added at the end takes the next free number. A milestone is inserted only after the last one already merged. A lettered milestone belongs to the phase of the milestone it follows, unless that milestone closed its phase, in which case it belongs to the next one. A removed milestone's number is retired and never reused. Each such change is a change of scope and needs the maintainer's approval.
- **Dependencies are explicit.** Each milestone names the milestones it builds on. Numeric order satisfies every one of them, so a "Depends on" line says what a milestone relies on, not when it may start.
- **Scope is what "Delivers" says.** Work that is not listed belongs to another milestone or is not planned. A milestone still needs its own plan approved before work starts (section 3); the plan says *how*, this section says *what*.
- **Changing a milestone needs the maintainer.** Splitting one, merging two, adding one or moving scope between them is the maintainer's decision. Record it by editing this section in the same change. Now that the document is settled, a new milestone is numbered as the first rule above says.
- **Vertical units.** From Phase 3 on, a feature milestone delivers its commands, queries, read projections, components and tests together, so each one ends in something a creator can do. Every command on a story has its handler ask the `Story` whether the acting creator may do this, and its tests include a non-member and a Viewer being refused; every query's tests include a non-member getting nothing (architecture section 5.5). The administration use cases of `M52` and `M53` are the one exception: the host checks their caller. The maintainer decided on 2026-11-27 that this holds from the first command, not from `M48`.
- **Whole-story operations.** A milestone that adds data to a story also extends, in the same change and with a test for each, every earlier operation that acts on a whole story: deleting it and deleting it for good, the trash and restoring from it, `DuplicateStory`, the structural snapshot with the statistics and graph exports built on it, search with its kind filter, and the package once it exists. This is part of that milestone's scope without being listed in its "Delivers". Foreign keys between aggregates do not cascade, so a delete that forgets the new data fails instead of leaving rows behind (architecture section 5.3).
- **Claims to verify.** A "Verify in the plan" line lists what these documents assume about a framework, a tool or the browser without having checked it. The milestone's plan checks each claim against the documentation of the pinned version, or with a small experiment, and states what it found. A claim that turns out wrong is reported to the maintainer with what it changes, before the plan is approved. The lines were added on 2026-12-09, from the claims an independent review listed.
- **A "Done when" that spans a command and a query.** Where a "Done when" states an outcome that takes a command and a query to observe (a saved position survives a reload, a copy validates as its original does), an integration test that runs both use cases proves it, never the command's own test, which `design-cqrs` forbids from running a query. That is the maintainer's reading of the rule, decided on 2026-12-09, and `M17`, which has the first commands, records it in `.claude/rules/project/`.
- **Phase close.** The last milestone of a phase also closes it (clean version, annotated tag), as section 3 states.

The MVP is Phases 1 to 5 (`M1` to `M32`). v1 is Phases 6 to 12 (`M33` to `M72`). The maintainer approved this map on 2026-11-23, and added `M46` on 2026-11-24. The maintainer accepted the definitions of the ten milestones added since the first draft (`M32`, `M36`, `M37`, `M38`, `M42` with `M43`, `M44`, `M45`, `M46`, `M51` to `M53`, `M66`; two of the ten have since been split) on 2026-11-24. Chapters (`D23`) added `M20` and `M29` on 2026-11-24 and widened several other milestones; the maintainer accepted those definitions on 2026-11-30. The maintainer added `M39`, the image library, on 2026-11-27. On 2026-11-30 the maintainer decided that a chapter shows a number taken from its place in the order, which `M20` and `M31` display, that a chapter's title is optional, and that `M1` creates the host as a minimal app, which `M8` prepares for `dotnet ef` and `M14` turns into the Blazor Web App. On 2026-12-09 the maintainer took the decisions that an independent review of both documents asked for; each is recorded where it applies, with that date. One of them split four milestones that were too large for one review, which took the map from 67 milestones to 72 and renumbered every milestone after the first split: the database foundation became `M8` and `M9`, the editor page `M18` and `M19`, the trash `M42` and `M43`, and the server administrator `M51`, `M52` and `M53`. No scope was added or removed. Also on 2026-12-09, after two further independent reads and the corrections they asked for, the maintainer declared both documents settled.

### Phase 1 — Foundation and Story Domain (`0.1.x`)

*Exit: a story can be built and validated entirely in memory.*

#### M1 — Repository scaffolding and CI

Depends on: nothing.

- **Delivers:** `Fourthwall.slnx`; `Directory.Build.props` (`net10.0`, nullable, warnings as errors, style enforcement in build, `IsPackable` false, `Version`); `Directory.Packages.props`; `global.json`; `.editorconfig`; the three layer projects, empty, and the host `Fourthwall.Web` as a minimal app that only builds and starts, all four with exactly the project references `architecture-clean` allows; the synced rule set with `.sync-source`; the project's own rule folder, `.claude/rules/project/`, holding the rule files for the conventions of section 3 that it assigns to no later milestone, the plan step and the precedence of what the folder records among them; `CLAUDE.md`, with the `## Architecture areas` table that `architecture-areas` requires (architecture section 4.1); the first real `README`, replacing the one-line file of the initial commit (what the project is, its status, how to build and test); the `.gitignore` of the initial commit completed, since it does not cover the IDE folder `.idea/`; a GitHub Actions workflow running restore, format check, build and test.
- **Settles:** `O14`, `O40`. `O13` was settled on 2026-11-23, before this milestone's plan (section 3).
- **Done when:** a fresh clone builds with zero warnings, `dotnet format --verify-no-changes` passes, and CI is green.
- **Review:** no `code-reviewer` agent exists yet, so the review runs as a fresh in-session subagent given the overlay's contract.

#### M2 — Reviewer agent

Depends on: `M1`.

- **Delivers:** `.claude/agents/code-reviewer.md`, adapted from claude-rules' `.claude/rules/templates/reviewer-subagent.md`, with model and effort pinned. Nothing else.
- **Settles:** `O15`.
- **Done when:** the agent, invoked on a branch, returns a findings report in the form the overlay describes.
- **Review:** this branch adds the definition that would review it, so the maintainer decided on 2026-12-29 that a fresh in-session subagent given the overlay's contract reviews it, as one reviewed `M1`.

#### M3 — Scene aggregate

Depends on: `M1`.

- **Delivers:** the `Scene` root and its `Choice` entity; the kinds Choice, Linear and Ending; the value objects `ChoiceLabel`, `EndingOutcome` and `ImageReference`; the id of the chapter the scene belongs to; the operations set title (`O21`), set text, move to another chapter, change kind (discarding the transitions the new kind cannot carry), add, relabel, retarget, move and remove a choice, set and clear the follow-up, attach and clear the image reference; one domain exception per invariant; `Fourthwall.Domain.UnitTests`.
- **Settles:** `O10`, `O21`, `O41`.
- **Done when:** every shape invariant has a test for state it allows and a test asserting its exception by type.
- **Verify in the plan:** that the shape chosen for `EndingOutcome` is one `M10` can store: a single type with a member that is never null, saying which outcome it is. `M10` gives the reason.

#### M4 — Story aggregate

Depends on: `M1`.

- **Delivers:** the `Story` root with `StoryTitle`; the `Chapter` entity with an optional `ChapterTitle`, non-blank and bounded in length when given, a story being created with one untitled chapter and never left with none; add, reorder and remove a chapter, and set or clear its title; the `StoryMember` entity and the roles Owner, Editor and Viewer; create (the creator becomes Owner), rename, add a member, change a role, remove a member, transfer ownership, after which the former Owner is an Editor (decided on 2026-12-09); the exactly-one-Owner invariant; the start scene id; the role checks commands will ask (may this creator edit, may this creator manage members), each refusing with its own domain exception. The maintainer reads `design-domain-model` as making such a refusal a domain exception, since membership and roles are the `Story`'s own state; this milestone records that reading in `.claude/rules/project/` (decided on 2026-12-09).
- **Done when:** every invariant and every role check has allowing and refusing tests.

#### M5 — Rules across aggregates

Depends on: `M3`, `M4`.

- **Delivers:** the domain services of architecture section 5.3: linking a scene to another scene of the same story; choosing a start scene that belongs to the story; placing a scene in a chapter that belongs to its story; removing a chapter, as `O26` decides; deleting a scene, which removes every transition targeting it from the scenes it is given and clears the story's start scene if it was the start.
- **Settles:** `O26`.
- **Done when:** each service is tested with real aggregates, including the refusals (a target in another story, a start scene from another story).

#### M6 — Structural validation

Depends on: `M3`.

- **Delivers:** in Application: the structural snapshot records, chapters included; the graph-analyzer interface, designed after the chosen library's documentation has been read (architecture section 5.6); validation rules 1 to 5 and 9; the typed report (rule, severity, message, and scene, choice and chapter ids); the `ValidateStory` query handler over a snapshot read interface and the analyzer, taking the acting creator's id and passing it to the read interface (architecture section 5.5); the start of `AddFourthwallApplication`, which registers that handler; `Fourthwall.Application.UnitTests`. It also records, in `.claude/rules/project/`, the convention section 3 assigns to this milestone.
- **Settles:** `O27`. The library is chosen here because the analyzer interface is designed here; `M7` builds the adapter over it (decided on 2026-12-09).
- **Done when:** each rule has tests for a snapshot that passes it and one that breaks it, including the skipped-rule cases (no start scene, no ending) and the read interface returning nothing, using test doubles for the read interface and the analyzer. The analyzer's double gives the answers each test states, so these tests prove how a rule turns the analyzer's answers into a report and not that the answers are right; `M7` proves that.

#### M7 — Graph adapter and the story corpus

Depends on: `M6`.

- **Delivers:** the `internal sealed` adapter in Infrastructure over the graph library chosen in `M6` (`O27`) (forward reachability, reverse reachability from a set, depth from one or several scenes); the start of `AddFourthwallInfrastructure`; the hand-built story corpus (valid stories, one per broken rule, pathological cycles including self-loops and exit-less loops); `Fourthwall.Infrastructure.UnitTests`.
- **Settles:** `O35`.
- **Done when:** every corpus story produces its hand-reasoned report through the real adapter and the real rules, and no type of the graph library is visible outside Infrastructure.

### Phase 2 — Persistence and Images (`0.2.x`)

*Exit: a story with images survives a full round trip through the real database, and two conflicting saves of one scene are detected.*

#### M8 — Database foundation and Story persistence

Depends on: `M4`, `M7`.

- **Delivers:** `compose.yaml` for local PostgreSQL; the area's `DbContext`, registered through `IDbContextFactory<T>`; in the host, what `dotnet ef` needs to use it as the startup project (the design-time package reference and the call that registers Infrastructure; the host first calls `AddFourthwallApplication` in `M14`, when every handler it registers can be resolved), checked against the pinned version's documentation in the plan; the mapping and first migration for `stories`, `chapters` and `story_members`; the Story write interface (add, load, save, delete) and its implementation; the Testcontainers fixture and `Fourthwall.Infrastructure.IntegrationTests`. The pattern for mapping value objects and private state is settled here and reused by every later mapping. The Story write interface takes its context in a way that lets the write interfaces of one use case share one context and one transaction; `M10` is the first to need that, and builds it. The registration reads the connection string from configuration, which user-secrets or the environment supply.
- **Done when:** the migration applies to an empty database, and a story with chapters and members round-trips.
- **Verify in the plan:** that `dotnet ef` finds and builds an `internal` context that is registered only through `IDbContextFactory<T>`, with the minimal host as the startup project.

#### M9 — Aggregate versions and the conflict exception

Depends on: `M8`.

- **Delivers:** the version of the `Story` aggregate, in the form `O11` decides, with whatever migration it needs; the concurrency check in the Story write interface; the Application-declared conflict exception of architecture section 5.5, which the write-interface implementation throws in place of EF Core's concurrency error, with the convention recorded in `.claude/rules/project/`; what each failure `O29` names becomes, recorded with that convention. The write interface of each later aggregate that carries a version repeats this check.
- **Settles:** `O11`, `O29`.
- **Done when:** of two saves made from the same loaded version, the second fails with the conflict exception and changes nothing.
- **Verify in the plan:** that an explicit version on the root makes the concurrency check fire when a save changed only child rows (a chapter, a member).

#### M10 — Scene persistence

Depends on: `M3`, `M5`, `M8`, `M9`.

- **Delivers:** the `scenes` and `transitions` tables with foreign keys, each scene's chapter among them; the foreign key from a story's start scene to `scenes`, which `M8` could not add before that table existed; the check constraints that repeat those of the Domain's shape invariants a constraint on one row can express (an Ending has an outcome, a label is not blank), an invariant that spans `scenes` and `transitions` staying with the Domain unless the plan finds a composite key that carries it; the Scene write interface (add, load one, load several by id, load the scenes that have a transition to a given scene, save, delete) and its implementation, with the version and concurrency check of `M9`; a way to save several aggregates in one transaction, used by scene deletion. It also records, in `.claude/rules/project/`, the convention section 3 assigns to this milestone.
- **Done when:** a scene of every kind round-trips with its choices in order; stories with cycles save and load; conflicting saves of one scene are detected while saves of two different scenes both succeed; a transition to a missing scene, a start scene that is missing, and a row that breaks a repeated invariant, are rejected by the database; deleting a scene that others link to commits atomically.
- **Verify in the plan:** how a scene's choices come back in their order, since EF Core promises none for a child collection; in what order scenes that refer to each other are inserted when they are saved by more than one `SaveChanges`, and whether that needs deferrable constraints; and that `EndingOutcome`, which a scene that is not an Ending does not have, maps as an optional complex type. The last was checked on 2026-12-09 against the EF Core documentation: version 10 supports an optional complex type, on condition that the type has a property that is never null, which the outcome's kind is. Still to verify: that a `sealed record` with one constructor and an enum member maps so, with the explicit `Property` call for each member that `persistence-efcore` prescribes.

#### M11 — Structural snapshot reader

Depends on: `M6`, `M7`, `M10`.

- **Delivers:** the implementation of the snapshot read interface, projecting straight into the snapshot records and returning nothing to a creator who is not a member of the story; `ValidateStory` running end to end, through the two registration methods.
- **Done when:** each corpus story, saved to the database, produces the same report it produces in memory, and a creator who is not a member gets none.

#### M12 — Image store

Depends on: `M7`, `M8`.

- **Delivers:** the Application image-store write interface and read interface; the one file-system implementation of both (hash-named files, streamed ingest, atomic publish, deduplication, lookups contained in the configured root); configuration for the root folder, the size limit and the accepted formats. It also records, in `.claude/rules/project/`, the convention section 3 assigns to this milestone.
- **Settles:** `O9`.
- **Done when:** on a temporary folder, identical content yields one file; a path that escapes the root is refused; an oversized or unsupported upload is refused; a cancelled ingest leaves no file behind.

#### M13 — Story images and image integrity

Depends on: `M10`, `M11`, `M12`.

- **Delivers:** the `story_images` table and the write side that records which story holds which image and its size in bytes, in the domain shape `O30` decides; the snapshot extended with scene image references and the story's stored images; the error of validation rule 6, a scene pointing at a missing image. Its warning for an unused image waits for the image library (`M39`).
- **Settles:** `O30`, `O31`.
- **Done when:** a scene pointing at a missing image is an error, and a story with images round-trips.

### Phase 3 — Accounts, Web Shell and Form-Based Editing (`0.3.x`)

*Exit: a signed-in creator can author a complete story in the browser before any canvas exists.*

#### M14 — Web host shell

Depends on: `M11`.

- **Delivers:** `Fourthwall.Web`, a minimal app since `M1`, turned into a Blazor Web App that is static SSR by default with Interactive Server available; the composition root completed, which calls the two registration methods and names no other Infrastructure type; the layout, error and not-found pages; the connection string, configured since `M8`, now used by the running app; `Fourthwall.Web.UnitTests` with its first bUnit test.
- **Done when:** the app starts against the compose database and serves its home page, and CI builds and tests the host.

#### M15 — Accounts

Depends on: `M14`.

- **Delivers:** in the host: the Identity user type with a `Guid` key; the accounts `DbContext` in its own schema with its own migrations history, its migrations in a folder of the host that `.editorconfig` marks `generated_code = true`; register, sign-in, sign-out and change-password pages as static SSR; registration open only while the server has no account, with that first account made the administrator (`D12`), and two first registrations made at once handled as the plan decides (architecture section 8); lockout after repeated failures; pages that require sign-in by default; `Fourthwall.Web.IntegrationTests` over real PostgreSQL. Two readings of imported rules are recorded in `.claude/rules/project/` (architecture section 5.8): the one migrations folder of `persistence-efcore` is one for each context, and the ban of `frontend-blazor` on an injected scoped `DbContext` does not reach Identity's stores on static pages, where a scope lasts one request. It also records, in `.claude/rules/project/`, the convention section 3 assigns to this milestone.
- **Done when:** integration tests cover the first registration and its account being the administrator, a second registration being refused, sign in, sign out, change password, lockout, and an anonymous request being sent to sign-in.
- **Verify in the plan:** how Identity's stores, which need a scoped context, coexist with a context registered through a factory; that lockout applies only when the sign-in call asks for it; that two contexts in one database each keep their own schema and migrations history table; what the fallback authorization policy does to static assets, the framework script and the circuit's hub; and what a circuit already open does after its creator signs out.

#### M16 — Visual direction

Depends on: `M15`.

- **Delivers:** `docs/design/0002-visual-direction.md` (palette, type, spacing, layout, copy register, quality checklist); the tokens in the global stylesheet; the shell and account pages restyled to it.
- **Done when:** the maintainer approves the document, and the handoff carries screenshots of the shell and account pages.

#### M17 — Story library

Depends on: `M10`, `M13`, `M15`.

- **Delivers:** `CreateStory` (the creator becomes Owner and the story gets its first chapter), `RenameStory`, `DeleteStory` (with its scenes and image records, deleted by set through each write interface in one transaction, as architecture section 5.3 describes, with the reading of `design-domain-model` that allows it recorded in `.claude/rules/project/`), `ListStories` (the stories the creator is a member of, with their role); the library page, interactive; what `O3` decides, recorded in `.claude/rules/project/`: which of the things bUnit cannot cover are accepted as a boundary, and until when. `RenameStory` and `DeleteStory` carry a version if `O33` gives them one, and a conflict on either is translated into a message that has the creator reload the library. It also records, in `.claude/rules/project/`, the three conventions section 3 assigns to this milestone.
- **Settles:** `O3`, `O33`, `O37`.
- **Done when:** a creator sees only stories they belong to; a non-member's rename or delete is refused inside Application, as are a Viewer's rename and an Editor's delete (architecture section 5.8); the library works in the browser.
- **Verify in the plan:** that a scoped service lasts one request during prerender and one circuit afterwards, which decides what `O37` can allow.

#### M18 — Editor page and scene text

Depends on: `M17`.

- **Delivers:** the editor page for one story, interactive; the per-circuit editor session, the one place that runs a command and then the queries for what it changed, and that runs the several queries the page needs when it opens, a deviation recorded in `.claude/rules/project/` (architecture section 5.7); the dock with the scene list and the selected scene's form; `AddScene` (into a chapter), `SetSceneTitle`, `EditSceneText`; the queries for the scene list and one scene's detail; every edit that `O33` gives a version carrying the one it was based on; a conflict translated into a reload prompt; autosave on each committed edit. A story is recorded as opened when its editor page loads, and the library lists the recently opened stories, with where they are remembered decided in the plan. The list moved here from `M17` on 2026-12-09, since this is the first page that opens a story.
- **Done when:** scenes can be added, titled and edited in the browser; a non-member gets not-found; a stale edit shows the reload prompt instead of overwriting; and a story that was just opened is listed among the recent ones.

#### M19 — Scene kind, deletion and the start scene

Depends on: `M18`.

- **Delivers:** `ChangeSceneKind` (with outcome), `DeleteScene`, `SetStartScene`, each run through the editor session of `M18` and carrying a version where `O33` gives it one; their controls in the scene list and the scene's form.
- **Done when:** a scene can be re-kinded, deleted and marked as start in the browser.

#### M20 — Chapters in the editor

Depends on: `M18`.

- **Delivers:** `AddChapter`, `RenameChapter` (which sets or clears the title), `MoveChapter`, `RemoveChapter`, `MoveSceneToChapter`; the chapter list in the dock, in reader-facing order, each chapter shown with the number its place gives it and its title if it has one, with one chapter current; the scene list showing the current chapter's scenes; a new scene added to the current chapter.
- **Done when:** in the browser, chapters can be added, reordered and removed, a chapter's title can be set, changed and cleared, and a scene can be moved from one chapter to another; after any of those, each chapter's number matches its place in the list; the last chapter cannot be removed; and removing a chapter that still holds scenes does what `O26` decides.

#### M21 — Transition editing

Depends on: `M18`, `M19`, `M20`.

- **Delivers:** `AddChoice`, `RelabelChoice`, `RetargetChoice`, `MoveChoice`, `RemoveChoice`, `SetFollowUp`, `ClearFollowUp`; the dock's transition editor, listing choices in reader-facing order with a target picker grouped by chapter.
- **Done when:** a complete branching story can be wired through the dock, and each refusal (blank label, target in another story, a choice on a non-Choice scene) shows its own message.

#### M22 — Scene images in the dock

Depends on: `M13`, `M18`.

- **Delivers:** `AttachSceneImage`, `ClearSceneImage`, `OpenSceneImage`; the authorized endpoint that serves an image only to members of its story and tells the browser it may keep its own copy, with the address and the caching headers settled in the plan (architecture section 5.6), the address naming the story and the image and not the scene, so that the image library can later show an image no scene uses; the upload control with server-side size and format checks; the image preview in the dock; a sentence in the `README` saying that an image is stored and served as it was uploaded, with any metadata inside it (the metadata risk in architecture section 8).
- **Done when:** an image can be attached, previewed, replaced and cleared; a non-member's request for the image is refused; an invalid upload is refused with a message.
- **Verify in the plan:** that `InputFile` on Interactive Server streams the file over the circuit and has a small default size limit, which the upload control must replace with the configured one (`O9`); and which `Cache-Control` value lets a browser keep an image that an endpoint requiring sign-in serves at an address naming its content hash.

#### M23 — Validation panel

Depends on: `M13`, `M18`, `M20`.

- **Delivers:** the dock's validation panel: run `ValidateStory` on demand, list errors and warnings by severity, and select the scene or chapter at fault from a problem.
- **Done when:** every violation of rules 1 to 6 and 9 in a story appears in the panel, and picking a problem selects its scene or chapter.

### Phase 4 — Interactive Canvas (`0.4.x`)

*Exit: the primary authoring loop happens on the canvas; the dock is the detail view.*

#### M24 — Story map query and auto-layout

Depends on: `M21`.

- **Delivers:** `GetStoryMap` for one chapter (each of its scenes with its kind, its title, a text excerpt and its image reference; each transition with its label; and, for a transition that enters or leaves the chapter, the chapter and scene at its far end); the plain canvas model classes (nodes, links, geometry); auto-layout that places every scene of the chapter without a saved position by depth from the chapter's entry scenes (the story's start scene, and any scene reached from another chapter), with the rest in a trailing column.
- **Settles:** `O32`.
- **Done when:** the layout is unit-tested for stories with no start, for a chapter with no entry scene, with cycles, and with unreachable scenes, and no two scenes share a position.

#### M25 — Static canvas

Depends on: `M16`, `M22`, `M24`.

- **Delivers:** the canvas design plan added to `0002-visual-direction.md`; SVG node components (styled by kind, with the scene's image drawn small as its thumbnail) and labeled link components, each with scoped styles; stub components for transitions that enter or leave the chapter, each naming the chapter and scene at its far end; the map fitted to the view; selection in sync between canvas and dock.
- **Done when:** a chapter renders as a readable map, and selecting a scene on the canvas or in the dock selects it in the other.
- **Verify in the plan:** whether an `<image>` inside SVG can be loaded lazily, as an `<img>` can.

#### M26 — Scene placement

Depends on: `M24`.

- **Delivers:** the `ScenePlacement` aggregate, its table and write interface; `PlaceScene`; saved positions returned by `GetStoryMap`, with auto-layout filling in only the scenes that have none; deleting a scene or a story removing its placements.
- **Done when:** a saved position survives a reload and survives edits to its scene, and deleting a scene or a story removes its placements.

#### M27 — Pan, zoom and node drag

Depends on: `M25`, `M26`.

- **Delivers:** the viewport class (pan, zoom about a point, fit, centre on a scene), hit-testing and the gesture state machine, all plain C#; the JS module (pointer capture, non-passive wheel, resize observation), which applies pan and zoom to the map in the browser and reports the viewport when the gesture ends, and which coalesces drag events to one call per animation frame with latest-wins backpressure; toolbar view controls; a drag saved through `PlaceScene` on release; the module's pan and zoom arithmetic as pure functions with JavaScript unit tests written first, and one file of cases that feeds both the JavaScript tests and the C# tests, which embed it at build time and read no file when they run (architecture section 5.7); the JavaScript test runner added to CI and to the `README`'s prerequisites, with where those tests live settled in the plan.
- **Settles:** `O28`.
- **Done when:** the viewport and gesture classes are unit-tested without a browser; the module's pan and zoom functions pass the same cases as the viewport class, in CI; the map pans, zooms and drags in the browser; and the maintainer has tried the interaction on localhost with a network delay added at the operating-system level, which the implementer sets up, at several round-trip values (50, 100 and 200 ms are placeholders, confirmed in the plan). Pan and zoom must stay smooth at every value, in the maintainer's judgement. The result for node drag at each value is reported to the maintainer, who decides whether drag also needs a browser-side preview.
- **Verify in the plan:** that a non-passive wheel listener and pointer capture behave as architecture section 5.7 assumes in the browsers the project supports; and how a network delay is added to loopback traffic on the machine used, which differs between operating systems.

#### M28 — Authoring on the canvas

Depends on: `M27`.

- **Delivers:** `AddSceneAt`, one command that adds a scene and places it in one transaction, used for adding a scene where the creator points (architecture section 5.7; decided on 2026-12-09); drawing a link by dragging from one scene to another, which adds a choice or sets a follow-up according to the source's kind, a new choice needing a label whose source (a prompt, or a placeholder the creator then edits) is settled in the plan; selecting a link to edit it in the dock.
- **Done when:** a story can be built from an empty map using the canvas for structure and the dock for detail.

#### M29 — Chapters on the canvas

Depends on: `M20`, `M28`.

- **Delivers:** following a stub, which opens the other chapter with the scene at the stub's far end selected and centred; selecting a scene in the dock opening its chapter on the canvas; moving a scene to another chapter from the canvas; a link to a scene in another chapter, made through the dock's target picker, appearing as a stub at once.
- **Done when:** a story of several chapters can be built and walked through on the canvas; every transition that crosses a chapter boundary appears as a stub at both of its ends; and following a stub always lands on the scene at its far end.

#### M30 — Validation overlays

Depends on: `M23`, `M27`, `M29`.

- **Delivers:** marks on the scenes a report blames and on the links leaving them, distinct for errors and warnings; picking a problem in the dock opens its chapter and centres its scene.
- **Done when:** every problem in the panel is visible on the map, and any edit made after a report clears its marks, so they never show a stale one.

### Phase 5 — Preview and MVP Close (`0.5.x`)

*Exit: the MVP. One creator designs, validates and reads through a story on localhost.*

#### M31 — Preview walkthrough

Depends on: `M21`, `M22`.

- **Delivers:** the `PlayableStory` value object in Domain, the immutable story the engine reads, and `GetPlayableStory`, whose response carries it; the first cut of the `Playthrough` engine (current scene, path taken, choose, go back, restart); the preview surface, whose component holds the engine and calls it directly, a deviation recorded in `.claude/rules/project/` (architecture section 5.9), showing each scene's text and image and its choices, and each chapter's number, with its title if it has one, when the reader enters it.
- **Settles:** `O36`.
- **Done when:** a story can be read from its start to any ending, and preview copes with an unfinished story (no start, a scene with no way out) by saying so.

#### M32 — MVP close

Depends on: `M31`.

- **Delivers:** one real story authored from start to finish on localhost; fixes, with tests, for what that exercise finds; a judgement of how the canvas loads with that story's images (the image risk in architecture section 8); the `README`, kept current since `M1`, completed to say what the MVP does and how to run it locally (prerequisites, the compose database, the connection string, applying the migrations, the first sign-in).
- **Settles:** `O39`.
- **Done when:** the maintainer accepts the MVP on that story, and a clean machine can be brought to a running local app by following the `README` alone. This milestone closes Phase 5, and its tag, `v0.5.0`, is the MVP.

### Phase 6 — Authoring Completion (`0.6.x`)

*Exit: the editor validates as the creator works, can be used without a pointer, and gives insight into a large story.*

#### M33 — Canvas keyboard access

Depends on: `M28`, `M29`.

- **Delivers:** keyboard equivalents for every canvas action: moving between scenes, selecting, moving a scene, adding a scene, starting and completing a link, panning and zooming; visible focus.
- **Done when:** a story can be authored on the canvas without a pointer.

#### M34 — Browser-level tests

Depends on: `M17`, `M28`.

- **Delivers:** per `O3`, which `M17` settled: either a small browser test suite covering what bUnit cannot (JS interop, prerender handoff, render-mode wiring, one pan, one zoom, one drag and one drawn link), with the statement `M17` recorded reduced to what the suite leaves uncovered, or, if the boundary was accepted for good, the statement `M17` recorded in `.claude/rules/project/` brought up to date with what the canvas added since.
- **Done when:** the suite runs in CI, or the maintainer approves the updated statement.

#### M35 — Live validation

Depends on: `M30`.

- **Delivers:** validation re-run after every change, debounced through `TimeProvider`; a problem count that is always visible; the panel and overlays updating without being asked.
- **Done when:** the debounce is unit-tested with a fake clock, and a broken story shows its count within one debounce interval of the edit that broke it.

#### M36 — Re-layout on demand

Depends on: `M27`.

- **Delivers:** a toolbar command that lays the current chapter's map out again by the auto-layout's rule, after the creator confirms that it replaces every saved position; the command that saves the new positions in one transaction.
- **Done when:** a tangled map takes the auto-layout's arrangement in one action, the new positions survive a reload, and declining the confirmation changes nothing.

#### M37 — Scene search and filter

Depends on: `M18`, `M20`, `M27`, `M29`.

- **Delivers:** a search box over the dock's scene list that matches scene titles and narrative text; a filter by scene kind; the query behind them; picking a result opens the scene's chapter, selects the scene in the dock and centres it on the canvas.
- **Done when:** a scene is found by a word from its title or from its text in a story of several hundred scenes, and the query returns nothing to a creator who does not belong to the story.

#### M38 — Image alt text

Depends on: `M22`, `M23`, `M25`, `M31`.

- **Delivers:** alternative text stored on the scene beside its image reference; the field in the dock; the text used as the image's `alt` on the canvas, in the dock and in preview; validation rule 10, a warning for a scene image that has none.
- **Done when:** alt text round-trips, is rendered wherever the image is, and is cleared with the image; a scene image without it appears in the validation panel as a warning.

#### M39 — Story image library

Depends on: `M22`, `M23`.

- **Delivers:** `ListStoryImages` (each image the story holds, with the scenes that use it); `RemoveStoryImage`, refused while a scene uses the image; choosing one of the story's images for a scene in place of uploading; the image library panel in the dock, which shows each image as a thumbnail and marks the unused ones; the warning of validation rule 6 for an image no scene uses. Whether an image can be uploaded straight into the library is settled in the plan.
- **Done when:** an image stays in the library after its scene clears it, can be given to another scene without uploading again, and can be removed once no scene uses it; removing an image a scene still uses is refused with a message; and an unused image appears in the validation panel as a warning.

#### M40 — Graph exports

Depends on: `M7`, `M18`.

- **Delivers:** `ExportStoryGraph` in DOT and in Mermaid, through the graph adapter; a download control.
- **Done when:** the exports of the corpus stories match expected text, and both formats download from the editor.

#### M41 — Story statistics

Depends on: `M18`.

- **Delivers:** `GetStoryStatistics`: scene counts by kind, ending counts by outcome, depth and branching factor; a statistics view in the dock.
- **Settles:** `O8`.
- **Done when:** each figure is unit-tested on the corpus stories, including stories with cycles.

### Phase 7 — Story Management (`0.7.x`)

*Exit: a deleted scene or story can be recovered, and a story can be copied.*

#### M42 — Trash for scenes

Depends on: `M19`.

- **Delivers:** deleting a scene moves it to the story's trash instead of destroying it; a trash view listing the story's deleted scenes and when each was deleted; restoring a scene; deleting a scene for good, which is the only way its rows are removed. An Editor restores a scene or deletes it for good (architecture section 5.8).
- **Settles:** `O22`.
- **Done when:** a deleted scene is restored with its title, text and outgoing transitions, and with its image as `O22` decides; no trashed scene appears wherever a story is read: on the map, in the scene list and the target picker, in search, statistics and the graph exports, in validation and in preview, except that the image library and the unused-image warning of validation rule 6 count it or not as `O22` decides, both the same way; and deleting a scene for good leaves nothing behind.

#### M43 — Trash for stories

Depends on: `M17`, `M42`.

- **Delivers:** deleting a story moves it, with everything it holds, to a trash instead of destroying it; a trash view listing the creator's deleted stories and when each was deleted; restoring a story; deleting a story for good, which is the only way its rows are removed. Only the Owner moves the story to the trash, restores it or deletes it for good, and a trashed story is listed only in its Owner's trash (architecture section 5.8).
- **Done when:** a deleted story is restored with everything it held, the scenes in its own trash among them; a trashed story appears in no library's list of stories; deleting it for good leaves nothing behind; and an Editor is refused each action on a trashed story.

#### M44 — Duplicate a story

Depends on: `M17`.

- **Delivers:** `DuplicateStory`, allowed to the roles `O16` gives export: a new story owned by the acting creator, with fresh ids and copies of every chapter, scene, transition, placement and image record; a control in the library. A later milestone that adds data to a story (the rulebook, encounters) extends the copy.
- **Settles:** the part of `O16` that is still open.
- **Done when:** the copy produces the same validation report as the original, changing either never changes the other, neither a non-member nor a Viewer can duplicate it, and an Editor can only if `O16` allows.

### Phase 8 — Collaboration and Administration (`0.8.x`)

*Exit: two creators work on one story at once, see each other's changes, and never lose an edit silently; an administrator can look after the server's accounts.*

#### M45 — Display name

Depends on: `M15`.

- **Delivers:** a display name on the account, asked for at registration and editable on an account page; the name shown in the shell; a rule for accounts created before the name existed, settled in the plan.
- **Done when:** integration tests cover setting the name at registration, changing it, and an account that predates it.

#### M46 — Invitations

Depends on: `M15`, `M45`.

- **Delivers:** in the host: an administration area that only the administrator reaches, as static SSR pages; issuing an invitation for an email address, which yields a single-use link with an expiry for the administrator to pass on; a list of pending invitations, each of which can be revoked; registration through an invitation link, accepting only the address the invitation names.
- **Done when:** integration tests cover registering through an invitation, and each refusal: no invitation, one that is expired, revoked or already used, a different email address, and a creator who is not the administrator trying to issue one.

#### M47 — Member management

Depends on: `M17`, `M45`, `M46`.

- **Delivers:** the host's accounts lookup service (an account id by email, display names for a set of ids), which uses short-lived contexts and is the only way an interactive component reaches account data (architecture section 5.8); `AddStoryMember` (the host finds the creator by email and passes the id), `ChangeMemberRole`, `RemoveStoryMember`, `TransferOwnership`, `ListStoryMembers`; the members view; shared stories listed in each member's library with their role.
- **Done when:** only the Owner can manage members; the story always has exactly one Owner; adding an address that no account uses says so plainly and points the Owner to the administrator's invitations. A signed-in creator can therefore learn whether an address has an account on this server, which the maintainer accepted on 2026-11-27.

#### M48 — The read-only editor

Depends on: `M47`.

- **Delivers:** a read-only dock and canvas for Viewers; what `O4` allows a Viewer beyond reading, applied to the queries and controls it concerns; a check that every command written so far has its test of a Viewer being refused, with any missing one added. The refusals themselves are not new here: every command has refused a Viewer since it was written (section 2, "Vertical units").
- **Settles:** `O4`.
- **Done when:** a Viewer can do what `O4` allows and nothing else, with the refusals enforced below the host (architecture section 5.5).

#### M49 — Live updates

Depends on: `M35`, `M41`.

- **Delivers:** the in-process broadcaster; the one host helper that runs a command and then tells it, which every host call site that runs a command uses from here on: the editor session of `M18`, the library page and, once it runs a command on a story, the administration area (architecture section 5.7; decided on 2026-12-09); the editor session extended to listen to the broadcaster; the library, canvas, dock, validation and statistics refreshing when another creator saves. It also records, in `.claude/rules/project/`, the convention section 3 assigns to this milestone.
- **Settles:** `O38`.
- **Done when:** a host integration test with two sessions shows one seeing the other's change, whether it was made in the editor or from the library page, and a circuit that closes leaves no subscription behind.
- **Verify in the plan:** how a host integration test holds two sessions, since there is no in-process client for a circuit: the test either drives the session objects directly or needs a browser.

#### M50 — Conflict experience

Depends on: `M49`.

- **Delivers:** the reload prompt that keeps an uncommitted draft visible when someone else changed the scene; defined behaviour when the scene being edited, the selected link's target, or the story itself is deleted by someone else, and when the creator's own role is changed or their membership removed while the editor is open; integration tests for the delete-while-linking race.
- **Done when:** each case this milestone defines has an integration test, and in none of them is a committed change lost or a draft discarded without the creator being told.

#### M51 — Administrator: accounts and password reset

Depends on: `M46`.

- **Delivers:** in the administration area, a page listing the accounts; resetting an account's password to a one-time value the administrator passes on, which the creator must replace at the next sign-in.
- **Done when:** integration tests prove a creator who is not an administrator is refused at the accounts page and each of its form posts, and a reset password signs in once and forces a change.
- **Verify in the plan:** that Identity has nothing built in that forces a password change at the next sign-in, so the forced change is the host's own; and what a circuit already open does after its account's password is reset.

#### M52 — Administrator: removing an account

Depends on: `M47`, `M49`, `M51`.

- **Delivers:** the administration use case `RemoveCreator`, which takes no acting creator and is called only from the administration area (architecture section 5.5), through the helper of `M49` that tells the broadcaster; on the accounts page, removing an account (`O24`), which is refused for the administrator's own account (decided on 2026-12-09), with what a circuit the removed account still has open may do settled in the plan. It also records, in `.claude/rules/project/`, the convention section 3 assigns to this milestone.
- **Settles:** `O24`.
- **Done when:** integration tests prove a creator who is not an administrator is refused at the form post that removes an account; removing the administrator's own account is refused; a removed account's open circuit can run no further command; and removing an account does what `O24` decides.
- **Verify in the plan:** whether a circuit stays authenticated after its account is removed, until something checks again.

#### M53 — Administrator: storage and the quota

Depends on: `M22`, `M43`, `M44`, `M47`, `M51`.

- **Delivers:** the administration use case `ListStorageByOwner`, which takes no acting creator and is called only from the administration area (architecture section 5.5); the accounts page showing the storage each account's images use; a storage quota, which is one limit for every account, read from configuration and counted over every image record of the stories an account owns; it is enforced by the handler that accepts an upload and by `DuplicateStory`, which `M44` built before the quota existed (decided on 2026-12-09). The two cases of `O42` are built as it decides, a check in `TransferOwnership` among them if it says so.
- **Settles:** `O42`.
- **Done when:** the accounts page shows the storage each account uses, an upload or a duplication over the quota is refused with a message, and a trashed story and a transfer of ownership are treated as `O42` decides.

### Phase 9 — Game Rules: State, Conditions and Dice (`0.9.x`)

*Exit: a story's rules for state, conditions and checks are authored and validated.*

#### M54 — Game rules document

Depends on: nothing. It is written in its numeric place, after `M53`, and must be approved before `M55` starts.

- **Delivers:** `docs/design/0003-game-rules.md`, written from architecture section 6 and the maintainer's decisions on it. No code. The document also closes what the second independent review, of 2026-12-09, found undefined in the rules milestones: which milestone delivers the part of validation rule 7 that covers encounters, since `M60` extends only rule 3; how an enemy's image (architecture section 6.5) relates to rule 6, the image library, alt text and the storage quota; what the "death effect" of rule 8 is, since section 6.3 defines none; how the health stat is designated; what deleting a scene, or moving it to the trash, does to a check, a table or an encounter that targets it; whether the engine of `M62` tracks the deck and applies card effects, since the state panel gains the deck only in `M65`; that `M62` extends `PlayableStory` and `GetPlayableStory` with the rulebook, conditions and effects, as `M58` and `M60` say for theirs; and that the "Done when" of `M57` tests the default death ending it delivers. Where an answer changes a milestone, the change that records the approval makes it.
- **Settles:** `O1`, `O34`.
- **Done when:** the maintainer approves the document. No later milestone of Phases 9 to 11 starts before that.

#### M55 — Rulebook: stats, items and flags

Depends on: `M18`, `M54`.

- **Delivers:** the `Rulebook` aggregate with stat, item and flag definitions and starting values; its tables, write interface and commands; `GetRulebook`; the rulebook editor in the dock.
- **Done when:** definitions can be added, changed and removed with their invariants enforced, and the rulebook has its own version so editing it never conflicts with editing a scene.

#### M56 — Conditions on choices

Depends on: `M28`, `M31`, `M55`.

- **Delivers:** the `Condition` value object, with nested ALL and ANY groups and the predicates of architecture section 6.2, including stat against stat and scene visited; conditions stored on choices; the *hidden when unavailable* and *once-only* marks on a choice; the condition editor in the dock; conditional links drawn distinctly on the canvas; the part of validation rule 7 that covers conditions.
- **Done when:** a condition that names an undefined stat, item or flag, or a scene that no longer exists, is a validation error, and preview still offers every choice.

#### M57 — Effects on scenes and choices

Depends on: `M55`.

- **Delivers:** the `DiceExpression` value object; the `Effect` value objects, whose amounts are a fixed number or a dice roll; the *once-only* mark on an effect; effects stored on scenes and on choices, in order; the effect editor in the dock; the rulebook's default death ending, with what deleting that scene does to the rulebook (architecture section 6.3); the part of validation rule 7 that covers effects.
- **Done when:** an effect that names an undefined stat, item or flag is a validation error, and effects keep their order, their marks and their dice through a round trip.

#### M58 — Dice checks and random tables

Depends on: `M28`, `M31`, `M55`, `M57`.

- **Delivers:** check choices, roll-over or roll-under, with a success target and a failure target; table choices with a target for each result range; the check and table editors in the dock; check and table links drawn with every outcome on the canvas; validation rule 3 extended to require both targets of a check and, for a table, ranges that cover every total exactly once; the part of rule 7 that covers checks; `PlayableStory` and the engine of `M31` extended so that preview offers a check or a table as a pick among its outcomes.
- **Done when:** a check with a missing target or an undefined stat is a validation error, as is a table with a gap, an overlap or a missing target; preview offers a check or a table as a pick among its outcomes.

### Phase 10 — Combat Encounters (`0.10.x`)

*Exit: card- and dice-based encounters are authored and validated.*

#### M59 — Cards and the starting deck

Depends on: `M57`.

- **Delivers:** card definitions and the starting deck in the rulebook, with a card's roll optionally adding a stat; the add-card and remove-card effects; the card editor in the dock; the part of validation rule 7 that covers cards.
- **Done when:** cards can be defined and the starting deck composed, and an effect naming an undefined card, or a card naming an undefined stat, is a validation error.

#### M60 — Encounter scenes

Depends on: `M28`, `M31`, `M55`, `M57`.

- **Delivers:** the Encounter scene kind with its enemy definition, its victory and defeat targets and its optional escape target; its persistence; the encounter editor in the dock; the encounter node and its outcome links on the canvas; validation rule 3 extended to encounters; `PlayableStory` and the engine of `M31` extended so that preview offers an encounter as a pick among its outcomes.
- **Done when:** an encounter missing its victory or its defeat target is a validation error, and preview offers an encounter as a pick among its outcomes.

#### M61 — Rulebook consistency

Depends on: `M59`, `M60`.

- **Delivers:** validation rule 8: starting values within their bounds, a health stat designated when the story has an encounter or a death effect, a non-empty starting deck when the story has an encounter.
- **Done when:** each inconsistency is reported as an error naming what is missing.

### Phase 11 — Playtest (`0.11.x`)

*Exit: a creator plays a story from its start, or from any scene, to an ending with every rule applied.*

#### M62 — Playthrough engine: state, conditions and effects

Depends on: `M31`, `M56`, `M57`.

- **Delivers:** the `Playthrough` engine extended with a rules-on mode: starting state from the rulebook, the history of visited scenes and of used once-only choices and effects, conditions gating choices, hidden and once-only choices, effects on entering a scene and on taking a choice with fixed or rolled amounts, the default death ending; the seeded dice source and how it reaches the engine. Preview remains the same engine with rules off. What "go back" does with rules on is settled in the plan.
- **Done when:** every condition and effect form is unit-tested with fixed inputs, including a once-only effect inside a loop, and the same seed and the same picks always produce the same playthrough.

#### M63 — Playtest surface

Depends on: `M48`, `M62`.

- **Delivers:** the playtest surface: play with rules on, locked choices shown as locked, hidden choices left out, a state panel (stats, inventory, flags), a log of every effect, restart, and replay from a seed. Until `M64` and `M65` resolve them, a playtest offers a check, a table or an encounter as a pick among its outcomes, as preview does. The surface is open to a Viewer only if `O4` allowed playtesting.
- **Done when:** a story with conditions and effects can be played to an ending in the browser, and a replay from the logged seed repeats it.

#### M64 — Dice checks and random tables in play

Depends on: `M58`, `M63`.

- **Delivers:** check and table resolution in the engine; the roll shown on the playtest surface and written to the log.
- **Done when:** checks of both forms are unit-tested at the boundary of success and failure, tables at the edges of each range, and a playtest shows each roll with its dice and its modifier and difficulty, or its range.

#### M65 — Combat in play

Depends on: `M59`, `M60`, `M63`.

- **Delivers:** encounter resolution in the engine (draw, hand, play, pass or escape, card effects with a stat added to a roll, enemy attack, discard and reshuffle, victory, defeat and escape); the combat view on the playtest surface; the deck in the state panel.
- **Done when:** every card effect and every outcome is unit-tested with fixed dice, and an encounter can be fought to victory, to defeat and to an escape in the browser.

#### M66 — Playtest from any scene

Depends on: `M63`.

- **Delivers:** starting a playtest at a chosen scene, with state the creator sets first (stat values, inventory, flags and deck, beginning from the rulebook's starting values); the control on the canvas and in the dock; the chosen scene and state written at the head of the log, so the run can be repeated.
- **Done when:** a playtest started at a deep scene with edited state behaves as one that reached that scene with that state, and state outside the rulebook's bounds is refused.

### Phase 12 — Story Package, Hardening and Release (`1.0.0`)

*Exit: the full promise of architecture section 1, demonstrable on a real story on a hosted server.*

#### M67 — Package format and export

Depends on: `M61`.

- **Delivers:** `docs/design/0004-story-package-format.md`; `ExportStoryPackage`, writing the manifest (story, chapters, scenes, transitions, rulebook, encounters, and positions under the `editor` section) and the referenced images into a zip; a download control.
- **Settles:** the part of `O19` that is still open.
- **Done when:** the manifest of an exported corpus story matches its specification, and only the roles `O16` allows can export.

#### M68 — Package import

Depends on: `M53`, `M67`.

- **Delivers:** `ImportStoryPackage`: the manifest and every image validated before anything is written, fresh ids for everything, one transaction, the importer as Owner; the storage quota of `M53` checked before anything is written (decided on 2026-12-09); an upload control.
- **Done when:** export followed by import yields a story that validates and plays identically; importing the same package twice yields two independent stories; a malformed or oversized package, or one that would take the importer over the storage quota, is refused and leaves nothing behind.

#### M69 — Deployment

Depends on: `M12`, `M13`, `M15`.

- **Delivers:** how the server is built, configured, migrated and run, as `O5` decides; a health endpoint; a cleanup step the operator runs, which removes the image files that no story holds and is built against its race with an upload in flight (architecture section 8); the step by which the operator lets the administrator back in after a lost password, as `O25` decides; operator notes covering configuration, registering the first account before the server's address is shared, the image folder, backing up the database and the image folder so that they agree, upgrades and that recovery. Architecture section 8 gives the reasons for the two additions to the notes.
- **Settles:** `O5`, and the part of `O25` that is still open.
- **Done when:** a clean machine can be brought to a running server by following the operator notes alone; the cleanup step removes a file no story holds and leaves every file a story holds; and the recovery step, followed from the notes, lets the administrator sign in again.

#### M70 — Security pass

Depends on: `M65`, `M66`, `M68`, `M69`.

- **Delivers:** a review, with fixes and tests, of authorization on every use case and endpoint, upload validation, path containment, antiforgery, transport security and sign-in lockout.
- **Done when:** every command and query on a story, and every endpoint, has a test proving that a non-member is refused and, where a role is required, a member without it; the use cases that act on no existing story (`CreateStory`, `ImportStoryPackage`, `ListStories`) are proved to need a signed-in creator; and the administration use cases are called from the administration area only.

#### M71 — Hardening on a real story

Depends on: `M69`.

- **Delivers:** a large, real story authored on a deployed server; measurements of the canvas over a real network, including how a chapter with many images loads; fixes for what the exercise finds.
- **Done when:** the maintainer accepts the editor's behaviour on that story.

#### M72 — Documentation and release

Depends on: `M70`, `M71`.

- **Delivers:** the `README` walkthrough with screenshots; the design documents brought up to date; version `1.0.0`; the `v1.0.0` tag.
- **Done when:** the maintainer approves the release.

### 2.1 Feature checklist

Every feature is traceable to the milestones that deliver it:

| Tier | Feature | Milestones |
|---|---|---|
| MVP | Scenes of kind Choice, Linear, Ending, with a title; ordered labeled choices; one start scene | `M3`, `M4`, `M5` |
| MVP | Chapters: numbered by their order, optionally titled, one per scene | `M4`, `M5`, `M20` |
| MVP | Structural validation rules 1 to 5 and 9; cycles legal and analyzed | `M6`, `M7` |
| MVP | Durable storage | `M8`, `M10`, `M11` |
| MVP | Stale edits refused | `M9`, `M10`, `M18` |
| MVP | Image attach with content-hashed files; image integrity validation | `M12`, `M13`, `M22` |
| MVP | Accounts: the first account, sign-in, change password | `M15` |
| MVP | Story library with recent stories | `M17`, `M18` |
| MVP | Form-based editing of scenes, transitions and images | `M18`, `M19`, `M21`, `M22` |
| MVP | On-demand validation panel with navigation | `M23` |
| MVP | Canvas: nodes, links, auto-layout | `M24`, `M25` |
| MVP | Canvas: pan, zoom, drag, saved positions | `M26`, `M27` |
| MVP | Canvas authoring; canvas and dock in sync | `M25`, `M28` |
| MVP | One chapter per canvas view; links between chapters as stubs | `M24`, `M25`, `M29` |
| MVP | Validation overlays | `M30` |
| MVP | Preview walkthrough | `M31` |
| MVP | The MVP accepted on a real story; a `README` for running locally | `M32` |
| v1 | Canvas keyboard access; browser-level tests | `M33`, `M34` |
| v1 | Live validation with a visible problem count | `M35` |
| v1 | Re-layout on demand | `M36` |
| v1 | Scene search and filter | `M37` |
| v1 | Image alt text | `M38` |
| v1 | Image library per story | `M39` |
| v1 | DOT and Mermaid exports | `M40` |
| v1 | Story statistics | `M41` |
| v1 | Trash for scenes and stories | `M42`, `M43` |
| v1 | Duplicate a story | `M44` |
| v1 | Display name | `M45` |
| v1 | Registration by invitation | `M46` |
| v1 | Multi-creator editing with roles | `M47`, `M48` |
| v1 | Live updates and conflict detection | `M49`, `M50` |
| v1 | Server administrator, password reset, storage quotas | `M51`, `M52`, `M53` |
| v1 | Game state: stats, inventory, flags | `M55` |
| v1 | Conditions, effects, dice checks | `M56`, `M57`, `M58` |
| v1 | Combat encounter authoring | `M59`, `M60`, `M61` |
| v1 | Story simulation with full game state | `M62`, `M63`, `M64`, `M65` |
| v1 | Playtest from any scene | `M66` |
| v1 | Story package export and import | `M67`, `M68` |
| v1 | Hosted deployment | `M69`, `M70`, `M71` |
| v1 | Documentation and release | `M72` |

## 3. Workflow

Per `workflow-core`, `workflow-solo` and `workflow-agent-review-solo`:

1. **Plan.** Take the next milestone from section 2 in numeric order. Draft a plan for it — how its "Delivers" will be built and tested, and the open decisions it settles — and present it. Work starts only after the maintainer approves the plan. This step is the project's own convention: none of the three modules asks for a plan.
2. **Branch.** All work happens on `feature/M<number>-<description>`. Never commit to the default branch.
3. **Build with TDD.** A failing test before any production code. `dotnet test` after every change.
4. **Hand off.** The implementer ends with a handoff summary: intent, tests added, deliberate rule deviations. It restates each recorded deviation the change relies on, with the rule file that records it.
5. **Review.** The `code-reviewer` agent, in a separate context, reads the branch's whole diff against the default branch and returns a findings report citing the rule each finding violates. It edits nothing.
6. **Adjudicate.** The maintainer decides which findings are accepted. The implementer fixes them. Any further review covers only the fix commits, and the maintainer may waive it.
7. **Merge.** Only on the maintainer's explicit approval: squash-merge into the default branch as one commit. There is no pull request.

Conventions, settled by the maintainer on 2026-11-23 (`O13`):

- Each phase is one minor version. `Version` in `Directory.Build.props` is `X.Y.0-preview.N` during a phase, with `N` starting at 1 in each phase and advancing once per merged milestone, so `M1` sets `0.1.0-preview.1`. The milestone that closes a phase drops the suffix and gets an annotated tag (`v0.3.0`). Phase 12 runs as `1.0.0-preview.N` and closes as `1.0.0`.
- There are no patch versions before `1.0.0`. The `x` in a phase heading (`0.1.x`) names the version line and nothing more.
- The tag that closes Phase 5, `v0.5.0`, is the MVP.
- Milestones are worked in numeric order only (section 2).
- From `M16` on, a UI milestone adds its design plan to `0002-visual-direction.md` before building. `M14` and `M15` come before that document exists and are built unstyled.
- Screenshots for a handoff are shown to the maintainer in the session and are not committed. `M72` adds the ones the `README` needs.
- The `README` is kept current milestone by milestone, as the maintainer decided on 2026-11-30. A milestone updates it, on its own branch, when it changes what a reader would do or see: a prerequisite, a command, a configuration value, or something a creator can now do. It describes only what is merged and carries a status line naming the version the repository is at. The reviewer checks it with the rest of the change. This is part of every milestone's scope without being listed in its "Delivers". `M32` proves the `README` on a clean machine, and `M72` adds the walkthrough.
- `CLAUDE.md`'s current state is kept the same way, as the maintainer decided on 2026-11-30. Each milestone sets it, on its own branch, to name that milestone as the last one merged and the version it sets, so the squash commit carries the update and nothing is committed to the default branch for it. The reviewer checks it with the rest of the change. This too is part of every milestone's scope without being listed in its "Delivers".
- The project's own rules live in `.claude/rules/project/`, where `core/workflow-core.md` has a project record them, as the maintainer decided on 2026-12-09. `M1` creates the folder with the conventions of this list that a change can break, as rule files with no `paths:` frontmatter, since they hold for the whole repository. Each convention or deliberate deviation that a later milestone establishes is added there on that milestone's branch, to the file that already covers its subject or to a new one, which is path-scoped when it governs only some of the files. Until 2026-12-09 these documents had `CLAUDE.md` record them. Claude Code loads these files without an import, `workflow-agent-review-solo` puts them within the reviewer's authority, and a sync neither writes nor audits them. No milestone edits a synced module: a change to one is made in claude-rules and arrives with the next sync. A deviation or a reading recorded in that folder prevails over the module rule it names. No module says which of the two the reviewer follows, so this is the maintainer's decision for the project, taken on 2026-12-09, and `M1` records it as a rule file.
- The conventions these documents state with no module behind them are recorded the same way, each by the first milestone that applies it, so that the reviewer can cite them (decided on 2026-12-09): the acting creator's id as a required parameter of every read-interface method that reads a story's data from the database, by `M6` (architecture section 5.5 names the one exception, the image-store read interface); foreign keys between aggregates that do not cascade, by `M10`; no command deletes an image file, by `M12`; no interactive component injects Identity's user manager, its sign-in manager or the accounts `DbContext`, by `M15`; a command authorized inside its handler and never only in the host, the whole-story operations of section 2, and the reading of section 2 on a "Done when" that spans a command and a query, by `M17`; every command run through the one host helper, by `M49`; and the administration use cases as the one exception to the acting creator, by `M52`. This list is complete: another convention gets a rule file when the maintainer adds it here.

Standard loop:

```
dotnet build                          # zero warnings
dotnet test                           # after every change; integration tests need Docker
dotnet format --verify-no-changes     # enforced in CI
```

## 4. Risks

These are the risks to delivery. The architecture lists the technical risks.

| Risk | Likelihood | Mitigation |
|---|---|---|
| v1 is large: twelve phases, 72 milestones | High | Every milestone merges on its own and every phase ends in something usable; milestones are taken in numeric order; scope changes go through the maintainer |
| The game-rules proposal changes after work has started | Medium | Rules approved in their own document (`M54`) before any rules milestone; `M1` to `M53` do not depend on them |
| The milestone numbers freeze before the game rules are approved: `M55` to `M66` are defined from a proposal, so approving the rules (`M54`) may add, remove or reshape milestones | Medium | The numbering rule of section 2 covers it: an added milestone takes a letter and a removed one retires its number. The change that records the approval updates the definitions, the "Depends on" lines and the checklist together |
| One maintainer approves 72 plans, decides every disputed review finding and performs every "Done when" that needs a person | High | Accepted: the project moves at the maintainer's pace. A milestone starts only when the one before it is merged, so nothing piles up behind a waiting approval, and four milestones were split on 2026-12-09 so that each fits one review |
| A real story exists from `M32`, and nothing before `1.0.0` says a later migration must keep existing data | Medium | Open (`O39`). Until it is settled, a milestone whose migration would lose data says so in its plan |
| The rule set changes in its own repository while the project runs, so the copied modules fall behind, or a later sync changes the rules in the middle of a phase | Medium | `tools/sync.ps1 -Check` audits the copy against its source (architecture section 4.2) at the handoff of each milestone that closes a phase. A re-sync is a change of its own, which the maintainer approves and which is made only between milestones, so the rules never change while a milestone is being built (`O40`, settled on 2026-12-24) |
| Collaboration is built and accepted with every creator on one machine: Phase 8 runs on localhost, and the first use over a real network is `M71` | Medium | Accepted. The integration tests of `M49` and `M50` cover the cases those milestones define, and what `M71` finds is in its own scope to fix. Whether a second person takes part in `M71` is the maintainer's choice |

## 5. Open decisions

None of these is decided unless its row says it is settled. Each open one has a proposed default; ask the maintainer while planning the named milestone, before its plan is approved.

| # | Question | Proposed default | Settle by |
|---|---|---|---|
| `O1` | The game rules of architecture section 6 | As proposed | `M54` |
| `O2` | Canvas positions: one shared layout per story or one per creator; conflict policy | Settled on 2026-12-09: one shared layout per story, last writer wins, in a `ScenePlacement` aggregate, which `M26` builds. Both documents were already written to that default | Settled |
| `O3` | Browser-level tests (Playwright) for JS interop and render-mode wiring, or accept as boundary | A small Playwright suite, built by `M34`. Decided on 2026-12-09: the question is asked at the first interactive page and not after the MVP, because `frontend-blazor` has a project test in a browser what bUnit cannot cover, or accept it as a boundary and say so. The same plan says what is accepted as a boundary until the suite exists | `M17` |
| `O4` | What a Viewer may do beyond reading: validate, preview, playtest. A Viewer never exports a package or duplicates a story (decided on 2026-12-09, under `O16`). Search, statistics, the graph exports, the image library list and the trashed scenes count as reading (decided on 2026-11-30) | Validate, preview and playtest | `M48` |
| `O5` | Deployment artifact, how migrations are applied, where data-protection keys are kept, reverse proxy assumptions | A container image; migrations applied by an explicit step before start | `M69` |
| `O6` | Account deletion and any password recovery without email | Settled on 2026-11-24: deletion by the creator is a post-v1 candidate; recovery is the administrator's reset in v1 (`M51`), and the MVP has none, which is a known limit | Settled |
| `O7` | Automated batch playthroughs or rule-aware reachability analysis | Settled on 2026-11-24: not in v1; a post-v1 candidate (section 1.3) | Settled |
| `O8` | Exact definitions of the statistics, notably "longest path" in a graph with cycles | Depth of the deepest scene from the start | `M41` |
| `O9` | Image size limit and accepted formats | PNG, JPEG, WebP; limit from configuration | `M12` |
| `O10` | Ids as plain `Guid` or one-member value objects | Settled on 2026-12-30: plain `Guid`, since no rule constrains an id. The caller gives a `Scene` its id, and the `Scene` creates the id of each choice it adds. Decided on 2026-12-31, with the plan of `M4`: the caller gives a `Story` its id, and the `Story` creates the id of each chapter it adds. Who creates the id of an entity inside any other root is not decided here | Settled |
| `O11` | Concurrency token: an explicit version the root increments, or a PostgreSQL system column | Explicit version, since a child-row change must also count | `M9` |
| `O12` | Whether to show who else has the story open | Settled on 2026-11-24: no, in the MVP and in v1 (section 1.4); a post-v1 candidate (section 1.3) | Settled |
| `O13` | Versioning and tagging conventions of section 3 | Settled on 2026-11-23: as proposed, with the clarifications section 3 now carries | Settled |
| `O14` | Default branch name; repository license | Settled on 2026-12-24: both are kept as the initial commit has them, `master` as the default branch and the Apache 2.0 `LICENSE` | Settled |
| `O15` | Model and effort the `code-reviewer` agent is pinned to | Settled on 2026-12-29: the `fable` model alias at `xhigh` effort. The alias is pinned and not a full model id, so the reviewer moves to each new Fable model without an edit to its definition | Settled |
| `O16` | Whether an Editor may export a story package, as the Owner may. Duplicating a story (`M44`) follows the answer | Yes: Owner and Editor. The rest of this question was settled on 2026-12-09: a Viewer never exports a package or duplicates a story, and any signed-in creator imports a package, becoming the Owner of the story it creates | `M44` |
| `O17` | How the canvas is tried over a real network while the MVP runs only on localhost | Settled on 2026-11-24: `M27` tries it on localhost with a simulated network delay; the measurement over a real network stays in `M71` | Settled |
| `O18` | Whether the MVP's `Story` aggregate already holds members and the three roles | Settled on 2026-11-24: yes, as `D15` and `D16` describe. Managing members and the read-only editor wait for v1 (`M47`, `M48`) | Settled |
| `O19` | Narrative text format | Settled on 2026-11-24 for the MVP: plain text in paragraphs, with no formatting marks. Still open: whether formatting is added later, which is decided when the package format is specified | `M67` |
| `O20` | Whether the MVP ends with a closing milestone | Settled on 2026-11-23 with the milestone map: yes, `M32` | Settled |
| `O21` | Whether a scene must have a title | Settled on 2026-12-30: optional. A scene without one is shown by a text excerpt; a title that is given is a `SceneTitle` value object, non-blank and at most 200 characters, kept as given and not trimmed | Settled |
| `O22` | What restoring a scene from the trash brings back, how the trash treats a scene's chapter, image and placement, whether a trashed scene still counts as using its image (which decides whether the image library can remove that image meanwhile, and whether validation rule 6 warns that it is unused), and whether duplicating a story copies its trashed scenes | Its own content and outgoing transitions; links that other scenes had to it are not restored. A duplicate holds no trashed scenes. The rest is settled in the plan | `M42` |
| `O23` | How an account becomes an administrator | Settled on 2026-11-24: the first account registered on an empty server (`D12`) | Settled |
| `O24` | What happens to the stories of a removed account | The stories it owns are deleted with it, after the administrator confirms; it is removed from the stories it only belongs to | `M52` |
| `O25` | Whether there can be more than one administrator, and how an administrator who has lost their password gets back in | Settled on 2026-12-09 for the first part: v1 has exactly one administrator, the first account (`O23`), and that account cannot be removed. Still open: the operator step on the server that lets the administrator back in, described in the operator notes. Until that step exists a lost administrator password cannot be recovered, as in the MVP | `M69` |
| `O26` | What removing a chapter does to the scenes in it | Settled on 2026-12-31: a chapter can be removed only when it is empty; the creator moves or deletes its scenes first | Settled |
| `O27` | Which graph library the adapter wraps (`D7`). It must provide what architecture section 5.6 lists | Ask. No library is named before `M6` is planned. Decided on 2026-12-09: it is settled there and not in `M7`, because the analyzer interface is designed there and the architecture has the library's API read first | `M6` |
| `O28` | Which JavaScript test runner tests the JS module's pan and zoom functions, and where those tests live | Ask. One that needs nothing installed beyond the JavaScript runtime is preferred | `M27` |
| `O29` | What a command does when the story or scene it names no longer exists, what a foreign-key violation at save becomes, and how a refusal that is not a domain invariant is reported (an upload the image store refuses, the storage quota, an image still in use, a malformed package) | Both stale cases throw the conflict exception of architecture section 5.5, since each means the creator's view is out of date. Each other refusal is its own `sealed` exception declared in Application, deriving directly from `Exception` and translated only in a component or endpoint, as a domain exception is | `M9` |
| `O30` | The domain shape of "a story holds an image": an aggregate of its own, part of `Story`, or a row with no domain type | An aggregate of its own (story id, image reference, size in bytes). `design-cqrs` has a command change stored state only through a root, and inside `Story` every upload would change the story's version | `M13` |
| `O31` | What "resolves to a stored image" means in validation rule 6: a `story_images` row, or a file in the image folder | A row. Validation reads no file; a file missing from the folder is an operator matter, for the notes on backups | `M13` |
| `O32` | Where auto-layout runs, which decides how `RelayoutChapter` gets its positions, and whether depth counts paths that leave the chapter | In Application, as one plain class that `GetStoryMap` and `RelayoutChapter` both use. The analyzer computes and performs no I/O, so the read and write split of `design-cqrs` does not bind its interface. Depth counts transitions inside the chapter only | `M24` |
| `O33` | Which commands carry the version their edit was based on | Those that edit a scene's content or the rulebook. A command on `Story` (title, start scene, chapters, members) carries none: it loads, changes and saves, and the database check alone guards it, so creators changing different parts of a story do not refuse each other. Decided on 2026-12-09: asked in `M17`, whose `RenameStory` is the first command the answer governs | `M17` |
| `O34` | When a story's `Rulebook` comes to exist, for new stories and for those created before it | The first command that edits it creates it; a story without one has no definitions | `M54` |
| `O35` | The form of the story corpus and the project it lives in, since several test projects use it | Code that builds real aggregates, from which the snapshot is derived, in one shared project under `test/` that the test projects reference. The areas table says whether that project joins the area | `M7` |
| `O36` | Which kind of domain type `Playthrough` is: `design-domain-model` lists five, and it matches none | It follows the shape rules of an entity (a class, private state, changed only through its methods, refusals as domain exceptions) with no id and no aggregate, recorded as a deliberate deviation | `M31` |
| `O37` | Whether the interactive pages prerender, and how load-once data and the editor session cross the handoff | They prerender. Load-once data crosses with persistent component state, and the editor session subscribes to nothing before its circuit exists | `M17` |
| `O38` | What the broadcaster is told when a change concerns creators and not one open story: a creator added to or removed from a story, a story created, deleted or restored | The helper names the story and the creators concerned, and each library listens for its own creator | `M49` |
| `O39` | Whether a migration must keep the data a database already holds, before `1.0.0` | From the MVP's tag on, yes: a migration keeps existing data unless the maintainer agrees, in that milestone's plan, to drop it. Before that tag a database may be recreated | `M32` |
| `O40` | When the synced rule modules are audited against their source, and how a re-sync is done | Settled on 2026-12-24: `tools/sync.ps1 -Check` is run at the handoff of each milestone that closes a phase. A re-sync is a change of its own, made between milestones on a `feature/rules-sync-<short-sha>` branch, reviewed as any change is, and it does not advance `Version`. `.claude/rules/project/rule-set.md` records both | Settled |
| `O41` | Which kind a new scene has, and whether `AddScene` takes one | Settled on 2026-12-30: a new scene is a Choice scene with no choices, and `AddScene` takes no kind; the creator changes it with `ChangeSceneKind` | Settled |
| `O42` | Whether a story in the trash counts toward its Owner's storage quota, and whether a transfer of ownership is checked against the new Owner's quota | A trashed story counts. A transfer that would take the new Owner over the quota is refused | `M53` |

## 6. First actions

1. **Read this document, the architecture and every imported rule module.** Both documents are settled, as the maintainer declared on 2026-12-09, so the first milestone can be planned.
2. **Plan `M1`.** Settle `O14` and `O40` with the maintainer as part of the plan, and present it for approval. `O13` is already settled (section 3).
3. **Deliver `M1`**: the scaffolded repository, the synced rule set, `CLAUDE.md`, the first `README` and green CI. `CLAUDE.md` states what the project is, points to this document and to the architecture, gives the current state and the commands, carries the pasted `@import` lines and the `## Architecture areas` table, points to the project's own rules in `.claude/rules/project/`, and lists the constraints an agent would not guess: strict TDD, never commit to the default branch, plans need approval, under `src/` only the host references Infrastructure, integration tests need Docker.
4. **Deliver `M2`**: the reviewer agent, settling `O15`.
5. **Continue through section 2 in numeric order**, one milestone per branch, starting with `M3` (which settles `O10`, `O21` and `O41`). Each milestone updates `CLAUDE.md`'s current state on its own branch, before the merge (section 3).
