using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
 public class ShoppingCartConfig : IEntityTypeConfiguration<ShoppingCart>
 {
  public void Configure(EntityTypeBuilder<ShoppingCart> builder)
        {
              builder.HasKey(e => e.Id).HasName("PK__Shopping__3214EC07E4D47BEF");

            builder.HasIndex(e => e.UserId, "UQ__Shopping__1788CC4D145D150C").IsUnique();

            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            builder.Property(e => e.UpdatedAt).HasColumnType("datetime");

            builder.HasOne(d => d.User).WithOne(p => p.ShoppingCart)
                .HasForeignKey<ShoppingCart>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ShoppingC__UserI__38996AB5");
        }
 }
}