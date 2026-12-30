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

    [HttpGet]
    public IActionResult Get(string? search, string? business)
    {
        var query = _context.Customers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();

            var phoneSearch = search
                .Replace(" ", "")
                .Replace("-", "")
                .Replace("+", "");

            if (phoneSearch.Length > 0 && phoneSearch.All(char.IsDigit))
            {
                query = query.Where(c =>
                    (c.CountryCode + c.AreaCode + c.PhoneNumber)
                        .Contains(phoneSearch) ||

                    ("0" + c.AreaCode + c.PhoneNumber)
                        .Contains(phoneSearch));
            }
            else
            {
                var nameSearch = search.ToUpperInvariant();

                query = query.Where(c =>
                    (c.FirstName + " " + c.LastName)
                        .ToUpper().Contains(nameSearch));
            }
        }

        var customers = query.ToList();

switch (business)
{
    case "ac":
        customers = customers.Where(c =>
            c.IsACCustomer).ToList();
        break;

    case "olive":
        customers = customers.Where(c =>
            c.IsOliveOilCustomer).ToList();
        break;

    case "both":
        customers = customers.Where(c =>
            c.IsACCustomer && c.IsOliveOilCustomer).ToList();
        break;

    case "none":
        customers = customers.Where(c =>
            !c.IsACCustomer && !c.IsOliveOilCustomer).ToList();
        break;
}

    ViewData["Search"] = search;
    ViewData["Business"] = business;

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