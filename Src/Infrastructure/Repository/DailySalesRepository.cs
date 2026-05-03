

using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class DailySalesRepository(AppDbContext appDbContext) : IDailySalesReportRepository
{
 public async Task AddDailySalesReport(DailySalesReport dailySales)
 {
    await  appDbContext.DailySales.AddAsync(dailySales);
    await appDbContext.SaveChangesAsync();
 }
}