using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using WebApplication1.Models.OilOrders;
using WebApplication1.Repositories.OilOrders;

namespace WebApplication1.Services.OilOrders;

// הספרנית של המנהלים: בודקת את הסיסמה ונותנת כרטיס כניסה (token)
public class OilAdminService
{
    // כמה זמן הכרטיס תקף
    private const int TokenHours = 8;

    // הכרטיסים שחילקנו, ומתי כל אחד מפסיק להיות תקף.
    // static: הרשימה משותפת לכל הבקשות. היא נמחקת כשהשרת נכבה, ואז נכנסים מחדש.
    private static readonly Dictionary<string, DateTime> tokens = new();

    // מנעול: רק בקשה אחת בכל רגע משנה את הרשימה
    private static readonly object tokensLock = new();

    private readonly OilAdminRepository _repository;

    public OilAdminService(OilAdminRepository repository)
    {
        _repository = repository;
    }

    // מחזירה כרטיס חדש אם הפרטים נכונים, או null אם לא
    public string? Login(string username, string password)
    {
        OilAdmin? admin = _repository.GetByUsername(username);
        if (admin == null)
        {
            return null;
        }

        // מערבלים את הסיסמה שהוקלדה ומשווים לערבול ששמור
        PasswordHasher<OilAdmin> hasher = new();
        PasswordVerificationResult result = hasher.VerifyHashedPassword(admin, admin.PasswordHash, password);
        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return CreateToken();
    }

    // בודקת אם הכרטיס הוא כרטיס שחילקנו, ושעוד לא פג התוקף שלו
    public bool IsTokenValid(string token)
    {
        lock (tokensLock)
        {
            return tokens.TryGetValue(token, out DateTime validUntil) && validUntil > DateTime.UtcNow;
        }
    }

    // ממציאה קוד ארוך ואקראי, ושומרת עד מתי הוא תקף
    private static string CreateToken()
    {
        string token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

        lock (tokensLock)
        {
            // קודם מוחקים כרטיסים שפג התוקף שלהם
            foreach (string oldToken in tokens.Keys.ToList())
            {
                if (tokens[oldToken] <= DateTime.UtcNow)
                {
                    tokens.Remove(oldToken);
                }
            }

            tokens[token] = DateTime.UtcNow.AddHours(TokenHours);
        }

        return token;
    }
}
