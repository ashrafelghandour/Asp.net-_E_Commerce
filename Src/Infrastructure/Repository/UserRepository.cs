
using System.Linq.Expressions;
using Application.Interfaces;
using Infrastructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;
public class UserRepository : GenericRepository<User>, IUserRepository
{
 public UserRepository(AppDbContext appDbContext) : base(appDbContext)
 {
   
 }

 public async Task<User?> GetByEmailAsync(string email)
 {
     return await _dbSet.AsNoTracking().SingleOrDefaultAsync(u => u.Email == email && u.IsActive);
 }

 public Task<User?> GetByRefreshTokenAsync(string refreshToken)
    {
        return _dbSet.AsNoTracking().SingleOrDefaultAsync(u => u.RefreshToken == refreshToken && u.IsActive);
    }

 public async Task<User?> GetByUsernameAsync(string username)
 {
    return await _dbSet.AsNoTracking().SingleOrDefaultAsync(u => u.Username == username && u.IsActive);
 }

 public  async Task<IEnumerable<User>> GetUsersByRoleAsync(string role)
 {
  return   _dbSet.AsNoTracking().Where(u => u.Role == role && u.IsActive).ToList();
 }
}