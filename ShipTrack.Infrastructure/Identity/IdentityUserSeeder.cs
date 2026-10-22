using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Infrastructure.Identity
{
    public static class IdentityUserSeeder
    {
        public static async Task SeedDevelopmentAdminAsync(
            IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var environment = scope.ServiceProvider
                .GetRequiredService<IConfiguration>();

            if (!environment.GetValue<bool>("SeedAdmin:Enabled"))
                return;

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var email = environment["SeedAdmin:Email"]
                ?? throw new InvalidOperationException(
                    "SeedAdmin:Email is missing.");

            var password = environment["SeedAdmin:Password"]
                ?? throw new InvalidOperationException(
                    "SeedAdmin:Password is missing.");

            var user = await userManager.FindByEmailAsync(email);

            if (user is null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = "ShipTrack Development Admin",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, password);

                if (!result.Succeeded)
                {
                    var errors = string.Join(
                        "; ",
                        result.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"Failed to create development admin: {errors}");
                }
            }

            if (!await userManager.IsInRoleAsync(user, "Admin"))
            {
                var result = await userManager.AddToRoleAsync(user, "Admin");

                if (!result.Succeeded)
                {
                    var errors = string.Join(
                        "; ",
                        result.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"Failed to assign Admin role: {errors}");
                }
            }
        }
    }

}
