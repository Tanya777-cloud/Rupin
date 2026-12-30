namespace WebApplication1.Services;

// Sample data until real ratings exist in the database.
// To switch, implement IRatingsSource and replace the registration in Program.cs.
public class SampleRatingsSource : IRatingsSource
{
    private static readonly IReadOnlyList<CustomerRating> Ratings =
    [
        .. Repeat(10, "יוסי", service: 5, technician: 5),
        .. Repeat(2, "יוסי", service: 4, technician: 5),
        .. Repeat(3, "יוסי", service: 5, technician: 4),
        .. Repeat(6, "דנה", service: 5, technician: 5),
        .. Repeat(5, "דנה", service: 4, technician: 4),
        .. Repeat(3, "עומר", service: 5, technician: 5),
        .. Repeat(3, "עומר", service: 4, technician: 4),
        .. Repeat(2, "עומר", service: 3, technician: 3),
    ];

    public bool IsSample => true;

    public IReadOnlyList<CustomerRating> GetRatings() => Ratings;

    private static IEnumerable<CustomerRating> Repeat(
        int count, string name, int service, int technician) =>
        Enumerable.Repeat(new CustomerRating(name, service, technician), count);
}
