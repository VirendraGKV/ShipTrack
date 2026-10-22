using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Application.DTOs.Shipments
{
    public sealed class CreateShipmentRequest
    {
        public Guid SenderCustomerId { get; init; }

        public Guid ReceiverCustomerId { get; init; }

        public decimal WeightKg { get; init; }
    }
}
