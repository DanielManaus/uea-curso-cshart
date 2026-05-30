namespace LivrariaOnline.Domain.Entities;

public class OrderItem
{
    private OrderItem()
    {
    }

    public OrderItem(int bookId, string bookTitle, int quantity, decimal unitPrice)
    {
        BookId = bookId;
        BookTitle = bookTitle;
        Quantity = quantity;
        UnitPrice = unitPrice;

        Validate();
    }

    public int Id { get; private set; }
    public int OrderId { get; private set; }
    public int BookId { get; private set; }
    public string BookTitle { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TotalPrice => Quantity * UnitPrice;

    public void Validate()
    {
        if (BookId <= 0)
        {
            throw new ArgumentException("O livro do item e obrigatorio.");
        }

        if (string.IsNullOrWhiteSpace(BookTitle))
        {
            throw new ArgumentException("O titulo do livro do item e obrigatorio.");
        }

        if (Quantity <= 0)
        {
            throw new ArgumentException("A quantidade do item precisa ser maior que zero.");
        }

        if (UnitPrice <= 0)
        {
            throw new ArgumentException("O preco unitario do item precisa ser maior que zero.");
        }
    }
}
