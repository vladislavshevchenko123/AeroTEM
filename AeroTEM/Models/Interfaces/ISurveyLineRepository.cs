using AeroTEM.Models.Tables;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AeroTEM.Models.Interfaces;

public interface ISurveyLineRepository : IRepository<SurveyLine>
{
    Task<IEnumerable<SurveyLine>> GetLinesByProjectAsync(int projectId);
    Task<IEnumerable<SurveyLine>> GetLinesByEquipmentAsync(int equipmentId);
    Task<IEnumerable<SurveyLine>> GetLinesByDateAsync(DateOnly? surveyDate);
    Task<SurveyLine?> GetLineWithMeasurementsAsync(int lineId);
    Task<decimal> GetTotalLineLengthByProjectAsync(int projectId);
    Task<IEnumerable<SurveyLine>> GetLinesByTypeAsync(string lineType);
    Task<SurveyLine?> GetLineByNumberAsync(int projectId, int? lineNumber);
}