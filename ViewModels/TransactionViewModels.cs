using System.ComponentModel.DataAnnotations;
using FinanzApp.Models;

namespace FinanzApp.ViewModels;

// Opción para los selectores de categoría.
// Guarda el tipo para poder filtrar con JavaScript.
public class CategoryOption
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;
}

// Formulario para crear o editar un movimiento (RF-04, RF-05, RF-08).
public class TransactionFormViewModel
{
    // Nulo al crear, con valor al editar.
    public int? Id { get; set; }

    [Required(ErrorMessage = "Selecciona el tipo.")]
    [RegularExpression("^(Income|Expense)$", ErrorMessage = "Tipo no válido.")]
    [Display(Name = "Tipo de movimiento")]
    public string Type { get; set; } = "Expense";

    // RN-03: el valor debe ser mayor a cero.
    [Range(typeof(decimal), "0.01", "9999999999999999",
        ErrorMessage = "El valor debe ser mayor a cero.")]
    [Display(Name = "Valor (COP)")]
    public decimal Amount { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una categoría.")]
    [Display(Name = "Categoría")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha")]
    public DateTime Date { get; set; } = DateTime.Today;

    [StringLength(250)]
    [Display(Name = "Descripción")]
    public string? Description { get; set; }

    public List<CategoryOption> Categories { get; set; } = [];
}

// Listado de movimientos con filtros (RF-06, RF-07).
public class TransactionIndexViewModel
{
    // Filtros (llegan por la URL).
    [DataType(DataType.Date)]
    public DateTime? From { get; set; }

    [DataType(DataType.Date)]
    public DateTime? To { get; set; }

    public string? Type { get; set; }

    public int? CategoryId { get; set; }

    // Resultados.
    public List<Transaction> Transactions { get; set; } = [];

    public List<CategoryOption> Categories { get; set; } = [];

    public decimal TotalIncome { get; set; }

    public decimal TotalExpenses { get; set; }

    public decimal Balance => TotalIncome - TotalExpenses;
}
