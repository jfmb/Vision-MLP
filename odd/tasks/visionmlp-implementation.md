# VisionMLP phased implementation
Source: `.junie/plans/visionmlp-technical-design-review.md` (Junie-approved five-step plan).
Scope: Deliver plan steps in order; this task begins with Step 1 only.

## Specs

### S1 — Preserve host and module boundaries
- “Preserve the existing Assembly-CSharp host, ServiceLocator and EventQueue. Create the four pure C# assemblies as specified.”
- “Keep ComputerVision independent of Core.”
- “Do not modify existing working services or scene infrastructure unless strictly necessary.”

### S2 — Core model and persistence boundary
- “Keep Core independent of Unity. Use versioned model DTOs and defer the JSON codec implementation until the persistence phase, verifying available serialization options first.”
- “without complicating the initial MLP.”

### S3 — OCR confidence contract
- “Add per-character confidence and an unknown/low-confidence result when implementing OCR, without complicating the initial MLP.”

### S4 — Tests and verification
- “Use Unity Test Framework for focused EditMode tests.”
- “Verify each phase before proceeding.”
- “Report failures and unresolved issues rather than working around them silently.”

### S5 — Scope and engineering discipline
- “Do not expand scope or introduce external ML/CV frameworks.”
- “Follow AGENTS.md and consult Engram before exploring existing architecture or conventions.”
- “Follow `AGENTS.md` and `TECHNICAL_DESIGN.md` strictly.”
- “When multiple solutions are viable, choose the simplest one that satisfies the requirements.”

### S6 — Ordered delivery and closeout
- “Follow its five delivery phases in order.”
- “Start with Phase 1. Do not skip ahead if it has not been verified.”
- “At the end, report completed phases, tests and verification results, files changed, unresolved issues, and time/model usage by phase.”

## Tasks
- T1 | S1-S2,S4-S6 | Junie Step 1: pure-C# MLP Core and contracts | commit: pending (Unity EditMode verification required)
- T2 | S1,S4-S6 | Junie Step 2: classical ComputerVision and extraction | commit: pending
- T3 | S1-S2,S4-S6 | Junie Step 3: Dataset and training workflow | commit: pending
- T4 | S1-S4,S6 | Junie Step 4: OCR and Unity image-source integration | commit: pending
- T5 | S4-S6 | Junie Step 5: held-out evaluation | commit: pending

## Log

### L1 — Original user request
```text
Implement the approved VisionMLP implementation plan produced by Junie.

Follow its five delivery phases in order. Preserve the existing Assembly-CSharp host, ServiceLocator and EventQueue. Create the four pure C# assemblies as specified.

Additional constraints:
- Keep Core independent of Unity. Use versioned model DTOs and defer the JSON codec implementation until the persistence phase, verifying available serialization options first.
- Add per-character confidence and an unknown/low-confidence result when implementing OCR, without complicating the initial MLP.
- Keep ComputerVision independent of Core.
- Use Unity Test Framework for focused EditMode tests.
- Verify each phase before proceeding. Report failures and unresolved issues rather than working around them silently.
- Do not expand scope or introduce external ML/CV frameworks.
- Follow AGENTS.md and consult Engram before exploring existing architecture or conventions.
- Minimize repository exploration and token usage. Inspect only files relevant to each phase.
- Use the most appropriate OpenCode models for quality, time and cost. Prefer cheaper models when sufficient.
- Before using Unity CLI, configure it for concise output.
- Do not modify existing working services or scene infrastructure unless strictly necessary.

At the end, report completed phases, tests and verification results, files changed, unresolved issues, and time/model usage by phase.

Start with Phase 1. Do not skip ahead if it has not been verified.

### Engineering discipline, architecture and agent selection

**Avoid overengineering.** This is a professional portfolio project, not a commercial product. Prioritize a simple, maintainable and demonstrable implementation.

**Architecture and project rules:**
- Follow `AGENTS.md` and `TECHNICAL_DESIGN.md` strictly.
- Preserve the approved architecture, module boundaries and dependency directions.
- Keep Core and ComputerVision pure C#, independent of Unity.
- Preserve existing infrastructure and working legacy components. Prefer additive changes over unnecessary modifications.
- Follow the project's coding conventions and existing patterns.
- Do not introduce new architectural patterns, events, packages or dependencies without a clear justification.
- Do not silently change agreed design decisions. If a genuine architectural conflict arises, explain it before proceeding.
- When multiple solutions are viable, choose the simplest one that satisfies the requirements.

**Agent selection and token efficiency:**
- You have full authority to select, replace or reassign agents and models for each task, regardless of the default selections.
- Choose agents based on actual task requirements, relevant expertise, expected output quality and token cost.
- Prefer inexpensive or free models for straightforward implementation, routine edits and simple verification. Reserve stronger models for complex architecture, algorithms or difficult debugging.
- Do not use multiple agents when one can complete the task reliably.
- Avoid redundant reviews, repeated planning cycles and unnecessary parallel exploration.
- Replace an agent or model whenever you believe another option offers a better quality-to-cost ratio.
- Keep exploration focused on the specific files and dependencies required for each phase. Consult Engram first for relevant existing decisions.
- Track agent/model usage and estimated time by phase for the final report.

**Decision-making:** Use your judgment and proceed autonomously within the approved plan. Do not stop for minor implementation details or theoretical improvements. Raise only genuine blockers, significant risks or decisions that would materially change the agreed architecture or scope.
```

### L2 — Parent review and Phase 1 verification
- Parent reviewed the four Core C# files and both asmdefs. The module is additive and pure C#; Assembly-CSharp, ServiceLocator/EventQueue, scenes and package manifests remain untouched.
- Corrected `VisionMLP.Core.asmdef.autoReferenced` to `true`, preserving the existing Assembly-CSharp host's ability to reference Core. Marked the EditMode assembly with `optionalUnityReferences: ["TestAssemblies"]`. Added EditMode contract tests for the full character order, multiple hidden layers, same-seed training and versioned-state round-trip.
- Verification: Core built as `netstandard2.1` with 0 warnings/errors. An Editor-independent .NET scratch harness passed 19/19 checks (9 direct behavior checks plus all 10 NUnit test methods invoked directly); the separable training fixture loss fell from 3.5011 to 0.0000. JSON/asmdef structural checks and source whitespace/purity checks passed.
- Unity Test Framework EditMode execution remains unverified: `unity test` could not start the Linux Editor because `libxml2.so.2` is missing; a temporary-library shim attempt hung for more than 30 minutes. Per the user's direction, no further Linux library workaround or Unity Editor retry was made. Headless NUnit execution does not verify Unity test discovery, import, or Editor compilation.
- No `.meta` files have been generated; Unity can generate them on the first successful import. Phase 2 was not started.
- Phase 1 is **not accepted** until the Unity EditMode suite is executed successfully. `Risk: none` — only new isolated Core/test files and assembly settings changed; no existing shared code was modified.
- Time/model: the worker reported approximately 55 minutes using `glm-5.3-flash` via opencode-go-console. Parent review used `gpt-6-luna`; its elapsed time was not separately tracked.