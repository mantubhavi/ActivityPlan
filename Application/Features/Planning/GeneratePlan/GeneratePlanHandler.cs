using Application.Abstractions;

namespace Application.Features.Planning.GeneratePlan;

public class GeneratePlanHandler
{
    private readonly IActivityPlannerAI _activityPlannerAI;

    public GeneratePlanHandler(IActivityPlannerAI activityPlannerAI)
    {
        _activityPlannerAI = activityPlannerAI;
    }

    public async Task<string> Handle(GeneratePlanCommand command, CancellationToken cancellationToken)
    {
        return await _activityPlannerAI.GeneratePlanAsync(command, cancellationToken);
    }
}
