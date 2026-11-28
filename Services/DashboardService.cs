using System.Globalization;
using FinanzApp.Data;
using FinanzApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FinanzApp.Services;

// Cálculos del dashboard y los reportes (RF-10, RF-14, RF-15).
// Separa la lógica de negocio de los controladores (RNF-08).
public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _db;
    private readonly IBudgetService _budgets;

    public DashboardService(ApplicationDbContext db, IBudgetService budgets)
    {
        _db = db;
        _budgets = budgets;
    }

    public async Task<DashboardViewModel> GetForUserAsync(string userId)
    {
        // Solo movimientos del usuario (RN-02).
        var query = _db.Transactions
            .AsNoTracking()
            .Where(t => t.UserId == userId);

        // RN-05: saldo = ingresos - gastos.
        var income = await query
            .Where(t => t.Type == "Income")
            .SumAsync(t => (decimal?)t.Amount) ?? 0m;

        var expenses = await query
            .Where(t => t.Type == "Expense")
            .SumAsync(t => (decimal?)t.Amount) ?? 0m;

        var recent = await query
            .Include(t => t.Category)
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .Take(5)
            .ToListAsync();

        // Gastos del mes actual por categoría.
        var monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var byCategory = await GetTotalsByCategoryAsync(
            userId, monthStart, monthStart.AddMonths(1).AddDays(-1));

        var user = await _db.Users.FindAsync(userId);

        return new DashboardViewModel
        {
            FullName = user?.FullName ?? string.Empty,
            Balance = income - expenses,
            TotalIncome = income,
            TotalExpenses = expenses,
            TransactionCount = await query.CountAsync(),
            RecentTransactions = recent,
            ExpensesByCategory = byCategory.Where(c => c.Type == "Expense").ToList(),
            ActiveBudgets = await _budgets.GetStatusForUserAsync(userId, onlyActive: true)
        };
    }

    public async Task<ReportViewModel> GetReportAsync(
        string userId,
        DateTime from,
        DateTime to)
    {
        var periodQuery = _db.Transactions
            .AsNoTracking()
            .Where(t => t.UserId == userId
                && t.Date >= from
                && t.Date < to.AddDays(1));

        // Totales por mes: se agrupa por año y mes.
        var monthly = await periodQuery
            .GroupBy(t => new { t.Date.Year, t.Date.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Income = g.Where(t => t.Type == "Income").Sum(t => t.Amount),
                Expenses = g.Where(t => t.Type == "Expense").Sum(t => t.Amount)
            })
            .OrderBy(m => m.Year)
            .ThenBy(m => m.Month)
            .ToListAsync();

        var culture = new CultureInfo("es-CO");

        var byMonth = monthly
            .Select(m => new MonthTotal
            {
                Label = new DateTime(m.Year, m.Month, 1).ToString("MMM yyyy", culture),
                Income = m.Income,
                Expenses = m.Expenses
            })
            .ToList();

        var byCategory = await GetTotalsByCategoryAsync(userId, from, to);

        return new ReportViewModel
        {
            From = from,
            To = to,
            TotalIncome = byMonth.Sum(m => m.Income),
            TotalExpenses = byMonth.Sum(m => m.Expenses),
            ByCategory = byCategory,
            ByMonth = byMonth
        };
    }

    // Suma de movimientos por categoría entre dos fechas (incluidas).
    private async Task<List<CategoryTotal>> GetTotalsByCategoryAsync(
        string userId,
        DateTime from,
        DateTime to)
    {
        return await _db.Transactions
            .AsNoTracking()
            .Where(t => t.UserId == userId
                && t.Date >= from
                && t.Date < to.AddDays(1))
            .GroupBy(t => new { t.Category!.Name, t.Type })
            .Select(g => new CategoryTotal
            {
                CategoryName = g.Key.Name,
                Type = g.Key.Type,
                Total = g.Sum(t => t.Amount)
            })
            .OrderByDescending(c => c.Total)
            .ToListAsync();
    }
}
