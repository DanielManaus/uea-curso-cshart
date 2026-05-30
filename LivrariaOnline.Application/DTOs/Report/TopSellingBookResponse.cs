namespace LivrariaOnline.Application.DTOs.Report;

public class TopSellingBookResponse
{
    public int BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal Revenue { get; set; }
}
