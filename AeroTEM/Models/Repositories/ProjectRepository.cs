using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AeroTEM.Models.Tables;
using AeroTEM.Data;
using AeroTEM.Models.Interfaces;

namespace AeroTEM.Models.Repositories;

public class ProjectRepository : BaseRepository<Project>, IProjectRepository
{
    public ProjectRepository(YourDbContext context) : base(context) { }
    public ProjectRepository() : base() { }
    public async Task<IEnumerable<Project>> GetProjectsAsync()
    {
        return await _dbSet
            .Include(p => p.Areas)
            .Include(p => p.SurveyLines)
            .ToListAsync();
    }
    public async Task<Project?> GetProjectByIdAsync(int id)
    {
        return await _context.Projects
            .Include(p => p.Users)
            .Include(p => p.Areas)
            .Include(p => p.SurveyLines)
                .ThenInclude(sl => sl.Equipment)
                    .ThenInclude(e => e.Transmitter)
            .Include(p => p.SurveyLines)
                .ThenInclude(sl => sl.Equipment)
                    .ThenInclude(e => e.Receiver)
            .FirstOrDefaultAsync(p => p.ProjectId == id);
    }

    public async Task<IEnumerable<Project>> GetProjectsByLeaderAsync(int leaderId)
    {
        return await _dbSet
            .Where(p => p.ProjectLeaderId == leaderId)
            .OrderByDescending(p => p.StartDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Project>> GetProjectsByStatusAsync(string status)
    {
        return await _dbSet
            .Where(p => p.Status == status)
            .ToListAsync();
    }

    public async Task<IEnumerable<Project>> GetProjectsByDateRangeAsync(DateOnly? startDate, DateOnly? endDate)
    {
        var query = _dbSet.AsQueryable();

        if (startDate.HasValue)
            query = query.Where(p => p.StartDate >= startDate);

        if (endDate.HasValue)
            query = query.Where(p => p.StartDate <= endDate);

        return await query.ToListAsync();
    }

    public async Task<IEnumerable<Project>> GetActiveProjectsAsync()
    {
        return await _dbSet
            .Where(p => p.Status == "Active" || p.Status == "InProgress")
            .Include(p => p.Areas)
            .Include(p => p.SurveyLines)
            .ToListAsync();
    }

    public async Task<Project?> GetProjectWithDetailsAsync(int projectId)
    {
        return await _dbSet
            .Include(p => p.Areas)
                .ThenInclude(a => a.Users)
            .Include(p => p.SurveyLines)
                .ThenInclude(sl => sl.MeasurementPoints)
                    .ThenInclude(mp => mp.Measurements)
            .Include(p => p.SurveyLines)
                .ThenInclude(sl => sl.Equipment)
                    .ThenInclude(e => e.Transmitter)
            .Include(p => p.SurveyLines)
                .ThenInclude(sl => sl.Equipment)
                    .ThenInclude(e => e.Receiver)
            .Include(p => p.Users)
            .FirstOrDefaultAsync(p => p.ProjectId == projectId);
    }

    public async Task<decimal> GetTotalBudgetByLeaderAsync(int leaderId)
    {
        return await _dbSet
            .Where(p => p.ProjectLeaderId == leaderId)
            .SumAsync(p => p.Budget ?? 0);
    }

    public async Task<IEnumerable<Project>> SearchProjectsAsync(string searchTerm)
    {
        return await _dbSet
            .Where(p => p.ProjectName.Contains(searchTerm) ||
                       p.WorkType.Contains(searchTerm) ||
                       p.ResearchGoal!.Contains(searchTerm))
            .ToListAsync();
    }
}