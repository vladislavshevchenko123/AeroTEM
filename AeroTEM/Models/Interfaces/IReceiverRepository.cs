using AeroTEM.Models.Tables;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AeroTEM.Models.Interfaces;

public interface IReceiverRepository : IRepository<Receiver>
{
    Task<IEnumerable<Receiver>> GetActiveReceiversAsync();
    Task<IEnumerable<Receiver>> GetReceiversByTypeAsync(string sensorType);
    Task<Receiver?> GetReceiverWithEquipmentAsync(int receiverId);
    Task UpdateCalibrationDateAsync(int receiverId, DateOnly calibrationDate);
}