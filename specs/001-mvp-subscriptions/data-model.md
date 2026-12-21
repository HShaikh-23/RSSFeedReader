# Data Model: MVP Subscription Management

## Subscription

Represents one URL added by the user during the running app session.

| Field | Type | Required | Validation |
| --- | --- | --- | --- |
| Id | Integer identifier | Yes | Unique within the running process |
| Url | String | Yes | Non-empty after trimming; duplicate values remain allowed |
| Position | Integer | Yes | Stable display position within the in-memory list |

## Relationships

No relationships are required by the MVP. A subscription is independent of user accounts, feed items,
folders, and read state.

## State Rules

- New subscriptions are appended to the list.
- Duplicate URL values create separate subscriptions.
- Whitespace-only URLs are rejected and do not change state.
- The list is empty when the process starts.
- Restarting the app resets the list.

## Lifecycle

1. The API receives an add request.
2. The service rejects an empty URL.
3. The service creates a subscription with a unique process-local ID and appends it.
4. The list endpoint returns the current subscriptions in insertion order.
