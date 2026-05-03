using Application.Interfaces;
using Domain.Entities;
namespace Application.Interfaces;

public interface IProductRepo : IGenericRepository<Product>
{
   Task<IEnumerable<Product>> GetFeaturedProductsAsync(int count);
 Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(int categoryId);
    Task<IEnumerable<Product>> GetProductsWithReviewsAsync();
    Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm);
    Task UpdateStockAsync(int productId, int Quantity);
}