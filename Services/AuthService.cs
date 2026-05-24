using Microsoft.AspNetCore.Identity;

namespace DigitalMarketplace.Services
{
    public interface IAuthService
    {
        Task AssignRoleAsync(IdentityUser user, string roleName);
    }

    public class AuthService : IAuthService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AuthService(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task AssignRoleAsync(IdentityUser user, string roleName)
        {
            // 1. Check if the role exists in the database. If not, create it.
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole(roleName));
            }

            // 2. Assign the user to the requested role
            await _userManager.AddToRoleAsync(user, roleName);
        }
    }
}