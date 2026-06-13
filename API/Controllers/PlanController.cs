using Application.Features.Planning.GeneratePlan;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/plans")]
public class PlansController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Generate(
        GeneratePlanCommand command,
        [FromServices]
        GeneratePlanHandler handler,
        CancellationToken ct)
    {
        var result = await handler.Handle(command, ct);
        return Ok(result);
    }
}