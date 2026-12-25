# Workflow — milestones

Adds to `core/workflow-core.md`, `overlays/workflow-solo.md` and
`overlays/workflow-agent-review-solo.md`. Source: `docs/roadmap.md`
sections 2 and 3.

- Work is done one milestone at a time, in the numeric order roadmap
  section 2 defines. A milestone starts only when the one before it is
  merged.
- Each milestone is delivered on one branch, named
  `feature/M<number>-<description>`, and squash-merged as one commit.
- A milestone starts with a plan, which the maintainer approves before
  the milestone's branch exists or any file is written. No module asks
  for this step: it is the project's own. The plan says:
  - how each item of the milestone's "Delivers" is built and tested;
  - a proposal for each open decision the milestone settles (roadmap
    section 5), put to the maintainer as a question. An open decision
    is never settled silently;
  - for each claim on the milestone's "Verify in the plan" line, what
    the documentation of the pinned version, or a small experiment,
    showed. A claim that turns out wrong is reported to the maintainer,
    with what it changes, before the plan is approved.
- A handoff summary restates each recorded deviation or reading the
  change relies on, and names the file in `.claude/rules/project/` that
  records it.
- Screenshots made for a handoff are shown to the maintainer in the
  session. They are never committed. The ones the `README` needs are
  added by `M72`.
