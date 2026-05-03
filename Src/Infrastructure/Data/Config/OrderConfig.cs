using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
 public class OrderConfig : IEntityTypeConfiguration<Order>
 {
  public void Configure(EntityTypeBuilder<Order> builder)
        {
             builder.HasKey(e => e.Id).HasName("PK__Orders__3214EC0737729152");

            builder.HasIndex(e => e.OrderDate, "IX_Orders_OrderDate");

            builder.HasIndex(e => e.UserId, "IX_Orders_UserId");

            builder.HasIndex(e => e.OrderNumber, "UQ__Orders__CAC5E7433219DA42").IsUnique();

            builder.Property(e => e.BillingAddress).HasMaxLength(500);
            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.OrderDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            builder.Property(e => e.OrderNumber).HasMaxLength(50);
            builder.Property(e => e.PaymentMethod).HasMaxLength(50);
            builder.Property(e => e.PaymentTransactionId).HasMaxLength(100);
            builder.Property(e => e.ShippingAddress).HasMaxLength(500);
            builder.Property(e => e.ShippingCost).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");
            builder.Property(e => e.SubTotal).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.Tax).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");

            builder.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Orders__UserId__47DBAE45");
        }
 }
}