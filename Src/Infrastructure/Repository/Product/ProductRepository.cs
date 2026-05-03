using Application.Interfaces;
using Infrastructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepo
{
 public ProductRepository(AppDbContext appDbContext) : base(appDbContext)
 {
 }

 public async Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(int categoryId)
 {
   return await _dbSet.AsNoTracking().Include(p=>p.Category).
                         Where(c=>c.CategoryId == categoryId && c.IsActive).
                         ToListAsync();
 }

 public async Task<IEnumerable<Product>> GetProductsWithReviewsAsync()
 {
   return await _dbSet.AsNoTracking().Include(p=>p.ProductReviews).ToListAsync();
 }

 public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
  {
     return await _dbSet.Include(p=>p.Category).AsNoTracking()
                              .Where(p => p.Name.Contains(searchTerm)||
                               p.Description!.Contains(searchTerm)).
                               Take(50).
                               ToListAsync();
  }

 public async Task UpdateStockAsync(int productId, int quantity)
 {
     var product = await GetByIdAsync(productId);
        if (product != null)
        {
            product.StockQuantity -= quantity;
            await UpdateAsync(product);
        }
 }
   public async Task<IEnumerable<Product>> GetFeaturedProductsAsync(int count)
    {
        return await _dbSet.AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.Id)
            .Take(count)
            .ToListAsync();
    }
 public override async Task<Product?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public override async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _dbSet.AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }
}
