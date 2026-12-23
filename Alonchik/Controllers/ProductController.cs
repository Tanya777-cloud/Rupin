using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        private static readonly List<string> products = new()
        {
            "סט דמפרים",
            "מזגנים",
            "פתרונות לבית חכם",
            "ביטוחים"
        };

        public ActionResult Index()
        {
            return View(products);
        }

        [HttpGet]
        public ActionResult GetProducts()
        {
            return Json(products);
        }
    }
}