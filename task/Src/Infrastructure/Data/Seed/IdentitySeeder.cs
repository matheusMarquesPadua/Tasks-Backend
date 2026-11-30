using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace task.Src.Infrastructure.Data.Seed;

public static class IdentitySeeder
{
    public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
        string[] roles = { "Admin", "User" };

        foreach (var role in roles)
        {
            if(!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<int>(role));
            }
        }
    }
}