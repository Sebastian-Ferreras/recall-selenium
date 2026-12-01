using System.ComponentModel.DataAnnotations;

namespace Recall.Application.DTOs;

public record RegisterRequest(
    [Required(ErrorMessage = "El usuario es obligatorio")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "El usuario debe tener entre 3 y 50 caracteres")]
    string UserName,
    [Required(ErrorMessage = "La contrasena es obligatoria")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "La contrasena debe tener entre 8 y 100 caracteres")]
    string Password);

public record LoginRequest(
    [Required(ErrorMessage = "El usuario es obligatorio")]
    [MaxLength(50, ErrorMessage = "El usuario no puede superar los 50 caracteres")]
    string UserName,
    [Required(ErrorMessage = "La contrasena es obligatoria")]
    [MaxLength(100, ErrorMessage = "La contrasena no puede superar los 100 caracteres")]
    string Password);

public record AuthResponse(string Token, string UserName, DateTime ExpiresAt);
