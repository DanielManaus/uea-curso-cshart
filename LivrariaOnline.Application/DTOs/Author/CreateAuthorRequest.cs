namespace LivrariaOnline.Application.DTOs.Author;

public class CreateAuthorRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Biography { get; set; }
}
