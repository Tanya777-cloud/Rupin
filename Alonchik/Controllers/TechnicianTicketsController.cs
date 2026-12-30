using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class TechnicianTicketsController : Controller
    {
        // GET: /TechnicianTickets/TechnicianTicketsPage
        public IActionResult TechnicianTicketsPage()
        {
            return View();
        }
    }
}
