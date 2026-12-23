using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

public class CustomerController: Controller
{
    public IActionResult Get()
    {
        return View("~/Views/Customers/Customer.cshtml");
    }

}
