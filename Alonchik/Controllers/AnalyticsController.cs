using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.DAL;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

public class AnalyticsController : Controller
{
    // Cancelled is in neither list, so it is not counted.
    private static readonly FaultStatus[] OpenStatuses =
    [
        FaultStatus.New,
        FaultStatus.PendingCustomerConfirmation,
        FaultStatus.PendingApproval,
        FaultStatus.Approved,
        FaultStatus.InProgress
    ];

    private static readonly FaultStatus[] ClosedStatuses =
    [
        FaultStatus.Completed,
        FaultStatus.Closed
    ];

    private readonly AppDbContext _context;
    private readonly IRatingsSource _ratingsSource;
    private readonly ILogger<AnalyticsController> _logger;

    public AnalyticsController(
        AppDbContext context,
        IRatingsSource ratingsSource,
        ILogger<AnalyticsController> logger)
    {
        _context = context;
        _ratingsSource = ratingsSource;
        _logger = logger;
    }

    // GET: /Analytics
    public async Task<IActionResult> Index()
    {
        var counts = await CountFaultsByStatusAsync();
        var ratings = _ratingsSource.GetRatings();

        return View(new AnalyticsViewModel
        {
            OpenCount = counts?.Where(c => OpenStatuses.Contains(c.Key)).Sum(c => c.Value),
            ClosedCount = counts?.Where(c => ClosedStatuses.Contains(c.Key)).Sum(c => c.Value),
            ServiceAverage = ratings.Count == 0 ? null : ratings.Average(r => r.ServiceScore),
            Technicians = ratings
                .GroupBy(r => r.TechnicianName)
                .Select(g => new TechnicianRating(
                    g.Key, g.Average(r => r.TechnicianScore), g.Count()))
                .OrderByDescending(t => t.Average)
                .ToList(),
            RatingsAreSample = _ratingsSource.IsSample
        });
    }

    // Returns null when the database cannot be read, so the page can say so
    // instead of showing a misleading 0.
    private async Task<Dictionary<FaultStatus, int>?> CountFaultsByStatusAsync()
    {
        try
        {
            return await _context.Faults
                .GroupBy(f => f.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not load fault counts for the analytics page");
            return null;
        }
    }
}
