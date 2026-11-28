using FinanzApp.Data;
using FinanzApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FinanzApp.Services;

// Calcula cuánto se ha gastado en cada presupuesto (RF-13, RN-08).
public class BudgetService : IBudgetService
{
    private readonly ApplicationDbContext _db;

    public BudgetService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<BudgetStatusViewModel>> GetStatusForUserAsync(
        string userId,
        bool onlyActive = false)
    {
        var query = _db.Budgets
            .AsNoTracking()
            .Where(b => b.UserId == userId);

        if (onlyActive)
        {
            var today = DateTime.Today;
            query = query.Where(b => b.StartDate <= today && b.EndDate >= today);
        }

        // Para cada presupuesto se suman los gastos de esa categoría
        // dentro del periodo. EF Core lo traduce a una sola consulta SQL.
        return await query
            .OrderByDescending(b => b.StartDate)
            .Select(b => new BudgetStatusViewModel
            {
                Id = b.Id,
                CategoryName = b.Category!.Name,
                LimitAmount = b.LimitAmount,
                StartDate = b.StartDate,
                EndDate = b.EndDate,
                Spent = _db.Transactions
                    .Where(t => t.UserId == userId
                        && t.Type == "Expense"
                        && t.CategoryId == b.CategoryId
                        && t.Date >= b.StartDate
                        && t.Date < b.EndDate.AddDays(1))
                    .Sum(t => (decimal?)t.Amount) ?? 0m
            })
            .ToListAsync();
    }
}
