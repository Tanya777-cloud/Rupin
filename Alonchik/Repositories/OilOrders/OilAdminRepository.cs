using WebApplication1.Models.OilOrders;

namespace WebApplication1.Repositories.OilOrders;

// הארכיונאי של המנהלים: רק הוא יודע איפה הם שמורים.
// כשטבלת המנהלים תהיה מוכנה, מחליפים את הקוד כאן.
public class OilAdminRepository
{
    // משתמש לניסיון בלבד: alon, סיסמה demo (כמו בדף ההדגמה /admin?demo).
    // הריפו פתוח לכולם, לכן אסור לכתוב כאן את הפרטים האמיתיים של אלון.
    private static readonly OilAdmin testAdmin = new()
    {
        Username = "alon",
        PasswordHash = "AQAAAAIAAYagAAAAEBci++/HDlq3nNrAqk4Pb5ON5ll/BQJBMh/pK1DawtAPWSMbqO6Z+sf7BB4+cAX19A=="
    };

    private readonly bool _isDevelopment;

    public OilAdminRepository(bool isDevelopment)
    {
        _isDevelopment = isDevelopment;
    }

    // מחזיר מנהל לפי שם משתמש, או null אם אין כזה
    public OilAdmin? GetByUsername(string username)
    {
        // משתמש הניסיון עובד רק כשמריצים את האתר במחשב לפיתוח
        if (_isDevelopment && username == testAdmin.Username)
        {
            return testAdmin;
        }

        return null;
    }
}
