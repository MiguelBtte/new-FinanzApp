using FinanzApp.ViewModels;

namespace FinanzApp.Services;

public interface IDashboardService
{
    // Resumen para la pantalla principal.
    Task<DashboardViewModel> GetForUserAsync(string userId);

    // Reporte de ingresos y gastos entre dos fechas.
    Task<ReportViewModel> GetReportAsync(string userId, DateTime from, DateTime to);
}
