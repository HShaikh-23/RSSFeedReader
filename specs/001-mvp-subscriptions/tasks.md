# Tasks: MVP Subscription Management

**Input**: Design documents from `specs/001-mvp-subscriptions/`

**Prerequisites**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `contracts/openapi.yaml`

**Tests**: Included because the project constitution requires automated tests for behavior changes.

**Organization**: Tasks are grouped by user story so each story can be implemented and verified as
an incremental deliverable.

## Phase 1: Setup

**Purpose**: Create the solution and the projects defined by the implementation plan.

- [X] T001 Create the `RSSFeedReader.sln` solution file at the repository root.
- [X] T002 Create the ASP.NET Core Web API project at `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj` and add it to `RSSFeedReader.sln`.
- [X] T003 Create the Blazor WebAssembly project at `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj` and add it to `RSSFeedReader.sln`.
- [X] T004 Create the xUnit test project at `backend/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj`, add the API project reference, add the project to `RSSFeedReader.sln`, and configure HTTP integration-test support.

---

## Phase 2: Foundational

**Purpose**: Complete cross-story startup and configuration prerequisites.

- [X] T005 [P] Remove template demo pages `Home.razor`, `Counter.razor`, and `Weather.razor` from `frontend/RSSFeedReader.UI/Pages/`, update `frontend/RSSFeedReader.UI/Layout/NavMenu.razor` and `frontend/RSSFeedReader.UI/Layout/MainLayout.razor` to remove template navigation, and remove `backend/RSSFeedReader.Api/Controllers/WeatherForecastController.cs`, `backend/RSSFeedReader.Api/WeatherForecast.cs`, `backend/RSSFeedReader.Api/RSSFeedReader.Api.http`, and `frontend/RSSFeedReader.UI/wwwroot/sample-data/weather.json`.
- [X] T006 [P] Configure the API pipeline and an explicit frontend-origin CORS allowlist in `backend/RSSFeedReader.Api/Program.cs`.
- [X] T007 [P] Configure the API base URL in `frontend/RSSFeedReader.UI/wwwroot/appsettings.json` and register the configured `HttpClient` in `frontend/RSSFeedReader.UI/Program.cs`.

**Checkpoint**: Solution projects, startup configuration, CORS, and template-route cleanup are ready.

---

## Phase 3: User Story 1 - Add a Feed Subscription (Priority: P1)

**Goal**: Allow the user to submit a URL and immediately see the new subscription.

**Independent Test**: With a running app and empty subscription state, submit a feed URL and verify
that it appears. Verify blank input is rejected without changing state and repeated URLs remain
separate entries.

### Tests for User Story 1

- [X] T008 [US1] Add API integration tests for successful subscription creation, blank-URL rejection, and duplicate submissions in `backend/RSSFeedReader.Api.Tests/SubscriptionsPostTests.cs`.

### Implementation for User Story 1

- [X] T009 [US1] Create the `Subscription` model in `backend/RSSFeedReader.Api/Models/Subscription.cs`, implementing the canonical definitions for `Subscription.Id`, `Subscription.Url`, and `Subscription.Position` in `specs/001-mvp-subscriptions/data-model.md`.
- [X] T010 [US1] Implement the in-memory add operation and process-local ID/position assignment in `backend/RSSFeedReader.Api/Services/SubscriptionService.cs`, preserving the canonical `Subscription.Id`, `Subscription.Url`, and `Subscription.Position` definitions in `specs/001-mvp-subscriptions/data-model.md`.
- [X] T011 [US1] Implement `POST /api/subscriptions` with the request and response contract in `specs/001-mvp-subscriptions/contracts/openapi.yaml` in `backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs`.
- [X] T012 [US1] Create the subscription page with URL input, submit behavior, blank-input feedback, and immediate display of the newly added entry in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`.

**Checkpoint**: User Story 1 is independently demonstrable through the UI and API.

---

## Phase 4: User Story 2 - View the Subscription List (Priority: P2)

**Goal**: Show all session subscriptions, including a clear empty state, on opening or revisiting
the subscription page.

**Independent Test**: With no subscriptions, open the page and verify the empty state. Add multiple
subscriptions, navigate away and back without restarting the app, and verify every entry remains
visible in insertion order. Restart the app and verify the list is empty.

### Tests for User Story 2

- [ ] T013 [US2] Add API integration tests for empty and populated subscription-list responses in `backend/RSSFeedReader.Api.Tests/SubscriptionsGetTests.cs`.

### Implementation for User Story 2

- [ ] T014 [US2] Implement the in-memory list operation in `backend/RSSFeedReader.Api/Services/SubscriptionService.cs`, returning subscriptions in insertion order and honoring `Subscription.Id`, `Subscription.Url`, and `Subscription.Position` as defined in `specs/001-mvp-subscriptions/data-model.md`.
- [ ] T015 [US2] Implement `GET /api/subscriptions` with the response schema in `specs/001-mvp-subscriptions/contracts/openapi.yaml` in `backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs`.
- [ ] T016 [US2] Load and display the complete session list on page entry, render the empty state, and refresh the view after adding an entry in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`.

