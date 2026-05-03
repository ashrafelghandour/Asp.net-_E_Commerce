using Domain.Entities;

namespace Application.Interfaces;

public interface IProductReviewRepository : IGenericRepository<ProductReview>
{
    Task<IEnumerable<ProductReview>> GetReviewsByProductAsync(int productId);
    Task<IEnumerable<ProductReview>> GetReviewsByUserAsync(int userId);
    Task<double> GetAverageRatingAsync(int productId);
    Task<bool> HasUserReviewedProductAsync(int userId, int productId);
    Task<IEnumerable<ProductReview>> GetRecentReviewsAsync(int count);
}