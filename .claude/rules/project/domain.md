---
paths:
  - "src/Fourthwall.Domain/**"
  - "test/Fourthwall.Domain.*/**"
---

# Domain — readings of the modules

Source: the plan of `M3`, which the maintainer approved on 2026-12-30.

- Reading of `overlays/design-domain-model.md`, "An operation that
  would break an invariant throws a domain exception". An argument
  that is `null` where the parameter's type does not allow `null`, and
  an enum argument that is none of the enum's members, break no
  invariant of the model. A domain type refuses the first with
  `ArgumentNullException` and the second with
  `ArgumentOutOfRangeException`, and neither has a domain exception
  type. Reason: such an argument is a defect in the calling code, not
  a state a creator can ask for. Nullable reference types already
  report the first at compile time, and no component would translate
  either into a message for a creator.
