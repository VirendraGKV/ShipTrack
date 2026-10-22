using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Application.DTOs.Shipments
{
    public sealed class ShipmentListResponse
    {
        public Guid Id { get; init; }
        public string TrackingNumber { get; init; } = string.Empty;
        public string SenderName { get; init; } = string.Empty;
        public string ReceiverName { get; init; } = string.Empty;
        public decimal WeightKg { get; init; }
        public string Status { get; init; } = string.Empty;
        public DateTimeOffset CreatedAt { get; init; }
    }
}
