<!--
Sync Impact Report:
- Version change: template -> 1.0.0
- Modified principles: none (initial governance definition)
- Added sections: Security Requirements; Development Workflow
- Removed sections: none
- Follow-up TODOs: Ratification date is unknown; set RATIFICATION_DATE when approved.
-->

# RSS Feed Reader Constitution

## Core Principles

### I. Security and Defensive Development
Every implementation MUST validate and constrain externally supplied data at trust boundaries,
including API inputs and feed URLs. Production configuration MUST NOT contain secrets or
expose unnecessary error details. Cross-origin requests MUST use an explicit CORS allowlist,
and future HTML or feed-content rendering MUST sanitize untrusted content before display.
These rules protect a local proof-of-concept from becoming unsafe as persistence, network
operations, and richer rendering are added.

### II. Maintainable Incremental Architecture
The ASP.NET Core Web API backend and Blazor WebAssembly frontend MUST maintain clear
responsibilities and dependencies. Subscription state and feed operations MUST be isolated behind
small application services or models instead of being embedded in UI components or controllers.
MVP simplicity MUST NOT introduce architecture choices that prevent the planned transition to
EF Core, SQLite, HTTP feed fetching, and background processing.

### III. Code Quality and Readability
Production code MUST use descriptive names, idiomatic C#/.NET conventions, and focused methods
with explicit dependencies. Public APIs and non-obvious state transitions MUST be documented
where a reader cannot infer their purpose from the code. Debug-only experiments and generated
template demonstrations MUST NOT remain in committed feature paths. Dependencies MUST be added
only when they provide a clear benefit over the in-repository implementation.

### IV. Verification and Testability
Behavior changes MUST include the smallest relevant automated tests. API routes MUST be tested
for success and invalid-input behavior where the route accepts external input, and UI behavior
MUST be verified through build and focused component or browser tests. A clean build and relevant
test run MUST pass before review; known limitations MUST be recorded rather than silently ignored.

### V. MVP-First Delivery
Implementation MUST follow the MVP scope: add one subscription by URL and display the subscription
list. It MUST NOT add feed fetching, parsing, persistence, removal, polling, or advanced UI
behavior unless the current feature specification explicitly authorizes it. The implementation
MUST remain simple and complete enough to run on Windows, macOS, and Linux.

## Security Requirements

- User-provided URLs and API payloads MUST be treated as untrusted. MVP implementations MAY defer
  network fetching and semantic feed validation, but they MUST define and enforce a basic URL shape
  contract before Extended-MVP network operations begin.
- CORS MUST allow only the configured frontend origin. It MUST NOT use a wildcard allowlist for
  local credentials or future authenticated operations.
- Feed HTML and other external content MUST be sanitized before rendering. Link targets MUST use
  safe protocols, and sensitive data MUST never be written to browser storage or logs.
- Configuration MUST be externalized through ASP.NET Core configuration. Committed files MUST NOT
  contain secrets, credentials, private tokens, or personal information.

## Development Workflow

Before feature implementation:

1. Confirm that the feature belongs to the current MVP, Extended-MVP, or future scope.
2. Remove conflicting Blazor template demo routes and verify that only one page owns `/`.
3. Confirm backend and frontend ports, API base configuration, and CORS configuration match.

During implementation:

1. Apply the smallest coherent change that satisfies the accepted feature behavior.
2. Keep API contracts, frontend usage, configuration, and tests synchronized.
3. Run targeted tests and a clean relevant build before review.
4. Record deferred scope explicitly instead of introducing implicit feature expansion.

## Governance

This constitution governs project implementation decisions and supersedes informal practices.
Amendments MUST document the changed principle or section, the rationale, compatibility impact,
and migration steps when applicable. Version changes follow semantic versioning: MAJOR for
backward-incompatible governance or principle removal/redefinition, MINOR for a new or materially
expanded principle or section, and PATCH for clarifications or refinements.

All pull requests and reviews MUST verify applicable requirements in this constitution. A
constitution conflict or unresolved risk MUST block merge until the conflict is resolved or a
documented exception is approved. Compliance reviews MUST check scope, security boundaries,
dependency choices, test evidence, configuration consistency, and maintainability.

**Version**: 1.0.0 | **Ratified**: TODO(RATIFICATION_DATE): set when governance is approved | **Last Amended**: 2026-12-18
