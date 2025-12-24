using DeckMaster.Data;
using DeckMaster.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace DeckMaster.Repositories;

public class RoleRepository
{
    private readonly ApplicationDbContext _context;

    public RoleRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<RoleVM> GetAllRoles()
    {
        return _context.Roles.Select(r => new RoleVM
        {
            Id = r.Id,
            RoleName = r.Name
        }).ToList();
    }

    public RoleVM? GetRole(string id)
    {
        var role = _context.Roles.FirstOrDefault(r => r.Id == id);
        if (role != null)
        {
            return new RoleVM
            {
                Id = role.Id,
                RoleName = role.Name
            };
        }

        return null;
    }

    public bool CreateRole(string roleName)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return false;
            string normalized = roleName.ToUpper();
            bool exists = _context.Roles.Any(r => r.NormalizedName == normalized);
            if (exists) return false;
            
            _context.Roles.Add(new IdentityRole
            {
                Id =  roleName,
                Name = roleName,
                NormalizedName = normalized
            });
            _context.SaveChanges();
            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error creating role:"+$"{e.Message}");
            throw;
        }
    }
    
    public bool DeleteRole(string roleId)
    {
        try
        {
            var role = _context.Roles.FirstOrDefault(r => r.Id == roleId);
            if (role == null)
                return false;
            bool isAssigned = _context.UserRoles
                .Any(ur => ur.RoleId == roleId);

            if (isAssigned)
            {
                return false;
            }
            _context.Roles.Remove(role);
           
            _context.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }
    }
    
