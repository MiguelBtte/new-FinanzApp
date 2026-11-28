using System.Security.Claims;
using FinanzApp.Data;
using FinanzApp.Models;
using FinanzApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanzApp.Controllers;

// CRUD de movimientos. Cada consulta filtra por el usuario
// que inició sesión para que nadie vea datos ajenos (RF-20, RN-02).
[Authorize]
public class TransactionsController : Controller
{
    private readonly ApplicationDbContext _db;

    public TransactionsController(ApplicationDbContext db)
    {
        _db = db;
    }

    // Id del usuario actual.
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // GET: /Transactions?From=...&To=...&Type=...&CategoryId=...
    public async Task<IActionResult> Index(TransactionIndexViewModel filter)
    {
        var query = _db.Transactions
            .AsNoTracking()
            .Include(t => t.Category)
            .Where(t => t.UserId == UserId);

        // Filtros opcionales (RF-07).
        if (filter.From.HasValue)
        {
            query = query.Where(t => t.Date >= filter.From.Value);
        }

        if (filter.To.HasValue)
        {
            // Se suma un día para incluir todo el día final.
            var end = filter.To.Value.Date.AddDays(1);
            query = query.Where(t => t.Date < end);
        }

        if (filter.Type is "Income" or "Expense")
        {
            query = query.Where(t => t.Type == filter.Type);
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == filter.CategoryId.Value);
        }

        filter.Transactions = await query
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .ToListAsync();

        filter.TotalIncome = filter.Transactions
            .Where(t => t.Type == "Income")
            .Sum(t => t.Amount);

        filter.TotalExpenses = filter.Transactions
            .Where(t => t.Type == "Expense")
            .Sum(t => t.Amount);

        filter.Categories = await GetCategoryOptionsAsync(includeInactive: true);

        return View(filter);
    }

    [HttpGet]
    public async Task<IActionResult> Create(string type = "Expense")
    {
        var model = new TransactionFormViewModel
        {
            Type = type == "Income" ? "Income" : "Expense",
            Categories = await GetCategoryOptionsAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TransactionFormViewModel model)
    {
        await ValidateCategoryAsync(model);

        if (!ModelState.IsValid)
        {
            model.Categories = await GetCategoryOptionsAsync();
            return View(model);
        }

        var transaction = new Transaction
        {
            UserId = UserId,
            CategoryId = model.CategoryId,
            Type = model.Type,
            Amount = model.Amount,
            Date = model.Date.Date,
            Description = model.Description?.Trim() ?? string.Empty
        };

        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Movimiento registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var transaction = await FindOwnTransactionAsync(id);

        if (transaction is null)
        {
            return NotFound();
        }

        var model = new TransactionFormViewModel
        {
            Id = transaction.Id,
            Type = transaction.Type,
            Amount = transaction.Amount,
            CategoryId = transaction.CategoryId,
            Date = transaction.Date,
            Description = transaction.Description,
            Categories = await GetCategoryOptionsAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TransactionFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var transaction = await FindOwnTransactionAsync(id);

        if (transaction is null)
        {
            return NotFound();
        }

        await ValidateCategoryAsync(model);

        if (!ModelState.IsValid)
        {
            model.Categories = await GetCategoryOptionsAsync();
            return View(model);
        }

        transaction.Type = model.Type;
        transaction.Amount = model.Amount;
        transaction.CategoryId = model.CategoryId;
        transaction.Date = model.Date.Date;
        transaction.Description = model.Description?.Trim() ?? string.Empty;

        await _db.SaveChangesAsync();

        TempData["Success"] = "Movimiento actualizado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var transaction = await FindOwnTransactionAsync(id);

        if (transaction is null)
        {
            return NotFound();
        }

        _db.Transactions.Remove(transaction);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Movimiento eliminado.";
        return RedirectToAction(nameof(Index));
    }

    // Busca un movimiento solo si pertenece al usuario actual.
    private Task<Transaction?> FindOwnTransactionAsync(int id)
    {
        return _db.Transactions
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == UserId);
    }

    // La categoría debe existir, estar activa, ser del mismo tipo
    // y ser general o del usuario (RN-04).
    private async Task ValidateCategoryAsync(TransactionFormViewModel model)
    {
        var isValid = await _db.Categories.AnyAsync(c =>
            c.Id == model.CategoryId
            && c.IsActive
            && c.Type == model.Type
            && (c.IsGlobal || c.UserId == UserId));

        if (!isValid)
        {
            ModelState.AddModelError(nameof(model.CategoryId),
                "Selecciona una categoría válida para este tipo de movimiento.");
        }
    }

    // Categorías generales y personales del usuario.
    private async Task<List<CategoryOption>> GetCategoryOptionsAsync(bool includeInactive = false)
    {
        return await _db.Categories
            .AsNoTracking()
            .Where(c => (c.IsGlobal || c.UserId == UserId)
                && (includeInactive || c.IsActive))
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
