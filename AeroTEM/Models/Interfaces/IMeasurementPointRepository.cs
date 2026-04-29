using AeroTEM.Models.Tables;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AeroTEM.Models.Interfaces;

public interface IMeasurementPointRepository : IRepository<MeasurementPoint>
{
    Task<IEnumerable<MeasurementPoint>> GetPointsByLineAsync(int lineId);
    Task<IEnumerable<MeasurementPoint>> GetPointsWithMeasurementsAsync(int lineId);
    Task<MeasurementPoint?> GetPointWithDetailsAsync(int pointId);
    Task<IEnumerable<MeasurementPoint>> GetPointsByDistanceRangeAsync(int lineId, decimal fromDistance, decimal toDistance);
    Task<int> GetPointsCountByLineAsync(int lineId);
    Task UpdatePointStatusAsync(int pointId, string status);
}