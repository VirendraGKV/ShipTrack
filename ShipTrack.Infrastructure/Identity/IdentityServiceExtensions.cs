using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using ShipTrack.Application.Interfaces;
using ShipTrack.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Infrastructure.Identity
{
    public static class IdentityServiceExtensions
    {
        public static IServiceCollection AddShipTrackIdentity(
            this IServiceCollection services)
        {
            services
                .AddIdentityCore<ApplicationUser>(options =>
                {
                    // Password policy
                    options.Password.RequiredLength = 8;
                    options.Password.RequireDigit = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireNonAlphanumeric = true;

                    // Account policy
                    options.User.RequireUniqueEmail = true;

                    // Lock account after repeated failed attempts
                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.DefaultLockoutTimeSpan =
                        TimeSpan.FromMinutes(15);
                    options.Lockout.AllowedForNewUsers = true;
                })
                .AddRoles<IdentityRole<Guid>>()
                .AddEntityFrameworkStores<ShipTrackDbContext>()
                .AddSignInManager()
                .AddDefaultTokenProviders();
            services.AddScoped<IShipmentOwnershipService, ShipmentOwnershipService>();

            return services;
        }
    }

}
