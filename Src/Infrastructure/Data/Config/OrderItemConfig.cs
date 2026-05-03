using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Config
{
 public class OrderItemConfig : IEntityTypeConfiguration<OrderItem>
 {
  public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<OrderItem> builder)
        {
             builder.HasKey(e => e.Id).HasName("PK__OrderIte__3214EC07A973823F");

            builder.HasIndex(e => e.OrderId, "IX_OrderItems_OrderId");

            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            builder.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");

            builder.HasOne(d => d.Order).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK__OrderItem__Order__4BAC3F29");

            builder.HasOne(d => d.Product).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OrderItem__Produ__4CA06362");
        }
 }
}