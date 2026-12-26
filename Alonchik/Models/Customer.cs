using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("CUSTOMERS")]
public class Customer
{
    [Key]
    [Column("CUSTOMERID")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("FIRSTNAME")]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(100)]
    [Column("LASTNAME")]
    public string? LastName { get; set; }

    [Required]
    [MaxLength(3)]
    [Column("COUNTRYCODE")]
    public string CountryCode { get; set; } = string.Empty;

    [MaxLength(5)]
    [Column("AREACODE")]
    public string? AreaCode { get; set; }

    [Required]
    [MaxLength(15)]
    [Column("PHONENUMBER")]
    public string PhoneNumber { get; set; } = string.Empty;

    [MaxLength(250)]
    [Column("ADDRESS")]
    public string? Address { get; set; }

    [MaxLength(1000)]
    [Column("NOTES")]
    public string? Notes { get; set; }

    [Column("ISACCUSTOMER", TypeName = "NUMBER(1)")]
    public bool IsACCustomer { get; set; }

    [Column("ISOLIVEOILCUSTOMER", TypeName = "NUMBER(1)")]
    public bool IsOliveOilCustomer { get; set; }
}