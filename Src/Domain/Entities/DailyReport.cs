
namespace Domain.Entities;

public class DailySalesReport
{  public int id ;
  public DateTime DateTeport {get; set;}
  public decimal TotalSales {get;set;}
  public int TotalOrders {get;set;}
  public int AverageOrder {get;set;}
}