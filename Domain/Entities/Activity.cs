namespace Domain.Entities;

public class Activity
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public string Category { get; private set; }
    public int DurationMinutes { get; private set; }
    public decimal EstimatedCost { get; private set; }
    public bool IsCompleted { get; private set; }

    public Activity(
        string title,
        string category,
        int durationMinutes,
        decimal estimatedCost)
    {
        Id = Guid.NewGuid();
        Title = title;
        Category = category;
        DurationMinutes = durationMinutes;
        EstimatedCost = estimatedCost;
    }

    public void Complete()
    {
        IsCompleted = true;
    }
}