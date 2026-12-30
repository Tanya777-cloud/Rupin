using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

/// <summary>קריאת שירות למזגן, שורה בטבלת AC_FAULTS.</summary>
[Table("AC_FAULTS")]
public class AcFault
{
    [Key]
    [Column("ORDERID")]
    public long OrderId { get; set; }

    [Column("CUSTOMERID")]
    public long? CustomerId { get; set; }

    [Column("SERVICETYPE")]
    public string? ServiceType { get; set; }

    [Column("ORDERSTATUS")]
    public string? OrderStatus { get; set; }

    [Column("ACMODEL")]
    public string? AcModel { get; set; }

    [Column("SERVICEADDRESS")]
    public string? ServiceAddress { get; set; }

    [Column("INTEGRATIONSTATUS")]
    public string? IntegrationStatus { get; set; }

    [Column("CREATEDAT")]
    public DateTime? CreatedAt { get; set; }
}
