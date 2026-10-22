using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Application.DTOs.Shipments
{
    public sealed class PagedResponse<T>
    {
        public List<T> Items { get; init; } = [];
        public int PageNumber { get; init; }
        public int PageSize { get; init; }
        public int TotalRecords { get; init; }
        public int TotalPages { get; init; }
    }
}
