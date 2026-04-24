using System.Text.Json.Serialization;

namespace GoodHamburguer.Models;

public class OrderItem
{
    public Guid OrderItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

public class OrderSummary
{
    public Guid Id { get; set; }
    public decimal SubTotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
}

public class OrderDetails
{
    public Guid Id { get; set; }

    [JsonPropertyName("itens")]
    public List<OrderItem> Items { get; set; } = new();

    [JsonPropertyName("subtotal")]
    public decimal SubTotal { get; set; }

    public decimal Discount { get; set; }
    public decimal Total { get; set; }
}

public class CreateOrderRequest
{
    public List<Guid> IdsItems { get; set; } = new();
}

public class UpdateOrderRequest
{
    public List<Guid> IdsItems { get; set; } = new();
    public Guid OrderId { get; set; }
}
