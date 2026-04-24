using GoodHamburguer.Domain.Orders.Enums;

namespace GoodHamburguer.Domain.Orders;

public class OrderItem
{
    public Guid Id { get; set; }
    public Guid ItemId { get; set; }
    public Guid OrderId { get; set; }
    public Item Item { get; set; }
    public decimal Price { get; set; }
    public Category Category { get; set; }
    public OrderItem()
    {}
}