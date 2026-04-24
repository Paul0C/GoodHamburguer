using GoodHamburguer.Models;

namespace GoodHamburguer.Services;

public class OrderService
{
    private readonly ApiClient _api;
    public OrderService(ApiClient api) => _api = api;

    public Task<ApiResult<List<OrderSummary>>> GetAllAsync() =>
        _api.GetAsync<List<OrderSummary>>("/Order");

    public Task<ApiResult<OrderDetails>> GetByIdAsync(Guid id) =>
        _api.GetAsync<OrderDetails>($"/Order/{id}");

    public Task<ApiResult<OrderDetails>> CreateAsync(List<Guid> itemIds) =>
        _api.PostAsync<OrderDetails>("/Order", new CreateOrderRequest { IdsItems = itemIds });

    public Task<ApiResult<OrderDetails>> UpdateAsync(Guid orderId, List<Guid> itemIds) =>
        _api.PutAsync<OrderDetails>($"/Order",
            new UpdateOrderRequest { IdsItems = itemIds, OrderId = orderId });

    public Task<ApiResult<object>> DeleteAsync(Guid id) =>
        _api.DeleteAsync($"/Order/{id}");
}
