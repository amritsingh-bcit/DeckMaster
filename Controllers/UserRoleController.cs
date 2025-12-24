using DeckMaster.Repositories;
using DeckMaster.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DeckMaster.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class UserRoleController : Controller
{
    private readonly UserRepository _userRepo;
    private readonly RoleRepository _roleRepo;
    private readonly UserRoleRepository _userRoleRepo;

    public UserRoleController(UserRepository userRepo,
        RoleRepository roleRepo,
        UserRoleRepository userRoleRepo
    )
    {
        _userRepo = userRepo;
        _roleRepo = roleRepo;
        _userRoleRepo = userRoleRepo;
    }

    public IActionResult Index()
    {
        var users = _userRepo.GetAllUsers();
        return View(users);
    }

    public async Task<IActionResult> Detail(string userName)
    {
        var roles = await _userRoleRepo.GetUserRolesAsync(userName);
        ViewBag.UserName = userName;
        return View(roles);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(string userName)
    {
        BuildDropdowmLists(userName);
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserRoleVM userRoleVm)
    {
        if (!ModelState.IsValid)
        {
            BuildDropdowmLists(userRoleVm.Email ?? string.Empty);
            return View(userRoleVm);
        }

        var success = await _userRoleRepo.AddUserRoleAsync(userRoleVm.Email, userRoleVm.Role);
        if (!success)
        {
            ModelState.AddModelError("",
                "Unable to assign the role. The user may already" + "have this role or the role does not exist.");
            BuildDropdowmLists(userRoleVm.Email);
            return View(userRoleVm);
        }

        return RedirectToAction("Detail", "UserRole", new { userName = userRoleVm.Email });
    }

    [HttpGet]
    public IActionResult Delete(string userName, string role)
    {
        
        var vm = new UserRoleVM
        {
            Email = userName ?? string.Empty,
            Role = role ?? string.Empty
        };

        return View(vm);
    }
    
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleConfirmed(UserRoleVM userRoleVm)
    {
        await _userRoleRepo.RemoveUserRoleAsync(userRoleVm.Email,userRoleVm.Role);

        return RedirectToAction("Detail", new {userName=userRoleVm.Email});
    }

    private void BuildDropdowmLists(string selectedUSer)
    {
        var users = _userRepo.GetAllUsers();
        ViewBag.UserSelectList = new SelectList(
            users.Select(u => new SelectListItem
            {
                Value = u.Email,
                Text = u.Email
            }),
            "Value",
            "Text",
            selectedUSer
        );

        var roles = _roleRepo.GetAllRoles();
        ViewBag.RoleSelectList = new SelectList(
            roles.Select(r => new SelectListItem
            {
                Value = r.RoleName,
                Text = r.RoleName
            }),
            "Value",
            "Text"
        );
        ViewBag.SelectedUser = selectedUSer;
    }
}