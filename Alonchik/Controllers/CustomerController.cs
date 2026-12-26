using Microsoft.AspNetCore.Mvc;
using WebApplication1.DAL;

namespace WebApplication1.Controllers;

public class CustomerController : Controller
{
    private readonly AppDbContext _context;

    public CustomerController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Get()
    {
        var customers = _context.Customers.ToList();

        return View("~/Views/Customers/Customer.cshtml", customers);
    }
}
