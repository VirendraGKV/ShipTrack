using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShipTrack.Application.Interfaces;
using ShipTrack.Infrastructure.Data;
using ShipTrack.Infrastructure.Identity;
using ShipTrack.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using ShipTrack.Application.Authentication;

namespace ShipTrack.Infrastructure
{
    public static class DependencyInjection 
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString =
                configuration.GetConnectionString("ShipTrackConnection")
                ?? throw new InvalidOperationException(
                    "ShipTrackConnection is not configured.");

            services.AddDbContext<ShipTrackDbContext>(options =>
                options.UseSqlServer(connectionString));
            services.AddScoped<IShipmentRepository, ShipmentRepository>();

            services.AddScoped<ICustomerRepository, CustomerRepository>();

            services.AddScoped<IJwtTokenService, JwtTokenService>();
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}
