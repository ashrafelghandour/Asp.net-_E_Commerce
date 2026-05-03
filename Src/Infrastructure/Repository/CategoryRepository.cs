using Application.Interfaces;
using Infrastructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepo
{
    public CategoryRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Category>> GetMainCategoriesAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(c => c.ParentCategoryId == null && c.IsActive)
            .Include(c => c.InverseParentCategory)
            .ToListAsync();
    }

    public async Task<IEnumerable<Category>> GetSubCategoriesAsync(int parentId)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(c => c.ParentCategoryId == parentId && c.IsActive)
            .ToListAsync();
    }

    public override async Task<Category?> GetByIdAsync(int id)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(c => c.ParentCategory)
            .Include(c => c.InverseParentCategory)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public override async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(c => c.IsActive)
            .Include(c => c.ParentCategory)
            .Include(c => c.InverseParentCategory)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
}