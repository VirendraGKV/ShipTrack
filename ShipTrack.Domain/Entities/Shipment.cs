using ShipTrack.Domain.Enums;

namespace ShipTrack.Domain.Entities;

public class Shipment
{
    private readonly List<ShipmentStatusHistory> _statusHistory = [];

    public Guid Id { get; private set; } = Guid.NewGuid();

    public string TrackingNumber { get; private set; } = string.Empty;

    public Guid SenderCustomerId { get; private set; }

    public Customer Sender { get; private set; } = null!;

    public Guid ReceiverCustomerId { get; private set; }

    public Customer Receiver { get; private set; } = null!;

    public decimal WeightKg { get; private set; }

    public ShipmentStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public IReadOnlyCollection<ShipmentStatusHistory> StatusHistory
        => _statusHistory.AsReadOnly();

    // For Entity Framework Core
    private Shipment()
    {
    }

    public Shipment(
        string trackingNumber,
        Guid senderCustomerId,
        Guid receiverCustomerId,
        decimal weightKg)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(trackingNumber);

        if (senderCustomerId == Guid.Empty)
            throw new ArgumentException(
                "Sender customer ID is required.",
                nameof(senderCustomerId));

        if (receiverCustomerId == Guid.Empty)
            throw new ArgumentException(
                "Receiver customer ID is required.",
                nameof(receiverCustomerId));

        if (senderCustomerId == receiverCustomerId)
            throw new ArgumentException(
                "Sender and receiver must be different customers.");

        if (weightKg <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(weightKg),
                "Shipment weight must be greater than zero.");

        Id = Guid.NewGuid();
        TrackingNumber = trackingNumber.Trim();
        SenderCustomerId = senderCustomerId;
        ReceiverCustomerId = receiverCustomerId;
        WeightKg = weightKg;
        Status = ShipmentStatus.Created;
        CreatedAt = DateTimeOffset.UtcNow;

        // Record the initial shipment status.
        _statusHistory.Add(
            new ShipmentStatusHistory(
                Id,
                ShipmentStatus.Created,
                CreatedAt));
    }

    public void ChangeStatus(
        ShipmentStatus newStatus,
        string? notes = null,
        string? location = null)
    {
        if (!Enum.IsDefined(newStatus))
            throw new ArgumentOutOfRangeException(
                nameof(newStatus),
                "Invalid shipment status.");

        if (!IsValidTransition(Status, newStatus))
            throw new InvalidOperationException(
                $"Cannot change shipment status from {Status} to {newStatus}.");

        Status = newStatus;

        _statusHistory.Add(
            new ShipmentStatusHistory(
                Id,
                newStatus,
                DateTimeOffset.UtcNow,
                notes,
                location));
    }

    private static bool IsValidTransition(
        ShipmentStatus current,
        ShipmentStatus next)
    {
        return current switch
        {
            ShipmentStatus.Created =>
                next is ShipmentStatus.PickedUp
                    or ShipmentStatus.Cancelled,

            ShipmentStatus.PickedUp =>
                next == ShipmentStatus.InTransit,

            ShipmentStatus.InTransit =>
                next == ShipmentStatus.OutForDelivery,

            ShipmentStatus.OutForDelivery =>
                next is ShipmentStatus.Delivered
                    or ShipmentStatus.DeliveryFailed,

            ShipmentStatus.DeliveryFailed =>
                next == ShipmentStatus.InTransit,

            ShipmentStatus.Delivered => false,

            ShipmentStatus.Cancelled => false,

            _ => false
        };
    }
}