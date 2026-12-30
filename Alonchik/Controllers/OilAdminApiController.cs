using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models.OilOrders;
using WebApplication1.Repositories.OilOrders;
using WebApplication1.Services.OilOrders;

namespace WebApplication1.Controllers;

// הפקיד של דף הניהול: מקבל בקשות מ-/admin ומחזיר תשובות.
public class OilAdminApiController : Controller
{
    private readonly OilAdminService _service;
    private readonly OilOrderService _orderService;

    public OilAdminApiController(IWebHostEnvironment environment)
    {
        // יוצרים כאן בעצמנו, כדי לא לשנות בינתיים את Program.cs המשותף
        _service = new OilAdminService(new OilAdminRepository(environment.IsDevelopment()));
        _orderService = new OilOrderService(new OilOrderRepository());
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

    // GET /api/admin/deliveries
    // עם ?includeDelivered=true חוזרות גם הזמנות שכבר סופקו.
    // NoStore: הדפדפן לא שומר עותק, כי יש כאן פרטים של לקוחות.
    [HttpGet("/api/admin/deliveries")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult GetDeliveries(bool includeDelivered = false)
    {
        if (!IsLoggedIn())
        {
            return Unauthorized(CreateError("יש להיכנס למערכת"));
        }

        return Ok(_orderService.GetDeliveries(includeDelivered));
    }

    // PATCH /api/admin/orders/5
    // מסמן הזמנה כסופקה (delivered) או מבטל את הסימון (new)
    [HttpPatch("/api/admin/orders/{id:int}")]
    public IActionResult UpdateStatus(int id, [FromBody] UpdateStatusRequest? request)
    {
        if (!IsLoggedIn())
        {
            return Unauthorized(CreateError("יש להיכנס למערכת"));
        }

        if (request == null || !_orderService.IsValidStatus(request.Status))
        {
            return BadRequest(CreateError("הסטטוס יכול להיות רק new או delivered"));
        }

        if (!_orderService.UpdateStatus(id, request.Status!))
        {
            return NotFound(CreateError("ההזמנה לא נמצאה"));
        }

        return Ok(new { orderId = id, status = request.Status });
    }

    // הדף מצרף לכל בקשה כותרת: "Authorization: Bearer <הכרטיס>".
    // בלי כרטיס תקף לא מחזירים שום פרט של לקוח.
    private bool IsLoggedIn()
    {
        const string prefix = "Bearer ";
        string header = Request.Headers.Authorization.ToString();

        if (!header.StartsWith(prefix))
        {
            return false;
        }

        return _service.IsTokenValid(header.Substring(prefix.Length));
    }

    // אותו מבנה שגיאה כמו בקבלת הזמנה
    private static object CreateError(string message)
    {
        return new { errors = new { general = message } };
    }
}
