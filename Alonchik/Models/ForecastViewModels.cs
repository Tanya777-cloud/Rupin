using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

/// <summary>מה שזוהה בהודעה אחת, לפני שאלון אישר.</summary>
public class WorkDraft
{
    public bool Include { get; set; } = true;
    public WorkType? Type { get; set; }
    [StringLength(100)] public string? CustomerName { get; set; }
    [StringLength(20)] public string? Phone { get; set; }
    [StringLength(100)] public string? City { get; set; }
    [StringLength(100)] public string? AcModel { get; set; }
    [Range(1, 50, ErrorMessage = "מספר המזגנים צריך להיות בין 1 ל-50.")] public int Units { get; set; } = 1;
    public DateOnly? Date { get; set; }
    [StringLength(1000)] public string? SourceText { get; set; }
}

public record DayLoad(DateOnly Date, int Installations, int Repairs, int Maintenance, double Hours, int Technicians)
{
    public int Jobs => Installations + Repairs + Maintenance;
}

public class ForecastViewModel
{
    public required IReadOnlyList<DayLoad> Days { get; init; }
    public required IReadOnlyList<WorkItem> Upcoming { get; init; }
    public required IReadOnlyList<WorkItem> Unscheduled { get; init; }

    /// <summary>ממוצע עבודות בשבוע לפי ההיסטוריה, או null כשעוד אין מספיק.</summary>
    public required double? WeeklyAverage { get; init; }

    public required WorkHours Hours { get; init; }
    public required string SampleText { get; init; }

    public int Installations => Days.Sum(d => d.Installations);
    public int Repairs => Days.Sum(d => d.Repairs);
    public int Maintenance => Days.Sum(d => d.Maintenance);
    public double TotalHours => Days.Sum(d => d.Hours);
}

/// <summary>הנחות החישוב. אפשר לשנות אותן ב-appsettings.json תחת Forecast.</summary>
public class WorkHours
{
    public double Installation { get; set; } = 4;
    public double Repair { get; set; } = 1.5;
    public double Maintenance { get; set; } = 1;
    public double WorkDay { get; set; } = 8;
}
