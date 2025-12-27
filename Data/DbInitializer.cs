using Microsoft.AspNetCore.Identity;

namespace App12_RestauranteIdentity.Data
{
    public class DbInitializer
    {
        public static async Task SeedRoles(IServiceProvider services)
        {
            var roleManager =
                services.GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles = { "Admin", "Cajero" };

            foreach (var rol in roles)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                {
                    await roleManager.CreateAsync(
                        new IdentityRole(rol));
                }
            }
        }
    }
}
