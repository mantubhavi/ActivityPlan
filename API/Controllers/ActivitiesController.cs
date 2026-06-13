using Application.Features.Activities.CreateActivity;
using Application.Features.Activities.GetActivities;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/activities")]
public class ActivitiesController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateActivityCommand command,
        [FromServices]CreateActivityHandler handler,
        CancellationToken ct)
    {
        await handler.Handle(command, ct);
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromServices]
        GetActivitiesHandler handler,
        CancellationToken ct)
    {
        var activities =
            await handler.Handle(
                new GetActivitiesQuery(),
                ct);

        return Ok(activities);
    }
}