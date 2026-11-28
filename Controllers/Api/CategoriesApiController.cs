using System.Security.Claims;
using FinanzApp.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanzApp.Controllers.Api;

// API de categorías: devuelve las que el usuario puede usar
// (generales + personales, solo activas).
[ApiController]
[Route("api/categories")]
[Authorize]
public class CategoriesApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public CategoriesApiController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET /api/categories?type=Expense
    [HttpGet]
    public async Task<ActionResult<List<CategoryResponse>>> GetAll(string? type)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        if (type is not null && type is not ("Income" or "Expense"))
        {
            return BadRequest(new { message = "El tipo debe ser Income o Expense." });
        }

        var query = _db.Categories
            .AsNoTracking()
            .Where(c => c.IsActive && (c.IsGlobal || c.UserId == userId));

        if (type is not null)
        {
            query = query.Where(c => c.Type == type);
        }

        var result = await query
            .OrderBy(c => c.Name)
            .Select(c => new CategoryResponse(c.Id, c.Name, c.Type))
            .ToListAsync();

        return Ok(result);
    }

    public record CategoryResponse(int Id, string Name, string Type);
}
