using FinanzApp.ViewModels;

namespace FinanzApp.Services;

public interface IBudgetService
{
    // Presupuestos del usuario con lo gastado en cada uno.
    Task<List<BudgetStatusViewModel>> GetStatusForUserAsync(
        string userId,
        bool onlyActive = false);
}
