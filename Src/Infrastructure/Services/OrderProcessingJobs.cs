using Application.Interfaces;

using Domain.Entities;
using Domain.Enums;
using Hangfire;
using Infrastructure.Repositories;
using Infrastructure.Service;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Jobs;

public interface IOrderProcessingJob
{
    Task ProcessPendingOrdersAsync();
    Task UpdateOrderStatusesAsync();
    Task SendOrderRemindersAsync();
    Task CleanupExpiredCartsAsync(User user);
    Task GenerateDailySalesReportAsync();
}
public class OrderProcessingJob : IOrderProcessingJob
{
    private readonly IShoppingCartRepo _cartRepository;
    private readonly IOrderRepo _orderRepository;
    private readonly IUserRepository _userRepository;
    private readonly IDailySalesReportRepository _dailySalesRepo;
    private readonly IEmailService _emailService;
    private readonly ILogger<OrderProcessingJob> _logger;

    public OrderProcessingJob(
        IOrderRepo orderRepository,
        IEmailService emailService,
        ILogger<OrderProcessingJob> logger,
        IUserRepository userRepository)
    {
        _orderRepository = orderRepository;
        _emailService = emailService;
        _logger = logger;
      _userRepository = userRepository;

    }

    [AutomaticRetry(Attempts = 3, DelaysInSeconds = new[] { 60, 300, 600 })]
    public async Task ProcessPendingOrdersAsync()
    {
        _logger.LogInformation("Starting pending orders processing");

        var pendingOrders = await _orderRepository.FindAsync(o => o.Status == OrderStatus.Pending.ToString());
         
        foreach (var order in pendingOrders)
        {
            try
            {

                order.Status = OrderStatus.Processing.ToString();
                await _orderRepository.UpdateAsync(order);
                
                var email = (await _userRepository.GetByIdAsync(order.UserId))?.Email;
                // Send confirmation email
                await _emailService.SendOrderConfirmationAsync(
                    email,
                    order.OrderNumber,
                    order.TotalAmount);

                _logger.LogInformation($"Order {order.OrderNumber} processed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing order {order.OrderNumber}");
            }
        }

        _logger.LogInformation($"Processed {pendingOrders.Count()} pending orders");
    }

    public async Task UpdateOrderStatusesAsync()
    {
        _logger.LogInformation("Updating order statuses");

       var processingOrders = await _orderRepository.FindAsync(o => o.Status == OrderStatus.Processing.ToString());

        foreach (var order in processingOrders)
        {
            // Simulate shipping after 2 days
            if (order.CreatedAt.AddDays(2) <= DateTime.UtcNow)
            {
                order.Status = OrderStatus.Shipped.ToString();
                order.ShippedDate = DateTime.UtcNow;
                order.TrackingNumber = GenerateTrackingNumber();
                await _orderRepository.UpdateAsync(order);

                var email = (await _userRepository.GetByIdAsync(order.UserId))?.Email??null;
                await _emailService.SendOrderShippedAsync(
                    email, 
                    order.OrderNumber, 
                    order.TrackingNumber);
            }
        }

        var shippedOrders = await _orderRepository.FindAsync(o => o.Status == OrderStatus.Shipped.ToString());
        
        foreach (var order in shippedOrders)
        {

            // Mark as delivered after 5 days
            if (order.ShippedDate?.AddDays(5) <= DateTime.UtcNow)
            {
                order.Status = OrderStatus.Delivered.ToString();
                order.DeliveredDate = DateTime.UtcNow;
                await _orderRepository.UpdateAsync(order);
                
               // await CleanupExpiredCartsAsync(order.UserId);
                var email = (await _userRepository.GetByIdAsync(order.UserId))?.Email??null;

                await _emailService.SendOrderDeliveredAsync(
                   email, 
                    order.OrderNumber);
            }
        }
    }

    public async Task SendOrderRemindersAsync()
    {
        var orders = await _orderRepository.GetAllAsync();
        var abandonedCarts = orders.Where(o => 
            o.Status == OrderStatus.Pending.ToString() && 
            o.CreatedAt.AddHours(24) <= DateTime.UtcNow);

        foreach (var order in abandonedCarts)
        {
            await _emailService.SendEmailRemindrsAsync(order.User.Email,
                  order.OrderNumber
                 );

            _logger.LogInformation($"Reminder sent for order {order.OrderNumber}");
        }
    }

    public async Task CleanupExpiredCartsAsync(int userid)
    {
       
       await _cartRepository.ClearCartAsync(userid);
        _logger.LogInformation("Cleaning up expired carts");
    }

    public async Task GenerateDailySalesReportAsync()
    {
        var yesterday = DateTime.UtcNow.AddDays(-1);
        var orders = await _orderRepository.GetAllAsync();
        var yesterdayOrders = orders.Where(o => 
            o.CreatedAt.Date == yesterday.Date && 
            o.Status == OrderStatus.Delivered.ToString());

        var totalSales = yesterdayOrders.Sum(o => o.TotalAmount);
        var totalOrders = yesterdayOrders.Count();

        _logger.LogInformation($"Daily Sales Report for {yesterday:yyyy-MM-dd}:");
        _logger.LogInformation($"Total Sales: {totalSales:C}");
        _logger.LogInformation($"Total Orders: {totalOrders}");
        _logger.LogInformation($"Average Order Value: {(totalOrders > 0 ? totalSales / totalOrders : 0):C}");
   
        //Add into database Avrey day to show in admin dashboard
        var dailySales = new DailySalesReport{
            DateTeport = yesterday,
            TotalOrders = totalOrders,
            TotalSales = totalSales,
            AverageOrder =  (int)(totalSales / totalOrders)
        };
        await _dailySalesRepo.AddDailySalesReport(dailySales);
    }

    private string GenerateTrackingNumber()
    {
        return $"TRK-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
    }

 public Task CleanupExpiredCartsAsync(User user)
 {
  throw new NotImplementedException("Will Implement in Future");
 }
}