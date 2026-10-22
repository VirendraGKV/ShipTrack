using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ShipTrack.Application.DTOs.Customers
{
    public sealed class CreateCustomerRequest
    {
        [Required]
        [StringLength(150, MinimumLength = 2)]
        public string FullName { get; init; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string Email { get; init; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(30)]
        public string PhoneNumber { get; init; } = string.Empty;
    }
}
