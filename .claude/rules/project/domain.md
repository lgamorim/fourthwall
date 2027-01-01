---
paths:
  - "src/Fourthwall.Domain/**"
  - "test/Fourthwall.Domain.*/**"
---

# Domain — readings of the modules

Each reading names its source.

- Source: the plan of `M3`, which the maintainer approved on
  2026-12-30. Reading of `overlays/design-domain-model.md`, "An
  operation that would break an invariant throws a domain exception".
  An argument
  that is `null` where the parameter's type does not allow `null`, and
  an enum argument that is none of the enum's members, break no
  invariant of the model. A domain type refuses the first with
  `ArgumentNullException` and the second with
  `ArgumentOutOfRangeException`, and neither has a domain exception
  type. Reason: such an argument is a defect in the calling code, not
  a state a creator can ask for. Nullable reference types already
  report the first at compile time, and no component would translate
  either into a message for a creator.
- Source: `docs/roadmap.md`, `M4`, and
  `docs/design/0001-architecture.md` section 5.5, decided by the
  maintainer on 2026-12-09. Reading of the same rule of
  `overlays/design-domain-model.md`. When the `Story` is asked whether
  a creator may do something, as a command asks before it changes
  anything, and the creator's membership or role does not allow it,
  the refusal is a domain exception, and each such check has its own
  exception type. Reason: membership and roles are the `Story`'s own
  state, and the `Story` is the type that refuses.
- Source: the plan of `M5`, which the maintainer approved on
  2026-12-31. Reading of `overlays/design-domain-model.md`, "A rule
  that reads the state of more than one aggregate belongs to none of
  them. A domain service enforces it". When a domain service can
  refuse a change, the constructor or method of the root that makes
  that change is `internal`, so code outside `Fourthwall.Domain` makes
  it only through the service. A member that a service calls and no
  such rule can refuse stays public. `Fourthwall.Domain` grants
  `InternalsVisibleTo` to `Fourthwall.Domain.UnitTests` and to no
  other assembly, so the tests of a root's own rules still call the
  root. Reason: while the member is public, a handler can call the
  root and skip the rule, and only a review would notice. The change
  that makes such a member `internal` is a deviation from
  `core/testing-philosophy.md`, "Never write production code without a
  failing test that motivates it": it has no failing test before it.
  Reason: it adds no behaviour that a test could state, so the build
  and the tests passing are its gate.
