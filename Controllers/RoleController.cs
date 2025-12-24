using DeckMaster.Repositories;
using DeckMaster.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeckMaster.Controllers;

[Authorize (Roles = "Admin,Manager")]

public class RoleController:Controller
{
    private readonly ILogger<RoleController> _logger;
    private readonly RoleRepository _roleRepo;
    
    public RoleController(ILogger<RoleController> logger,
        RoleRepository roleRepo)
    {
        _logger = logger;
        _roleRepo = roleRepo;
    }
    public IActionResult Index()
    {
        List<RoleVM> roleVM = _roleRepo.GetAllRoles();
        return View(roleVM);
    }
    

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(RoleVM roleVM)
    {
        if (ModelState.IsValid )
        {
            bool isSuccess = roleVM.RoleName != null && _roleRepo.CreateRole(roleVM.RoleName);
            if (isSuccess)
            {
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["Error"] = "This role is already exist.";
                return RedirectToAction(nameof(Index));
            }
        }

        return View(roleVM);
    }
    
    [HttpGet]
    public IActionResult Delete(string id)
    {
        var roleVm = _roleRepo.GetAllRoles().FirstOrDefault(r => r.Id == id);
        if (roleVm != null)
        {
            return View(roleVm);
        }

        return View("Index");


    }
    
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(string id)
    {
        bool isSuccess = _roleRepo.DeleteRole(id);

        if (isSuccess)
        {
            return RedirectToAction(nameof(Index));
        }
        else
        {
            TempData["Error"] = "This role is currently assigned to users and cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }
    }


    
}