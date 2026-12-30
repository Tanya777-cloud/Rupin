using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models.OilOrders;
using WebApplication1.Repositories.OilOrders;
using WebApplication1.Services.OilOrders;

namespace WebApplication1.Controllers;

// הפקיד של דף הניהול: מקבל בקשות מ-/admin ומחזיר תשובות.
public class OilAdminApiController : Controller
{
    private readonly OilAdminService _service;

    public OilAdminApiController(IWebHostEnvironment environment)
    {
        // יוצרים כאן בעצמנו, כדי לא לשנות בינתיים את Program.cs המשותף
        _service = new OilAdminService(new OilAdminRepository(environment.IsDevelopment()));
    }

    // POST /api/admin/login
    [HttpPost("/api/admin/login")]
    public IActionResult Login([FromBody] LoginRequest? request)
    {
        // חסר שם משתמש או סיסמה, או שהבקשה לא תקינה
        if (request == null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            return BadRequest(CreateError("יש להזין שם משתמש וסיסמה"));
        }

        string? token = _service.Login(request.Username.Trim(), request.Password);
        if (token == null)
        {
            // לא מגלים איזה מהשדות שגוי
            return Unauthorized(CreateError("שם המשתמש או הסיסמה שגויים"));
        }

        return Ok(new { token });
    }

    // אותו מבנה שגיאה כמו בקבלת הזמנה
    private static object CreateError(string message)
    {
        return new { errors = new { general = message } };
    }
}
