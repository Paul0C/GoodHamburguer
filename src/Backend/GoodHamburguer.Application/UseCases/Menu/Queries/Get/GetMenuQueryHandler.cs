using GoodHamburguer.Application.Common.Results;
using GoodHamburguer.Application.Common.UseCases.Abstractions;
using GoodHamburguer.Domain.Common.Abstractions.Repository;

namespace GoodHamburguer.Application.UseCases.Menu.Queries.Get;

public class GetMenuQueryHandler(IItemRepository itemRepository) : IQueryHandler<GetMenuQuery>
{
    public async Task<Result> Handle(GetMenuQuery request, CancellationToken cancellationToken)
    {
        var items = await itemRepository.GetAllAsync();
        var response = items.Select(GetMenuQueryResponse.FromEntity).ToList();

        return Result.Success(response);
    }
}
