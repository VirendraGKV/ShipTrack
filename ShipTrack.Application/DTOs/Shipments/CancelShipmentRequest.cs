using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Application.DTOs.Shipments
{
    public sealed class CancelShipmentRequest
    {
        public string Reason { get; set; } = string.Empty;
        public string? Location { get; set; }
    }
}
