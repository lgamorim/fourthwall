# Fourthwall

Fourthwall is the story creation tool for a text-based RPG in the
tradition of write-your-own-adventure gamebooks. A story is a directed
graph of scenes in which every choice leads to another scene, and the
tool is where that graph will be made. It is being built as a web
editor in which creators will design scenes, wire choices between
them, validate that the story works and play it through. The plan is
.NET end to end: a domain model, EF Core on PostgreSQL, and Blazor.

**Status:** `0.1.0-preview.5`. The domain model has its first two
parts, the scene with its choices and the story with its chapters and
members, and the rules that hold between them, built and tested in
memory. The host starts, but there is no editor yet, and nothing a
creator can use.

[The roadmap](docs/roadmap.md) says what is built and in what order,
and [the architecture](docs/design/0001-architecture.md) says how.

## Prerequisites

- The .NET SDK `10.0.405`, or a later patch of the same feature band
  (`10.0.4xx`). `global.json` pins it.

## Build and test

From the repository root:

```
dotnet build                          # a warning fails the build
dotnet test                           # the unit tests
dotnet format --verify-no-changes     # the format check that CI enforces
```
