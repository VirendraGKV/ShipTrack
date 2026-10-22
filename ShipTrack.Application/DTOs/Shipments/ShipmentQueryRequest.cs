using ShipTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Application.DTOs.Shipments
{
    public sealed class ShipmentQueryRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public ShipmentStatus? Status { get; set; }
    }
}
