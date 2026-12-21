# Implementation Plan: MVP Subscription Management

**Branch**: `001-mvp-subscriptions` | **Date**: 2026-12-19 | **Spec**: [spec.md](./spec.md)

## Summary

Build a single-user local MVP that allows a user to add a feed URL and view the resulting
subscription list. The ASP.NET Core Web API stores subscriptions in memory and exposes add/list
operations; the Blazor WebAssembly UI submits and displays subscriptions. Feed fetching, parsing,
persistence, removal, polling, and item display are explicitly excluded.

## Technical Context

**Language/Version**: C# and ASP.NET Core 11.0 using the installed .NET SDK 11.0.101

**Primary Dependencies**: ASP.NET Core Web API, Blazor WebAssembly, built-in HTTP/JSON infrastructure

**Storage**: In-memory process collection; no database

**Testing**: xUnit for API/service behavior; Blazor build and focused UI verification

**Target Platform**: Local browser and .NET 11 API on Windows, macOS, or Linux

**Project Type**: Web application with a frontend and backend

**Performance Goals**: A user can add and see a subscription immediately; no production scale target

**Constraints**: MVP scope only; no network feed operations, persistence, or advanced UI features

**Scale/Scope**: One local user, two MVP workflows, and a small subscription list

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **MVP scope gate**: Pass. The plan implements only add and list workflows.
- **Security gate**: Pass. Blank input is rejected; API and UI configuration use an explicit CORS
  allowlist, and no secrets or external content are handled.
- **Maintainability gate**: Pass. API routes delegate subscription operations to a small service,
  with UI state kept in the page or service boundary.
- **Testability gate**: Pass. API/service behavior and UI build/routing have defined verification
  steps.
- **Incremental architecture gate**: Pass. In-memory storage is isolated so persistence can replace
  it later without changing UI contracts.

## Project Structure

### Documentation (this feature)

```text
specs/001-mvp-subscriptions/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
└── tasks.md
```

### Source Code (repository root)

```text
backend/
├── RSSFeedReader.Api/
│   ├── Models/
│   ├── Services/
│   ├── Controllers/
│   └── Properties/
└── RSSFeedReader.Api.Tests/

frontend/
└── RSSFeedReader.UI/
    ├── Layout/
    ├── Pages/
    └── Services/
```

**Structure Decision**: Use the stakeholder-defined separate ASP.NET Core Web API and Blazor
WebAssembly structure. This keeps HTTP operations and UI state separated while matching the
cross-platform MVP deployment model.

## Complexity Tracking

No constitution violations require justification. The implementation uses the smallest structure
needed for the selected frontend/backend architecture.

## Post-Design Constitution Re-check

- **MVP scope gate**: Pass. Research, data model, contracts, and quickstart cover add/list only.
- **Security gate**: Pass. The contract rejects blank input and does not expose secrets or external
  content.
- **Maintainability gate**: Pass. Service-backed in-memory state and a separate UI/API boundary keep
  responsibilities clear.
- **Testability gate**: Pass. Success and empty-state behavior are represented in acceptance and
  validation artifacts.
- **Incremental architecture gate**: Pass. No persistence or feed dependency is introduced.
