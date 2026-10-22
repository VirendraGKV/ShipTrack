using ShipTrack.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ShipTrack.Application.DTOs.Shipments
{
    public sealed class UpdateShipmentStatusRequest
    {
        [Required]
        [EnumDataType(typeof(ShipmentStatus))]
        public ShipmentStatus? Status { get; init; }

        [StringLength(500)]
        public string? Notes { get; init; }

        [StringLength(200)]
        public string? Location { get; init; }
    }
}
