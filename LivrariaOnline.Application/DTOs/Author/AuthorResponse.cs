namespace LivrariaOnline.Application.DTOs.Author;

public class AuthorResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public DateTime CreatedAt { get; set; }
}
