using System.ComponentModel.DataAnnotations;

namespace FinanzApp.ViewModels;

// Formulario para crear un presupuesto (RF-12).
public class BudgetFormViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una categoría.")]
    [Display(Name = "Categoría de gasto")]
    public int CategoryId { get; set; }

    // RN-07: el límite debe ser mayor a cero.
    [Range(typeof(decimal), "0.01", "9999999999999999",
        ErrorMessage = "El límite debe ser mayor a cero.")]
    [Display(Name = "Límite (COP)")]
    public decimal LimitAmount { get; set; }

    [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Desde")]
    public DateTime StartDate { get; set; } =
        new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

    [Required(ErrorMessage = "La fecha final es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Hasta")]
    public DateTime EndDate { get; set; } =
        new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
            .AddMonths(1).AddDays(-1);

    public List<CategoryOption> Categories { get; set; } = [];
}

// Estado de un presupuesto: cuánto se ha gastado frente al límite (RF-13).
public class BudgetStatusViewModel
{
    public int Id { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public decimal LimitAmount { get; set; }

    public decimal Spent { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public decimal Remaining => LimitAmount - Spent;

    // Porcentaje usado (puede pasar de 100).
    public int Percentage => LimitAmount == 0
        ? 0
        : (int)Math.Round(Spent * 100 / LimitAmount);

    // RN-08: alerta cuando se sobrepasa el presupuesto.
    public bool IsExceeded => Spent > LimitAmount;

    // Aviso preventivo al llegar al 80 %.
    public bool IsNearLimit => !IsExceeded && Percentage >= 80;

    public bool IsActiveToday =>
        StartDate <= DateTime.Today && EndDate >= DateTime.Today;
}
