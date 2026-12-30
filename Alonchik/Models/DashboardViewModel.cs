namespace WebApplication1.Models;

public class DashboardViewModel
{
    public required string DataSource { get; init; }
    public required int TotalCalls { get; init; }

    // דשבורד 1: קריאות פתוחות
    public required int OpenCalls { get; init; }
    public required int OpenOverThreeDays { get; init; }
    public required double? AverageOpenDays { get; init; }
    public required IReadOnlyList<CountRow> OpenByAge { get; init; }
    public required IReadOnlyList<OpenCallRow> OldestOpenCalls { get; init; }

    // דשבורד 2: סיווג תקלות
    public required IReadOnlyList<CountRow> ByServiceType { get; init; }
    public required IReadOnlyList<CountRow> ByAcModel { get; init; }
}

/// <summary>שורה בתרשים: כמות כוללת, ומתוכה כמה עדיין פתוחות.</summary>
public record CountRow(string Label, int Count, int Open);

public record OpenCallRow(AcFault Fault, string ServiceType, int? DaysOpen);
