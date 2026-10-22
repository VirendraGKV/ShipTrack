using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShipTrack.Application.Interfaces;
using ShipTrack.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Infrastructure.Identity
{
    public sealed class ShipmentOwnershipService
     : IShipmentOwnershipService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ShipTrackDbContext _dbContext;

        public ShipmentOwnershipService(
            UserManager<ApplicationUser> userManager,
            ShipTrackDbContext dbContext)
        {
            _userManager = userManager;
            _dbContext = dbContext;
        }

        public async Task<bool> CanAccessShipmentAsync(
            Guid userId,
            Guid shipmentId,
            CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user?.CustomerId is not Guid customerId)
                return false;

            return await _dbContext.Shipments
                .AsNoTracking()
                .AnyAsync(
                    shipment =>
                        shipment.Id == shipmentId &&
                        (shipment.SenderCustomerId == customerId ||
                         shipment.ReceiverCustomerId == customerId),
                    cancellationToken);
        }

        public async Task<bool> IsCustomerOwnerAsync(
    Guid userId,
    Guid customerId,
    CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());

            return user?.CustomerId == customerId;
        }


    }
}
