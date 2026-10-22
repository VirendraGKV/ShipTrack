using ShipTrack.Application.DTOs.Shipments;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Application.Interfaces
{
    public interface IShipmentService
    {
        Task<Guid> CreateShipmentAsync(
            CreateShipmentRequest request,
            CancellationToken cancellationToken = default);

        Task<ShipmentResponse?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<ShipmentResponse?> GetByTrackingNumberAsync(
            string trackingNumber,
            CancellationToken cancellationToken = default);

        Task UpdateStatusAsync(
            Guid id,
            UpdateShipmentStatusRequest request,
            CancellationToken cancellationToken = default);

        Task<List<ShipmentListResponse>> GetAllAsync(
    CancellationToken cancellationToken);

        Task<PagedResponse<ShipmentListResponse>> GetPagedAsync(
    ShipmentQueryRequest request,
    CancellationToken cancellationToken);


        Task CancelAsync(
            Guid id,
            CancelShipmentRequest request,
            CancellationToken cancellationToken);

        Task<List<ShipmentStatusHistoryResponse>?> GetStatusHistoryAsync(
    Guid shipmentId,
    CancellationToken cancellationToken);



    }
}
