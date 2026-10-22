using ShipTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Application.Interfaces
{
    public interface ICustomerRepository
    {
        Task<bool> EmailExistsAsync(
            string email,
            CancellationToken cancellationToken);

        Task AddAsync(
            Customer customer,
            CancellationToken cancellationToken);

        Task<List<Customer>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<Customer?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken);
    }
}
