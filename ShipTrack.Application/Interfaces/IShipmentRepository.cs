using ShipTrack.Domain.Entities;
using ShipTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Application.Interfaces
{
    public interface IShipmentRepository
    {
        Task<bool> CustomerExistsAsync(
            Guid customerId,
            CancellationToken cancellationToken);

        Task AddAsync(
            Shipment shipment,
            CancellationToken cancellationToken);
        Task<Shipment?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken);
        Task<Shipment?> GetByTrackingNumberAsync(
            string trackingNumber,
            CancellationToken cancellationToken);

        Task<Shipment?> GetForUpdateAsync(
            Guid id,
            CancellationToken cancellationToken);

        Task SaveChangesAsync(
            CancellationToken cancellationToken);

        void AddStatusHistory(ShipmentStatusHistory history);

        Task<List<Shipment>> GetAllAsync(
    CancellationToken cancellationToken);

        Task<(List<Shipment> Items, int TotalRecords)> GetPagedAsync(
    int pageNumber,
    int pageSize,
    ShipmentStatus? status,
    CancellationToken cancellationToken);



    }
}
