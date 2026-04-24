using GoodHamburguer.Domain.Orders.Exceptions;

namespace GoodHamburguer.Domain.Orders;

public class Order
{
    public Guid Id { get;}
    public decimal SubTotal { get; private set;}
    public decimal Total { get; private set;}
    public decimal Discount { get; private set;}
    private List<OrderItem> _items = [];
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

    private const decimal DiscountHamburguerSideDrink = 0.20m;
    private const decimal DiscountHamburguerSide = 0.10m;
    private const decimal DiscountHamburguerDrink = 0.15m;


    private Order()
    {
        
    }

    private Order(List<Item> items)
    {
        Id = Guid.NewGuid();
        AddItems(items);
    }

    public static Order Create(List<Item> items)
    {
        if(items.Count == 0)
            throw new ItemsNotFoundToOrderException();
        
        return new Order(items);
    }

    public void Update(List<Item> items)
    {
        if (items.Count == 0)
            throw new ItemsNotFoundToOrderException();
        
        _items.Clear();
        AddItems(items);
    }
    
	private void AddItems(List<Item> items)
    {
        if (items.GroupBy(i => i.Category).Any(g => g.Count() > 1))
            throw new LimitOneItemPerCategoryException();
        
        foreach (var item in items)
        {
            _items.Add(new OrderItem
            {
                Id = Guid.NewGuid(),
                ItemId =  item.Id,
                Price = item.Price,
                Category = item.Category
            });
        }
        CalculateTotal(items);
    }

    private void CalculateTotal(List<Item> items)
    {
        SubTotal = _items.Sum(i => i.Price);
        Total = SubTotal;
        
        CalculateDiscount(items);
    }

    private void UpdateItems(List<Item> items)
    {
        if (items.GroupBy(i => i.Category).Any(g => g.Count() > 1))
            throw new LimitOneItemPerCategoryException();
        
        var itemIdsNovos = items.Select(i => i.Id).ToList();
        _items.RemoveAll(oi => !itemIdsNovos.Contains(oi.ItemId));
        
        foreach (var item in items)
        {
            if (!_items.Exists(i => i.ItemId == item.Id) && _items.Exists(i => i.Category == item.Category))
            {
                var orderItem = _items.FirstOrDefault(i => i.Item.Category == item.Category);
                orderItem.ItemId = item.Id;
                orderItem.Price = item.Price;
            }
            else if (!_items.Exists(i => i.ItemId == item.Id) && !_items.Exists(i => i.Category == item.Category))
            {
                _items.Add(new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ItemId =  item.Id,
                    Price = item.Price,
                    Category = item.Category
                });
            }
            
        }
        
        CalculateTotal(items);
    }

    private void CalculateDiscount(List<Item> items)
    {
        if (items.Any(i => i.Category == Enums.Category.Hamburguer) && items.Any(i => i.Category == Enums.Category.Side) && items.Any(i => i.Category == Enums.Category.Drink))
            Discount = DiscountHamburguerSideDrink;
        else if (items.Any(i => i.Category == Enums.Category.Hamburguer) && items.Any(i => i.Category == Enums.Category.Side))
            Discount = DiscountHamburguerSide;
        else if (items.Any(i => i.Category == Enums.Category.Hamburguer) && items.Any(i => i.Category == Enums.Category.Drink))
            Discount = DiscountHamburguerDrink;

        if (Discount != 0) Total = SubTotal - (SubTotal * Discount);
    }
}