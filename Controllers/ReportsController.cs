using System.Security.Claims;
using FinanzApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanzApp.Controllers;

// Reportes y gráficos por periodo (RF-14, RF-15).
[Authorize]
public class ReportsController : Controller
{
    private readonly IDashboardService _dashboard;

    public ReportsController(IDashboardService dashboard)
    {
        _dashboard = dashboard;
    }

    // GET: /Reports?from=2026-01-01&to=2026-06-30
    public async Task<IActionResult> Index(DateTime? from, DateTime? to)
    {
        // Por defecto: los últimos 6 meses.
        var today = DateTime.Today;
        var start = from?.Date ?? new DateTime(today.Year, today.Month, 1).AddMonths(-5);
        var end = to?.Date ?? today;

        if (end < start)
        {
            TempData["Error"] = "La fecha final debe ser posterior a la inicial.";
            (start, end) = (end, start);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var model = await _dashboard.GetReportAsync(userId, start, end);

        return View(model);
    }
}
