using ShipTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Domain.Entities
{
    public class ShipmentStatusHistory
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        public Guid ShipmentId { get; private set; }

        public Shipment Shipment { get; private set; } = null!;

        public ShipmentStatus Status { get; private set; }

        public DateTimeOffset OccurredAt { get; private set; }

        public string? Notes { get; private set; }

        public string? Location { get; private set; }

        // For Entity Framework Core
        private ShipmentStatusHistory()
        {
        }

        internal ShipmentStatusHistory(
            Guid shipmentId,
            ShipmentStatus status,
            DateTimeOffset occurredAt,
            string? notes = null,
            string? location = null)
        {
            if (shipmentId == Guid.Empty)
                throw new ArgumentException(
                    "Shipment ID is required.",
                    nameof(shipmentId));

            if (!Enum.IsDefined(status))
                throw new ArgumentOutOfRangeException(
                    nameof(status),
                    "Invalid shipment status.");

            Id = Guid.NewGuid();
            ShipmentId = shipmentId;
            Status = status;
            OccurredAt = occurredAt;
            Notes = string.IsNullOrWhiteSpace(notes)
                ? null
                : notes.Trim();
            Location = string.IsNullOrWhiteSpace(location)
                ? null
                : location.Trim();
        }
    }
}
