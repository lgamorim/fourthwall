# Overlay — Persistence (EF Core)

Add when the project maps entities with Entity Framework Core.

- An **EF-mapped entity type** is any class a `DbContext` maps, the
  outbox row of `design-event-driven.md` included. The entity of
  `design-domain-model.md` is a narrower thing, so this term keeps its
  qualifier.
- ORM exception to the records rule: EF-mapped entities that require mutable,
  parameterless-constructible state may remain classes with settable
  properties. The exception covers EF-mapped entity types only.
- Keep mapping in the `DbContext` (`OnModelCreating`) or
  `IEntityTypeConfiguration<T>` types — not scattered as data annotations on
  domain types.
- Schema changes go through EF migrations checked into the repo; never
  hand-edit the database.
- Migrations are `dotnet ef migrations add` output, so core's coding
  standards do not bind them. Keep them in one folder that `.editorconfig`
  marks `generated_code = true`, which keeps the analyzers and
  `dotnet format` off them. A migration is edited only to change what it
  does, such as adding a data step, never to satisfy a style rule.
- Anything asserting **provider behavior** — SQL translation, migrations,
  constraints, transactions, concurrency tokens — belongs under
  `.IntegrationTests` against a real engine (Testcontainers/Npgsql). An
  in-memory shim silently diverges from the real provider and gives false
  confidence exactly where it matters.
- The in-memory provider is acceptable only for **mapping/configuration smoke
  tests**: checks on the model's shape (an entity round-trips, a key or index is
  configured) whose result would be identical on any provider. Keep those in the
  unit-test project and don't let them grow into provider assertions.

The rules in the list below bind an area for which an imported overlay
names a **persistence location**; a **host** is that overlay's term
too. They bind no area, and no repo, for which none names one.

- The `DbContext` and its mapping live in the persistence location,
  and its migrations in the folder that overlay names for migration
  files a tool generates, where it names one. Where
  `frontend-blazor.md` is imported too, code that uses the `DbContext`
  takes it from `IDbContextFactory<T>`, as that overlay requires.
- The `DbContext` is `internal`, which the EF Core tools support.
- `dotnet ef` runs with `--project` set to the project that holds the
  persistence location and `--startup-project` set to a host, and that
  host references `Microsoft.EntityFrameworkCore.Design` with
  `PrivateAssets="all"`. Two kinds of host are never the startup
  project. The first is a .NET MAUI, WinUI, or Azure Functions
  application, or a host whose project sets the `RuntimeIdentifier`
  property: the tools' documentation advises against each, and it stays
  excluded on a machine where `dotnet ef` happens to run it. The second
  is any other host `dotnet ef` cannot execute because of the platform
  it targets; a host that fails for a defect in its own code is fixed,
  not excluded. When every host is excluded, the project that holds the
  persistence location is both target and startup project, and holds
  the `Design` reference and an `internal sealed`
  `IDesignTimeDbContextFactory<TContext>`.
- Every `Microsoft.EntityFrameworkCore*` package and every ADO.NET
  provider is a package whose purpose is to reach a database, so a
  project that the overlay bars from such packages references none.

With `design-domain-model.md`, the rules below bind the code that
overlay binds: under `architecture-areas.md`, the areas whose rows name
it. An entity, a value object, a root, and a domain event are that
overlay's.

- An entity keeps the shape that overlay gives it, which narrows the
  ORM exception above permitting settable properties. Each mapped
  property declares a `private` setter: EF Core does not map a get-only
  property by convention.
- EF Core can create an entity through a constructor whose every
  parameter matches a mapped property by name, as `customerName` matches
  `CustomerName`. A value object mapped by a value converter is such a
  property; one mapped as a complex type is not. An entity with such a
  constructor declares no other for EF Core, unless that constructor
  records a domain event: EF Core would run it for each entity it
  loads, and every loaded root would hold that event again. Such a
  root, and an entity with no constructor EF Core can bind, adds a
  `private` parameterless constructor, which EF Core then uses; it
  assigns `null!` to each non-nullable reference property the compiler
  would otherwise report (`CS8618`), with the comment core requires
  saying that EF Core sets it. No test builds an entity through that
  constructor.
- A value object held in one property is mapped by a value converter
  (`HasConversion`) when it has one member, and as a complex type
  (`ComplexProperty`) when it has several, with an explicit `Property`
  call for each member: without those calls EF Core finds no
  constructor it can bind. An id that is a value object is mapped by
  its value converter like any other, and is the key.

With `architecture-modular-monolith.md`, the rules below bind each
business module, which is that overlay's term.

- No `DbContext` maps the tables of two business modules.
- Where that overlay's rule under Data gives a business module a
  schema, its `DbContext` sets that schema with `HasDefaultSchema`,
  and the code that registers the `DbContext` calls
  `MigrationsHistoryTable`, on the provider's options, with
  `HistoryRepository.DefaultTableName` and that schema, so that the
  table recording the business module's migrations is one of its own.
  Where the business module declares an
  `IDesignTimeDbContextFactory<TContext>`, the factory makes the same
  call: `dotnet ef` then takes the options from the factory, not from
  the registration.
- `dotnet ef` is always run with `--context` naming the business
  module's `DbContext`: a host that runs several business modules
  registers a `DbContext` for each, and without `--context` the tool
  finds more than one and stops.

With `architecture-microservices.md`, the body types of a served
contract of that overlay hold no EF-mapped entity type.

With `design-cqrs.md`, the rules below bind the code that overlay
binds: under `architecture-areas.md`, the areas whose rows name it. A
command, a query, and a response are that overlay's.

- A response holds no EF-mapped entity type.
- Where `persistence-dapper.md` is not imported: a query reads through
  the `DbContext` and projects into its response inside the query,
  with `Select`. It never materializes an EF-mapped entity type.

With `design-event-driven.md`, the rule below binds the code that
overlay binds: under `architecture-areas.md`, the areas whose rows
name it. The outbox, the inbox, a publisher, and a consumer are that
overlay's.

- The outbox row is an EF-mapped entity type of the `DbContext` that
  maps the publisher's state, and the inbox row of the one that maps
  the consumer's. The publisher adds the outbox row to the `DbContext`
  instance tracking the state change, and one `SaveChangesAsync` call
  saves both, which EF Core applies in one transaction on a provider
  that supports them. A consumer saves its inbox row with its write
  the same way.

With `design-event-sourcing.md`, the rule below binds the code that
overlay binds: under `architecture-areas.md`, the areas whose rows
name it. The event store, a projection, a projector, and
`ProjectAsync` are that overlay's.

- No entity or value object of the area is an EF-mapped entity type or
  part of one, so the mapping rules this overlay states for
  `design-domain-model.md` bind nothing there. The event store row and
  the row of each projection are EF-mapped entity types of one
  `DbContext`, and `ProjectAsync` takes that `DbContext` as its first
  parameter. The code that saves a root adds the event store rows to
  one `DbContext` instance and passes that instance to the projectors,
  which add and change projection rows through it. One
  `SaveChangesAsync` call then saves them all, which EF Core applies
  in one transaction on a provider that supports them. A projector
  calls no `SaveChangesAsync`. It gets a row it changes with
  `FindAsync`, which returns a row that an earlier domain event of the
  same save added, as a query does not. It never calls
  `ExecuteUpdateAsync` or `ExecuteDeleteAsync`, which run at once,
  outside that `SaveChangesAsync`.
