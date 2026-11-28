using FinanzApp.Models;

namespace FinanzApp.ViewModels;

public class DashboardViewModel
{
    public string FullName { get; set; } = string.Empty;

    public decimal Balance { get; set; }

    public decimal TotalIncome { get; set; }

    public decimal TotalExpenses { get; set; }

    public int TransactionCount { get; set; }

    // Últimos movimientos registrados.
    public List<Transaction> RecentTransactions { get; set; } = [];

    // Gastos del mes actual agrupados por categoría (para el gráfico).
    public List<CategoryTotal> ExpensesByCategory { get; set; } = [];

    // Presupuestos vigentes hoy.
    public List<BudgetStatusViewModel> ActiveBudgets { get; set; } = [];
}

// Total de dinero de una categoría.
public class CategoryTotal
{
    public string CategoryName { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public decimal Total { get; set; }
}

// Ingresos y gastos de un mes (para el gráfico de barras).
public class MonthTotal
{
    public string Label { get; set; } = string.Empty;

    public decimal Income { get; set; }

    public decimal Expenses { get; set; }
}

// Reporte por periodo (RF-15).
public class ReportViewModel
{
    public DateTime From { get; set; }

    public DateTime To { get; set; }

    public decimal TotalIncome { get; set; }

    public decimal TotalExpenses { get; set; }

    public decimal Balance => TotalIncome - TotalExpenses;

    public List<CategoryTotal> ByCategory { get; set; } = [];

    public List<MonthTotal> ByMonth { get; set; } = [];
}
