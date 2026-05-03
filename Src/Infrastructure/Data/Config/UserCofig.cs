using Domain .Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
 public class UserConfig : IEntityTypeConfiguration<User>
 {
  public void Configure(EntityTypeBuilder<User> builder)
        {
             builder.HasKey(e => e.Id).HasName("PK__Users__3214EC07577301C2");

            builder.HasIndex(e => e.Username, "UQ__Users__536C85E4230C8B28").IsUnique();

            builder.HasIndex(e => e.Email, "UQ__Users__A9D1053446A044F1").IsUnique();

            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            builder.Property(e => e.Email).HasMaxLength(100);
            builder.Property(e => e.FirstName).HasMaxLength(50);
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.LastName).HasMaxLength(50);
            builder.Property(e => e.PasswordHash).HasMaxLength(255);
            builder.Property(e => e.Phone).HasMaxLength(20);
            builder.Property(e => e.RefreshToken).HasMaxLength(255);
            builder.Property(e => e.RefreshTokenExpiryAt).HasColumnType("datetime");
            builder.Property(e => e.Role)
                .HasMaxLength(20)
                .HasDefaultValue("Customer");
            builder.Property(e => e.UpdatedAt).HasColumnType("datetime");
            builder.Property(e => e.Username).HasMaxLength(50);
        }
 }
}