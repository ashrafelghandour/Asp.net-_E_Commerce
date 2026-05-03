using Application.Interfaces;
using Domain.Entities;
namespace Application.Interfaces;
public interface ICategoryRepo : IGenericRepository<Category>
{
    Task<IEnumerable<Category>> GetMainCategoriesAsync();
    Task<IEnumerable<Category>> GetSubCategoriesAsync(int parentId);
}