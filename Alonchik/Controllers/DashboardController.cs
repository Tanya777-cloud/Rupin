using Microsoft.AspNetCore.Mvc;
using WebApplication1.DAL;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class DashboardController(IAcFaultsSource source) : Controller
{
    private const string Unknown = "לא ידוע";

    private static readonly Dictionary<string, string> ServiceTypeNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Repair"] = "תיקון",
        ["Installation"] = "התקנה",
        ["Maintenance"] = "תחזוקה"
    };

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var now = DateTime.Now;
        var faults = await source.GetAllAsync(cancellationToken);

        var open = faults.Where(IsOpen)
            .OrderBy(f => f.CreatedAt ?? DateTime.MaxValue)
            .Select(f => new OpenCallRow(f, ServiceTypeName(f), DaysOpen(f, now)))
            .ToList();
        var ages = open.Where(c => c.DaysOpen.HasValue).Select(c => c.DaysOpen!.Value).ToList();

        CountRow Age(string label, Func<int, bool> inRange)
        {
            var count = ages.Count(inRange);
            return new CountRow(label, count, count);
        }

        var openByAge = new List<CountRow>
        {
            Age("עד יממה", d => d < 1),
            Age("1–3 ימים", d => d is >= 1 and <= 3),
            Age("4–7 ימים", d => d is >= 4 and <= 7),
            Age("מעל שבוע", d => d > 7)
        };
        if (open.Count > ages.Count)
            openByAge.Add(new CountRow("ללא תאריך", open.Count - ages.Count, open.Count - ages.Count));

        return View(new DashboardViewModel
        {
            DataSource = source.Name,
            TotalCalls = faults.Count,
            OpenCalls = open.Count,
            OpenOverThreeDays = ages.Count(d => d > 3),
            AverageOpenDays = ages.Count == 0 ? null : ages.Average(),
            OpenByAge = openByAge,
            OldestOpenCalls = open.Take(10).ToList(),
            ByServiceType = CountBy(faults, ServiceTypeName),
            ByAcModel = CountBy(faults, f => TextOrUnknown(f.AcModel))
        });
    }

    private static bool IsOpen(AcFault fault) =>
        string.Equals(fault.OrderStatus?.Trim(), "Open", StringComparison.OrdinalIgnoreCase);

    private static int? DaysOpen(AcFault fault, DateTime now) =>
        fault.CreatedAt is { } created ? Math.Max(0, (int)(now - created).TotalDays) : null;

    private static string ServiceTypeName(AcFault fault)
    {
        var value = TextOrUnknown(fault.ServiceType);
        return ServiceTypeNames.GetValueOrDefault(value, value);
    }

    private static string TextOrUnknown(string? value) =>
        string.IsNullOrWhiteSpace(value) ? Unknown : value.Trim();

    private static List<CountRow> CountBy(IEnumerable<AcFault> faults, Func<AcFault, string> column) =>
        faults.GroupBy(column)
            .Select(g => new CountRow(g.Key, g.Count(), g.Count(IsOpen)))
            .OrderByDescending(r => r.Count)
            .ToList();
}
