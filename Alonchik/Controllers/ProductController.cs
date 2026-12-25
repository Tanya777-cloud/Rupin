using Microsoft.AspNetCore.Mvc;
using WebApplication1.DAL;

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

        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }
        public ActionResult Index()
        {
            var products = _context.Products.ToList();
            return View(products.Select(p => p.Name).ToList());
        }

        [HttpGet]
        public ActionResult GetProducts()
        {
            return Json(products);
        }
    }
}