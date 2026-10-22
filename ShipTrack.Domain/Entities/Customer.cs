using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Domain.Entities
{
    public class Customer
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        public string FullName { get; private set; }

        public string Email { get; private set; }

        public string PhoneNumber { get; private set; }

        private Customer()
        {
            // Reserved for ORM materialization.
            FullName = string.Empty;
            Email = string.Empty;
            PhoneNumber = string.Empty;
        }

        public Customer(
            string fullName,
            string email,
            string phoneNumber)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);

            FullName = fullName.Trim();
            Email = email.Trim();
            PhoneNumber = phoneNumber.Trim();
        }
    }
}
