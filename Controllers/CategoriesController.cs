using System.Security.Claims;
using FinanzApp.Data;
using FinanzApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanzApp.Controllers;

// Categorías generales (de todos) y personales (de cada usuario) (RF-11).
[Authorize]
public class CategoriesController : Controller
{
    private readonly ApplicationDbContext _db;

    public CategoriesController(ApplicationDbContext db)
    {
        _db = db;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var categories = await _db.Categories
            .AsNoTracking()
            .Where(c => c.IsGlobal || c.UserId == UserId)
            .OrderBy(c => c.Type)
            .ThenBy(c => c.Name)
            .ToListAsync();

        return View(categories);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name, string type)
    {
        name = (name ?? string.Empty).Trim();

        if (name.Length is < 2 or > 50 || type is not ("Income" or "Expense"))
        {
            TempData["Error"] = "El nombre debe tener entre 2 y 50 caracteres.";
            return RedirectToAction(nameof(Index));
        }

        // Evita duplicados con las categorías generales o personales.
        var exists = await _db.Categories.AnyAsync(c =>
            (c.IsGlobal || c.UserId == UserId)
            && c.Type == type
            && c.Name.ToLower() == name.ToLower());

        if (exists)
        {
            TempData["Error"] = "Ya existe una categoría con ese nombre.";
            return RedirectToAction(nameof(Index));
        }

        _db.Categories.Add(new Category
        {
            Name = name,
            Type = type,
            UserId = UserId,
            IsGlobal = false
        });

        await _db.SaveChangesAsync();

        TempData["Success"] = "Categoría creada.";
        return RedirectToAction(nameof(Index));
    }

    // Activa o desactiva una categoría personal.
    // No se eliminan para conservar el historial (RN-09):
    // una categoría inactiva no aparece al registrar movimientos nuevos.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(c =>
            c.Id == id && !c.IsGlobal && c.UserId == UserId);

        if (category is null)
        {
            return NotFound();
        }

        category.IsActive = !category.IsActive;
        await _db.SaveChangesAsync();

        TempData["Success"] = category.IsActive
            ? "Categoría activada."
            : "Categoría desactivada.";

        return RedirectToAction(nameof(Index));
    }

    // Solo se pueden eliminar categorías personales sin movimientos (RN-09).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(c =>
            c.Id == id && !c.IsGlobal && c.UserId == UserId);

        if (category is null)
        {
            return NotFound();
        }

        var inUse = await _db.Transactions.AnyAsync(t => t.CategoryId == id)
            || await _db.Budgets.AnyAsync(b => b.CategoryId == id);

        if (inUse)
        {
            TempData["Error"] =
                "No puedes eliminar una categoría con movimientos o presupuestos. Puedes desactivarla.";
            return RedirectToAction(nameof(Index));
        }

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Categoría eliminada.";
        return RedirectToAction(nameof(Index));
    }
}
