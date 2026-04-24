using GoodHamburguer.Domain.Orders.Enums;

namespace GoodHamburguer.Domain.Orders;

public class Item
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public Category Category { get; set; }
}