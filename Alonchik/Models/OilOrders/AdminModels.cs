using System.Text.Json.Serialization;

namespace WebApplication1.Models.OilOrders;

// מה שדף הכניסה שולח לשרת.
// הכול יכול להיות ריק (?), כדי שנחזיר הודעה משלנו כששדה חסר.
public class LoginRequest
{
    public string? Username { get; set; }
    public string? Password { get; set; }
}

// מה שהדף שולח כשאלון לוחץ "סופק" או מבטל את הסימון
public class UpdateStatusRequest
{
    // delivered = סופק, new = עוד לא סופק
    public string? Status { get; set; }
}

// שורה אחת ברשימת החלוקה של אלון.
// השמות זהים למה שהדף של נטע מצפה לקבל.
public class DeliveryItem
{
    public int OrderId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string HouseNumber { get; set; } = string.Empty;
    public string? DeliveryNotes { get; set; }
    public int TinQuantity { get; set; }
    public string Status { get; set; } = string.Empty;

    // משמש רק למיון בשרת, ולא נשלח לדף
    [JsonIgnore]
    public int RouteOrder { get; set; }
}

// מנהל שמותר לו להיכנס
public class OilAdmin
{
    public string Username { get; set; } = string.Empty;

    // הסיסמה אחרי ערבול (hash). את הסיסמה עצמה לא שומרים אף פעם.
    public string PasswordHash { get; set; } = string.Empty;
}
