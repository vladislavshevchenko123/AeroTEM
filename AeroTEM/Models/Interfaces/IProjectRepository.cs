using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AeroTEM.Models.Tables;

namespace AeroTEM.Models.Interfaces;

public interface IProjectRepository : IRepository<Project>
{
    Task<IEnumerable<Project>> GetProjectsAsync();
    Task<Project?> GetProjectByIdAsync(int id);
    Task<IEnumerable<Project>> GetProjectsByLeaderAsync(int leaderId);
    Task<IEnumerable<Project>> GetProjectsByStatusAsync(string status);
    Task<IEnumerable<Project>> GetProjectsByDateRangeAsync(DateOnly? startDate, DateOnly? endDate);
    Task<IEnumerable<Project>> GetActiveProjectsAsync();
    Task<Project?> GetProjectWithDetailsAsync(int projectId);
    Task<decimal> GetTotalBudgetByLeaderAsync(int leaderId);
    Task<IEnumerable<Project>> SearchProjectsAsync(string searchTerm);
}