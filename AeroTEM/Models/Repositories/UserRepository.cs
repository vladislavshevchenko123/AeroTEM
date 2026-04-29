// Repositories/UserRepository.cs
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AeroTEM.Models.Tables;
using AeroTEM.Data;
using AeroTEM.Models.Interfaces;

namespace AeroTEM.Models.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(YourDbContext context) : base(context) { }
    public UserRepository() : base() { }

    public async Task<User?> GetUserByLoginAsync(string login)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Login == login);
    }

    public async Task<User?> GetUserWithProjectsAsync(int userId)
    {
        return await _dbSet
            .Include(u => u.Projects)
            .FirstOrDefaultAsync(u => u.UserId == userId);
    }

    public async Task<User?> GetUserWithAreasAsync(int userId)
    {
        return await _dbSet
            .Include(u => u.Areas)
                .ThenInclude(a => a.Project)
            .FirstOrDefaultAsync(u => u.UserId == userId);
    }

    public async Task<IEnumerable<User>> GetUsersByRoleAsync(string role)
    {
        return await _dbSet
            .Where(u => u.Role == role)
            .OrderBy(u => u.FullName)
            .ToListAsync();
    }

    public async Task<IEnumerable<User>> GetUsersByAccountStatusAsync(string status)
    {
        return await _dbSet
            .Where(u => u.AccountStatus == status)
            .ToListAsync();
    }

    public async Task<bool> ValidateUserCredentialsAsync(string login, string passwordHash)
    {
        return await _dbSet
            .AnyAsync(u => u.Login == login &&
                          u.PasswordHash == passwordHash &&
                          u.AccountStatus == "Active");
    }

    public async Task<IEnumerable<User>> GetProjectLeadersAsync()
    {
        return await _dbSet
            .Where(u => u.Role == "ProjectLeader" || u.Role == "Admin")
            .OrderBy(u => u.FullName)
            .ToListAsync();
    }

    public async Task UpdateAccountStatusAsync(int userId, string status)
    {
        var user = await GetByIdAsync(userId);
        if (user != null)
        {
            user.AccountStatus = status;
            await UpdateAsync(user);
        }
    }
}