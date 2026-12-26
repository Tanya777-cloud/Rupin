using Microsoft.AspNetCore.Mvc;
using WebApplication1.DAL;
using WebApplication1.Models;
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

    [HttpGet]
    public IActionResult Create()
    {
        return View("~/Views/Customers/Create.cshtml");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("FirstName,LastName,CountryCode,AreaCode,PhoneNumber,Address,Notes,IsACCustomer,IsOliveOilCustomer")]
        Customer customer)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Customers/Create.cshtml", customer);
        }

        _context.Customers.Add(customer);
        _context.SaveChanges();

        return RedirectToAction("Get");
    }
}
