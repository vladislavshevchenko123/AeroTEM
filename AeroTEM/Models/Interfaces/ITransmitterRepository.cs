using AeroTEM.Models.Tables;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AeroTEM.Models.Interfaces;

public interface ITransmitterRepository : IRepository<Transmitter>
{
    Task<IEnumerable<Transmitter>> GetActiveTransmittersAsync();
    Task<IEnumerable<Transmitter>> GetTransmittersByModelAsync(string model);
    Task<Transmitter?> GetTransmitterWithEquipmentAsync(int transmitterId);
}