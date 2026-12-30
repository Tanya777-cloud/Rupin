using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.DAL;

/// <summary>מקור הנתונים של הדשבורד: נתוני דמה או בסיס הנתונים.</summary>
public interface IAcFaultsSource
{
    string Name { get; }

    Task<IReadOnlyList<AcFault>> GetAllAsync(CancellationToken cancellationToken = default);
}

/// <summary>קריאה מטבלת AC_FAULTS דרך תשתית ה-EF המשותפת.</summary>
public class EfAcFaultsSource(AppDbContext context) : IAcFaultsSource
{
    public string Name => "בסיס הנתונים";

    public async Task<IReadOnlyList<AcFault>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.Faults.AsNoTracking()
            .Select(f => new AcFault
            {
                OrderId = f.OrderId,
                CustomerId = f.CustomerId,
                ServiceType = f.Type.ToString(),
                OrderStatus = f.Status.ToString(),
                AcModel = f.AcModel,
                ServiceAddress = f.ServiceAddress,
                IntegrationStatus = f.IntegrationStatus.ToString(),
                CreatedAt = f.CreatedAt
            })
            .ToListAsync(cancellationToken);
}
