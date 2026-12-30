using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using WebApplication1.DAL;

namespace Alonchik.Controllers
{
    [Route("[controller]")]
    public class FaultsController : Controller
    {
        private readonly ILogger<FaultsController> _logger;
        private readonly AppDbContext _context;

         public FaultsController(ILogger<FaultsController> logger,
                          AppDbContext context)
        {
            _logger = logger;
            _context = context;

        }


        [HttpGet]
        public IActionResult Faults()
        {
            var faults = _context.Faults.ToList();

            return View(faults);
        }

   
    }
}

