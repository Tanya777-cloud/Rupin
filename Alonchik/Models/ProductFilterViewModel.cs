namespace WebApplication1.Models;

public class ProductFilterViewModel
{
    public string? Category { get; set; }           // הקטגוריה שנבחרה
    public string? Query { get; set; }              // טקסט החיפוש
    public List<string> Categories { get; set; } = new();  // כל הקטגוריות, בשביל הכפתורים
    public List<Product> Products { get; set; } = new();   // התוצאות
}
