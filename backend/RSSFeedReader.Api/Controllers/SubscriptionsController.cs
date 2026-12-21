using Microsoft.AspNetCore.Mvc;
using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Controllers;

[ApiController]
[Route("api/subscriptions")]
public sealed class SubscriptionsController(SubscriptionService subscriptionService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<Subscription>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Subscription> Create([FromBody] AddSubscriptionRequest? request)
    {
        if (string.IsNullOrWhiteSpace(request?.Url))
        {
            return BadRequest(new { message = "A subscription URL is required." });
        }

        return StatusCode(
            StatusCodes.Status201Created,
            subscriptionService.Add(request.Url));
    }
}
