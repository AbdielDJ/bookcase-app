using System.ComponentModel.DataAnnotations;

namespace BackEnd.Modules.Authors.Dtos;

public class AuthorRequestDto
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres")]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000,
        ErrorMessage = "La biografía no puede superar los 2000 caracteres")]
    public string? Biography { get; set; }

    [StringLength(100,
        ErrorMessage = "La nacionalidad no puede superar los 100 caracteres")]
    public string? Nationality { get; set; }

    [Url(ErrorMessage = "La URL de la fotografía no es válida")]
    [StringLength(2048)]
    public string? PhotoUrl { get; set; }
}