using Microsoft.EntityFrameworkCore;
using ShipTrack.Application.Interfaces;
using ShipTrack.Domain.Entities;
using ShipTrack.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Infrastructure.Repositories
{
    public sealed class CustomerRepository : ICustomerRepository
    {
        private readonly ShipTrackDbContext _dbContext;

        public CustomerRepository(ShipTrackDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> EmailExistsAsync(
            string email,
            CancellationToken cancellationToken)
        {
            return await _dbContext.Customers
                .AnyAsync(c => c.Email == email, cancellationToken);
        }

        public async Task AddAsync(
            Customer customer,
            CancellationToken cancellationToken)
        {
            await _dbContext.Customers.AddAsync(customer, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<Customer>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            return await _dbContext.Customers
                .AsNoTracking()
                .OrderBy(c => c.FullName)
                .ToListAsync(cancellationToken);
        }

        public async Task<Customer?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken)
        {
            return await _dbContext.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }
    }
}
