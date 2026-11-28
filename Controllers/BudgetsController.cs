using System.Security.Claims;
using FinanzApp.Data;
using FinanzApp.Models;
using FinanzApp.Services;
using FinanzApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanzApp.Controllers;

// Presupuestos por categoría y periodo (RF-12, RF-13).
[Authorize]
public class BudgetsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IBudgetService _budgetService;

    public BudgetsController(ApplicationDbContext db, IBudgetService budgetService)
    {
        _db = db;
        _budgetService = budgetService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var budgets = await _budgetService.GetStatusForUserAsync(UserId);
        return View(budgets);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new BudgetFormViewModel
        {
            Categories = await GetExpenseCategoriesAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BudgetFormViewModel model)
    {
        // RN-06: periodo válido.
        if (model.EndDate < model.StartDate)
        {
            ModelState.AddModelError(nameof(model.EndDate),
                "La fecha final debe ser igual o posterior a la inicial.");
        }

        // Solo categorías de gasto disponibles para el usuario.
        var categoryIsValid = await _db.Categories.AnyAsync(c =>
            c.Id == model.CategoryId
            && c.IsActive
            && c.Type == "Expense"
            && (c.IsGlobal || c.UserId == UserId));

        if (!categoryIsValid)
        {
            ModelState.AddModelError(nameof(model.CategoryId),
                "Selecciona una categoría de gasto válida.");
        }

        if (!ModelState.IsValid)
        {
            model.Categories = await GetExpenseCategoriesAsync();
            return View(model);
        }

        _db.Budgets.Add(new Budget
        {
            UserId = UserId,
            CategoryId = model.CategoryId,
            LimitAmount = model.LimitAmount,
            StartDate = model.StartDate.Date,
            EndDate = model.EndDate.Date
        });

        await _db.SaveChangesAsync();

        TempData["Success"] = "Presupuesto creado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var budget = await _db.Budgets
            .FirstOrDefaultAsync(b => b.Id == id && b.UserId == UserId);

        if (budget is null)
        {
            return NotFound();
        }

        _db.Budgets.Remove(budget);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Presupuesto eliminado.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<List<CategoryOption>> GetExpenseCategoriesAsync()
    {
        return await _db.Categories
            .AsNoTracking()
            .Where(c => c.IsActive
                && c.Type == "Expense"
                && (c.IsGlobal || c.UserId == UserId))
            .OrderBy(c => c.Name)
            .Select(c => new CategoryOption
            {
                Id = c.Id,
                Name = c.Name,
                Type = c.Type
            })
            .ToListAsync();
    }
}
