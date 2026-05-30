namespace LivrariaOnline.Domain.Entities;

public class Book
{
    private Book()
    {
    }

    public Book(
        string title,
        string isbn,
        string? description,
        decimal price,
        int stockQuantity,
        int authorId,
        int categoryId)
    {
        Title = title;
        Isbn = isbn;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
        AuthorId = authorId;
        CategoryId = categoryId;
        CreatedAt = DateTime.UtcNow;

        Validate();
    }

    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Isbn { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public int AuthorId { get; private set; }
    public int CategoryId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public void Update(
        string title,
        string isbn,
        string? description,
        decimal price,
        int stockQuantity,
        int authorId,
        int categoryId)
    {
        Title = title;
        Isbn = isbn;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
        AuthorId = authorId;
        CategoryId = categoryId;
        UpdatedAt = DateTime.UtcNow;

        Validate();
    }

    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("A quantidade precisa ser maior que zero.");
        }

        if (StockQuantity < quantity)
        {
            throw new InvalidOperationException("Estoque insuficiente para o livro informado.");
        }

        StockQuantity -= quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            throw new ArgumentException("O titulo do livro e obrigatorio.");
        }

        if (string.IsNullOrWhiteSpace(Isbn))
        {
            throw new ArgumentException("O ISBN do livro e obrigatorio.");
        }

        if (Price <= 0)
        {
            throw new ArgumentException("O preco do livro precisa ser maior que zero.");
        }

        if (StockQuantity < 0)
        {
            throw new ArgumentException("O estoque nao pode ser negativo.");
        }

        if (AuthorId <= 0)
        {
            throw new ArgumentException("O autor do livro e obrigatorio.");
        }

        if (CategoryId <= 0)
        {
            throw new ArgumentException("A categoria do livro e obrigatoria.");
        }
    }
}
