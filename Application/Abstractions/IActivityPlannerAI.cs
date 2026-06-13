using Application.Features.Planning.GeneratePlan;

namespace Application.Abstractions;

public interface IActivityPlannerAI
{
    Task<string> GeneratePlanAsync(GeneratePlanCommand command, CancellationToken cancellationToken);
}