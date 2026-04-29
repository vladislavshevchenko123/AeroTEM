using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AeroTEM.Models.Tables;
using AeroTEM.Data;
using AeroTEM.Models.Interfaces;

namespace AeroTEM.Models.Repositories;

public class ReceiverRepository : BaseRepository<Receiver>, IReceiverRepository
{
    public ReceiverRepository(YourDbContext context) : base(context) { }
    public ReceiverRepository() : base() { }

    public async Task<IEnumerable<Receiver>> GetActiveReceiversAsync()
    {
        return await _dbSet
            .Where(r => r.Status == "Active")
            .Include(r => r.Equipment)
            .ToListAsync();
    }

    public async Task<IEnumerable<Receiver>> GetReceiversByTypeAsync(string sensorType)
    {
        return await _dbSet
            .Where(r => r.SensorType == sensorType)
            .ToListAsync();
    }

    public async Task<Receiver?> GetReceiverWithEquipmentAsync(int receiverId)
    {
        return await _dbSet
            .Include(r => r.Equipment)
                .ThenInclude(e => e.SurveyLines)
            .FirstOrDefaultAsync(r => r.ReceiverId == receiverId);
    }

    public async Task UpdateCalibrationDateAsync(int receiverId, DateOnly calibrationDate)
    {
        var receiver = await GetByIdAsync(receiverId);
        if (receiver != null)
        {
            receiver.CalibrationDate = calibrationDate;
            await UpdateAsync(receiver);
        }
    }
}