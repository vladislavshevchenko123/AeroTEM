// Repositories/EquipmentRepository.cs
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AeroTEM.Models.Tables;
using AeroTEM.Data;
using AeroTEM.Models.Interfaces;

namespace AeroTEM.Models.Repositories;

public class EquipmentRepository : BaseRepository<Equipment>, IEquipmentRepository
{
    public EquipmentRepository(YourDbContext context) : base(context) { }
    public EquipmentRepository() : base() { }

    public async Task<IEnumerable<Equipment>> GetEquipmentByTransmitterAsync(int transmitterId)
    {
        return await _dbSet
            .Where(e => e.TransmitterId == transmitterId)
            .Include(e => e.Transmitter)
            .Include(e => e.Receiver)
            .Include(e => e.SurveyLines)
            .ToListAsync();
    }

    public async Task<IEnumerable<Equipment>> GetEquipmentByReceiverAsync(int receiverId)
    {
        return await _dbSet
            .Where(e => e.ReceiverId == receiverId)
            .Include(e => e.Transmitter)
            .Include(e => e.Receiver)
            .Include(e => e.SurveyLines)
            .ToListAsync();
    }

    public async Task<Equipment?> GetEquipmentWithDetailsAsync(int equipmentId)
    {
        return await _dbSet
            .Include(e => e.Transmitter)
            .Include(e => e.Receiver)
            .Include(e => e.SurveyLines)
                .ThenInclude(sl => sl.Project)
            .Include(e => e.SurveyLines)
                .ThenInclude(sl => sl.MeasurementPoints)
            .FirstOrDefaultAsync(e => e.EquipmentId == equipmentId);
    }

    public async Task<IEnumerable<Equipment>> GetEquipmentByDateRangeAsync(DateOnly? fromDate, DateOnly? toDate)
    {
        var query = _dbSet.AsQueryable();

        if (fromDate.HasValue)
            query = query.Where(e => e.InstallationDate >= fromDate);

        if (toDate.HasValue)
            query = query.Where(e => e.InstallationDate <= toDate);

        return await query
            .Include(e => e.Transmitter)
            .Include(e => e.Receiver)
            .ToListAsync();
    }
}