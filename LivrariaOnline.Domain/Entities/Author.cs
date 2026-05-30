namespace LivrariaOnline.Domain.Entities;

public class Author
{
    private Author()
    {
    }

    public Author(string name, string? biography)
    {
        Name = name;
        Biography = biography;
        CreatedAt = DateTime.UtcNow;

        Validate();
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Biography { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            throw new ArgumentException("O nome do autor e obrigatorio.");
        }
    }
}
