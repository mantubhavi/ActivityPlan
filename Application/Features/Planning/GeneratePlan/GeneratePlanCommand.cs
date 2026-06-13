namespace Application.Features.Planning.GeneratePlan;

public record GeneratePlanCommand(
    int AvailableHours,
    decimal Budget,
    string Participants,
    List<string> Preferences);