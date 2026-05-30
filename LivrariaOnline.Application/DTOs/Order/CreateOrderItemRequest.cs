namespace LivrariaOnline.Application.DTOs.Order;

public class CreateOrderItemRequest
{
    public int BookId { get; set; }
    public int Quantity { get; set; }
}
