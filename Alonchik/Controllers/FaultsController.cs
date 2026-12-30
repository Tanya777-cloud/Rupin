using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using WebApplication1.DAL;
using WebApplication1.Models;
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

            // Display service faults and service orders in a table format

        [HttpGet]
        public IActionResult Faults()
        {
            var faults = _context.Faults.ToList();
            CalculateServiceOrdersSummary(faults);

            return View(faults);
        }
         // Calculate service orders summary
        private void CalculateServiceOrdersSummary(List<Fault> faults)
        {
            ViewData["NewServiceOrdersCount"] =
                faults.Count(f => f.Status == FaultStatus.New);

            ViewData["ApprovedServiceOrdersCount"] =
                faults.Count(f => f.Status == FaultStatus.Approved);

            ViewData["InProgressServiceOrdersCount"] =
                faults.Count(f => f.Status == FaultStatus.InProgress);

            ViewData["CompletedServiceOrdersCount"] =
                faults.Count(f => f.Status == FaultStatus.Completed);
        }

   
    }
}

