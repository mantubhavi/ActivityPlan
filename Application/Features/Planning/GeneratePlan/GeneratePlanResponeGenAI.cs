using Application.Abstractions;
using Google.GenAI;

namespace Application.Features.Planning.GeneratePlan;

public class GeminiService : IActivityPlannerAI
{
    private readonly Client _client;

    public GeminiService(Client client)
    {
        _client = client;
    }

    public async Task<string> GeneratePlanAsync(
        GeneratePlanCommand command,
        CancellationToken cancellationToken)
    {
        var prompt = $"""
            Create an activity plan.

            Available Hours: {command.AvailableHours}
            Budget: {command.Budget}
            Participants: {command.Participants}

            Preferences:
            {string.Join(", ", command.Preferences)}
            """;

        var response =
            await _client.Models.GenerateContentAsync(
                model: "gemini-2.5-flash",
                contents: prompt,
                cancellationToken: cancellationToken);

        var text = response?.Candidates?.FirstOrDefault()
                           ?.Content?.Parts?.FirstOrDefault()
                           ?.Text ?? string.Empty;

        return text;
    }
}