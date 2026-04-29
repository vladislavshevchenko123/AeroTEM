using AeroTEM.Data;
using AeroTEM.Models.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Threading.Tasks;

namespace AeroTEM.Models.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly YourDbContext _context;
    private IDbContextTransaction? _transaction;

    public IProjectRepository Projects { get; }
    public IAreaRepository Areas { get; }
    public ISurveyLineRepository SurveyLines { get; }
    public IMeasurementPointRepository MeasurementPoints { get; }
    public IMeasurementRepository Measurements { get; }
    public ITransmitterRepository Transmitters { get; }
    public IReceiverRepository Receivers { get; }
    public IEquipmentRepository Equipment { get; }
    public IUserRepository Users { get; }

    public UnitOfWork() : this(new YourDbContext()) { }
    public UnitOfWork(YourDbContext context)
    {
        _context = context;

        Projects = new ProjectRepository(_context);
        Areas = new AreaRepository(_context);
        SurveyLines = new SurveyLineRepository(_context);
        MeasurementPoints = new MeasurementPointRepository(_context);
        Measurements = new MeasurementRepository(_context);
        Transmitters = new TransmitterRepository(_context);
        Receivers = new ReceiverRepository(_context);
        Equipment = new EquipmentRepository(_context);
        Users = new UserRepository(_context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}