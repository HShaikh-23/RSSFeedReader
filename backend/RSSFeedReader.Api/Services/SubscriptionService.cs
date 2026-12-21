using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public sealed class SubscriptionService
{
    private readonly object _sync = new();
    private readonly List<Subscription> _subscriptions = [];
    private int _nextId = 1;

    public Subscription Add(string url)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);

        lock (_sync)
        {
            var subscription = new Subscription(
                _nextId++,
                url.Trim(),
                _subscriptions.Count + 1);
            _subscriptions.Add(subscription);
            return subscription;
        }
    }
}
