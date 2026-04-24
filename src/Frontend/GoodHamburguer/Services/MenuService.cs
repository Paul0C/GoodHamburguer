using GoodHamburguer.Models;

namespace GoodHamburguer.Services;

public class MenuService
{
    private readonly ApiClient _api;
    public MenuService(ApiClient api) => _api = api;

    public Task<ApiResult<List<MenuItem>>> GetMenuAsync() =>
        _api.GetAsync<List<MenuItem>>("/Menu");
}
