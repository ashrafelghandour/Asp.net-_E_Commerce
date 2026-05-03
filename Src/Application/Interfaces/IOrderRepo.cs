using Application.Interfaces;
using Domain.Enums;
using Domain.Entities;

namespace Application.Interfaces;
public interface IOrderRepo : IGenericRepository<Order>
{
Task<IEnumerable<Order>> GetOrdersByUserAsync(int userId);
    Task<Order?> GetOrderWithDetailsAsync(int orderId);
    Task UpdateOrderStatusAsync(int orderId, OrderStatus status);

}