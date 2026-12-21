# Quickstart: MVP Subscription Management

## Prerequisites

- A supported .NET SDK for the chosen ASP.NET Core LTS release
- A terminal with access to the repository
- A browser

## Start the backend

From the repository root:

```powershell
dotnet run --project backend/RSSFeedReader.Api
```

Confirm the API listens on the configured backend port and that CORS allows the configured frontend
origin.

## Start the frontend

In a separate terminal:

```powershell
dotnet run --project frontend/RSSFeedReader.UI
```

Open the frontend URL reported by .NET.

## Validate add and list

1. Open the subscription page.
2. Confirm an empty state is shown before any subscriptions are added.
3. Enter `https://devblogs.microsoft.com/dotnet/feed/` and submit.
4. Confirm the URL appears in the list immediately.
5. Add a second URL and confirm both entries remain visible.
6. Restart the app and confirm the list is empty.

## API validation

List subscriptions:

```powershell
curl http://localhost:5151/api/subscriptions
```

Add a subscription:

```powershell
curl -X POST http://localhost:5151/api/subscriptions `
  -H "Content-Type: application/json" `
  -d '{\"url\":\"https://devblogs.microsoft.com/dotnet/feed/\"}'
```

Submit a blank URL and confirm the API rejects it without changing the list.

## Build and test

```powershell
dotnet clean backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
dotnet build backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
dotnet clean frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
dotnet build frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
dotnet test backend/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj
```
