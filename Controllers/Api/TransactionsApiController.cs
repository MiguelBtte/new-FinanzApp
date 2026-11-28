using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using FinanzApp.Data;
using FinanzApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanzApp.Controllers.Api;

// API REST de movimientos. Devuelve JSON en lugar de vistas.
// Usa la misma cookie de sesión que la página web, por eso las
// operaciones que modifican datos (POST, PUT, DELETE) exigen el
// token antifalsificación en el encabezado "RequestVerificationToken".
[ApiController]
[Route("api/transactions")]
[Authorize]
[AutoValidateAntiforgeryToken]
public class TransactionsApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public TransactionsApiController(ApplicationDbContext db)
    {
        _db = db;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // GET /api/transactions
    [HttpGet]
    public async Task<ActionResult<List<TransactionResponse>>> GetAll()
    {
        var result = await _db.Transactions
            .AsNoTracking()
            .Where(t => t.UserId == UserId)
            .OrderByDescending(t => t.Date)
            .Select(t => new TransactionResponse(
                t.Id, t.Type, t.Amount, t.Date, t.Description, t.Category!.Name))
            .ToListAsync();

        return Ok(result);
    }

    // GET /api/transactions/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TransactionResponse>> GetById(int id)
    {
        var result = await _db.Transactions
            .AsNoTracking()
            .Where(t => t.Id == id && t.UserId == UserId)
            .Select(t => new TransactionResponse(
                t.Id, t.Type, t.Amount, t.Date, t.Description, t.Category!.Name))
            .FirstOrDefaultAsync();

        return result is null ? NotFound() : Ok(result);
    }

    // POST /api/transactions
    [HttpPost]
    public async Task<IActionResult> Create(TransactionRequest request)
    {
        if (!await CategoryIsValidAsync(request))
        {
            return BadRequest(new { message = "Categoría no válida para este usuario y tipo." });
        }

        var transaction = new Transaction
        {
            UserId = UserId,
            CategoryId = request.CategoryId,
            Type = request.Type,
            Amount = request.Amount,
            Date = request.Date.Date,
            Description = request.Description?.Trim() ?? string.Empty
        };

        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, new { transaction.Id });
    }

    // PUT /api/transactions/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TransactionRequest request)
    {
        // Solo se encuentra si pertenece al usuario (RF-20).
        var transaction = await _db.Transactions
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == UserId);

        if (transaction is null)
        {
            return NotFound();
        }

        if (!await CategoryIsValidAsync(request))
        {
            return BadRequest(new { message = "Categoría no válida para este usuario y tipo." });
        }

        transaction.CategoryId = request.CategoryId;
        transaction.Type = request.Type;
        transaction.Amount = request.Amount;
        transaction.Date = request.Date.Date;
        transaction.Description = request.Description?.Trim() ?? string.Empty;

        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE /api/transactions/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var transaction = await _db.Transactions
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == UserId);

        if (transaction is null)
        {
            return NotFound();
        }

        _db.Transactions.Remove(transaction);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // La categoría debe estar activa, ser del mismo tipo y ser
    // general o del propio usuario.
    private Task<bool> CategoryIsValidAsync(TransactionRequest request)
    {
        return _db.Categories.AnyAsync(c =>
            c.Id == request.CategoryId
            && c.IsActive
            && c.Type == request.Type
            && (c.IsGlobal || c.UserId == UserId));
    }

    public record TransactionResponse(
        int Id,
        string Type,
        decimal Amount,
        DateTime Date,
        string Description,
        string Category);

    public record TransactionRequest(
        [Required(ErrorMessage = "El tipo es obligatorio.")]
        [RegularExpression("^(Income|Expense)$", ErrorMessage = "El tipo debe ser Income o Expense.")]
        string Type,

        [Range(typeof(decimal), "0.01", "9999999999999999", ErrorMessage = "El valor debe ser mayor a cero.")]
        decimal Amount,

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona una categoría.")]
        int CategoryId,

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        DateTime Date,

        [StringLength(250, ErrorMessage = "La descripción admite máximo 250 caracteres.")]
        string? Description);
}
