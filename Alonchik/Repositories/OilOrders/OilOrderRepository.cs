using WebApplication1.Models.OilOrders;

namespace WebApplication1.Repositories.OilOrders;

// הארכיונאי: רק הוא יודע איפה הנתונים שמורים.
// כרגע אלה רשימות זמניות בזיכרון, והן נמחקות כשהשרת נכבה.
// כשהטבלאות יהיו מוכנות, מחליפים את הקוד כאן.
public class OilOrderRepository
{
    // רשימה לדוגמה: הערים והסדר שלהן זמניים, עד שאלון יאשר
    private static readonly List<City> cities = new()
    {
        new City { Id = 1, Name = "קריית אונו", RouteOrder = 1 },
        new City { Id = 2, Name = "גני תקווה", RouteOrder = 2 },
        new City { Id = 3, Name = "סביון", RouteOrder = 3 },
        new City { Id = 4, Name = "יהוד", RouteOrder = 4 },
        new City { Id = 5, Name = "אור יהודה", RouteOrder = 5 },
        new City { Id = 6, Name = "פתח תקווה", RouteOrder = 6 },
        new City { Id = 7, Name = "גבעת שמואל", RouteOrder = 7 },
        new City { Id = 8, Name = "רמת גן", RouteOrder = 8 }
    };

    // static: הרשימות משותפות לכל הבקשות
    private static readonly List<OilCustomer> customers = new();
    private static readonly List<OilOrder> orders = new();
    private static int nextOrderId = 1;

    // מנעול: רק בקשה אחת בכל רגע משנה את הרשימות
    private static readonly object dataLock = new();

    // כל הערים, לפי סדר המסלול
    public List<City> GetCities()
    {
        return cities.OrderBy(c => c.RouteOrder).ToList();
    }

    // מחזיר עיר אחת, או null אם אין עיר כזאת
    public City? GetCityById(int cityId)
    {
        return cities.FirstOrDefault(c => c.Id == cityId);
    }

    // שומר לקוח והזמנה, ומחזיר את ההזמנה עם המספר שלה
    public OilOrder SaveOrder(OilCustomer customer, OilOrder order)
    {
        lock (dataLock)
        {
            // מחפשים לקוח עם אותו טלפון
            OilCustomer? existing = customers.FirstOrDefault(c => c.Phone == customer.Phone);

            if (existing == null)
            {
                // לקוח חדש
                customers.Add(customer);
            }
            else
            {
                // לקוח חוזר: מעדכנים את השם שלו
                existing.FullName = customer.FullName;
            }

            // נותנים להזמנה את המספר הבא
            order.OrderId = nextOrderId;
            nextOrderId++;

            orders.Add(order);
            return order;
        }
    }

    // מחזיר עותק של רשימת ההזמנות, כדי שהזמנה חדשה לא תפריע למי שעובר עליה
    public List<OilOrder> GetOrders()
    {
        lock (dataLock)
        {
            return orders.ToList();
        }
    }

    // משנה את הסטטוס של הזמנה. מחזיר false אם אין הזמנה עם המספר הזה.
    public bool UpdateStatus(int orderId, string status, DateTime? deliveredAt)
    {
        lock (dataLock)
        {
            OilOrder? order = orders.FirstOrDefault(o => o.OrderId == orderId);
            if (order == null)
            {
                return false;
            }

            order.Status = status;
            order.DeliveredAt = deliveredAt;
            return true;
        }
    }

    // מחזיר לקוח לפי טלפון, או null אם אין כזה
    public OilCustomer? GetCustomerByPhone(string phone)
    {
        lock (dataLock)
        {
            return customers.FirstOrDefault(c => c.Phone == phone);
        }
    }
}
