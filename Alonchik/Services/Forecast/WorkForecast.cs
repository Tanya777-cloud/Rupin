using WebApplication1.Models;

namespace WebApplication1.Services.Forecast;

/// <summary>מחשב כמה עבודה מחכה בכל יום, לפי העבודות שאושרו.</summary>
public static class WorkForecast
{
    public const int DaysAhead = 7;
    private const int HistoryWeeks = 8;
    private const int MinimumWeeks = 4;

    public static List<DayLoad> Days(IReadOnlyList<WorkItem> items, DateOnly today, WorkHours hours) =>
        Enumerable.Range(0, DaysAhead).Select(offset =>
        {
            var date = today.AddDays(offset);
            var day = items.Where(i => i.WorkDate is { } d && DateOnly.FromDateTime(d) == date).ToList();
            int Units(WorkType type) => day.Where(i => i.Type == type).Sum(i => i.Units);

            var total = Units(WorkType.Installation) * hours.Installation
                        + Units(WorkType.Repair) * hours.Repair
                        + Units(WorkType.Maintenance) * hours.Maintenance;

            return new DayLoad(date,
                Units(WorkType.Installation), Units(WorkType.Repair), Units(WorkType.Maintenance),
                total, (int)Math.Ceiling(total / Math.Max(1, hours.WorkDay)));
        }).ToList();

    /// <summary>
    /// ממוצע עבודות בשבוע, לפי מועדי העבודות ב-8 השבועות האחרונים.
    /// עם פחות מ-4 שבועות של נתונים הממוצע מטעה, ולכן מוחזר null.
    /// </summary>
    public static double? WeeklyAverage(IReadOnlyList<WorkItem> items, DateOnly today)
    {
        var past = items
            .Where(i => i.WorkDate is not null)
            .Select(i => (Date: DateOnly.FromDateTime(i.WorkDate!.Value), i.Units))
            .Where(i => i.Date < today && i.Date >= today.AddDays(-7 * HistoryWeeks))
            .ToList();
        if (past.Count == 0) return null;

        var weeks = (today.DayNumber - past.Min(i => i.Date).DayNumber) / 7.0;
        return weeks < MinimumWeeks ? null : past.Sum(i => i.Units) / weeks;
    }
}
