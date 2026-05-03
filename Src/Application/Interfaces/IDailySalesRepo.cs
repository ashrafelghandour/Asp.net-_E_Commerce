
using Domain.Entities;

namespace Application.Interfaces;

public interface IDailySalesReportRepository
{
  Task AddDailySalesReport(DailySalesReport dailySales);
}