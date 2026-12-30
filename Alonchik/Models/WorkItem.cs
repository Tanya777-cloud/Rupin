using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

public enum WorkType
{
    Installation,
    Repair,
    Maintenance
}

/// <summary>עבודה שאלון אישר, מתוך הודעה או מסמך.</summary>
[Table("TEAM3_WORK_ITEMS")]
public class WorkItem
{
    [Key]
    [Column("ID")]
    [MaxLength(32)]
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    [Column("WORKTYPE")]
    public WorkType Type { get; set; }

    [Column("CUSTOMERNAME")]
    [MaxLength(100)]
    public string? CustomerName { get; set; }

    [Column("PHONE")]
    [MaxLength(20)]
    public string? Phone { get; set; }

    [Column("CITY")]
    [MaxLength(100)]
    public string? City { get; set; }

    [Column("ACMODEL")]
    [MaxLength(100)]
    public string? AcModel { get; set; }

    [Column("UNITS")]
    public int Units { get; set; } = 1;

    /// <summary>המועד שסוכם עם הלקוח. null כשעוד לא תואם.</summary>
    [Column("WORKDATE")]
    public DateTime? WorkDate { get; set; }

    [Column("SOURCETEXT")]
    [MaxLength(1000)]
    public string? SourceText { get; set; }

    [Column("CREATEDAT")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
