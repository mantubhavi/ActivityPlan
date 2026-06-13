namespace Application.Features.Activities.CreateActivity;

public record CreateActivityCommand(
    string Title,
    string Category,
    int DurationMinutes,
    decimal EstimatedCost);