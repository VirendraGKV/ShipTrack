using ShipTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Application.DTOs.Shipments
{
    public sealed class ShipmentResponse
    {
        public Guid Id { get; init; }

        public string TrackingNumber { get; init; } = string.Empty;

        public Guid SenderCustomerId { get; init; }
        public string SenderName { get; init; } = string.Empty;

        public Guid ReceiverCustomerId { get; init; }
        public string ReceiverName { get; init; } = string.Empty;

        public decimal WeightKg { get; init; }

        public ShipmentStatus Status { get; init; }

        public DateTimeOffset CreatedAt { get; init; }

        public List<ShipmentStatusHistoryResponse> StatusHistory { get; init; }
            = new();
    }

    public sealed class ShipmentStatusHistoryResponse
    {
        public ShipmentStatus Status { get; init; }

        public DateTimeOffset OccurredAt { get; init; }

        public string? Notes { get; init; }

        public string? Location { get; init; }
    }

}
