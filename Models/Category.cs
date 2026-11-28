
namespace FinanzApp.Models;

public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // Income o Expense
    public string Type { get; set; } = string.Empty;

    // True: compartida. False: personal.
    public bool IsGlobal { get; set; } = false;

    // Nulo para categorías globales.
    public string? UserId { get; set; }

    public ApplicationUser? User { get; set; }

    public bool IsActive { get; set; } = true;

    // Relación con los movimientos.
    public ICollection<Transaction> Transactions { get; set; }
        = new List<Transaction>();
}

