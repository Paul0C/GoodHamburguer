using GoodHamburguer.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace GoodHamburguer.InfraStructure.Common.Data;

public class GoodHamburguerDbContext(DbContextOptions<GoodHamburguerDbContext> options) : DbContext(options)
{
    
    public DbSet<Order> Orders { get; set; }
    public DbSet<Item> Items { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GoodHamburguerDbContext).Assembly);
    }
}