using ShipTrack.Application.DTOs.Customers;
using ShipTrack.Application.Interfaces;
using ShipTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Application.Services
{
    public sealed class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<Guid> CreateCustomerAsync(
            CreateCustomerRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var fullName = request.FullName?.Trim();
            var email = request.Email?.Trim();
            var phoneNumber = request.PhoneNumber?.Trim();

            ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);

            if (await _customerRepository.EmailExistsAsync(
                    email, cancellationToken))
            {
                throw new InvalidOperationException(
                    "A customer with this email already exists.");
            }

            var customer = new Customer(fullName, email, phoneNumber);

            await _customerRepository.AddAsync(customer, cancellationToken);

            return customer.Id;
        }

        public async Task<List<CustomerResponse>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var customers = await _customerRepository.GetAllAsync(
                cancellationToken);

            return customers.Select(customer => new CustomerResponse
            {
                Id = customer.Id,
                FullName = customer.FullName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber
            }).ToList();
        }

        public async Task<CustomerResponse?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException(
                    "Customer ID cannot be empty.", nameof(id));
            }

            var customer = await _customerRepository.GetByIdAsync(
                id, cancellationToken);

            if (customer is null)
            {
                return null;
            }

            return new CustomerResponse
            {
                Id = customer.Id,
                FullName = customer.FullName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber
            };
        }

        


    }

}
