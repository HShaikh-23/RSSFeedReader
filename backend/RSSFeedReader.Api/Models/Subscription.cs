namespace RSSFeedReader.Api.Models;

public sealed record Subscription(int Id, string Url, int Position);

public sealed record AddSubscriptionRequest(string? Url);
