namespace FinanzApp.Models;

// Límite de gasto que el usuario define para una categoría
// durante un periodo (RF-12, RN-06).
public class Budget
{
    public int Id { get; set; }

    // Usuario propietario del presupuesto.
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    // Categoría de gasto a la que aplica.
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    // Valor máximo que se quiere gastar (debe ser > 0, RN-07).
    public decimal LimitAmount { get; set; }

    // Periodo del presupuesto (ambas fechas incluidas).
    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }
}
