using System.ComponentModel.DataAnnotations;

namespace FinanzApp.ViewModels;

// Fila del listado de usuarios del administrador (RF-16).
public class UserListItemViewModel
{
    public string Id { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}

// Formulario del administrador para crear o editar usuarios (RF-17, RF-18).
public class UserFormViewModel
{
    // Nulo al crear, con valor al editar.
    public string? Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100)]
    [Display(Name = "Nombre completo")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Escribe un correo válido.")]
    [Display(Name = "Correo electrónico")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(User|Admin)$", ErrorMessage = "Rol no válido.")]
    [Display(Name = "Rol")]
    public string Role { get; set; } = "User";

    // Solo se pide al crear el usuario.
    [MinLength(8, ErrorMessage = "Mínimo 8 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string? Password { get; set; }
}
