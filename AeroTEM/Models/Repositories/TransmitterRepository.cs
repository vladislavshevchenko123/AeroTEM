using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AeroTEM.Models.Tables;
using AeroTEM.Data;
using AeroTEM.Models.Interfaces;

namespace AeroTEM.Models.Repositories;

public class TransmitterRepository : BaseRepository<Transmitter>, ITransmitterRepository
{
    public TransmitterRepository(YourDbContext context) : base(context) { }
    public TransmitterRepository() : base() { }

    public async Task<IEnumerable<Transmitter>> GetActiveTransmittersAsync()
    {
        return await _dbSet
            .Where(t => t.Status == "Active")
            .Include(t => t.Equipment)
            .ToListAsync();
    }

    public async Task<IEnumerable<Transmitter>> GetTransmittersByModelAsync(string model)
    {
        return await _dbSet
            .Where(t => t.Model.Contains(model))
            .ToListAsync();
    }

    public async Task<Transmitter?> GetTransmitterWithEquipmentAsync(int transmitterId)
    {
        return await _dbSet
            .Include(t => t.Equipment)
                .ThenInclude(e => e.SurveyLines)
            .FirstOrDefaultAsync(t => t.TransmitterId == transmitterId);
    }
}