namespace LivrariaOnline.Application.DTOs.Book;

public class UpdateBookRequest
{
    public string Title { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public int AuthorId { get; set; }
    public int CategoryId { get; set; }
}
