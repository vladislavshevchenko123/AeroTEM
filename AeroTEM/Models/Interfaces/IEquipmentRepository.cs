using AeroTEM.Models.Tables;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AeroTEM.Models.Interfaces;

public interface IEquipmentRepository : IRepository<Equipment>
{
    Task<IEnumerable<Equipment>> GetEquipmentByTransmitterAsync(int transmitterId);
    Task<IEnumerable<Equipment>> GetEquipmentByReceiverAsync(int receiverId);
    Task<Equipment?> GetEquipmentWithDetailsAsync(int equipmentId);
    Task<IEnumerable<Equipment>> GetEquipmentByDateRangeAsync(DateOnly? fromDate, DateOnly? toDate);
}