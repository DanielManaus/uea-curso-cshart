using LivrariaOnline.Domain.Enums;

namespace LivrariaOnline.Domain.Entities;

public class Order
{
    private Order()
    {
    }

    public Order(int userId)
    {
        UserId = userId;
        Status = OrderStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public int Id { get; private set; }
    public int UserId { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public List<OrderItem> Items { get; private set; } = [];

    public void AddItem(OrderItem item)
    {
        item.Validate();
        Items.Add(item);
        TotalAmount = Items.Sum(orderItem => orderItem.TotalPrice);
    }

    public void Validate()
    {
        if (UserId <= 0)
        {
            throw new ArgumentException("O usuario do pedido e obrigatorio.");
        }

        if (Items.Count == 0)
        {
            throw new ArgumentException("O pedido precisa ter pelo menos um item.");
        }
    }
}
