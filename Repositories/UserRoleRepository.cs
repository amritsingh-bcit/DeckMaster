using DeckMaster.Models;
using DeckMaster.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace DeckMaster.Repositories;

public class UserRoleRepository
{
    private readonly UserManager<IdentityUser> _userManager;

    public UserRoleRepository(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<bool> AddUserRoleAsync(string email, string roleName)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return false;

        var result = await _userManager.AddToRoleAsync(user, roleName);
        return result.Succeeded;
    }

    public async Task<bool> RemoveUserRoleAsync(string email, string roleName)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return false;

        var result = await _userManager.RemoveFromRoleAsync(user, roleName);
        return result.Succeeded;
    }

    public async Task<IEnumerable<RoleVM>> GetUserRolesAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return Enumerable.Empty<RoleVM>();

        var roles = await _userManager.GetRolesAsync(user);
        return roles.Select(r => new RoleVM { RoleName = r });
    }
    
    
    
    
}