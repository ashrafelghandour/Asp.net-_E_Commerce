using Domain.Entities;

namespace Application.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
 Task<User> GetByRefreshTokenAsync(string refreshToken);
 Task<User?> GetByUsernameAsync(string username);
    Task<IEnumerable<User>> GetUsersByRoleAsync(string role);
}