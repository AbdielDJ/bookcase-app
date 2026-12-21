namespace BackEnd.Modules.Authors.Dtos;

public class AuthorDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public string? Biography { get; set; }
    public string? Nationality { get; set; }
    public string? PhotoUrl { get; set; }
}