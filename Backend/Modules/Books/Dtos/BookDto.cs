namespace BackEnd.Modules.Books.Dtos;

public class BookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;

    public string? Genre { get; set; }
    public string? Synopsis { get; set; }
    public int? PublicationYear { get; set; }
    public int? PageCount { get; set; }
    public string? CoverUrl { get; set; }

    public int AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
}