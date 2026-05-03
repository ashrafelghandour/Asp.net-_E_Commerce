using Application.Interfaces;
using Domain.Entities;
namespace Application.Interfaces;
public interface IShoppingCartRepo 
{
    Task<ShoppingCart> GetCartByUserIdAsync(int userId);
    Task AddItemToCartAsync(int userId, int productId, int quantity);
    Task RemoveItemFromCartAsync(int userId, int productId);
    Task ClearCartAsync(int userId);    

}