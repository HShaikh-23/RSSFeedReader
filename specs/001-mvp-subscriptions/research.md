# Research: MVP Subscription Management

## Decision: Use ASP.NET Core Web API and Blazor WebAssembly

**Decision**: Implement the MVP with an ASP.NET Core Web API backend and a Blazor WebAssembly
frontend.

**Rationale**: The selected technology is explicitly defined by the stakeholder and provides clear
separation between subscription operations and the user interface. It also supports the planned
incremental evolution into feed fetching and persistence without a rewrite.

**Alternatives considered**:
- A single Blazor application: simpler initially but does not preserve the documented
  backend/frontend responsibility split.
- A purely static browser application: lower setup cost but less compatible with the selected
  ASP.NET Core architecture and future API work.

## Decision: Store subscriptions in memory

**Decision**: Keep subscriptions in a process-local collection for the lifetime of the backend.

**Rationale**: The MVP must be rapid and does not require persistence. The collection is isolated
behind a service so a database can replace it later.

**Alternatives considered**:
- SQLite or EF Core: useful later, but outside MVP scope and would add setup and migration work.
- Browser-only storage: it would persist across restarts and change the stated MVP behavior.

## Decision: Reject blank input and permit duplicate entries

**Decision**: Reject whitespace-only input. Preserve duplicate URL submissions as separate entries
because de-duplication is deferred to a later feature.

**Rationale**: The decision supplies testable behavior for the main edge case without introducing
semantic RSS/Atom validation or network access.

**Alternatives considered**:
- Reject duplicates: reasonable future behavior, but not required by MVP acceptance criteria.
- Validate URLs: useful for security and usability later, but the MVP stakeholder guidance explicitly
  assumes valid URLs and no feed validation.

## Decision: Use an explicit HTTP contract

**Decision**: Provide `GET /api/subscriptions` for the list and `POST /api/subscriptions` for adding
a subscription.

**Rationale**: This is the smallest contract that supports independent add and view workflows,
with straightforward JSON request and response bodies.

**Alternatives considered**:
- UI-only state: would not provide the planned API responsibility or future feed boundary.
- Combined query and command endpoint: less clear and harder to test.

## Decision: Verify with API tests and application builds

**Decision**: Use xUnit for backend/service tests and run clean frontend/backend builds plus targeted
browser verification.

**Rationale**: This validates contract behavior and catches routing or configuration errors while
keeping the MVP dependency footprint small.

**Alternatives considered**:
- No automated tests: rejected because the constitution requires testability and verification.
- Full browser automation at MVP: more expensive than the risk and scope justify.
