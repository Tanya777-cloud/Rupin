using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

// מציג ללקוח את דף הזמנת השמן. ההזמנה עצמה נשלחת ל-/api/orders.
public class OrderController : Controller
{
    // GET: /Order
    public IActionResult Index()
    {
        return View();
    }
}
