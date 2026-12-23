using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Alonchik.Controllers
{
    [Route("[controller]")]
    public class FaultsController : Controller
    {
        private readonly ILogger<FaultsController> _logger;

        public FaultsController(ILogger<FaultsController> logger)
        {
            _logger = logger;
        }

        public IActionResult Faults()
        {
            return View();
        }

        // [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        // public IActionResult Error()
        // {
        //     return View("Error!");
        // }
    }
}