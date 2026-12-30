namespace WebApplication1.Models.OilOrders;

// מה שדף הכניסה שולח לשרת.
// הכול יכול להיות ריק (?), כדי שנחזיר הודעה משלנו כששדה חסר.
public class LoginRequest
{
    public string? Username { get; set; }
    public string? Password { get; set; }
}

// מנהל שמותר לו להיכנס
public class OilAdmin
{
    public string Username { get; set; } = string.Empty;

    // הסיסמה אחרי ערבול (hash). את הסיסמה עצמה לא שומרים אף פעם.
    public string PasswordHash { get; set; } = string.Empty;
}
