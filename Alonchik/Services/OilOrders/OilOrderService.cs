using WebApplication1.Models.OilOrders;
using WebApplication1.Repositories.OilOrders;

namespace WebApplication1.Services.OilOrders;

// הספרנית: בודקת שההזמנה תקינה ומכינה אותה לשמירה
public class OilOrderService
{
    // האורך הכי גדול שמותר לכל שדה
    private const int MaxFullNameLength = 100;
    private const int MaxStreetLength = 100;
    private const int MaxHouseNumberLength = 10;
    private const int MaxDeliveryNotesLength = 500;

    private readonly OilOrderRepository _repository;

    public OilOrderService(OilOrderRepository repository)
    {
        _repository = repository;
    }

    public List<City> GetCities()
    {
        return _repository.GetCities();
    }

    // מחזירה את כל השגיאות: שם השדה וההודעה. רשימה ריקה = הכול תקין.
    public Dictionary<string, string> Validate(CreateOrderRequest request)
    {
        // קודם מורידים רווחים מיותרים מהטקסטים
        request.FullName = request.FullName?.Trim();
        request.Phone = request.Phone?.Trim();
        request.Street = request.Street?.Trim();
        request.HouseNumber = request.HouseNumber?.Trim();
        request.DeliveryNotes = request.DeliveryNotes?.Trim();

        Dictionary<string, string> errors = new();

        // שם מלא
        if (string.IsNullOrEmpty(request.FullName))
        {
            errors["fullName"] = "יש להזין שם מלא";
        }
        else if (request.FullName.Length > MaxFullNameLength)
        {
            errors["fullName"] = $"השם יכול להכיל עד {MaxFullNameLength} תווים";
        }

        // טלפון
        if (string.IsNullOrEmpty(request.Phone))
        {
            errors["phone"] = "יש להזין מספר טלפון";
        }
        else if (!IsValidPhone(request.Phone))
        {
            errors["phone"] = "מספר הטלפון צריך להכיל 10 ספרות ולהתחיל ב-05";
        }

        // עיר
        if (request.CityId == null)
        {
            errors["cityId"] = "יש לבחור עיר";
        }
        else if (_repository.GetCityById(request.CityId.Value) == null)
        {
            errors["cityId"] = "העיר שנבחרה לא נמצאת ברשימה";
        }

        // רחוב
        if (string.IsNullOrEmpty(request.Street))
        {
            errors["street"] = "יש להזין רחוב";
        }
        else if (request.Street.Length > MaxStreetLength)
        {
            errors["street"] = $"שם הרחוב יכול להכיל עד {MaxStreetLength} תווים";
        }

        // מספר בית
        if (string.IsNullOrEmpty(request.HouseNumber))
        {
            errors["houseNumber"] = "יש להזין מספר בית";
        }
        else if (request.HouseNumber.Length > MaxHouseNumberLength)
        {
            errors["houseNumber"] = $"מספר הבית יכול להכיל עד {MaxHouseNumberLength} תווים";
        }

        // הערות: לא חובה, בודקים רק אורך
        if (request.DeliveryNotes != null && request.DeliveryNotes.Length > MaxDeliveryNotesLength)
        {
            errors["deliveryNotes"] = $"ההערות יכולות להכיל עד {MaxDeliveryNotesLength} תווים";
        }

        // כמות פחים
        if (request.TinQuantity == null)
        {
            errors["tinQuantity"] = "יש להזין כמות פחים";
        }
        else if (request.TinQuantity < 1 || request.TinQuantity > 10)
        {
            errors["tinQuantity"] = "אפשר להזמין בין 1 ל-10 פחים";
        }

        return errors;
    }

    // שומרת הזמנה. קוראים לה רק אחרי ש-Validate לא החזירה שגיאות.
    public OilOrder CreateOrder(CreateOrderRequest request)
    {
        // פרטי הלקוח
        OilCustomer customer = new()
        {
            Phone = request.Phone!,
            FullName = request.FullName!,
            CityId = request.CityId!.Value,
            Street = request.Street!,
            HouseNumber = request.HouseNumber!
        };

        // פרטי ההזמנה
        OilOrder order = new()
        {
            CustomerPhone = request.Phone!,
            TinQuantity = request.TinQuantity!.Value,
            DeliveryNotes = request.DeliveryNotes,
            Status = "new",
            OrderDate = DateTime.Now
        };

        return _repository.SaveOrder(customer, order);
    }

    // הכתובת כטקסט אחד, להודעת האישור ללקוח
    public string BuildAddress(CreateOrderRequest request)
    {
        City city = _repository.GetCityById(request.CityId!.Value)!;
        return $"{request.Street} {request.HouseNumber}, {city.Name}";
    }

    // בדיוק 10 ספרות, ומתחיל ב-05
    private static bool IsValidPhone(string phone)
    {
        if (phone.Length != 10 || phone[0] != '0' || phone[1] != '5')
        {
            return false;
        }

        foreach (char c in phone)
        {
            if (c < '0' || c > '9')
            {
                return false;
            }
        }

        return true;
    }
}
