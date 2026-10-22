using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Domain.Enums
{
    public enum ShipmentStatus
    {
        Created = 1,
        PickedUp = 2,
        InTransit = 3,
        OutForDelivery = 4,
        Delivered = 5,
        DeliveryFailed = 6,
        Cancelled = 7
    }
}
