# AGENTS.md

Entry point for AI agents working on VisionMLP. Keep this file concise. Detailed architecture and project decisions belong in `TECHNICAL_DESIGN.md`.

## 1. Project documentation

- `TECHNICAL_DESIGN.md` is the authoritative reference for project goals, architecture, module responsibilities, dependencies and technical decisions.
- Read it before planning or implementing architectural changes.
- `DEVLOG.md` records project progress and relevant decisions. Consult it when historical context is needed.
- If implementation reveals a conflict with the documentation, report it rather than silently changing the established design.

## 2. Architecture principles

- Preserve the module boundaries and dependency rules defined in `TECHNICAL_DESIGN.md`.
- Keep pure C# modules independent of Unity and Unity-specific APIs.
- Keep Unity integration code inside the Unity module.
- Use Service Locator and EventQueue only where they provide genuine value in the Unity integration layer.
- Prefer direct method calls when events or additional abstractions are unnecessary.
- Do not introduce new event types, interfaces, services or abstractions without a concrete justification.
- Prefer small, cohesive classes and explicit dependencies.
- Avoid modifying working components unnecessarily. Prefer additive and decoupled extensions when appropriate.

## 3. C# conventions

- Types, methods and properties: `PascalCase`.
- Interfaces: `IPascalCase`.
- Parameters and local variables: `camelCase`.
- Serialized private fields: `[SerializeField] private camelCase;` (no leading underscore).
- Non-serialized private fields: `private _camelCase;`.
- Constants: `PascalCase`.
- Prefer `var` when the assigned type is evident.
- Use Allman-style braces.
- Prefer guard clauses and early returns when they improve readability without changing behavior.
- Prefer small methods, clear naming and straightforward control flow.
- Avoid public mutable fields.
- Use properties for simple, side-effect-free data access.
- Add XML documentation to public APIs and contracts when it clarifies behavior or constraints. Do not document every member by default.
- Follow existing conventions in the surrounding code when they are consistent with these rules.

## 4. Code quality and dependencies

- Apply SOLID and Clean Code pragmatically. Avoid artificial class splitting, unnecessary interfaces and overengineering.
- Validate mandatory dependencies at their ownership boundary.
- In Unity, use `Assert.IsNotNull` in `Awake()` for mandatory serialized references when appropriate.
- Retain runtime null checks for genuinely optional or dynamically resolved references.
- Avoid redundant validation and defensive code that hides configuration errors.
- Keep pure C# code independently testable.
- Prefer unit tests for deterministic logic and integration tests where they provide meaningful value.

## 5. Unity development

- Unity version: **6000.6.0f1**.
- Follow Unity lifecycle semantics and avoid unnecessary allocations in frequently executed methods.
- Cache component references instead of repeatedly searching for them in update loops.
- Do not introduce Unity dependencies into pure C# assemblies.
- For scene and asset modifications, use the available Unity tooling when appropriate and verify that changes have persisted.
- Do not assume a particular local Unity Editor path or CLI installation. Inspect the available environment before using them.

## 6. AI agent workflow

- Keep repository exploration proportional to the task.
- Inspect only relevant files and assets. Avoid broad exploration or rediscovering documented decisions.
- Before implementation, understand the existing code and verify the actual APIs and dependencies.
- Separate planning from implementation when requested.
- Prefer small, independently verifiable implementation phases.
- Do not modify files outside the task scope.
- Do not install packages or introduce external frameworks without justification and approval.
- Never claim that a build, test, Editor operation or file change succeeded without verifying it.

## 7. General rules

- Never commit secrets, credentials, API keys or Unity license files.
- Preserve existing working functionality.
- Do not silently change established architecture or technical decisions.
- When a decision materially affects architecture, dependencies or project scope, explain the trade-offs and request approval.
- Prioritize a professional, demonstrable portfolio project over commercial-scale complexity.