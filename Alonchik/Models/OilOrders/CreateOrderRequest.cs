using System.Text.Json.Serialization;

namespace WebApplication1.Models.OilOrders;

// מה שהטופס שולח לשרת (DTO).
// הכול יכול להיות ריק (?), כדי שנחזיר הודעה משלנו כששדה חסר.
// Strict: מספר חייב להגיע כמספר (3) ולא כטקסט ("3").
[JsonNumberHandling(JsonNumberHandling.Strict)]
public class CreateOrderRequest
{
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public int? CityId { get; set; }
    public string? Street { get; set; }

    // טקסט ולא מספר, כי יש בתים כמו 12א
    public string? HouseNumber { get; set; }

    // לא חובה
    public string? DeliveryNotes { get; set; }

    public int? TinQuantity { get; set; }
}

// עיר שמחלקים בה
public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // המקום של העיר במסלול החלוקה
    public int RouteOrder { get; set; }
}

// לקוח. מזהים אותו לפי הטלפון.
public class OilCustomer
{
    public string Phone { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
}

// הזמנה שנשמרה
public class OilOrder
{
    public int OrderId { get; set; }

    // הקישור ללקוח
    public string CustomerPhone { get; set; } = string.Empty;

    // הכתובת שמורה בהזמנה ולא אצל הלקוח.
    // כך הזמנה חדשה לכתובת אחרת לא משנה הזמנות קודמות.
    public int CityId { get; set; }
    public string Street { get; set; } = string.Empty;
    public string HouseNumber { get; set; } = string.Empty;

    public int TinQuantity { get; set; }
    public string? DeliveryNotes { get; set; }
    public string Status { get; set; } = "new";
    public DateTime OrderDate { get; set; }

    // מתי ההזמנה סופקה. ריק כל עוד היא לא סופקה.
    public DateTime? DeliveredAt { get; set; }
}
