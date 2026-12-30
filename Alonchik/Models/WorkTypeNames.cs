namespace WebApplication1.Models;

public static class WorkTypeNames
{
    public static string Hebrew(this WorkType type) => type switch
    {
        WorkType.Installation => "התקנה",
        WorkType.Repair => "תיקון",
        _ => "תחזוקה"
    };
}
