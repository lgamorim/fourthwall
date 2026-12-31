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
