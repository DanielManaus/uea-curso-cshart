namespace LivrariaOnline.Application.DTOs.Order;

public class CreateOrderRequest
{
    public List<CreateOrderItemRequest> Items { get; set; } = [];
}
