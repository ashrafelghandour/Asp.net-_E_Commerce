using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductReviewRepository : GenericRepository<ProductReview>, IProductReviewRepository
{
    public ProductReviewRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<ProductReview>> GetReviewsByProductAsync(int productId)
    {
        return await _dbSet
            .Include(r => r.User)
            .Where(r => r.ProductId == productId && r.IsActive)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ProductReview>> GetReviewsByUserAsync(int userId)
    {
        return await _dbSet
            .Include(r => r.Product)
            .Where(r => r.UserId == userId && r.IsActive)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<double> GetAverageRatingAsync(int productId)
    {
        var ratings = await _dbSet
            .Where(r => r.ProductId == productId && r.IsActive)
            .Select(r => r.Rating)
            .ToListAsync();

        if (!ratings.Any())
            return 0;

        return ratings.Average();
    }

    public async Task<bool> HasUserReviewedProductAsync(int userId, int productId)
    {
        return await _dbSet
            .AnyAsync(r => r.UserId == userId && r.ProductId == productId && r.IsActive);
    }

    public async Task<IEnumerable<ProductReview>> GetRecentReviewsAsync(int count)
    {
        return await _dbSet
            .Include(r => r.Product)
            .Include(r => r.User)
            .Where(r => r.IsActive)
            .OrderByDescending(r => r.CreatedAt)
            .Take(count)
            .ToListAsync();
    }
}