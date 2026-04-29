using System;
using System.Threading.Tasks;

namespace AeroTEM.Models.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IProjectRepository Projects { get; }
    IAreaRepository Areas { get; }
    ISurveyLineRepository SurveyLines { get; }
    IMeasurementPointRepository MeasurementPoints { get; }
    IMeasurementRepository Measurements { get; }
    ITransmitterRepository Transmitters { get; }
    IReceiverRepository Receivers { get; }
    IEquipmentRepository Equipment { get; }
    IUserRepository Users { get; }

    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}