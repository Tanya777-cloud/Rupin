using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

public enum ServiceType
{
    Repair,
    Maintenance
}

public enum FaultStatus
{
    New,
    PendingCustomerConfirmation,
    PendingApproval,
    Approved,
    InProgress,
    Completed,
    Closed,
    Cancelled
}

public enum IntegrationStatus
{
    NotSent,
    Sent,
    Failed
}

[Table("AC_FAULTS")]
public class Fault
{
    [Key]
    [Column("ORDERID")]
    public int OrderId { get; set; }

    [Column("CUSTOMERID")]
    public int CustomerId { get; set; }

    [Column("SERVICETYPE")]
    public ServiceType Type { get; set; }

    [Column("ORDERSTATUS")]
    public FaultStatus Status { get; set; }
        = FaultStatus.New;

    [Column("SERVICEADDRESS")]
    [MaxLength(255)]
    public string? ServiceAddress { get; set; }

    [Column("DESCRIPTION", TypeName = "CLOB")]
    public string? Description { get; set; }

    [Column("ACMODEL")]
    [MaxLength(100)]
    public string? AcModel { get; set; }

    [Column("INTERNALNOTES", TypeName = "CLOB")]
    public string? InternalNotes { get; set; }

    [Column("CANCELLATIONREASON", TypeName = "CLOB")]
    public string? CancellationReason { get; set; }

    [Column("CREATEDAT")]
    public DateTime CreatedAt { get; set; }
        = DateTime.Now;

    [Column("UPDATEDAT")]
    public DateTime? UpdatedAt { get; set; }

    [Column("COMPLETEDAT")]
    public DateTime? CompletedAt { get; set; }

    [Column("CLOSEDAT")]
    public DateTime? ClosedAt { get; set; }

    [Column("SERVICEREQUESTID")]
    public int? ServiceRequestId { get; set; }

    [Column("INTEGRATIONSTATUS")]
    public IntegrationStatus IntegrationStatus { get; set; }
        = IntegrationStatus.NotSent;

    [Column("SERVICESUMMARY", TypeName = "CLOB")]
    public string? ServiceSummary { get; set; }
}