**Checkpoint**: User Stories 1 and 2 work together; list state resets when the backend restarts.

---

## Phase 5: Polish & Cross-Cutting Concerns

**Purpose**: Validate the complete MVP while preserving its scope.

- [ ] T017 Verify the API and frontend build cleanly and run the test suite from `RSSFeedReader.sln`.
- [ ] T018 Run all add/list, empty-state, duplicate-entry, blank-input, session-retention, and restart scenarios from `specs/001-mvp-subscriptions/quickstart.md`, and confirm no feed fetching, parsing, persistence, removal, or polling was added.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies; create the root solution and projects in order because
  project registration updates the solution file.
- **Foundational (Phase 2)**: Depends on Setup. Tasks T005, T006, and T007 touch separate files and
  can run in parallel.
- **User Stories (Phase 3+)**: Depend on the Foundational phase. User Story 2 depends on User Story
  1's model, service, and API contract implementation.
- **Polish (Phase 5)**: Depends on both user stories.

### User Story Dependencies

- **User Story 1 (P1)**: Starts after the Foundational phase. It creates and displays subscriptions.
- **User Story 2 (P2)**: Starts after User Story 1 because it reads the session state created by
  subscription additions. It adds list retrieval and empty-state behavior.

### Within Each User Story

- Write API tests before implementation and verify the expected behavior.
- Implement the model before its service, and the service before its controller endpoint.
- Integrate the UI after the API behavior is available.
- Keep each story independently testable at its checkpoint.

### Parallel Opportunities

- Foundational tasks T005, T006, and T007 can run in parallel after project setup.
- Within User Story 1, the API integration-test task T008 can be authored independently of the model
  implementation; its execution requires the completed API host. The sequential implementation
  tasks T009–T012 have dependencies and are not marked parallel.
- User Story 2 is sequentially dependent on User Story 1; its list test can be authored ahead of
  implementation, but story delivery follows US1.
- Final validation T017 must pass before running the end-to-end quickstart scenarios in T018.

## Parallel Example: Foundational Tasks

```text
Task: T005 Remove demo pages and update navigation in frontend/RSSFeedReader.UI/
Task: T006 Configure API CORS and pipeline in backend/RSSFeedReader.Api/Program.cs
Task: T007 Configure frontend API URL and HttpClient in frontend/RSSFeedReader.UI/
```

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Setup and Foundational phases.
2. Complete User Story 1.
3. Validate adding a subscription through the API and UI, including blank and duplicate input.
4. Stop for an MVP demonstration if only the core add flow is required.

### Incremental Delivery

1. Complete Setup and Foundational phases.
2. Deliver User Story 1 as the minimum usable add-subscription increment.
3. Deliver User Story 2 to support loading and revisiting the complete session list.
4. Run Polish validation against the quickstart guide.

## Notes

- Every task uses the required checkbox, sequential ID, optional parallel/story labels, and concrete file path.
- `[P]` marks work that can proceed independently without editing the same files or depending on incomplete tasks.
- `specs/001-mvp-subscriptions/data-model.md` is canonical for subscription field definitions.
- Feed fetching, feed parsing, persistence, subscription removal, and background polling are explicitly out of scope.
