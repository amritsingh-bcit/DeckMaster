using DeckMaster.Data;
using DeckMaster.ViewModels;

namespace DeckMaster.Repositories;

public class UserRepository
{
    private ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<UserVM> GetAllUsers()
    {
        return _context.Users.Select(u => new UserVM
        {
            Email = u.Email,
        }).ToList();
    }
}