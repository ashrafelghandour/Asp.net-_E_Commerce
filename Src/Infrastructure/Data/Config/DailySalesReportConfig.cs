using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
 public class DailySalesReportConfig : IEntityTypeConfiguration<DailySalesReport>
 {
  
  public void Configure(EntityTypeBuilder<DailySalesReport> builder)
  {
          builder.HasKey(e => e.id);

            builder.Property(e => e.DateTeport)
                .HasColumnType("datetime");
            builder.Property(e => e.TotalOrders);
            builder.Property(e => e.AverageOrder);
            builder.Property(e => e.TotalSales);

 }}
}