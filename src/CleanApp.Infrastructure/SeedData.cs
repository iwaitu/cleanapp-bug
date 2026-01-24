using CleanApp.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace CleanApp.Infrastructure
{
    public class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider, SeedDataOptions? options = null)
        {
            options ??= new SeedDataOptions();
            if (!options.Enabled)
                return;

            var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var roleName = options.RoleName;
            var email = options.AdminEmail;
            var password = options.AdminPassword;

            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var role = new IdentityRole();
                role.Name = roleName;
                var result = await roleManager.CreateAsync(role);
            }


            if (userManager.Users.All(u => u.UserName != email))
            {
                var user = new AppUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                };

                var result = await userManager.CreateAsync(user, password);

                if (result.Succeeded && !string.IsNullOrEmpty(user.Id))
                {
                    await userManager.AddToRoleAsync(user, roleName);
                }
            }
        }
    }
}
