using AeroTEM.Models.Tables;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AeroTEM.Models.Interfaces;

public interface IMeasurementRepository : IRepository<Measurement>
{
    Task<IEnumerable<Measurement>> GetMeasurementsByPointAsync(int pointId);
    Task<Measurement?> GetMeasurementWithPointAsync(int measurementId);
    Task<IEnumerable<Measurement>> GetMeasurementsByQualityAsync(int minQuality, int maxQuality);
    Task<IEnumerable<Measurement>> GetMeasurementsByDateRangeAsync(DateTime? fromDate, DateTime? toDate);
    Task<IEnumerable<Measurement>> GetMeasurementsByPointNumberAsync(int lineId, int pointNumber);
    Task<double> GetAverageQualityByLineAsync(int lineId);
}