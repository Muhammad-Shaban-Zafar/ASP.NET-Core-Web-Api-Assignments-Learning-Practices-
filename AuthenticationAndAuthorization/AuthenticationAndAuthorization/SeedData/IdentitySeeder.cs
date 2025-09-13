
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using AuthenticationAndAuthorization.Models;
using System.Security.Claims; // Aapki ApplicationUser model ki namespace

public static class IdentitySeeder
{
    public static async Task SeedRolesAndClaimsAsync(IServiceProvider serviceProvider)
    {
        // RoleManager service ko dependency injection se haasil karna
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();


        // 1. Roles aur unke claims seed karna
        var rolesWithClaims = new Dictionary<string, List<Claim>>
        {
            { "SuperAdmin", new List<Claim> { new Claim("Permission", "CanManageProducts") } },
            { "Customer", new List<Claim> { new Claim("Permission", "CanBrowseProducts") } },
        };

        foreach (var roleData in rolesWithClaims)
        {
            string roleName = roleData.Key;
            var claims = roleData.Value;

            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null)
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
                role = await roleManager.FindByNameAsync(roleName);
            }

            var existingClaims = await roleManager.GetClaimsAsync(role);
            foreach (var claim in claims)
            {
                if (!existingClaims.Any(c => c.Type == claim.Type && c.Value == claim.Value))
                {
                    await roleManager.AddClaimAsync(role, claim);
                }
            }
        }

        // 2. SuperAdmin user ko seed karna
        var superAdminUserName = "SuperAdmin";
        var superAdminEmail = "superadmin@example.com";
        var superAdminPassword = "SecureSuperAdmin123!";

        var superAdminUser = await userManager.FindByEmailAsync(superAdminEmail);
        if (superAdminUser == null)
        {
            superAdminUser = new ApplicationUser
            {
                UserName = superAdminUserName,
                Email = superAdminEmail,
                EmailConfirmed = true,
                IsRealCustomer = false // SuperAdmin ke liye IsRealCustomer ko false set kiya gaya hai.
            };

            var result = await userManager.CreateAsync(superAdminUser, superAdminPassword);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(superAdminUser, "SuperAdmin");

                var superAdminClaims = new List<Claim>
                {
                    new Claim("IsSuperAdmin", "True"),
                    new Claim("ManagesId", "All"),
                };
                foreach (var claim in superAdminClaims)
                {
                    await userManager.AddClaimAsync(superAdminUser, claim);
                }
            }
        }

    }
}
