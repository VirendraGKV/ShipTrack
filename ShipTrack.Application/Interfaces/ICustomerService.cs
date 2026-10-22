using ShipTrack.Application.DTOs.Customers;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Application.Interfaces
{

    public interface ICustomerService
    {
        Task<Guid> CreateCustomerAsync(
            CreateCustomerRequest request,
            CancellationToken cancellationToken = default);

        Task<List<CustomerResponse>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<CustomerResponse?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default);

     
    }
}
