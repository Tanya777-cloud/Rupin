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

    [Required(ErrorMessage = "יש להזין שם פרטי")]
    [MaxLength(100, ErrorMessage = "שם פרטי יכול להכיל עד 100 תווים")]
    [Column("FIRSTNAME")]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(100, ErrorMessage = "שם משפחה יכול להכיל עד 100 תווים")]
    [Column("LASTNAME")]
    public string? LastName { get; set; }

    [Required(ErrorMessage = "יש להזין קידומת מדינה")]
    [MaxLength(3, ErrorMessage = "קידומת מדינה יכולה להכיל עד 3 תווים")]
    [Column("COUNTRYCODE")]
    public string CountryCode { get; set; } = string.Empty;

    [MaxLength(5, ErrorMessage = "קידומת טלפון יכולה להכיל עד 5 תווים")]
    [Column("AREACODE")]
    public string? AreaCode { get; set; }

    [Required(ErrorMessage = "יש להזין מספר טלפון")]
    [MaxLength(15, ErrorMessage = "מספר טלפון יכול להכיל עד 15 תווים")]
    [Column("PHONENUMBER")]
    public string PhoneNumber { get; set; } = string.Empty;

    [MaxLength(250, ErrorMessage = "כתובת יכולה להכיל עד 250 תווים")]
    [Column("ADDRESS")]
    public string? Address { get; set; }

    [MaxLength(1000, ErrorMessage = "הערות יכולות להכיל עד 1000 תווים")]
    [Column("NOTES")]
    public string? Notes { get; set; }

    [Column("ISACCUSTOMER", TypeName = "NUMBER(1)")]
    public bool IsACCustomer { get; set; }

    [Column("ISOLIVEOILCUSTOMER", TypeName = "NUMBER(1)")]
    public bool IsOliveOilCustomer { get; set; }
}