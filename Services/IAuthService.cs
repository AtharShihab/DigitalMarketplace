using Microsoft.AspNetCore.Identity;

namespace DigitalMarketplace.Services
{
    public interface IAuthService
    {
        Task AssignRoleAsync(IdentityUser user, string roleName);
    }
}
