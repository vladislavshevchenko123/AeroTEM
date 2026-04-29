using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AeroTEM.Models.Tables;
using AeroTEM.Data;
using AeroTEM.Models.Interfaces;

namespace AeroTEM.Models.Repositories;

public class MeasurementRepository : BaseRepository<Measurement>, IMeasurementRepository
{
    public MeasurementRepository(YourDbContext context) : base(context) { }
    public MeasurementRepository() : base() { }

    public async Task<IEnumerable<Measurement>> GetMeasurementsByPointAsync(int pointId)
    {
        return await _dbSet
            .Where(m => m.MeasurementPointId == pointId)
            .OrderBy(m => m.CycleNumber)
            .ToListAsync();
    }

    public async Task<Measurement?> GetMeasurementWithPointAsync(int measurementId)
    {
        return await _dbSet
            .Include(m => m.MeasurementPoint)
                .ThenInclude(mp => mp.SurveyLine)
            .FirstOrDefaultAsync(m => m.MeasurementId == measurementId);
    }

    public async Task<IEnumerable<Measurement>> GetMeasurementsByQualityAsync(int minQuality, int maxQuality)
    {
        return await _dbSet
            .Where(m => m.DataQuality >= minQuality && m.DataQuality <= maxQuality)
            .Include(m => m.MeasurementPoint)
            .ToListAsync();
    }

    public async Task<IEnumerable<Measurement>> GetMeasurementsByDateRangeAsync(DateTime? fromDate, DateTime? toDate)
    {
        var query = _dbSet.AsQueryable();

        if (fromDate.HasValue)
            query = query.Where(m => m.MeasurementTime >= fromDate);

        if (toDate.HasValue)
            query = query.Where(m => m.MeasurementTime <= toDate);

        return await query
            .Include(m => m.MeasurementPoint)
            .OrderBy(m => m.MeasurementTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Measurement>> GetMeasurementsByPointNumberAsync(int lineId, int pointNumber)
    {
        return await _dbSet
            .Where(m => m.MeasurementPoint.SurveyLineId == lineId &&
                       m.MeasurementPoint.PointNumber == pointNumber)
            .Include(m => m.MeasurementPoint)
            .ToListAsync();
    }

    public async Task<double> GetAverageQualityByLineAsync(int lineId)
    {
        var result = await _dbSet
            .Where(m => m.MeasurementPoint.SurveyLineId == lineId &&
                       m.DataQuality.HasValue)
            .AverageAsync(m => m.DataQuality);

        return result ?? 0;
    }
}