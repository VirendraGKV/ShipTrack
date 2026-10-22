using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Application.Interfaces
{
    public interface IShipmentOwnershipService
    {
        Task<bool> CanAccessShipmentAsync(
            Guid userId,
            Guid shipmentId,
            CancellationToken cancellationToken);

        Task<bool> IsCustomerOwnerAsync(
    Guid userId,
    Guid customerId,
    CancellationToken cancellationToken);
    }
}
