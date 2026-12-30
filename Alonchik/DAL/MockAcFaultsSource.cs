using WebApplication1.Models;

namespace WebApplication1.DAL;

/// <summary>100 קריאות שירות מומצאות, במבנה של AC_FAULTS. אותן קריאות בכל טעינה.</summary>
public class MockAcFaultsSource : IAcFaultsSource
{
    private const int RowCount = 100;

    private static readonly string[] ServiceTypes = ["Repair", "Repair", "Repair", "Installation", "Installation", "Maintenance"];
    private static readonly string[] Models = ["Tadiran Apex", "Tadiran Apex", "Electra Inverter", "Electra Inverter", "LG DualCool"];
    private static readonly string[] Cities = ["נתניה", "הרצליה", "חדרה", "כפר סבא", "רעננה", "חיפה", "תל אביב"];

    public string Name => "נתוני דמה";

    public Task<IReadOnlyList<AcFault>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var random = new Random(2026);
        var now = DateTime.Now;
        var rows = new List<AcFault>(RowCount);

        for (var i = 0; i < RowCount; i++)
        {
            // קריאה חדשה כל 14 שעות בממוצע; ככל שהקריאה ישנה יותר, סביר יותר שכבר נסגרה.
            var createdAt = now.AddHours(-14 * i - random.Next(1, 14));
            var openChance = i < 10 ? 0.9 : i < 30 ? 0.4 : 0.06;

            rows.Add(new AcFault
            {
                OrderId = 1100 - i,
                CustomerId = 501 + random.Next(60),
                ServiceType = Pick(random, ServiceTypes),
                OrderStatus = random.NextDouble() < openChance ? "Open" : random.Next(10) == 0 ? "Cancelled" : "Completed",
                AcModel = Pick(random, Models),
                ServiceAddress = Pick(random, Cities),
                IntegrationStatus = random.Next(12) == 0 ? "Failed" : "Synced",
                CreatedAt = createdAt
            });
        }

        return Task.FromResult<IReadOnlyList<AcFault>>(rows);
    }

    private static string Pick(Random random, string[] values) => values[random.Next(values.Length)];
}
