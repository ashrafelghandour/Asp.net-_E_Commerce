using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
 public class CartItemConfig : IEntityTypeConfiguration<CartItem>
 {
  public void Configure(EntityTypeBuilder<CartItem> builder)
  {
        
            builder.HasKey(e => e.Id).HasName("PK__CartItem__3214EC07B28F3A27");

            builder.HasIndex(e => e.CartId, "IX_CartItems_CartId");

            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            builder.Property(e => e.Quantity).HasDefaultValue(1);

            builder.HasOne(d => d.Cart).WithMany(p => p.CartItems)
                .HasForeignKey(d => d.CartId)
                .HasConstraintName("FK__CartItems__CartI__3D5E1FD2");

            builder.HasOne(d => d.Product).WithMany(p => p.CartItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CartItems__Produ__3E52440B");
    
  }
  
 }
}