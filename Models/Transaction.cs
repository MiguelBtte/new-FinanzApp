namespace FinanzApp.Models;

public class Transaction
{
    public int Id { get; set; }

    // Usuario propietario del movimiento.
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    // Categoría asociada al movimiento.
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    // Income o Expense.
    public string Type { get; set; } = string.Empty;

    // Valor del movimiento.
    public decimal Amount { get; set; }

    public DateTime Date { get; set; } = DateTime.UtcNow;

    public string Description { get; set; } = string.Empty;
}
