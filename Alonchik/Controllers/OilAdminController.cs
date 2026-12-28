using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

// מציג לאלון את דף הניהול: כניסה ורשימת חלוקה.
// הדף עצמו ריק מנתונים. ההזמנות מגיעות מ-/api/admin, רק אחרי כניסה.
public class OilAdminController : Controller
{
    // GET: /admin
    [HttpGet("/admin")]
    public IActionResult Index()
    {
        return View();
    }
}
