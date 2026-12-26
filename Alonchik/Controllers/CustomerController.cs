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

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var customer = _context.Customers.Find(id);

        if (customer == null)
        {
            return NotFound();
        }

        return View("~/Views/Customers/Edit.cshtml", customer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(
        int id,
        [Bind("FirstName,LastName,CountryCode,AreaCode,PhoneNumber,Address,Notes,IsACCustomer,IsOliveOilCustomer")]
        Customer customer)
        {
        var existingCustomer = _context.Customers.Find(id);

        if (existingCustomer == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            customer.Id = id;

            return View("~/Views/Customers/Edit.cshtml", customer);
        }

        existingCustomer.FirstName = customer.FirstName;
        existingCustomer.LastName = customer.LastName;
        existingCustomer.CountryCode = customer.CountryCode;
        existingCustomer.AreaCode = customer.AreaCode;
        existingCustomer.PhoneNumber = customer.PhoneNumber;
        existingCustomer.Address = customer.Address;
        existingCustomer.Notes = customer.Notes;
        existingCustomer.IsACCustomer = customer.IsACCustomer;
        existingCustomer.IsOliveOilCustomer = customer.IsOliveOilCustomer;

        _context.SaveChanges();

        return RedirectToAction("Get");
    }
}
