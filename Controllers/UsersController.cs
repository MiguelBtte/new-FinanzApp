using System.Security.Claims;
using FinanzApp.Data;
using FinanzApp.Models;
using FinanzApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanzApp.Controllers;

// Gestión de usuarios. Solo para administradores (RF-16 a RF-19, RN-12).
[Authorize(Roles = DbInitializer.AdminRole)]
public class UsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UsersController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users
            .AsNoTracking()
            .OrderBy(u => u.FullName)
            .ToListAsync();

        var admins = await _userManager.GetUsersInRoleAsync(DbInitializer.AdminRole);
        var adminIds = admins.Select(a => a.Id).ToHashSet();

        var model = users.Select(u => new UserListItemViewModel
        {
            Id = u.Id,
            FullName = u.FullName,
            Email = u.Email ?? string.Empty,
            Role = adminIds.Contains(u.Id) ? "Admin" : "User",
            IsActive = u.IsActive,
            CreatedAt = u.CreatedAt
        }).ToList();

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new UserFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "La contraseña es obligatoria.");
        }

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName.Trim(),
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password!);

        if (!result.Succeeded)
        {
            AddErrors(result);
            return View("Form", model);
        }

        await _userManager.AddToRoleAsync(user, model.Role);

        TempData["Success"] = "Usuario creado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user is null)
        {
            return NotFound();
        }

        var isAdmin = await _userManager.IsInRoleAsync(user, DbInitializer.AdminRole);

        var model = new UserFormViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Role = isAdmin ? "Admin" : "User"
        };

        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, UserFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var user = await _userManager.FindByIdAsync(id);

        if (user is null)
        {
            return NotFound();
        }

        // Un administrador no puede quitarse su propio rol.
        if (IsCurrentUser(user) && model.Role != "Admin")
        {
            ModelState.AddModelError(nameof(model.Role), "No puedes quitarte el rol de administrador.");
        }

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        user.FullName = model.FullName.Trim();
        user.Email = model.Email;
        user.UserName = model.Email;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            AddErrors(result);
            return View("Form", model);
        }

        // Actualiza el rol: se quitan los anteriores y se asigna el nuevo.
        var currentRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        await _userManager.AddToRoleAsync(user, model.Role);

        TempData["Success"] = "Usuario actualizado.";
        return RedirectToAction(nameof(Index));
    }

    // Activa o desactiva una cuenta (RF-19, RN-10).
    // Los datos no se borran para conservar el historial (RN-11).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user is null)
        {
            return NotFound();
        }

        if (IsCurrentUser(user))
        {
            TempData["Error"] = "No puedes desactivar tu propia cuenta.";
            return RedirectToAction(nameof(Index));
        }

        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);

        // Cambiar el "sello de seguridad" cierra las sesiones abiertas
        // del usuario en menos de un minuto (ver Program.cs).
        await _userManager.UpdateSecurityStampAsync(user);

        TempData["Success"] = user.IsActive
            ? $"{user.FullName} fue activado."
            : $"{user.FullName} fue desactivado.";

        return RedirectToAction(nameof(Index));
    }

    private bool IsCurrentUser(ApplicationUser user)
    {
        return user.Id == User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    private void AddErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }
}
