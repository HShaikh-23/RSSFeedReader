using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace RSSFeedReader.Api.Tests;

public sealed class SubscriptionsPostTests
{
    [Fact]
    public async Task PostValidUrlReturnsCreatedSubscription()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync(
            "/api/subscriptions",
            new { url = "https://example.com/feed.xml" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var subscription = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("https://example.com/feed.xml", subscription.GetProperty("url").GetString());
        Assert.Equal(1, subscription.GetProperty("id").GetInt32());
        Assert.Equal(1, subscription.GetProperty("position").GetInt32());
    }

    [Fact]
    public async Task PostBlankUrlReturnsBadRequest()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync(
            "/api/subscriptions",
            new { url = "   " });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostDuplicateUrlsCreatesDistinctSubscriptions()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        using var firstResponse = await client.PostAsJsonAsync(
            "/api/subscriptions",
            new { url = "https://example.com/feed.xml" });
        using var secondResponse = await client.PostAsJsonAsync(
            "/api/subscriptions",
            new { url = "https://example.com/feed.xml" });

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, secondResponse.StatusCode);

        using var first = await firstResponse.Content.ReadFromJsonAsync<JsonDocument>();
        using var second = await secondResponse.Content.ReadFromJsonAsync<JsonDocument>();
        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.NotEqual(
            first.RootElement.GetProperty("id").GetInt32(),
            second.RootElement.GetProperty("id").GetInt32());
        Assert.Equal(
            first.RootElement.GetProperty("url").GetString(),
            second.RootElement.GetProperty("url").GetString());
    }
}
