using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication7.Models;

namespace WebApplication7.Controllers;

[Authorize]
public class UsersController(UserManager<ApplicationUser> userManager, ILogger<UsersController> logger)
    : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var students = await userManager.GetUsersInRoleAsync("Student");
        var model = students
            .OrderBy(user => user.LastName)
            .ThenBy(user => user.FirstName)
            .Select(user => new UserListViewModel
            {
                Id = user.Id,
                FullName = $"{user.FirstName} {user.LastName}".Trim(),
                Email = user.Email ?? user.UserName ?? string.Empty
            })
            .ToList();

        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        if (await userManager.IsInRoleAsync(user, "Admin"))
        {
            return Forbid();
        }

        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View("Index", await GetStudentsAsync());
        }

        logger.LogInformation("Student жойылды: {Email}", user.Email);
        return RedirectToAction(nameof(Index));
    }

    private async Task<List<UserListViewModel>> GetStudentsAsync()
    {
        var students = await userManager.GetUsersInRoleAsync("Student");
        return students
            .OrderBy(user => user.LastName)
            .ThenBy(user => user.FirstName)
            .Select(user => new UserListViewModel
            {
                Id = user.Id,
                FullName = $"{user.FirstName} {user.LastName}".Trim(),
                Email = user.Email ?? user.UserName ?? string.Empty
            })
            .ToList();
    }
}
