using System.Diagnostics;
using System.Security.Claims;
using FinanzApp.Models;
using FinanzApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinanzApp.Controllers;

public class HomeController : Controller
{
    private readonly IDashboardService _dashboard;

    public HomeController(IDashboardService dashboard)
    {
        _dashboard = dashboard;
    }

    public async Task<IActionResult> Index()
    {
        // Visitantes sin sesión ven la página de bienvenida.
        if (User.Identity?.IsAuthenticated != true)
        {
            return View("Landing");
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var model = await _dashboard.GetForUserAsync(userId);

        return View(model);
    }

    // Página para códigos de estado sin contenido (404, 400...).
    // UseStatusCodePagesWithReExecute la llama conservando el código original.
    [Route("Home/Status/{code:int}")]
    public IActionResult Status(int code)
    {
        if (code == StatusCodes.Status404NotFound)
        {
            return View("NotFound");
        }

        return View("StatusCode", code);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
