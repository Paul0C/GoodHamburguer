using GoodHamburguer.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GoodHamburguer.InfraStructure.Common.Data.Mapping;

public class OrderMapping : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(x => x.Id);
        builder.Property(p => p.SubTotal)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(p => p.Discount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(p => p.Total)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
        
        builder.OwnsMany(o => o.Items, orderItem =>
        {
            orderItem.WithOwner().HasForeignKey(oi => oi.OrderId);
            orderItem.HasKey(oi => oi.Id);
            orderItem.HasOne(oi => oi.Item).WithMany().HasForeignKey(oi => oi.ItemId);
            orderItem.Property(oi => oi.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();
            
            orderItem.Property(oi => oi.Category)
                .IsRequired()
                .HasConversion<int>();
            
        });
    }
}