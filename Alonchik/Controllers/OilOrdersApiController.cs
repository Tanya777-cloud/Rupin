using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models.OilOrders;
using WebApplication1.Repositories.OilOrders;
using WebApplication1.Services.OilOrders;

namespace WebApplication1.Controllers;

// הפקיד: מקבל בקשה, מעביר לספרנית ומחזיר תשובה.
// בלי [ApiController], כדי שכל השגיאות יחזרו באותו מבנה שלנו.
public class OilOrdersApiController : Controller
{
    private readonly OilOrderService _service;

    public OilOrdersApiController()
    {
        // יוצרים כאן בעצמנו, כדי לא לשנות בינתיים את Program.cs המשותף.
        // כשנתחבר למסד הנתונים, נרשום אותם שם ונקבל אותם מבחוץ.
        _service = new OilOrderService(new OilOrderRepository());
    }

    // GET /api/cities
    [HttpGet("/api/cities")]
    public IActionResult GetCities()
    {
        List<object> result = new();

        // מחזירים רק את מה שהטופס צריך
        foreach (City city in _service.GetCities())
        {
            result.Add(new { cityId = city.Id, cityName = city.Name });
        }

        return Ok(result);
    }

    // POST /api/orders
    [HttpPost("/api/orders")]
    public IActionResult CreateOrder([FromBody] CreateOrderRequest? request)
    {
        // הגוף חסר, ה-JSON שבור או שהסוג של אחד השדות לא נכון
        if (request == null || !ModelState.IsValid)
        {
            Dictionary<string, string> generalError = new();
            generalError["general"] = "הנתונים שנשלחו לא תקינים";
            return BadRequest(new { errors = generalError });
        }

        // בודקים את כל השדות
        Dictionary<string, string> errors = _service.Validate(request);
        if (errors.Count > 0)
        {
            return BadRequest(new { errors });
        }

        // הכול תקין: שומרים
        OilOrder order = _service.CreateOrder(request);

        // מחזירים רק פרטים של ההזמנה הזאת
        return StatusCode(201, new
        {
            orderId = order.OrderId,
            tinQuantity = order.TinQuantity,
            address = _service.BuildAddress(request)
        });
    }
}
