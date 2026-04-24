using GoodHamburguer.Domain.Orders;
using GoodHamburguer.Domain.Orders.Enums;

namespace tests.Domain.Builders;

public class ItemBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _name = "Item";
    private decimal _price = 1m;
    private Category _category = Category.Hamburguer;

    public ItemBuilder WithName(string name) { _name = name; return this; }
    public ItemBuilder WithPrice(decimal price) { _price = price; return this; }
    public ItemBuilder WithCategory(Category category) { _category = category; return this; }

    public Item Build() => new()
    {
        Id = _id,
        Name = _name,
        Price = _price,
        Category = _category
    };

    public static Item XBurger() =>
        new ItemBuilder().WithName("X Burger").WithPrice(5.00m).WithCategory(Category.Hamburguer).Build();

    public static Item XEgg() =>
        new ItemBuilder().WithName("X Egg").WithPrice(4.50m).WithCategory(Category.Hamburguer).Build();

    public static Item XBacon() =>
        new ItemBuilder().WithName("X Bacon").WithPrice(7.00m).WithCategory(Category.Hamburguer).Build();

    public static Item Batata() =>
        new ItemBuilder().WithName("Batata frita").WithPrice(2.00m).WithCategory(Category.Side).Build();

    public static Item Refrigerante() =>
        new ItemBuilder().WithName("Refrigerante").WithPrice(2.50m).WithCategory(Category.Drink).Build();
}
