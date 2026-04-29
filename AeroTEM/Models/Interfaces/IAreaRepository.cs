using AeroTEM.Models.Tables;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AeroTEM.Models.Interfaces;

public interface IAreaRepository : IRepository<Area>
{
    Task<IEnumerable<Area>> GetAreasByProjectAsync(int projectId);
    Task<IEnumerable<Area>> GetAreasByStatusAsync(string status);
    Task<IEnumerable<Area>> GetAreasByUserAsync(int userId);
    Task<Area?> GetAreaWithDetailsAsync(int areaId);
    Task<decimal> GetTotalAreaByProjectAsync(int projectId);
    Task UpdateAreaStatusAsync(int areaId, string status);
}