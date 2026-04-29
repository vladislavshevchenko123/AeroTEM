using AeroTEM.Data;
using AeroTEM.Models.Interfaces;
using AeroTEM.Models.Tables;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AeroTEM.Models.Repositories;

public class SurveyLineRepository : BaseRepository<SurveyLine>, ISurveyLineRepository
{
    public SurveyLineRepository(YourDbContext context) : base(context) { }
    public SurveyLineRepository() : base() { }

    public async Task<IEnumerable<SurveyLine>> GetLinesByProjectAsync(int projectId)
    {
        return await _dbSet
            .Where(sl => sl.ProjectId == projectId)
            .Include(sl => sl.Equipment)
            .OrderBy(sl => sl.LineNumber)
            .ToListAsync();
    }

    public async Task<IEnumerable<SurveyLine>> GetLinesByEquipmentAsync(int equipmentId)
    {
        return await _dbSet
            .Where(sl => sl.EquipmentId == equipmentId)
            .Include(sl => sl.Project)
            .Include(sl => sl.Equipment)
            .ToListAsync();
    }

    public async Task<IEnumerable<SurveyLine>> GetLinesByDateAsync(DateOnly? surveyDate)
    {
        return await _dbSet
            .Where(sl => sl.SurveyDate == surveyDate)
            .Include(sl => sl.Project)
            .ToListAsync();
    }

    public async Task<SurveyLine?> GetLineWithMeasurementsAsync(int lineId)
    {
        return await _dbSet
            .Include(sl => sl.MeasurementPoints)
                .ThenInclude(mp => mp.Measurements)
            .Include(sl => sl.Equipment)
                .ThenInclude(e => e.Transmitter)
            .Include(sl => sl.Equipment)
                .ThenInclude(e => e.Receiver)
            .Include(sl => sl.Project)
            .FirstOrDefaultAsync(sl => sl.SurveyLineId == lineId);
    }

    public async Task<decimal> GetTotalLineLengthByProjectAsync(int projectId)
    {
        return await _dbSet
            .Where(sl => sl.ProjectId == projectId)
            .SumAsync(sl => sl.Length ?? 0);
    }

    public async Task<IEnumerable<SurveyLine>> GetLinesByTypeAsync(string lineType)
    {
        return await _dbSet
            .Where(sl => sl.LineType == lineType)
            .Include(sl => sl.Project)
            .ToListAsync();
    }

    public async Task<SurveyLine?> GetLineByNumberAsync(int projectId, int? lineNumber)
    {
        return await _dbSet
            .FirstOrDefaultAsync(sl => sl.ProjectId == projectId && sl.LineNumber == lineNumber);
    }
}