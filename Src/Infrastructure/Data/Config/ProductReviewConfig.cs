using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
 public class ProductReviewConfig : IEntityTypeConfiguration<ProductReview>
 {
  public void Configure(EntityTypeBuilder<ProductReview> builder)
        {
             builder.HasKey(e => e.Id).HasName("PK__ProductR__3214EC07807E959D");

            builder.HasIndex(e => e.ProductId, "IX_ProductReviews_ProductId");

            builder.Property(e => e.Comment).HasMaxLength(1000);
            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            builder.Property(e => e.IsActive).HasDefaultValue(true);

            builder.HasOne(d => d.Product).WithMany(p => p.ProductReviews)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProductRe__Produ__52593CB8");

            builder.HasOne(d => d.User).WithMany(p => p.ProductReviews)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProductRe__UserI__534D60F1");
        }
 }}