namespace WebApplication1.Services;

// A customer gives two separate scores (1-5) after a service visit:
// one for the business and one for the technician who came.
public record CustomerRating(string TechnicianName, int ServiceScore, int TechnicianScore);

public interface IRatingsSource
{
    // True while the ratings are made up, so the page can label them.
    bool IsSample { get; }

    IReadOnlyList<CustomerRating> GetRatings();
}
