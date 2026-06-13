using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Application.Features.Activities.GetActivities;

public class GetActivitiesHandler : IQueryHandler<GetActivitiesQuery, List<Activity>>
{
    private readonly ApplicationDbContext _dbContext;

    public GetActivitiesHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Activity>> Handle(GetActivitiesQuery query, CancellationToken cancellationToken)
    {
        return await _dbContext.Activities.ToListAsync(cancellationToken);
    }
}