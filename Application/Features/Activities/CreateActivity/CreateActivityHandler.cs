using Application.Abstractions;
using Domain.Entities;
using Persistence.Context;

namespace Application.Features.Activities.CreateActivity;

public class CreateActivityHandler : ICommandHandler<CreateActivityCommand>
{
    private readonly ApplicationDbContext _dbContext;

    public CreateActivityHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Handle(CreateActivityCommand command, CancellationToken cancellationToken)
    {
        var activity = new Activity(
            command.Title,
            command.Category,
            command.DurationMinutes,
            command.EstimatedCost);

        _dbContext.Activities.Add(activity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}