

using System.Dynamic;
using Application.Interfaces;
using Infrastructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Repositories;

public class GenericRepository<T>(AppDbContext appDbContext) : IGenericRepository<T>where T:class
{
   protected DbSet<T> _dbSet = appDbContext.Set<T>();

 public async Task<T> AddAsync(T entity)
 {
 
    await  _dbSet.AddAsync(entity);
    appDbContext.SaveChanges();
    return entity ;
 }

 public async Task DeleteAsync(T entity)
 {
   _dbSet.Remove(entity);
   await appDbContext.SaveChangesAsync();
 }

 public async Task<bool> ExistsAsync(int id)
 {
    var en = await _dbSet.FindAsync(id);
    return en!=null;
 }

 public async Task<IEnumerable<T>> FindAsync(System.Linq.Expressions.Expression<Func<T, bool>> predicate)
 {
  return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();

 }

 public virtual async Task<IEnumerable<T>> GetAllAsync()
 {
    return   _dbSet.AsNoTracking();
 }

 public virtual async Task<T?> GetByIdAsync(int id)
 {
   return await _dbSet.FindAsync(id);
 }

 public async Task UpdateAsync(T entity)
 {
      _dbSet.Update(entity);
    await appDbContext.SaveChangesAsync();
 }

}