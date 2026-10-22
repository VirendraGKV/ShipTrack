
using Microsoft.EntityFrameworkCore;
using ShipTrack.Application.Interfaces;
using ShipTrack.Domain.Entities;
using ShipTrack.Domain.Enums;
using ShipTrack.Infrastructure.Data;

namespace ShipTrack.Infrastructure.Repositories;

public sealed class ShipmentRepository : IShipmentRepository
{
    private readonly ShipTrackDbContext _dbContext;

    public ShipmentRepository(ShipTrackDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> CustomerExistsAsync(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        return _dbContext.Customers
            .AnyAsync(c => c.Id == customerId, cancellationToken);
    }

    public async Task AddAsync(
        Shipment shipment,
        CancellationToken cancellationToken)
    {
        await _dbContext.Shipments.AddAsync(
            shipment, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<Shipment?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Shipments
            .AsNoTracking()
            .Include(s => s.Sender)
            .Include(s => s.Receiver)
            .Include(s => s.StatusHistory)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<Shipment?> GetByTrackingNumberAsync(
        string trackingNumber,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Shipments
            .AsNoTracking()
            .Include(s => s.Sender)
            .Include(s => s.Receiver)
            .Include(s => s.StatusHistory)
            .FirstOrDefaultAsync(
                s => s.TrackingNumber == trackingNumber,
                cancellationToken);
    }

    public async Task<Shipment?> GetForUpdateAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Shipments
            .Include(s => s.StatusHistory)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public void AddStatusHistory(ShipmentStatusHistory history)
    {
        _dbContext.Entry(history).State = EntityState.Added;
    }

    public async Task<List<Shipment>> GetAllAsync(
    CancellationToken cancellationToken)
    {
        return await _dbContext.Shipments
            .AsNoTracking()
            .Include(s => s.Sender)
            .Include(s => s.Receiver)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<(List<Shipment> Items, int TotalRecords)> GetPagedAsync(
    int pageNumber,
    int pageSize,
    ShipmentStatus? status,
    CancellationToken cancellationToken)
    {
        var query = _dbContext.Shipments
            .AsNoTracking()
            .Include(s => s.Sender)
            .Include(s => s.Receiver)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(s => s.Status == status.Value);
        }

        var totalRecords = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(s => s.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalRecords);
    }




}
