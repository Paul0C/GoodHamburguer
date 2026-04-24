using GoodHamburguer.Domain.Orders;
using GoodHamburguer.Domain.Orders.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GoodHamburguer.InfraStructure.Common.Data.Mapping;

public class Itemapping : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.ToTable("Items");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(i => i.Price)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(i => i.Category)
            .IsRequired()
            .HasConversion<int>();

        builder.HasData(
            new Item { Id = new Guid("258ad9af-c22f-4ddf-88aa-ef20aab3477e"), Name = "X Burger",     Price = 5.00m, Category = Category.Hamburguer },
            new Item { Id = new Guid("27c11308-def9-46ec-83d5-d0d41849c109"), Name = "X Egg",        Price = 4.50m, Category = Category.Hamburguer },
            new Item { Id = new Guid("8ed1d424-1c65-4277-b0f0-2bae2c18af85"), Name = "X Bacon",      Price = 7.00m, Category = Category.Hamburguer },
            new Item { Id = new Guid("607e756c-8713-4de4-ad11-2ea9d715d66f"), Name = "Batata frita", Price = 2.00m, Category = Category.Side },
            new Item { Id = new Guid("d835aa89-d370-4bdc-bc20-de1db6a42999"), Name = "Refrigerante", Price = 2.50m, Category = Category.Drink }
        );
    }
}