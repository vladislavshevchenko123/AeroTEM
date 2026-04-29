using AeroTEM.Data;
using AeroTEM.Models.Tables;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AeroTEM.Models.Interfaces;

namespace AeroTEM.Models.Repositories;

public class AreaRepository : BaseRepository<Area>, IAreaRepository
{
    public AreaRepository(YourDbContext context) : base(context) { }
    public AreaRepository() : base() { }

    public async Task<IEnumerable<Area>> GetAreasByProjectAsync(int projectId)
    {
        return await _dbSet
            .Where(a => a.ProjectId == projectId)
            .Include(a => a.Project)
            .ToListAsync();
    }

    public async Task<IEnumerable<Area>> GetAreasByStatusAsync(string status)
    {
        return await _dbSet
            .Where(a => a.Status == status)
            .Include(a => a.Project)
            .ToListAsync();
    }

    public async Task<IEnumerable<Area>> GetAreasByUserAsync(int userId)
    {
        return await _dbSet
            .Where(a => a.Users.Any(u => u.UserId == userId))
            .Include(a => a.Project)
            .ToListAsync();
    }

    public async Task<Area?> GetAreaWithDetailsAsync(int areaId)
    {
        return await _dbSet
            .Include(a => a.Project)
            .Include(a => a.Users)
            .FirstOrDefaultAsync(a => a.AreaId == areaId);
    }

    public async Task<decimal> GetTotalAreaByProjectAsync(int projectId)
    {
        return await _dbSet
            .Where(a => a.ProjectId == projectId)
            .SumAsync(a => a.AreaArea ?? 0);
    }

    public async Task UpdateAreaStatusAsync(int areaId, string status)
    {
        var area = await GetByIdAsync(areaId);
        if (area != null)
        {
            area.Status = status;
            await UpdateAsync(area);
        }
    }
}