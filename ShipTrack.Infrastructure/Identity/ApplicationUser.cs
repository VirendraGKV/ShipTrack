using Microsoft.AspNetCore.Identity;
using ShipTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Infrastructure.Identity
{
    public sealed class ApplicationUser : IdentityUser<Guid>
    {
        public string FullName { get; set; } = string.Empty;
        public Guid? CustomerId { get; set; }
        public Customer? Customer { get; set; }
    }
}
