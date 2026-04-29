using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AeroTEM.Models.Tables;
using AeroTEM.Data;
using AeroTEM.Models.Interfaces;

namespace AeroTEM.Models.Repositories;

public class MeasurementPointRepository : BaseRepository<MeasurementPoint>, IMeasurementPointRepository
{
    public MeasurementPointRepository(YourDbContext context) : base(context) { }
    public MeasurementPointRepository() : base() { }

    public async Task<IEnumerable<MeasurementPoint>> GetPointsByLineAsync(int lineId)
    {
        return await _dbSet
            .Where(mp => mp.SurveyLineId == lineId)
            .OrderBy(mp => mp.PointNumber)
            .ToListAsync();
    }

    public async Task<IEnumerable<MeasurementPoint>> GetPointsWithMeasurementsAsync(int lineId)
    {
        return await _dbSet
            .Where(mp => mp.SurveyLineId == lineId)
            .Include(mp => mp.Measurements)
            .OrderBy(mp => mp.PointNumber)
            .ToListAsync();
    }

    public async Task<MeasurementPoint?> GetPointWithDetailsAsync(int pointId)
    {
        return await _dbSet
            .Include(mp => mp.Measurements)
            .Include(mp => mp.SurveyLine)
                .ThenInclude(sl => sl.Project)
            .FirstOrDefaultAsync(mp => mp.MeasurementPointId == pointId);
    }

    public async Task<IEnumerable<MeasurementPoint>> GetPointsByDistanceRangeAsync(int lineId, decimal fromDistance, decimal toDistance)
    {
        return await _dbSet
            .Where(mp => mp.SurveyLineId == lineId &&
                        mp.DistanceFromStart >= fromDistance &&
                        mp.DistanceFromStart <= toDistance)
            .OrderBy(mp => mp.DistanceFromStart)
            .ToListAsync();
    }

    public async Task<int> GetPointsCountByLineAsync(int lineId)
    {
        return await _dbSet.CountAsync(mp => mp.SurveyLineId == lineId);
    }

    public async Task UpdatePointStatusAsync(int pointId, string status)
    {
        var point = await GetByIdAsync(pointId);
        if (point != null)
        {
            point.Status = status;
            await UpdateAsync(point);
        }
    }
}