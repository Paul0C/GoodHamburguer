using GoodHamburguer.Domain.Common.Abstractions.Repository;
using GoodHamburguer.InfraStructure.Common.Data;
using GoodHamburguer.InfraStructure.Items.Repositories;
using GoodHamburguer.InfraStructure.Orders.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GoodHamburguer.InfraStructure.DependencyInjection;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<GoodHamburguerDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IItemRepository, ItemRepository>();

        return services;
    }
}