using ShipTrack.Application.DTOs.Shipments;
using ShipTrack.Application.Interfaces;
using ShipTrack.Domain.Entities;
using ShipTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Application.Services
{
    public sealed class ShipmentService : IShipmentService
    {
        private readonly IShipmentRepository _shipmentRepository;

        public ShipmentService(IShipmentRepository shipmentRepository)
        {
            _shipmentRepository = shipmentRepository;
        }

        public async Task<Guid> CreateShipmentAsync(
            CreateShipmentRequest request,
            CancellationToken cancellationToken = default)
        {
            if (request.SenderCustomerId == Guid.Empty)
                throw new ArgumentException("Sender customer ID is required.");

            if (request.ReceiverCustomerId == Guid.Empty)
                throw new ArgumentException("Receiver customer ID is required.");

            if (request.WeightKg <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(request.WeightKg),
                    "Weight must be greater than zero.");

            if (request.SenderCustomerId == request.ReceiverCustomerId)
                throw new ArgumentException(
                    "Sender and receiver must be different customers.");

            var senderExists = await _shipmentRepository.CustomerExistsAsync(
                request.SenderCustomerId,
                cancellationToken);

            if (!senderExists)
                throw new KeyNotFoundException("Sender customer was not found.");

            var receiverExists = await _shipmentRepository.CustomerExistsAsync(
                request.ReceiverCustomerId,
                cancellationToken);

            if (!receiverExists)
                throw new KeyNotFoundException("Receiver customer was not found.");

            var trackingNumber = $"SHP-{Guid.NewGuid():N}"[..16].ToUpperInvariant();

            var shipment = new Shipment(
                trackingNumber,
                request.SenderCustomerId,
                request.ReceiverCustomerId,
                request.WeightKg);

            await _shipmentRepository.AddAsync(
                shipment,
                cancellationToken);

            return shipment.Id;
        }


        public async Task<ShipmentResponse?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException(
                    "Shipment ID cannot be empty.", nameof(id));
            }

            var shipment = await _shipmentRepository.GetByIdAsync(
                id, cancellationToken);

            if (shipment is null)
            {
                return null;
            }

            return new ShipmentResponse
            {
                Id = shipment.Id,
                TrackingNumber = shipment.TrackingNumber,
                SenderCustomerId = shipment.SenderCustomerId,
                SenderName = shipment.Sender.FullName,
                ReceiverCustomerId = shipment.ReceiverCustomerId,
                ReceiverName = shipment.Receiver.FullName,
                WeightKg = shipment.WeightKg,
                Status = shipment.Status,
                CreatedAt = shipment.CreatedAt,
                StatusHistory = shipment.StatusHistory
                    .OrderBy(h => h.OccurredAt)
                    .Select(h => new ShipmentStatusHistoryResponse
                    {
                        Status = h.Status,
                        OccurredAt = h.OccurredAt,
                        Notes = h.Notes,
                        Location = h.Location
                    })
                    .ToList()
            };
        }


        public async Task<ShipmentResponse?> GetByTrackingNumberAsync(
            string trackingNumber,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(trackingNumber);

            trackingNumber = trackingNumber.Trim();

            var shipment = await _shipmentRepository.GetByTrackingNumberAsync(
                trackingNumber, cancellationToken);

            if (shipment is null)
            {
                return null;
            }

            return new ShipmentResponse
            {
                Id = shipment.Id,
                TrackingNumber = shipment.TrackingNumber,
                SenderCustomerId = shipment.SenderCustomerId,
                SenderName = shipment.Sender.FullName,
                ReceiverCustomerId = shipment.ReceiverCustomerId,
                ReceiverName = shipment.Receiver.FullName,
                WeightKg = shipment.WeightKg,
                Status = shipment.Status,
                CreatedAt = shipment.CreatedAt,
                StatusHistory = shipment.StatusHistory
                    .OrderBy(h => h.OccurredAt)
                    .Select(h => new ShipmentStatusHistoryResponse
                    {
                        Status = h.Status,
                        OccurredAt = h.OccurredAt,
                        Notes = h.Notes,
                        Location = h.Location
                    })
                    .ToList()
            };
        }


        public async Task UpdateStatusAsync(
            Guid id,
            UpdateShipmentStatusRequest request,
            CancellationToken cancellationToken = default)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException(
                    "Shipment ID cannot be empty.", nameof(id));
            }

            ArgumentNullException.ThrowIfNull(request);

            if (!request.Status.HasValue || !Enum.IsDefined(request.Status.Value))
            {
                throw new ArgumentException("Invalid shipment status.");
            }

            var shipment = await _shipmentRepository.GetForUpdateAsync(
                id, cancellationToken);

            if (shipment is null)
            {
                throw new KeyNotFoundException("Shipment not found.");
            }

            // Domain layer validates allowed transitions
            // and adds a new status history entry.
            shipment.ChangeStatus(request.Status.Value, request.Notes, request.Location);
            // The last history entry is the one just created by ChangeStatus().
            var newHistory = shipment.StatusHistory
                .OrderByDescending(h => h.OccurredAt)
                .First();

            _shipmentRepository.AddStatusHistory(newHistory);
            await _shipmentRepository.SaveChangesAsync(cancellationToken);
        }
        public async Task<List<ShipmentListResponse>> GetAllAsync(
    CancellationToken cancellationToken)
        {
            var shipments = await _shipmentRepository.GetAllAsync(
                cancellationToken);

            return shipments.Select(s => new ShipmentListResponse
            {
                Id = s.Id,
                TrackingNumber = s.TrackingNumber,
                SenderName = s.Sender.FullName,
                ReceiverName = s.Receiver.FullName,
                WeightKg = s.WeightKg,
                Status = s.Status.ToString(),
                CreatedAt = s.CreatedAt
            }).ToList();
        }
        public async Task<PagedResponse<ShipmentListResponse>> GetPagedAsync(
    ShipmentQueryRequest request,
    CancellationToken cancellationToken)
        {
            if (request.PageNumber < 1)
                throw new ArgumentException("Page number must be at least 1.");

            if (request.PageSize < 1 || request.PageSize > 100)
                throw new ArgumentException(
                    "Page size must be between 1 and 100.");

            if (request.Status.HasValue &&
                !Enum.IsDefined(request.Status.Value))
            {
                throw new ArgumentException("Invalid shipment status.");
            }

            var (shipments, totalRecords) =
                await _shipmentRepository.GetPagedAsync(
                    request.PageNumber,
                    request.PageSize,
                    request.Status,
                    cancellationToken);

            var items = shipments.Select(s => new ShipmentListResponse
            {
                Id = s.Id,
                TrackingNumber = s.TrackingNumber,
                SenderName = s.Sender.FullName,
                ReceiverName = s.Receiver.FullName,
                WeightKg = s.WeightKg,
                Status = s.Status.ToString(),
                CreatedAt = s.CreatedAt
            }).ToList();

            return new PagedResponse<ShipmentListResponse>
            {
                Items = items,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling(
                    totalRecords / (double)request.PageSize)
            };
        }


        public async Task CancelAsync(
            Guid id,
            CancelShipmentRequest request,
            CancellationToken cancellationToken)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Shipment ID is required.");

            if (string.IsNullOrWhiteSpace(request.Reason))
                throw new ArgumentException("Cancellation reason is required.");

            var shipment = await _shipmentRepository.GetForUpdateAsync(
                id, cancellationToken);

            if (shipment is null)
                throw new KeyNotFoundException("Shipment not found.");

            var historyCount = shipment.StatusHistory.Count;

            shipment.ChangeStatus(
                ShipmentStatus.Cancelled,
                request.Reason,
                request.Location);

            var newHistory = shipment.StatusHistory
                .Skip(historyCount)
                .Single();

            _shipmentRepository.AddStatusHistory(newHistory);

            await _shipmentRepository.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<ShipmentStatusHistoryResponse>?> GetStatusHistoryAsync(
    Guid shipmentId,
    CancellationToken cancellationToken)
        {
            var shipment = await _shipmentRepository.GetByIdAsync(
                shipmentId,
                cancellationToken);

            if (shipment is null)
            {
                return null;
            }

            return shipment.StatusHistory
                .OrderBy(history => history.OccurredAt)
                .Select(history => new ShipmentStatusHistoryResponse
                {
                    Status = history.Status,
                    OccurredAt = history.OccurredAt,
                    Notes = history.Notes,
                    Location = history.Location
                })
                .ToList();
        }




    }
}
