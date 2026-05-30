namespace LivrariaOnline.Domain.Entities;

public class Category
{
    private Category()
    {
    }

    public Category(string name, string? description)
    {
        Name = name;
        Description = description;
        CreatedAt = DateTime.UtcNow;

        Validate();
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            throw new ArgumentException("O nome da categoria e obrigatorio.");
        }
    }
}
