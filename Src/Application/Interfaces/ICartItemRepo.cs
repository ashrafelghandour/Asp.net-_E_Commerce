using Domain.Entities;
namespace Application.Interfaces;
public interface IcartItemRepo
{
 Task<ShoppingCart?> GetCartByUserIdAsync(int userId);
    Task<CartItem> AddToCartAsync(int userId, int productId, int quantity);
    Task<bool> RemoveFromCartAsync(int userId, int productId);
    Task UpdateQuantityAsync(int userId, int productId, int quantity);
    Task ClearCartAsync(int userId);
}
  