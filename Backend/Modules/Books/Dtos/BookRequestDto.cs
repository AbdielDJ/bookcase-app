using System.ComponentModel.DataAnnotations;

namespace BackEnd.Modules.Books.Dtos;

public class BookRequestDto
{
    [Required(ErrorMessage = "El título es obligatorio")]
    [StringLength(150, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un autor")]
    public int AuthorId { get; set; }

    [StringLength(100)]
    public string? Genre { get; set; }

    [StringLength(3000)]
    public string? Synopsis { get; set; }

    [Range(1, 2100)]
    public int? PublicationYear { get; set; }

    [Range(1, int.MaxValue)]
    public int? PageCount { get; set; }

    [Url]
    [StringLength(2048)]
    public string? CoverUrl { get; set; }
}