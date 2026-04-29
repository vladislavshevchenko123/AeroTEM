using AeroTEM.Models.Tables;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AeroTEM.Models.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetUserByLoginAsync(string login);
    Task<User?> GetUserWithProjectsAsync(int userId);
    Task<User?> GetUserWithAreasAsync(int userId);
    Task<IEnumerable<User>> GetUsersByRoleAsync(string role);
    Task<IEnumerable<User>> GetUsersByAccountStatusAsync(string status);
    Task<bool> ValidateUserCredentialsAsync(string login, string passwordHash);
    Task<IEnumerable<User>> GetProjectLeadersAsync();
    Task UpdateAccountStatusAsync(int userId, string status);
}