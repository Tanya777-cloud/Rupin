using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("PRODUCTS")]
public class Product
{
    [Key]
    [Column("PRODUCT_ID")]
    public int Id { get; set; }
    
    [Column("NAME")]
    public required string Name { get; set; }

    [Column("CATEGORY")]
    public required string Category { get; set; }

    [Column("ICON")]
    public string? Icon { get; set; }
}
