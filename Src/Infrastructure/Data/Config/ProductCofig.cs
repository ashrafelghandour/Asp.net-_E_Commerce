using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
 public class ProductConfiguration : IEntityTypeConfiguration<Product>
 {
  public void Configure(EntityTypeBuilder<Product> builder)
        {
             builder.HasKey(e => e.Id).HasName("PK__Products__3214EC0767AC6F61");

            builder.HasIndex(e => e.CategoryId, "IX_Products_CategoryId");

            builder.HasIndex(e => e.Price, "IX_Products_Price");

            builder.HasIndex(e => e.Sku, "UQ__Products__CA1ECF0DC3816220").IsUnique();

            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            builder.Property(e => e.ImageUrl).HasMaxLength(500);
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.Name).HasMaxLength(200);
            builder.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.Sku)
                .HasMaxLength(50)
                .HasColumnName("SKU");
            builder.Property(e => e.UpdatedAt).HasColumnType("datetime");

            builder.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Products__Catego__33D4B598");
        }
 }
}