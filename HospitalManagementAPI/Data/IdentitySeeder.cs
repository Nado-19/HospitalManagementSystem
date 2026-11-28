using HospitalManagementAPI.Areas.Auth.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementAPI.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(
            IServiceProvider services,
            IConfiguration configuration)
        {
            var roleManager = services
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = services
                .GetRequiredService<UserManager<ApplicationUser>>();

            var context = services
                .GetRequiredService<ApplicationDbContext>();

            string[] roles =
            {
                "Admin",
                "Receptionist",
                "Doctor"
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    EnsureSucceeded(
                        await roleManager.CreateAsync(
                            new IdentityRole(role)));
                }
            }

            await CreateUserAsync(
                userManager,
                configuration["SeedAdmin:Email"],
                configuration["SeedAdmin:Password"],
                "System Administrator",
                "Admin",
                null,
                configuration.GetValue<bool>(
                    "SeedAdmin:ResetPassword"));

            await CreateUserAsync(
                userManager,
                configuration["SeedReceptionist:Email"],
                configuration["SeedReceptionist:Password"],
                "Hospital Receptionist",
                "Receptionist", null, configuration.GetValue<bool>("SeedReceptionist:ResetPassword"));

            var doctorId = configuration
                .GetValue<int?>("SeedDoctor:DoctorId");

            if (doctorId.HasValue)
            {
                var doctorExists = await context.Doctors
                    .AnyAsync(d =>
                        d.Id == doctorId.Value &&
                        !d.IsDeleted);

                if (!doctorExists)
                {
                    throw new InvalidOperationException(
                        "Configured doctor does not exist.");
                }

                await CreateUserAsync(
                    userManager,
                    configuration["SeedDoctor:Email"],
                    configuration["SeedDoctor:Password"],
                    "Hospital Doctor",
                    "Doctor", doctorId, configuration.GetValue<bool>("SeedDoctor:ResetPassword"));
            }
        }

        private static async Task CreateUserAsync(
            UserManager<ApplicationUser> userManager,
            string? email,
            string? password,
            string fullName,
            string role,
            int? doctorId,
            bool resetPassword = false)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = fullName,
                    DoctorId = doctorId,
                    LockoutEnabled = true
                };

                EnsureSucceeded(
                    await userManager.CreateAsync(
                        user, password));

                EnsureSucceeded(
                    await userManager.AddToRoleAsync(
                        user, role));

                return;
            }

            if (!await userManager.IsInRoleAsync(user, role) ||
                user.DoctorId != doctorId)
            {
                throw new InvalidOperationException(
                    "Existing account configuration does not match.");
            }

            if (resetPassword)
            {
                var token = await userManager
                    .GeneratePasswordResetTokenAsync(user);

                EnsureSucceeded(
                    await userManager.ResetPasswordAsync(
                        user, token, password));

                EnsureSucceeded(
                    await userManager.SetLockoutEndDateAsync(
                        user, null));

                EnsureSucceeded(
                    await userManager.ResetAccessFailedCountAsync(
                        user));
            }
        }

        private static void EnsureSucceeded(
            IdentityResult result)
        {
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                        result.Errors.Select(
                            e => e.Description)));
            }
        }
    }
}