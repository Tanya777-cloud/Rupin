using Microsoft.AspNetCore.Mvc;
using WebApplication1.DAL;
using WebApplication1.Models;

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

                // GET: /Product/Search?category=...&q=...
        public ActionResult Search(string? category, string? q)
        {
            IQueryable<Product> query = _context.Products;

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(p => p.Category == category);
            }

            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(p => p.Name.Contains(q));
            }

            var model = new ProductFilterViewModel
            {
                Category = category,
                Query = q,
                Categories = _context.Products.Select(p => p.Category).Distinct().ToList(),
                Products = query.OrderBy(p => p.Id).ToList()
            };

            return View(model);
        }

    }
}