namespace WebApplication1.Models;

public record TechnicianRating(string Name, double Average, int Count);

public class AnalyticsViewModel
{
    // Null when the database is unavailable.
    public int? OpenCount { get; init; }
    public int? ClosedCount { get; init; }

    // Null when there are no ratings.
    public double? ServiceAverage { get; init; }

    public IReadOnlyList<TechnicianRating> Technicians { get; init; } = [];

    public bool RatingsAreSample { get; init; }
}
